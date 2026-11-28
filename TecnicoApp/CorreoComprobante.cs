using System;
using System.IO;
using System.Net;
using System.Net.Mail;
using System.Net.Mime;
using System.Text;
using System.Threading.Tasks;

namespace TecnicoApp
{
    internal static class CorreoComprobante
    {
        public static Task EnviarAsync(string destino, string asunto, string cuerpo, string archivo, byte[] pdf)
        {
            string usuario = Environment.GetEnvironmentVariable("CHANTA_SMTP_USUARIO");
            string clave = Environment.GetEnvironmentVariable("CHANTA_SMTP_CLAVE");

            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
                throw new InvalidOperationException("Configura CHANTA_SMTP_USUARIO y CHANTA_SMTP_CLAVE.");

            string servidor = Environment.GetEnvironmentVariable("CHANTA_SMTP_HOST");
            if (string.IsNullOrWhiteSpace(servidor)) servidor = "smtp.gmail.com";
            string puertoConfigurado = Environment.GetEnvironmentVariable("CHANTA_SMTP_PUERTO");
            int puerto = 587;
            if (!string.IsNullOrWhiteSpace(puertoConfigurado) &&
                (!int.TryParse(puertoConfigurado, out puerto) || puerto < 1 || puerto > 65535))
                throw new InvalidOperationException("CHANTA_SMTP_PUERTO debe ser un puerto válido con STARTTLS.");

            return Task.Run(() =>
            {
                using (var cliente = new SmtpClient(servidor, puerto))
                using (var mensaje = new MailMessage())
                {
                    cliente.EnableSsl = true;
                    cliente.Timeout = 25000;
                    cliente.UseDefaultCredentials = false;
                    cliente.Credentials = new NetworkCredential(usuario.Trim(), clave);
                    mensaje.From = new MailAddress(usuario.Trim(), Marca.Nombre);
                    mensaje.To.Add(new MailAddress(destino));
                    mensaje.Subject = asunto;
                    mensaje.SubjectEncoding = Encoding.UTF8;
                    mensaje.Body = cuerpo;
                    mensaje.BodyEncoding = Encoding.UTF8;
                    using (var datos = new MemoryStream(pdf, false))
                    {
                        mensaje.Attachments.Add(new Attachment(datos, archivo, MediaTypeNames.Application.Pdf));
                        cliente.Send(mensaje);
                    }
                }
            });
        }
    }
}
