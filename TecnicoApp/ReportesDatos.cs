using System;
using System.Data;
using System.Data.SqlClient;

namespace TecnicoApp
{
    // Consultas de los reportes. Todas devuelven dos columnas: etiqueta y valor.
    public class ReportesDatos
    {
        public static readonly string[] Nombres = new string[]
        {
            "Reparaciones por sede",
            "Reparaciones por técnico",
            "Reparaciones por estado",
            "Ingresos por mes (entregadas)",
            "Ingresos por sede (entregadas)",
            "Repuestos más usados (unidades)"
        };

        // Total de cada reparacion = mano de obra + repuestos
        private const string TOTAL_REPARACION =
            @"(SELECT r.idReparacion, r.estado, r.fechaEntrega, r.idTecnico, r.idSede,
                      r.costoManoObra + ISNULL(x.rep, 0) AS total
               FROM REPARACION r
               LEFT JOIN (SELECT idReparacion, SUM(cantidad * precioUnit) AS rep
                          FROM DETALLE_REPARACION GROUP BY idReparacion) x
                      ON x.idReparacion = r.idReparacion)";

        public DataTable Obtener(int indice)
        {
            string sql;
            switch (indice)
            {
                case 0:
                    sql = @"SELECT ISNULL(ds.nombre, 'Sin sede') AS etiqueta, COUNT(*) AS valor
                            FROM REPARACION r
                            LEFT JOIN DISTRITO ds ON r.idSede = ds.idDistrito
                            GROUP BY ds.nombre ORDER BY valor DESC";
                    break;
                case 1:
                    sql = @"SELECT t.nombre AS etiqueta, COUNT(*) AS valor
                            FROM REPARACION r
                            INNER JOIN TECNICO t ON r.idTecnico = t.idTecnico
                            GROUP BY t.nombre ORDER BY valor DESC";
                    break;
                case 2:
                    sql = @"SELECT estado AS etiqueta, COUNT(*) AS valor
                            FROM REPARACION GROUP BY estado ORDER BY valor DESC";
                    break;
                case 3:
                    sql = @"SELECT CONVERT(CHAR(7), r.fechaEntrega, 120) AS etiqueta, SUM(r.total) AS valor
                            FROM " + TOTAL_REPARACION + @" r
                            WHERE r.estado = 'ENTREGADO' AND r.fechaEntrega IS NOT NULL
                            GROUP BY CONVERT(CHAR(7), r.fechaEntrega, 120)
                            ORDER BY etiqueta";
                    break;
                case 4:
                    sql = @"SELECT ISNULL(ds.nombre, 'Sin sede') AS etiqueta, SUM(r.total) AS valor
                            FROM " + TOTAL_REPARACION + @" r
                            LEFT JOIN DISTRITO ds ON r.idSede = ds.idDistrito
                            WHERE r.estado = 'ENTREGADO'
                            GROUP BY ds.nombre ORDER BY valor DESC";
                    break;
                default:
                    sql = @"SELECT rp.nombre AS etiqueta, SUM(d.cantidad) AS valor
                            FROM DETALLE_REPARACION d
                            INNER JOIN REPUESTO rp ON rp.idRepuesto = d.idRepuesto
                            GROUP BY rp.nombre ORDER BY valor DESC";
                    break;
            }

            using (SqlConnection cn = Conexion.ObtenerConexion())
            using (SqlDataAdapter da = new SqlDataAdapter(sql, cn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
