using System;
using System.Data;
using System.Diagnostics;
using System.Net.Mail;
using System.Text;

namespace TecnicoApp
{
    // Arma el mensaje y abre WhatsApp o el correo con el mensaje YA ESCRITO.
    // No guarda contrasenas: usa las sesiones que ya tienes abiertas (WhatsApp Web, Gmail).
    public static class Notificador
    {
        private static string Texto(object v)
        {
            if (v == null || v == DBNull.Value) return "-";
            string s = v.ToString().Trim();
            return s == "" ? "-" : s;
        }

        public static string ConstruirMensaje(DataRow cab, DataTable det)
        {
            decimal mano = Convert.ToDecimal(cab["costoManoObra"]);
            decimal repuestos = 0;
            StringBuilder lineas = new StringBuilder();
            foreach (DataRow r in det.Rows)
            {
                decimal sub = Convert.ToDecimal(r["subtotal"]);
                repuestos += sub;
                lineas.AppendLine("  - " + r["repuesto"] + " x" + r["cantidad"] + " = S/ " + sub.ToString("N2"));
            }

            string estado = cab["estado"].ToString().Trim();
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Hola " + cab["cliente"] + ", te saludamos de " + Marca.Nombre + ".");
            sb.AppendLine();
            sb.AppendLine("Reparación N° " + cab["idReparacion"] + ": " + Texto(cab["tipo"]) + " " + Texto(cab["marca"]) + " " + Texto(cab["modelo"]));
            sb.AppendLine("Estado: " + estado);
            if (estado == "ENTREGADO") sb.AppendLine("Tu equipo ya fue entregado. ¡Gracias!");
            else if (estado == "EN PROCESO") sb.AppendLine("Estamos trabajando en tu equipo.");
            else sb.AppendLine("Recibimos tu equipo y pronto lo revisaremos.");
            sb.AppendLine("Sede: " + Texto(cab["sede"]));
            sb.AppendLine("Diagnóstico: " + Texto(cab["diagnostico"]));
            if (det.Rows.Count > 0)
            {
                sb.AppendLine("Repuestos:");
                sb.Append(lineas.ToString());
            }
            sb.AppendLine("Mano de obra: S/ " + mano.ToString("N2"));
            sb.AppendLine("TOTAL: S/ " + (mano + repuestos).ToString("N2"));
            sb.AppendLine();
            sb.Append("Gracias por confiar en " + Marca.Nombre + ".");
            return sb.ToString();
        }

        internal static string ConstruirResumenWhatsApp(DataRow cab, DataTable det, string trabajo, string garantia)
        {
            var resumen = new StringBuilder();
            resumen.AppendLine(Marca.Nombre);
            resumen.AppendLine("Reparación N° " + Texto(cab["idReparacion"]));
            resumen.AppendLine("Cliente: " + Texto(cab["cliente"]));
            resumen.AppendLine("DNI: " + Texto(cab["dni"]));
            string equipo = Texto(cab["tipo"]) + " " + Texto(cab["marca"]);
            string modelo = Convert.ToString(cab["modelo"]).Trim();
            resumen.AppendLine("Equipo: " + (modelo.Length == 0 ? equipo : equipo + " " + modelo));
            resumen.AppendLine("Diagnóstico: " + Texto(cab["diagnostico"]));
            resumen.AppendLine("Trabajo realizado: " + Texto(trabajo));
            resumen.AppendLine("Garantía: " + Texto(garantia));
            resumen.AppendLine();

            decimal mano = Convert.ToDecimal(cab["costoManoObra"]);
            decimal totalRepuestos = 0;
            resumen.AppendLine("Mano de obra: " + Soles(mano));
            resumen.AppendLine("Repuestos:");
            if (det.Rows.Count == 0) resumen.AppendLine("Sin repuestos registrados.");
            foreach (DataRow repuesto in det.Rows)
            {
                decimal subtotal = Convert.ToDecimal(repuesto["subtotal"]);
                totalRepuestos += subtotal;
                resumen.AppendLine("- " + Texto(repuesto["repuesto"]) + ": " + Texto(repuesto["cantidad"]) +
                    " x " + Soles(Convert.ToDecimal(repuesto["precioUnit"])) + " = " + Soles(subtotal));
            }
            resumen.AppendLine("Subtotal de repuestos: " + Soles(totalRepuestos));
            resumen.Append("Total a pagar: " + Soles(mano + totalRepuestos));
            return resumen.ToString();
        }

        private static string Soles(decimal importe)
        {
            return "S/ " + importe.ToString("N2", System.Globalization.CultureInfo.GetCultureInfo("es-PE"));
        }

        // Devuelve el numero con codigo de pais (51) o "" si no es valido
        public static string NormalizarTelefono(string telefono)
        {
            StringBuilder digitos = new StringBuilder();
            foreach (char c in telefono)
            {
                if (char.IsDigit(c)) digitos.Append(c);
            }
            string d = digitos.ToString();
            if (d.Length == 9) return "51" + d;
            if (d.Length == 11 && d.StartsWith("51")) return d;
            return "";
        }

        public static bool CorreoValido(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo)) return false;
            try
            {
                MailAddress m = new MailAddress(correo.Trim());
                return m.Address == correo.Trim() && m.Host.Contains(".");
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static void Abrir(string url)
        {
            ProcessStartInfo info = new ProcessStartInfo(url);
            info.UseShellExecute = true;
            Process.Start(info);
        }

        // Abre WhatsApp con el mensaje ya escrito; la persona solo presiona Enviar.
        // escritorio = true  -> app de WhatsApp para Windows (whatsapp://)
        // escritorio = false -> WhatsApp Web directo en el navegador
        public static void AbrirWhatsApp(string telefono, string mensaje, bool escritorio)
        {
            if (escritorio)
            {
                Abrir("whatsapp://send?phone=" + telefono + "&text=" + Uri.EscapeDataString(mensaje));
                return;
            }

            Abrir(EnlaceWhatsAppWeb(telefono, mensaje));
        }

        internal static string EnlaceWhatsAppWeb(string telefono, string mensaje)
        {
            return "https://wa.me/" + telefono + "?text=" + Uri.EscapeDataString(mensaje);
        }

        // Abre el correo con destinatario, asunto y mensaje ya escritos; la persona solo presiona Enviar.
        // appDeCorreo = false -> Gmail en el navegador (usa la sesion de Gmail que ya tienes abierta)
        // appDeCorreo = true  -> la aplicacion de correo de Windows (mailto:)
        public static void AbrirCorreo(string destino, string asunto, string cuerpo, bool appDeCorreo)
        {
            string su = Uri.EscapeDataString(asunto);
            string body = Uri.EscapeDataString(cuerpo);
            string url = appDeCorreo
                ? "mailto:" + destino + "?subject=" + su + "&body=" + body
                : "https://mail.google.com/mail/?view=cm&fs=1&to=" + Uri.EscapeDataString(destino) + "&su=" + su + "&body=" + body;
            Abrir(url);
        }
    }
}
