using System;
using System.Data;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using QRCoder;
using PdfSharp.Drawing;

namespace TecnicoApp
{
    internal static class ComprobantePdf
    {
        public static string NombreArchivo(int id)
        {
            return "CHANTA-Reparacion-" + id.ToString(CultureInfo.InvariantCulture) + ".pdf";
        }

        private static string Texto(object valor)
        {
            string texto = Convert.ToString(valor).Trim();
            return texto.Length == 0 ? "—" : texto;
        }

        private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-PE");

        private static string Moneda(decimal importe)
        {
            return "S/ " + importe.ToString("N2", Cultura);
        }

        private static Paragraph Centrado(Section seccion, string texto)
        {
            Paragraph parrafo = seccion.AddParagraph(texto);
            parrafo.Format.Alignment = ParagraphAlignment.Center;
            return parrafo;
        }

        private static void Separar(Section seccion)
        {
            var linea = seccion.AddParagraph();
            linea.Format.Font.Size = 1;
            linea.Format.SpaceBefore = Unit.FromPoint(4);
            linea.Format.SpaceAfter = Unit.FromPoint(6);
            linea.Format.Borders.Bottom.Width = Unit.FromPoint(0.55);
            linea.Format.Borders.Bottom.Color = Colors.Gray;
            linea.Format.KeepWithNext = true;
        }

        private static void Campo(Section seccion, string etiqueta, string valor)
        {
            var parrafo = seccion.AddParagraph();
            parrafo.AddFormattedText(etiqueta + "  ", TextFormat.Bold);
            parrafo.AddText(valor);
        }

        private static void Nota(Section seccion, string etiqueta, string texto)
        {
            var titulo = seccion.AddParagraph(etiqueta);
            titulo.Format.Font.Bold = true;
            titulo.Format.KeepWithNext = true;
            foreach (string linea in texto.Replace("\r\n", "\n").Replace('\r', '\n').Split('\n'))
                seccion.AddParagraph(linea);
        }

        private static void Fila(Table tabla, string cantidad, string descripcion, string importe, bool encabezado = false)
        {
            Row fila = tabla.AddRow();
            fila.HeadingFormat = encabezado;
            fila.Format.Font.Bold = encabezado;
            fila.BottomPadding = Unit.FromPoint(2);
            fila.Cells[0].AddParagraph(cantidad).Format.Alignment = ParagraphAlignment.Center;
            fila.Cells[1].AddParagraph(descripcion);
            fila.Cells[2].AddParagraph(importe).Format.Alignment = ParagraphAlignment.Right;
            if (encabezado) fila.Shading.Color = Colors.WhiteSmoke;
        }

        private static void Total(Section seccion, string etiqueta, decimal monto, bool destacado = false)
        {
            var parrafo = seccion.AddParagraph(etiqueta + "  " + Moneda(monto));
            parrafo.Format.Alignment = ParagraphAlignment.Right;
            parrafo.Format.Font.Bold = destacado;
            parrafo.Format.KeepWithNext = true;
            if (destacado) parrafo.Format.Font.Size = 12;
        }

        private static void ImagenCentrada(Section seccion, byte[] png, double ancho)
        {
            var parrafo = Centrado(seccion, "");
            parrafo.Format.KeepWithNext = true;
            var imagen = parrafo.AddImage("base64:" + Convert.ToBase64String(png));
            imagen.LockAspectRatio = true;
            imagen.Width = Unit.FromCentimeter(ancho);
        }

        public static byte[] Generar(DataRow cab, DataTable det, string trabajo, string garantia)
        {
            using (var logo = Logos.Obtener())
            using (var png = new MemoryStream())
            {
                if (logo != null) logo.Save(png, ImageFormat.Png);
                return Renderizar(cab, det, trabajo, garantia, png.ToArray());
            }
        }

        internal static byte[] Renderizar(DataRow cab, DataTable det, string trabajo, string garantia, byte[] logoPng)
        {
            DateTime emision = DateTime.Now;
            string numero = Texto(cab["idReparacion"]);
            string cliente = Texto(cab["cliente"]);
            string dni = Texto(cab["dni"]);
            string equipo = Texto(cab["tipo"]) + " " + Texto(cab["marca"]);
            string modelo = Convert.ToString(cab["modelo"]).Trim();
            if (modelo.Length > 0) equipo += " " + modelo;

            var documento = new Document();
            documento.Info.Title = "Comprobante de reparación N° " + numero;
            documento.Info.Author = Marca.Nombre;
            var normal = documento.Styles["Normal"];
            normal.Font.Name = "Arial";
            normal.Font.Size = 9;
            normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(3);

            var seccion = documento.AddSection();
            seccion.PageSetup.PageFormat = PageFormat.A4;
            // Un voucher de 80 mm centrado en una hoja A4 de 210 mm.
            seccion.PageSetup.LeftMargin = Unit.FromCentimeter(6.5);
            seccion.PageSetup.RightMargin = Unit.FromCentimeter(6.5);
            seccion.PageSetup.TopMargin = Unit.FromCentimeter(1.5);
            seccion.PageSetup.BottomMargin = Unit.FromCentimeter(1.5);

            if (logoPng.Length != 0) ImagenCentrada(seccion, logoPng, 1.65);
            var marca = Centrado(seccion, "CHANTA - CENTRO ESPECIALIZADO EN RED TECNICA");
            marca.Format.Font.Bold = true;
            marca.Format.KeepWithNext = true;
            string contacto = Environment.GetEnvironmentVariable("CHANTA_DATOS_NEGOCIO") ?? "";
            foreach (string linea in contacto.Split(new[] { '\r', '\n', '|' }, StringSplitOptions.RemoveEmptyEntries))
                Centrado(seccion, linea.Trim());

            var titulo = Centrado(seccion, "COMPROBANTE DE REPARACIÓN N° " + numero);
            titulo.Format.Font.Bold = true;
            titulo.Format.Font.Size = 10;
            titulo.Format.SpaceBefore = Unit.FromPoint(5);
            titulo.Format.KeepWithNext = true;
            Separar(seccion);

            Campo(seccion, "Fecha", emision.ToString("dd/MM/yyyy", Cultura));
            Campo(seccion, "Hora", emision.ToString("HH:mm", Cultura));
            Campo(seccion, "Técnico / Sede", Texto(cab["tecnico"]) + " / " + Texto(cab["sede"]));
            Campo(seccion, "Cliente", cliente);
            Campo(seccion, "DNI", dni);
            Campo(seccion, "Equipo", equipo);
            Campo(seccion, "Estado", Texto(cab["estado"]));
            Separar(seccion);

            var tabla = seccion.AddTable();
            tabla.Rows.LeftIndent = Unit.FromPoint(0);
            tabla.AddColumn(Unit.FromCentimeter(0.95));
            tabla.AddColumn(Unit.FromCentimeter(4.55));
            tabla.AddColumn(Unit.FromCentimeter(2.5));
            Fila(tabla, "CANT", "DESCRIPCIÓN", "IMPORTE", true);

            decimal mano = Convert.ToDecimal(cab["costoManoObra"]);
            decimal repuestos = 0;
            Fila(tabla, "1", "Mano de obra", Moneda(mano));
            foreach (DataRow repuesto in det.Rows)
            {
                decimal subtotal = Convert.ToDecimal(repuesto["subtotal"]);
                repuestos += subtotal;
                Fila(tabla, Texto(repuesto["cantidad"]), Texto(repuesto["repuesto"]), Moneda(subtotal));
            }

            decimal total = mano + repuestos;
            Separar(seccion);
            Total(seccion, "SUBTOTAL", total);
            Total(seccion, "MANO DE OBRA", mano);
            Total(seccion, "REPUESTOS", repuestos);
            Total(seccion, "TOTAL A PAGAR", total, true);
            Centrado(seccion, "SON: " + ImporteEnLetras.Soles(total));

            Separar(seccion);
            Nota(seccion, "Diagnóstico", Texto(cab["diagnostico"]));
            Nota(seccion, "Trabajo realizado", Texto(trabajo));
            Nota(seccion, "Garantía aplicable", Texto(garantia));

            Separar(seccion);
            string contenidoQr = "N°: " + numero + "\nCliente: " + cliente + "\nDNI: " + dni +
                                 "\nEquipo: " + equipo + "\nTotal: " + Moneda(total);
            using (var generador = new QRCodeGenerator())
            using (var datosQr = generador.CreateQrCode(contenidoQr, QRCodeGenerator.ECCLevel.M, forceUtf8: true, utf8BOM: true))
            using (var codigo = new PngByteQRCode(datosQr))
                ImagenCentrada(seccion, codigo.GetGraphic(8, new byte[] { 0, 0, 0 }, new byte[] { 255, 255, 255 }), 3.4);

            var cierre = Centrado(seccion, "Representación impresa del comprobante de servicio técnico");
            cierre.Format.KeepWithNext = true;
            Centrado(seccion, "¡GRACIAS POR SU PREFERENCIA!").Format.Font.Bold = true;

            var renderer = new PdfDocumentRenderer { Document = documento };
            renderer.RenderDocument();
            using (var salida = new MemoryStream())
            using (var pdf = renderer.PdfDocument)
            {
                var borde = new XPen(XColors.LightGray, 0.6);
                double margen = XUnit.FromCentimeter(6.5).Point;
                double altoInicial = XUnit.FromCentimeter(1.5).Point;
                const double relleno = 8;
                for (int i = 0; i < pdf.PageCount; i++)
                {
                    double fin = altoInicial;
                    foreach (var elemento in renderer.DocumentRenderer.GetRenderInfoFromPage(i + 1))
                    {
                        var area = elemento.LayoutInfo.ContentArea;
                        fin = Math.Max(fin, area.Y.Point + area.Height.Point);
                    }
                    var pagina = pdf.Pages[i];
                    using (var grafico = XGraphics.FromPdfPage(pagina, XGraphicsPdfPageOptions.Prepend))
                        grafico.DrawRoundedRectangle(borde, margen - relleno, altoInicial - relleno,
                            pagina.Width.Point - 2 * (margen - relleno), fin - altoInicial + 2 * relleno, 7, 7);
                }

                pdf.Save(salida, false);
                return salida.ToArray();
            }
        }
    }
}
