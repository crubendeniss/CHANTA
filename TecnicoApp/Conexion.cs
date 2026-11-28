using System.Data.SqlClient;

namespace TecnicoApp
{
    public class Conexion
    {
        // Cambia "MSI" por el nombre de tu servidor (el que ves arriba en el Explorador de objetos de SSMS)
        // y "TALLER_PC" por el nombre real de tu base de datos.
        private static string cadena =
            "Data Source=MSI;Initial Catalog=TALLER_PC;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(cadena);
        }
    }
}
