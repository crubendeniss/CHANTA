using System;
using System.Data;
using System.Data.SqlClient;

namespace TecnicoApp
{
    // Acceso a datos de los tecnicos y sus sedes (distritos)
    public class TecnicoDatos
    {
        private DataTable Consultar(string sql)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable Listar()
        {
            return Consultar(@"SELECT t.idTecnico, t.nombre, t.especialidad, RTRIM(t.telefono) AS telefono,
                                      t.idDistrito, d.nombre AS sede, u.usuario
                               FROM TECNICO t
                               LEFT JOIN DISTRITO d ON d.idDistrito = t.idDistrito
                               LEFT JOIN USUARIO  u ON u.idUsuario  = t.idUsuario
                               ORDER BY t.idTecnico");
        }

        public DataTable ListarSedes()
        {
            return Consultar("SELECT idDistrito, nombre FROM DISTRITO ORDER BY nombre");
        }

        public int Contar()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TECNICO", cn))
            {
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private object Telefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono)) return DBNull.Value;
            return telefono.Trim();
        }

        public void Insertar(string nombre, string especialidad, string telefono, int idDistrito)
        {
            string sql = @"INSERT INTO TECNICO (nombre, especialidad, telefono, idDistrito)
                           VALUES (@n, @e, @t, @d)";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@n", nombre);
                cmd.Parameters.AddWithValue("@e", especialidad);
                cmd.Parameters.AddWithValue("@t", Telefono(telefono));
                cmd.Parameters.AddWithValue("@d", idDistrito);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Edita nombre, especialidad, telefono y sede (cambiar la sede = rotar al tecnico)
        public void Actualizar(int idTecnico, string nombre, string especialidad, string telefono, int idDistrito)
        {
            string sql = @"UPDATE TECNICO
                           SET nombre = @n, especialidad = @e, telefono = @t, idDistrito = @d
                           WHERE idTecnico = @id";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@n", nombre);
                cmd.Parameters.AddWithValue("@e", especialidad);
                cmd.Parameters.AddWithValue("@t", Telefono(telefono));
                cmd.Parameters.AddWithValue("@d", idDistrito);
                cmd.Parameters.AddWithValue("@id", idTecnico);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idTecnico)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("DELETE FROM TECNICO WHERE idTecnico = @id", cn))
            {
                cmd.Parameters.AddWithValue("@id", idTecnico);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // Rota a todos: cada tecnico pasa a la siguiente sede (la ultima vuelve a la primera).
        // Las sedes que se usan son las que hoy tienen tecnicos.
        public void Rotar()
        {
            string sql = @"SELECT idDistrito, ROW_NUMBER() OVER (ORDER BY idDistrito) AS n
                           INTO #sedes
                           FROM (SELECT DISTINCT idDistrito FROM TECNICO WHERE idDistrito IS NOT NULL) x;

                           DECLARE @total INT = (SELECT COUNT(*) FROM #sedes);

                           UPDATE t SET t.idDistrito = sig.idDistrito
                           FROM TECNICO t
                           INNER JOIN #sedes cur ON cur.idDistrito = t.idDistrito
                           INNER JOIN #sedes sig ON sig.n = CASE WHEN cur.n = @total THEN 1 ELSE cur.n + 1 END;

                           DROP TABLE #sedes;";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
