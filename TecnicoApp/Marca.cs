using System;
using System.Data.SqlClient;

namespace TecnicoApp
{
    // Nombre del negocio, eslogan, tema de colores y si se usa el diseno automatico.
    // Se guardan en la tabla CONFIGURACION y se cambian desde el programa (menu Configuracion).
    public static class Marca
    {
        public static string Nombre = "CHANTA - CENTRO ESPECIALIZADO EN RED TECNICA";
        public static string Eslogan = "";
        public static string TemaActual = "Azul";

        // Iniciales para el logo (ejemplo: "CHANTA - CENTRO ..." -> "CH")
        public static string Iniciales
        {
            get
            {
                string baseTexto = Nombre.Trim();
                int corte = baseTexto.IndexOf(" - ");
                if (corte > 0) baseTexto = baseTexto.Substring(0, corte);

                string[] palabras = baseTexto.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (palabras.Length == 0) return "TP";
                if (palabras.Length == 1)
                    return palabras[0].Substring(0, Math.Min(2, palabras[0].Length)).ToUpper();
                return (palabras[0].Substring(0, 1) + palabras[1].Substring(0, 1)).ToUpper();
            }
        }

        // Si el nombre trae " - " (ejemplo: "CHANTA - CENTRO ESPECIALIZADO ..."), la primera parte
        // es el nombre principal y el resto pasa a ser el subtitulo.
        public static void Dividir(out string principal, out string secundaria)
        {
            principal = Nombre.Trim();
            secundaria = Eslogan.Trim();
            int corte = principal.IndexOf(" - ");
            if (corte > 0)
            {
                string resto = principal.Substring(corte + 3).Trim();
                principal = principal.Substring(0, corte).Trim();
                secundaria = (secundaria == "") ? resto : resto + "  |  " + secundaria;
            }
        }

        public static void Cargar()
        {
            try
            {
                using (SqlConnection cn = Conexion.ObtenerConexion())
                using (SqlCommand cmd = new SqlCommand("SELECT clave, valor FROM CONFIGURACION", cn))
                {
                    cn.Open();
                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            string clave = dr["clave"].ToString().Trim();
                            string valor = dr["valor"].ToString().Trim();

                            if (clave == "ESLOGAN") Eslogan = valor;                       // puede quedar vacio
                            else if (clave == "NOMBRE_NEGOCIO" && valor != "") Nombre = valor;
                            else if (clave == "TEMA" && valor != "") TemaActual = valor;
                            else if (clave == "DISENO_AUTOMATICO") Tema.Activo = (valor.ToUpper() != "NO");
                        }
                    }
                }
            }
            catch (SqlException)
            {
                // Si la tabla todavia no existe (o no hay conexion) se usan los valores por defecto
            }
        }

        private static void GuardarValor(SqlConnection cn, SqlTransaction tx, string clave, string valor)
        {
            using (SqlCommand cmd = new SqlCommand(
                @"UPDATE CONFIGURACION SET valor = @v WHERE clave = @k;
                  IF @@ROWCOUNT = 0 INSERT INTO CONFIGURACION (clave, valor) VALUES (@k, @v);", cn, tx))
            {
                cmd.Parameters.AddWithValue("@k", clave);
                cmd.Parameters.AddWithValue("@v", valor);
                cmd.ExecuteNonQuery();
            }
        }

        public static void Guardar(string nombre, string eslogan, string tema, bool disenoAutomatico)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        GuardarValor(cn, tx, "NOMBRE_NEGOCIO", nombre);
                        GuardarValor(cn, tx, "ESLOGAN", eslogan);
                        GuardarValor(cn, tx, "TEMA", tema);
                        GuardarValor(cn, tx, "DISENO_AUTOMATICO", disenoAutomatico ? "SI" : "NO");
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
            Nombre = nombre;
            Eslogan = eslogan;
            TemaActual = tema;
            Tema.Activo = disenoAutomatico;
        }
    }
}
