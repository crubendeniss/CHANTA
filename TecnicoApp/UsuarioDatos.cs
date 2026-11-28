using System;
using System.Data;
using System.Data.SqlClient;

namespace TecnicoApp
{
    public class UsuarioDatos
    {
        // Valida usuario y clave. La clave se guarda como hash SHA-256, asi que el hash
        // se calcula en SQL Server con la misma funcion con la que se guardo.
        public bool IniciarSesion(string usuario, string clave)
        {
            string sql = @"SELECT u.idUsuario, u.usuario, u.rol,
                                  ISNULL(t.idTecnico, 0)  AS idTecnico,
                                  ISNULL(t.idDistrito, 0) AS idSede,
                                  ISNULL(d.nombre, '')    AS sede
                           FROM USUARIO u
                           LEFT JOIN TECNICO t  ON t.idUsuario  = u.idUsuario
                           LEFT JOIN DISTRITO d ON d.idDistrito = t.idDistrito
                           WHERE u.usuario = @usuario
                             AND u.clave = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @clave), 2)";

            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                // Importante: VarChar (no nvarchar), para que el hash sea el mismo que el del script SQL
                cmd.Parameters.Add("@usuario", SqlDbType.VarChar, 50).Value = usuario;
                cmd.Parameters.Add("@clave", SqlDbType.VarChar, 100).Value = clave;
                cn.Open();
                using (SqlDataReader dr = cmd.ExecuteReader())
                {
                    if (!dr.Read()) return false;

                    Sesion.IdUsuario = Convert.ToInt32(dr["idUsuario"]);
                    Sesion.Usuario = dr["usuario"].ToString();
                    Sesion.Rol = dr["rol"].ToString().Trim().ToUpper();
                    Sesion.IdTecnico = Convert.ToInt32(dr["idTecnico"]);
                    Sesion.IdSede = Convert.ToInt32(dr["idSede"]);
                    Sesion.Sede = dr["sede"].ToString();
                    return true;
                }
            }
        }

        // ---------- Administracion de usuarios (solo administrador) ----------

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

        // Nunca se muestra la clave
        public DataTable Listar()
        {
            return Consultar(@"SELECT u.idUsuario, u.usuario, u.rol, t.nombre AS tecnico
                               FROM USUARIO u
                               LEFT JOIN TECNICO t ON t.idUsuario = u.idUsuario
                               ORDER BY u.idUsuario");
        }

        // Tecnicos que todavia no tienen cuenta de usuario
        public DataTable ListarTecnicosSinUsuario()
        {
            return Consultar("SELECT idTecnico, nombre FROM TECNICO WHERE idUsuario IS NULL ORDER BY nombre");
        }

        public bool ExisteUsuario(string usuario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM USUARIO WHERE usuario = @u", cn))
            {
                cmd.Parameters.Add("@u", SqlDbType.VarChar, 50).Value = usuario;
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        // Crea el usuario con la clave cifrada y, si es tecnico, lo vincula a su fila de TECNICO
        public void Crear(string usuario, string clave, string rol, int idTecnico)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idNuevo;
                        using (SqlCommand cmd = new SqlCommand(
                            @"INSERT INTO USUARIO (usuario, clave, rol)
                              VALUES (@u, CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @c), 2), @r);
                              SELECT CAST(SCOPE_IDENTITY() AS int);", cn, tx))
                        {
                            cmd.Parameters.Add("@u", SqlDbType.VarChar, 50).Value = usuario;
                            cmd.Parameters.Add("@c", SqlDbType.VarChar, 100).Value = clave;
                            cmd.Parameters.Add("@r", SqlDbType.VarChar, 30).Value = rol;
                            idNuevo = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        if (idTecnico > 0)
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                "UPDATE TECNICO SET idUsuario = @id WHERE idTecnico = @t", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", idNuevo);
                                cmd.Parameters.AddWithValue("@t", idTecnico);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }

        public void CambiarClave(int idUsuario, string clave)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(
                "UPDATE USUARIO SET clave = CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @c), 2) WHERE idUsuario = @id", cn))
            {
                cmd.Parameters.Add("@c", SqlDbType.VarChar, 100).Value = clave;
                cmd.Parameters.AddWithValue("@id", idUsuario);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int idUsuario)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        // Primero se desvincula del tecnico para no romper la llave foranea
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE TECNICO SET idUsuario = NULL WHERE idUsuario = @id", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", idUsuario);
                            cmd.ExecuteNonQuery();
                        }
                        using (SqlCommand cmd = new SqlCommand(
                            "DELETE FROM USUARIO WHERE idUsuario = @id", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@id", idUsuario);
                            cmd.ExecuteNonQuery();
                        }
                        tx.Commit();
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
