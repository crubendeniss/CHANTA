using System;
using System.Data;
using System.Globalization;
using QRCoder;

namespace TecnicoApp
{
    internal static class FichaComprobanteQr
    {
        private const string Pagina = "https://crubendeniss.github.io/CHANTA/verificar.html";
        private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-PE");

        internal static byte[] Generar(DataRow reparacion, DateTime? fecha, decimal total, string garantia = null)
        {
            string enlace = CrearEnlace(reparacion, fecha, total, garantia);
            // En modo byte, la versión 40 admite ~2300 bytes en M y ~2950 en L.
            var correccion = enlace.Length <= 2300 ? QRCodeGenerator.ECCLevel.M : QRCodeGenerator.ECCLevel.L;
            using (var generador = new QRCodeGenerator())
            using (var datos = generador.CreateQrCode(enlace, correccion))
            using (var codigo = new PngByteQRCode(datos))
                return codigo.GetGraphic(8, new byte[] { 0, 0, 0 }, new byte[] { 255, 255, 255 });
        }

        internal static string CrearEnlace(DataRow reparacion, DateTime? fecha, decimal total, string garantia = null)
        {
            string equipo = (Convert.ToString(reparacion["tipo"]) + " " + Convert.ToString(reparacion["marca"]) +
                             " " + Convert.ToString(reparacion["modelo"])).Trim();
            string datos = Pagina + "?" +
                Campo("orden", reparacion["idReparacion"]) + "&" +
                Campo("fecha", fecha?.ToString("dd/MM/yyyy", Cultura)) + "&" +
                Campo("cliente", reparacion["cliente"]) + "&" +
                Campo("dni", reparacion["dni"]) + "&" +
                Campo("equipo", equipo) + "&" +
                Campo("estado", reparacion["estado"]) + "&" +
                Campo("garantia", garantia) + "&" +
                Campo("total", "S/ " + total.ToString("N2", Cultura)) + "&diagnostico=";

            string diagnostico = Convert.ToString(reparacion["diagnostico"]).Trim();
            string codificado = diagnostico.Length > 2900 ? null : Uri.EscapeDataString(diagnostico);
            // Mantiene el QR dentro de su capacidad incluso con diagnósticos extensos.
            const int capacidad = 2900;
            if (codificado == null || datos.Length + codificado.Length > capacidad)
            {
                var abreviado = new System.Text.StringBuilder();
                var caracteres = StringInfo.GetTextElementEnumerator(diagnostico);
                const string puntos = "%E2%80%A6";
                while (caracteres.MoveNext())
                {
                    string siguiente = Uri.EscapeDataString(caracteres.GetTextElement());
                    if (datos.Length + abreviado.Length + siguiente.Length + puntos.Length > capacidad) break;
                    abreviado.Append(siguiente);
                }
                codificado = abreviado.ToString() + puntos;
            }
            return datos + codificado;
        }

        private static string Campo(string clave, object valor)
        {
            return clave + "=" + Uri.EscapeDataString(Convert.ToString(valor).Trim());
        }
    }
}
