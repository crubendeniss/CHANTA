using System;
using System.Data;
using System.Globalization;
using System.Net;
using QRCoder;

namespace TecnicoApp
{
    internal static class FichaComprobanteQr
    {
        private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-PE");

        internal static byte[] Generar(DataRow reparacion, DateTime? fecha, decimal total)
        {
            string enlace = CrearEnlace(reparacion, fecha, total);
            // En modo byte, la versión 40 admite ~2300 bytes en M y ~2950 en L.
            var correccion = enlace.Length <= 2300 ? QRCodeGenerator.ECCLevel.M : QRCodeGenerator.ECCLevel.L;
            using (var generador = new QRCodeGenerator())
            using (var datos = generador.CreateQrCode(enlace, correccion))
            using (var codigo = new PngByteQRCode(datos))
                return codigo.GetGraphic(8, new byte[] { 0, 0, 0 }, new byte[] { 255, 255, 255 });
        }

        internal static string CrearEnlace(DataRow reparacion, DateTime? fecha, decimal total)
        {
            string equipo = (Convert.ToString(reparacion["tipo"]) + " " + Convert.ToString(reparacion["marca"]) +
                             " " + Convert.ToString(reparacion["modelo"])).Trim();
            string html = "<!doctype html><html lang=es><meta charset=utf-8>" +
                "<meta name=viewport content='width=device-width,initial-scale=1'>" +
                "<title>CHANTA - Verificación de comprobante</title>" +
                "<style>body{background:#edf2f8;color:#163051;font:16px system-ui;margin:16px}" +
                "main{max-width:420px;margin:auto;background:white;padding:20px;border-radius:16px;overflow-wrap:anywhere}" +
                "h1{font-size:1.25em}b{background:#d9f4e5;color:#135b36;padding:6px;border-radius:6px}" +
                "dt,small{color:#4b5c70}dd{margin:0 0 .6em;font-weight:600}</style>" +
                "<main><h1>CHANTA - VERIFICACIÓN DE COMPROBANTE</h1><b>COMPROBANTE AUTÉNTICO</b><dl>" +
                Campo("N° de orden", reparacion["idReparacion"]) +
                Campo("Fecha", fecha?.ToString("dd/MM/yyyy", Cultura)) +
                Campo("Cliente", reparacion["cliente"]) +
                Campo("DNI", reparacion["dni"]) +
                Campo("Equipo", equipo) +
                Campo("Estado", reparacion["estado"]) +
                Campo("Total a pagar", "S/ " + total.ToString("N2", Cultura)) +
                "</dl><small>Ficha local. No comprueba el origen del documento.</small></main></html>";

            // Base64 reduce el tamaño frente al escape porcentual del HTML y mantiene UTF-8.
            return "data:text/html;charset=utf-8;base64," +
                Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(html));
        }

        private static string Campo(string etiqueta, object valor)
        {
            string texto = Convert.ToString(valor).Trim();
            return "<dt>" + etiqueta + "<dd>" + (texto.Length == 0 ? "—" : WebUtility.HtmlEncode(texto));
        }
    }
}
