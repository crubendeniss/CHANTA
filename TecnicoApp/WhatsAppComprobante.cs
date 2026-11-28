using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace TecnicoApp
{
    internal static class WhatsAppComprobante
    {
        private static readonly HttpClient Cliente = new HttpClient(new HttpClientHandler { AllowAutoRedirect = false })
        {
            Timeout = TimeSpan.FromSeconds(40)
        };

        public static async Task<string> EnviarAsync(string telefono, string archivo, byte[] pdf)
        {
            string token = Environment.GetEnvironmentVariable("CHANTA_WA_TOKEN");
            string numeroId = Environment.GetEnvironmentVariable("CHANTA_WA_NUMERO_ID");
            string version = Environment.GetEnvironmentVariable("CHANTA_WA_VERSION");
            if (string.IsNullOrWhiteSpace(token) || !Regex.IsMatch(numeroId ?? "", @"\A[0-9]+\z") ||
                !Regex.IsMatch(version ?? "", @"\Av[0-9]+\.[0-9]+\z"))
                throw new InvalidOperationException("Configura CHANTA_WA_TOKEN, CHANTA_WA_NUMERO_ID y CHANTA_WA_VERSION.");

            string plantilla = Environment.GetEnvironmentVariable("CHANTA_WA_PLANTILLA");
            string idioma = Environment.GetEnvironmentVariable("CHANTA_WA_IDIOMA");
            if (!string.IsNullOrWhiteSpace(plantilla) && string.IsNullOrWhiteSpace(idioma))
                throw new InvalidOperationException("Configura CHANTA_WA_IDIOMA con el idioma exacto de la plantilla.");

            string baseUrl = "https://graph.facebook.com/" + version + "/" + numeroId;
            string mediaId;
            using (var formulario = new MultipartFormDataContent())
            {
                formulario.Add(new StringContent("whatsapp"), "messaging_product");
                formulario.Add(new StringContent("application/pdf"), "type");
                var adjunto = new ByteArrayContent(pdf);
                adjunto.Headers.ContentType = new MediaTypeHeaderValue("application/pdf");
                formulario.Add(adjunto, "file", archivo);
                var subida = await PublicarAsync<RespuestaMedia>(baseUrl + "/media", token, formulario).ConfigureAwait(false);
                mediaId = subida?.id;
            }
            if (string.IsNullOrWhiteSpace(mediaId))
                throw new InvalidOperationException("Meta no devolvió el identificador del documento.");

            var documento = new { id = mediaId, filename = archivo };
            object mensaje;
            if (string.IsNullOrWhiteSpace(plantilla))
            {
                mensaje = new
                {
                    messaging_product = "whatsapp", to = telefono, type = "document",
                    document = documento
                };
            }
            else
            {
                mensaje = new
                {
                    messaging_product = "whatsapp", to = telefono, type = "template",
                    template = new
                    {
                        name = plantilla.Trim(),
                        language = new { code = idioma.Trim() },
                        components = new[]
                        {
                            new { type = "header", parameters = new[] { new { type = "document", document = documento } } }
                        }
                    }
                };
            }

            using (var json = new StringContent(new JavaScriptSerializer().Serialize(mensaje), Encoding.UTF8, "application/json"))
            {
                var envio = await PublicarAsync<RespuestaMensajes>(baseUrl + "/messages", token, json).ConfigureAwait(false);
                if (envio?.messages == null || envio.messages.Length == 0 || string.IsNullOrWhiteSpace(envio.messages[0]?.id))
                    throw new InvalidOperationException("Meta no confirmó la solicitud de envío.");
                return envio.messages[0].id;
            }
        }

        private static async Task<T> PublicarAsync<T>(string url, string token, HttpContent contenido)
        {
            using (var solicitud = new HttpRequestMessage(HttpMethod.Post, url))
            {
                solicitud.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token.Trim());
                solicitud.Content = contenido;
                using (var respuesta = await Cliente.SendAsync(solicitud).ConfigureAwait(false))
                {
                    string json = await respuesta.Content.ReadAsStringAsync().ConfigureAwait(false);
                    var serializer = new JavaScriptSerializer();
                    if (!respuesta.IsSuccessStatusCode)
                    {
                        int? codigo = null;
                        try { codigo = serializer.Deserialize<RespuestaError>(json)?.error?.code; }
                        catch (ArgumentException) { }
                        catch (InvalidOperationException) { }
                        string detalle = codigo.HasValue ? ", código Meta " + codigo.Value : "";
                        throw new InvalidOperationException("Meta rechazó la solicitud (HTTP " + (int)respuesta.StatusCode + detalle + ").");
                    }
                    return serializer.Deserialize<T>(json);
                }
            }
        }

        public sealed class RespuestaMedia { public string id { get; set; } }
        public sealed class RespuestaMensajes { public RespuestaMedia[] messages { get; set; } }
        public sealed class RespuestaError { public ErrorMeta error { get; set; } }
        public sealed class ErrorMeta { public int code { get; set; } }
    }
}
