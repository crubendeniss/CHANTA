using System;
using System.Data;
using System.Data.SqlClient;

namespace TecnicoApp
{
    public class ReparacionDatos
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
            return Listar(0);
        }

        // Reparaciones con cliente, equipo, tecnico, sede, diagnostico, fechas y total a pagar.
        // idSede = 0 muestra todas las sedes; si es mayor a 0, solo las reparaciones de esa sede.
        public DataTable Listar(int idSede)
        {
            string sql = @"SELECT r.idReparacion, c.nombre AS cliente, c.dni, e.tipo, e.marca,
                                  t.nombre AS tecnico, ds.nombre AS sede, r.estado, r.diagnostico,
                                  r.fecha AS fechaIngreso, r.fechaInicio, r.fechaEntrega,
                                  CASE WHEN r.fechaInicio IS NULL THEN NULL
                                       ELSE DATEDIFF(DAY, r.fechaInicio, ISNULL(r.fechaEntrega, CAST(GETDATE() AS date))) END AS dias,
                                  r.costoManoObra + ISNULL(SUM(d.cantidad * d.precioUnit), 0) AS total
                           FROM REPARACION r
                           INNER JOIN EQUIPO  e ON r.idEquipo  = e.idEquipo
                           INNER JOIN CLIENTE c ON e.idCliente = c.idCliente
                           INNER JOIN TECNICO t ON r.idTecnico = t.idTecnico
                           LEFT JOIN DISTRITO ds ON r.idSede = ds.idDistrito
                           LEFT JOIN DETALLE_REPARACION d ON r.idReparacion = d.idReparacion
                           WHERE (@idSede = 0 OR r.idSede = @idSede)
                           GROUP BY r.idReparacion, c.nombre, c.dni, e.tipo, e.marca, t.nombre, ds.nombre,
                                    r.estado, r.diagnostico, r.fecha, r.fechaInicio,
                                    r.fechaEntrega, r.costoManoObra
                           ORDER BY r.idReparacion";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@idSede", idSede);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // Datos completos de una reparacion para el comprobante (null si no existe)
        public DataRow ObtenerComprobante(int idReparacion)
        {
            string sql = @"SELECT r.idReparacion, r.fecha, r.fechaInicio, r.fechaEntrega, r.estado,
                                  r.diagnostico, r.costoManoObra,
                                  c.nombre AS cliente, c.dni, c.telefono, c.correo,
                                  e.tipo, e.marca, e.modelo,
                                  t.nombre AS tecnico, ds.nombre AS sede
                           FROM REPARACION r
                           INNER JOIN EQUIPO  e ON r.idEquipo  = e.idEquipo
                           INNER JOIN CLIENTE c ON e.idCliente = c.idCliente
                           INNER JOIN TECNICO t ON r.idTecnico = t.idTecnico
                           LEFT JOIN DISTRITO ds ON r.idSede = ds.idDistrito
                           WHERE r.idReparacion = @id";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", idReparacion);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }

        // Equipos que ya tiene un cliente (la primera fila, id 0, es "equipo nuevo")
        public DataTable ListarEquiposDeCliente(int idCliente)
        {
            string sql = @"SELECT * FROM (
                               SELECT 0 AS idEquipo, '(Registrar equipo nuevo)' AS texto,
                                      '' AS tipo, '' AS marca, '' AS modelo
                               UNION ALL
                               SELECT idEquipo, tipo + ' ' + marca + ISNULL(' ' + modelo, ''),
                                      tipo, marca, ISNULL(modelo, '')
                               FROM EQUIPO WHERE idCliente = @id
                           ) q
                           ORDER BY idEquipo";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@id", idCliente);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable ListarClientes()
        {
            return Consultar("SELECT idCliente, nombre FROM CLIENTE ORDER BY nombre");
        }

        public DataTable ListarTecnicos()
        {
            return Consultar("SELECT idTecnico, nombre FROM TECNICO ORDER BY nombre");
        }

        // Sedes = distritos donde hay un tecnico asignado
        public DataTable ListarSedes()
        {
            return Consultar(@"SELECT idDistrito, nombre FROM DISTRITO
                               WHERE idDistrito IN (SELECT idDistrito FROM TECNICO WHERE idDistrito IS NOT NULL)
                               ORDER BY nombre");
        }

        // Tecnicos que atienden en una sede
        public DataTable ListarTecnicosPorSede(int idDistrito)
        {
            string sql = "SELECT idTecnico, nombre FROM TECNICO WHERE idDistrito = @idDistrito ORDER BY nombre";
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                da.SelectCommand.Parameters.AddWithValue("@idDistrito", idDistrito);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // PENDIENTE -> EN PROCESO (guarda la fecha de inicio). Devuelve filas afectadas.
        public int PasarAEnProceso(int idReparacion)
        {
            string sql = @"UPDATE REPARACION
                           SET estado = 'EN PROCESO', fechaInicio = CAST(GETDATE() AS date)
                           WHERE idReparacion = @id AND estado = 'PENDIENTE'";
            return Ejecutar(sql, idReparacion);
        }

        // EN PROCESO -> ENTREGADO (guarda la fecha de entrega). Devuelve filas afectadas.
        public int MarcarEntregado(int idReparacion)
        {
            string sql = @"UPDATE REPARACION
                           SET estado = 'ENTREGADO', fechaEntrega = CAST(GETDATE() AS date)
                           WHERE idReparacion = @id AND estado = 'EN PROCESO'";
            return Ejecutar(sql, idReparacion);
        }

        private int Ejecutar(string sql, int id)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlCommand cmd = new SqlCommand(sql, cn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                cn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Registra la reparacion (y el equipo si es nuevo) en una sola transaccion:
        // si falla una de las dos, no se guarda ninguna.
        // idEquipoExistente > 0 = el cliente ya tiene ese equipo registrado.
        public int Registrar(int idCliente, int idEquipoExistente, string tipo, string marca, string modelo,
                             int idTecnico, int idSede, DateTime fecha, string diagnostico,
                             string estado, decimal costoManoObra)
        {
            using (SqlConnection cn = Conexion.ObtenerConexion())
            {
                cn.Open();
                using (SqlTransaction tx = cn.BeginTransaction())
                {
                    try
                    {
                        int idEquipo = idEquipoExistente;

                        if (idEquipo <= 0)
                        {
                            string sqlEquipo = @"INSERT INTO EQUIPO (tipo, marca, modelo, idCliente)
                                                 VALUES (@tipo, @marca, @modelo, @idCliente);
                                                 SELECT CAST(SCOPE_IDENTITY() AS int);";
                            using (SqlCommand cmd = new SqlCommand(sqlEquipo, cn, tx))
                            {
                                cmd.Parameters.AddWithValue("@tipo", tipo);
                                cmd.Parameters.AddWithValue("@marca", marca);
                                if (string.IsNullOrWhiteSpace(modelo))
                                    cmd.Parameters.AddWithValue("@modelo", DBNull.Value);
                                else
                                    cmd.Parameters.AddWithValue("@modelo", modelo);
                                cmd.Parameters.AddWithValue("@idCliente", idCliente);
                                idEquipo = Convert.ToInt32(cmd.ExecuteScalar());
                            }
                        }

                        string sqlRep = @"INSERT INTO REPARACION
                                              (fecha, diagnostico, estado, costoManoObra, idEquipo, idTecnico, idSede, fechaInicio, fechaEntrega)
                                          VALUES
                                              (@fecha, @diagnostico, @estado, @costo, @idEquipo, @idTecnico, @idSede, @fechaInicio, @fechaEntrega);
                                          SELECT CAST(SCOPE_IDENTITY() AS int);";
                        int idReparacion;
                        using (SqlCommand cmd = new SqlCommand(sqlRep, cn, tx))
                        {
                            cmd.Parameters.Add("@fecha", SqlDbType.Date).Value = fecha.Date;
                            cmd.Parameters.AddWithValue("@diagnostico", diagnostico);
                            cmd.Parameters.AddWithValue("@estado", estado);
                            cmd.Parameters.AddWithValue("@costo", costoManoObra);
                            cmd.Parameters.AddWithValue("@idEquipo", idEquipo);
                            cmd.Parameters.AddWithValue("@idTecnico", idTecnico);
                            cmd.Parameters.AddWithValue("@idSede", idSede);
                            // Si se registra ya EN PROCESO o ENTREGADO, se completan las fechas
                            cmd.Parameters.Add("@fechaInicio", SqlDbType.Date).Value =
                                (estado == "PENDIENTE") ? (object)DBNull.Value : (object)fecha.Date;
                            cmd.Parameters.Add("@fechaEntrega", SqlDbType.Date).Value =
                                (estado == "ENTREGADO") ? (object)fecha.Date : (object)DBNull.Value;
                            idReparacion = Convert.ToInt32(cmd.ExecuteScalar());
                        }

                        tx.Commit();
                        return idReparacion;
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
