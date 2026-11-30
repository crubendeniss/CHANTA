using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace TecnicoApp
{
    internal static class RespaldoDatos
    {
        internal static async Task<string> CrearAsync()
        {
            const string sql = @"
DECLARE @carpeta nvarchar(4000) = CONVERT(nvarchar(4000), SERVERPROPERTY('InstanceDefaultBackupPath'));
IF NULLIF(@carpeta, N'') IS NULL
    THROW 50000, N'SQL Server no informó la carpeta predeterminada de respaldos.', 1;
IF RIGHT(@carpeta, 1) NOT IN (N'\', N'/')
    SET @carpeta = @carpeta + CASE WHEN CHARINDEX(N'/', @carpeta) > 0 THEN N'/' ELSE N'\' END;
DECLARE @ruta nvarchar(4000) = @carpeta + N'TALLER_PC_' +
    CONVERT(nchar(8), GETDATE(), 112) + N'_' +
    REPLACE(CONVERT(nchar(8), GETDATE(), 108), N':', N'') + N'_' +
    CONVERT(nvarchar(36), NEWID()) + N'.bak';
BACKUP DATABASE [TALLER_PC] TO DISK = @ruta WITH COPY_ONLY, CHECKSUM;
SELECT @ruta;";
            using (var conexion = Conexion.ObtenerConexion())
            using (var comando = new SqlCommand(sql, conexion))
            {
                comando.CommandTimeout = 0;
                await conexion.OpenAsync().ConfigureAwait(false);
                return Convert.ToString(await comando.ExecuteScalarAsync().ConfigureAwait(false));
            }
        }
    }
}
