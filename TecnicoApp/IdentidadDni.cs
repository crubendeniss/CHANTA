using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace TecnicoApp
{
    internal static class IdentidadDni
    {
        private static readonly HttpClient Cliente = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        public static bool EsValido(string dni)
        {
            if (dni == null || dni.Length != 8) return false;
            foreach (char digito in dni)
                if (digito < '0' || digito > '9') return false;
            return true;
        }

        public static async Task<string> ConsultarAsync(string dni)
        {
            if (!EsValido(dni))
                throw new InvalidOperationException("Ingresa los ocho dígitos del DNI.");

            string token = Environment.GetEnvironmentVariable("CHANTA_DNI_TOKEN");
            if (string.IsNullOrWhiteSpace(token))
                throw new InvalidOperationException("Configura CHANTA_DNI_TOKEN y vuelve a abrir CHANTA.");

            using (var solicitud = new HttpRequestMessage(HttpMethod.Get, "https://api.endpoint.pe/v1/dni/" + dni))
            {
                solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Trim());
                using (var respuesta = await Cliente.SendAsync(solicitud).ConfigureAwait(false))
                {
                    if (respuesta.StatusCode == HttpStatusCode.NotFound)
                        throw new InvalidOperationException("El proveedor no encontró ese DNI.");
                    if (respuesta.StatusCode == HttpStatusCode.Unauthorized || respuesta.StatusCode == HttpStatusCode.Forbidden)
                        throw new InvalidOperationException("El proveedor rechazó el token de DNI.");
                    if ((int)respuesta.StatusCode == 429 || (int)respuesta.StatusCode == 402)
                        throw new InvalidOperationException("Revisa el límite o saldo de consultas de DNI.");
                    if (!respuesta.IsSuccessStatusCode)
                        throw new InvalidOperationException("El proveedor no pudo consultar el DNI (HTTP " + (int)respuesta.StatusCode + ").");

                    string json = await respuesta.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var resultado = new JavaScriptSerializer().Deserialize<RespuestaDni>(json);
                    if (resultado == null || !resultado.success || resultado.data == null ||
                        resultado.data.dni != dni || string.IsNullOrWhiteSpace(resultado.data.nombre_completo))
                        throw new InvalidOperationException("El proveedor no devolvió un nombre válido para ese DNI.");
                    return resultado.data.nombre_completo.Trim();
                }
            }
        }

        public sealed class RespuestaDni
        {
            public bool success { get; set; }
            public DatosDni data { get; set; }
        }

        public sealed class DatosDni
        {
            public string dni { get; set; }
            public string nombre_completo { get; set; }
        }
    }
}
