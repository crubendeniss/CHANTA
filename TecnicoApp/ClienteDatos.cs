using System;
using System.Data;
using System.Data.SqlClient;

namespace TecnicoApp
{
    // Clase de acceso a datos: todo el SQL de CLIENTE vive aqui
    public class ClienteDatos
    {
        public DataTable Listar()
        {
            string sql = @"SELECT c.idCliente, c.nombre, c.dni, c.telefono, c.correo, c.idDistrito, d.nombre AS distrito
                           FROM CLIENTE c
                           INNER JOIN DISTRITO d ON c.idDistrito = d.idDistrito
                           ORDER BY c.idCliente";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable ListarDistritos()
        {
            string sql = "SELECT idDistrito, nombre FROM DISTRITO ORDER BY nombre";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // true si ya existe otro cliente con ese DNI (idExcluir = el cliente que se esta editando, o 0)
        public bool ExisteDni(string dni, int idExcluir)
        {
            string sql = "SELECT COUNT(*) FROM CLIENTE WHERE dni = @dni AND idCliente <> @id";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@dni", dni);
                cmd.Parameters.AddWithValue("@id", idExcluir);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        public int Insertar(Cliente c)
        {
            string sql = "INSERT INTO CLIENTE (nombre, dni, telefono, correo, idDistrito) VALUES (@nombre, @dni, @telefono, @correo, @idDistrito)";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@dni", c.Dni);
                cmd.Parameters.AddWithValue("@telefono", c.Telefono);
                cmd.Parameters.AddWithValue("@correo", string.IsNullOrWhiteSpace(c.Correo) ? (object)DBNull.Value : c.Correo.Trim());
                cmd.Parameters.AddWithValue("@idDistrito", c.IdDistrito);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int Actualizar(Cliente c)
        {
            string sql = @"UPDATE CLIENTE
                           SET nombre = @nombre, dni = @dni, telefono = @telefono, correo = @correo, idDistrito = @idDistrito
                           WHERE idCliente = @idCliente";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@nombre", c.Nombre);
                cmd.Parameters.AddWithValue("@dni", c.Dni);
                cmd.Parameters.AddWithValue("@telefono", c.Telefono);
                cmd.Parameters.AddWithValue("@correo", string.IsNullOrWhiteSpace(c.Correo) ? (object)DBNull.Value : c.Correo.Trim());
                cmd.Parameters.AddWithValue("@idDistrito", c.IdDistrito);
                cmd.Parameters.AddWithValue("@idCliente", c.IdCliente);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public int Eliminar(int idCliente)
        {
            string sql = "DELETE FROM CLIENTE WHERE idCliente = @idCliente";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@idCliente", idCliente);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
