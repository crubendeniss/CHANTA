using System;
using System.Data;
using System.Data.SqlClient;

namespace TecnicoApp
{
    // Historial de avisos enviados a los clientes
    public class NotificacionDatos
    {
        public void Registrar(int idReparacion, string medio, string destino, string estado, string detalle)
        {
            if (detalle != null && detalle.Length > 290) detalle = detalle.Substring(0, 290);

            string sql = @"INSERT INTO NOTIFICACION (idReparacion, medio, destino, estado, detalle)
                           VALUES (@id, @medio, @destino, @estado, @detalle)";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@id", idReparacion);
                cmd.Parameters.AddWithValue("@medio", medio);
                cmd.Parameters.AddWithValue("@destino", destino);
                cmd.Parameters.AddWithValue("@estado", estado);
                cmd.Parameters.AddWithValue("@detalle", (object)detalle ?? DBNull.Value);
                cn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable Listar(int idReparacion)
        {
            string sql = @"SELECT fecha, medio, destino, estado
                           FROM NOTIFICACION
                           WHERE idReparacion = @id
                           ORDER BY fecha DESC";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", idReparacion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
