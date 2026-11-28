using System;
using System.Data;
using System.Data.SqlClient;

namespace TecnicoApp
{
    public class RepuestoDatos
    {
        // Un repuesto con este stock (o menos) se considera "stock bajo"
        public const int STOCK_BAJO = 10;

        private DataTable Consultar(string sql, int? idParametro)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                if (idParametro.HasValue)
                    da.SelectCommand.Parameters.AddWithValue("@id", idParametro.Value);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Repuestos para el combo: "Disco SSD 480GB  -  S/ 130.00  (stock 15)"
        public DataTable ListarParaCombo()
        {
            string sql = @"SELECT idRepuesto,
                                  nombre + '  -  S/ ' + CAST(precio AS varchar(20)) + '  (stock ' + CAST(stock AS varchar(10)) + ')' AS texto
                           FROM REPUESTO
                           ORDER BY nombre";
            return Consultar(sql, null);
        }

        // Repuestos usados en una reparacion
        public DataTable ListarDetalle(int idReparacion)
        {
            string sql = @"SELECT d.idRepuesto, r.nombre AS repuesto, d.cantidad, d.precioUnit,
                                  d.cantidad * d.precioUnit AS subtotal
                           FROM DETALLE_REPARACION d
                           INNER JOIN REPUESTO r ON r.idRepuesto = d.idRepuesto
                           WHERE d.idReparacion = @id
                           ORDER BY r.nombre";
            return Consultar(sql, idReparacion);
        }

        // Estado, mano de obra y total de repuestos de una reparacion (null si no existe)
        public DataRow ObtenerResumen(int idReparacion)
        {
            string sql = @"SELECT r.estado, r.costoManoObra,
                                  ISNULL((SELECT SUM(d.cantidad * d.precioUnit)
                                          FROM DETALLE_REPARACION d
                                          WHERE d.idReparacion = r.idReparacion), 0) AS repuestos
                           FROM REPARACION r
                           WHERE r.idReparacion = @id";
            DataTable dt = Consultar(sql, idReparacion);
            return dt.Rows.Count > 0 ? dt.Rows[0] : null;
        }

        public int ContarStockBajo()
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM REPUESTO WHERE stock <= @u", cn))
            {
                cmd.Parameters.AddWithValue("@u", STOCK_BAJO);
                cn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private static void VerificarReparacionEditable(SqlConnection cn, SqlTransaction tx, int idReparacion)
        {
            // Conserva el bloqueo hasta confirmar el cambio de stock o revertirlo.
            using (SqlCommand cmd = new SqlCommand(
                "SELECT estado FROM REPARACION WITH (UPDLOCK, HOLDLOCK) WHERE idReparacion = @id", cn, tx))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = idReparacion;
                object estado = cmd.ExecuteScalar();
                if (estado == null)
                    throw new InvalidOperationException("No se encontró la reparación.");
                if (string.Equals(estado.ToString().Trim(), "ENTREGADO", StringComparison.OrdinalIgnoreCase))
                    throw new InvalidOperationException("La reparación ya fue entregada. No se pueden modificar sus repuestos.");
            }
        }

        // Agrega un repuesto a la reparacion y descuenta el stock, todo en una transaccion
        public void Agregar(int idReparacion, int idRepuesto, int cantidad)
        {
            if (cantidad <= 0)
                throw new InvalidOperationException("La cantidad debe ser mayor que cero.");

            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        VerificarReparacionEditable(cn, tx, idReparacion);

                        // 1. Descontar stock (solo si alcanza)
                        using (SqlCommand cmd = new SqlCommand(
                            "UPDATE REPUESTO SET stock = stock - @c WHERE idRepuesto = @r AND stock >= @c", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@c", cantidad);
                            cmd.Parameters.AddWithValue("@r", idRepuesto);
                            if (cmd.ExecuteNonQuery() == 0)
                                throw new InvalidOperationException("No hay stock suficiente de ese repuesto.");
                        }

                        // 2. Precio actual del repuesto
                        decimal precio;
                        using (SqlCommand cmd = new SqlCommand(
                            "SELECT precio FROM REPUESTO WHERE idRepuesto = @r", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@r", idRepuesto);
                            precio = Convert.ToDecimal(cmd.ExecuteScalar());
                        }

                        // 3. Si el repuesto ya estaba en la reparacion, suma la cantidad
                        int filas;
                        using (SqlCommand cmd = new SqlCommand(
                            @"UPDATE DETALLE_REPARACION SET cantidad = cantidad + @c
                              WHERE idReparacion = @id AND idRepuesto = @r", cn, tx))
                        {
                            cmd.Parameters.AddWithValue("@c", cantidad);
                            cmd.Parameters.AddWithValue("@id", idReparacion);
                            cmd.Parameters.AddWithValue("@r", idRepuesto);
                            filas = cmd.ExecuteNonQuery();
                        }

                        // 4. Si no estaba, lo inserta con el precio de hoy
                        if (filas == 0)
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                @"INSERT INTO DETALLE_REPARACION (idReparacion, idRepuesto, cantidad, precioUnit)
                                  VALUES (@id, @r, @c, @p)", cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@id", idReparacion);
                                cmd.Parameters.AddWithValue("@r", idRepuesto);
                                cmd.Parameters.AddWithValue("@c", cantidad);
                                cmd.Parameters.AddWithValue("@p", precio);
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

        // Quita un repuesto de la reparacion y devuelve el stock, todo en una transaccion
        public void Quitar(int idReparacion, int idRepuesto)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        VerificarReparacionEditable(cn, tx, idReparacion);

                        // Devuelve exclusivamente las unidades borradas en esta operación.
                        using (SqlCommand cmd = new SqlCommand(
                            @"DECLARE @quitados TABLE (cantidad int);
                              DELETE FROM DETALLE_REPARACION
                              OUTPUT DELETED.cantidad INTO @quitados (cantidad)
                              WHERE idReparacion = @id AND idRepuesto = @r;

                              UPDATE REPUESTO
                              SET stock = stock + (SELECT SUM(cantidad) FROM @quitados)
                              WHERE idRepuesto = @r AND EXISTS (SELECT 1 FROM @quitados);

                              IF @@ROWCOUNT = 0 AND EXISTS (SELECT 1 FROM @quitados)
                                  THROW 50001, 'No se encontró el repuesto para devolver el stock.', 1;", cn, tx))
                        {
                            cmd.Parameters.Add("@id", SqlDbType.Int).Value = idReparacion;
                            cmd.Parameters.Add("@r", SqlDbType.Int).Value = idRepuesto;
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
