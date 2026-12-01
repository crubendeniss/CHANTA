using System;
using System.Data;
using System.Drawing.Imaging;
using System.IO;
using MigraDoc.DocumentObjectModel;
using MigraDoc.Rendering;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace TecnicoApp
{
    internal static class TicketIngresoPdf
    {
        private const double MargenCm = 0.45;

        internal static void Guardar(string ruta, DataRow reparacion, decimal total)
        {
            var documento = new Document();
            documento.Info.Title = "Ticket de ingreso";
            documento.Info.Author = Marca.Nombre;
            var normal = documento.Styles["Normal"];
            normal.Font.Name = "Arial";
            normal.Font.Size = 9;
            normal.ParagraphFormat.SpaceAfter = Unit.FromPoint(4);

            var seccion = documento.AddSection();
            seccion.PageSetup.PageWidth = Unit.FromCentimeter(8);
            seccion.PageSetup.PageHeight = Unit.FromCentimeter(29.7);
            seccion.PageSetup.LeftMargin = Unit.FromCentimeter(MargenCm);
            seccion.PageSetup.RightMargin = Unit.FromCentimeter(MargenCm);
            seccion.PageSetup.TopMargin = Unit.FromCentimeter(MargenCm);
            seccion.PageSetup.BottomMargin = Unit.FromCentimeter(MargenCm);
            using (var logo = Logos.Obtener())
            using (var imagen = new MemoryStream())
            {
                if (logo != null)
                {
                    logo.Save(imagen, ImageFormat.Png);
                    var parrafo = seccion.AddParagraph();
                    parrafo.Format.Alignment = ParagraphAlignment.Center;
                    var recurso = parrafo.AddImage("base64:" + Convert.ToBase64String(imagen.ToArray()));
                    recurso.Width = Unit.FromCentimeter(2);
                    recurso.LockAspectRatio = true;
                }
            }

            var negocio = seccion.AddParagraph(Marca.Nombre);
            negocio.Format.Font.Bold = true;
            negocio.Format.Alignment = ParagraphAlignment.Center;

            var titulo = seccion.AddParagraph("TICKET DE INGRESO N° " + Texto(reparacion["idReparacion"]));
            titulo.Format.Font.Size = 11;
            titulo.Format.Font.Bold = true;
            titulo.Format.Alignment = ParagraphAlignment.Center;
            titulo.Format.SpaceAfter = Unit.FromPoint(8);

            Campo(seccion, "Fecha de ingreso", reparacion.IsNull("fecha") ? "—" : Convert.ToDateTime(reparacion["fecha"]).ToString("dd/MM/yyyy"));
            Campo(seccion, "Cliente", Texto(reparacion["cliente"]));
            Campo(seccion, "DNI", Texto(reparacion["dni"]));
            Campo(seccion, "Teléfono", Texto(reparacion["telefono"]));
            Campo(seccion, "Equipo", (Convert.ToString(reparacion["tipo"]) + " " +
                Convert.ToString(reparacion["marca"]) + " " + Convert.ToString(reparacion["modelo"])).Trim());
            Campo(seccion, "Técnico / Sede", Texto(reparacion["tecnico"]) + " / " + Texto(reparacion["sede"]));

            var etiqueta = seccion.AddParagraph("Diagnóstico registrado");
            etiqueta.Format.Font.Bold = true;
            etiqueta.Format.KeepWithNext = true;
            string diagnostico = Texto(reparacion["diagnostico"]).Replace("\r\n", "\n").Replace('\r', '\n');
            foreach (string linea in diagnostico.Split('\n'))
                seccion.AddParagraph(linea);

            var firma = seccion.AddParagraph("________________________________");
            firma.Format.Alignment = ParagraphAlignment.Center;
            firma.Format.SpaceBefore = Unit.FromCentimeter(1.6);
            firma.Format.KeepWithNext = true;
            var leyenda = seccion.AddParagraph("Firma del cliente");
            leyenda.Format.Alignment = ParagraphAlignment.Center;
            leyenda.Format.Font.Bold = true;

            DateTime? fecha = reparacion.IsNull("fecha") ? (DateTime?)null : Convert.ToDateTime(reparacion["fecha"]);
            var qr = seccion.AddParagraph();
            qr.Format.Alignment = ParagraphAlignment.Center;
            qr.Format.SpaceBefore = Unit.FromPoint(10);
            var imagenQr = qr.AddImage("base64:" + Convert.ToBase64String(FichaComprobanteQr.Generar(reparacion, fecha, total)));
            imagenQr.Width = Unit.FromCentimeter(4.2);
            imagenQr.LockAspectRatio = true;

            var renderer = new PdfDocumentRenderer { Document = documento };
            using (var pdf = renderer.PdfDocument)
            {
                renderer.RenderDocument();
                double margen = XUnit.FromCentimeter(MargenCm).Point;
                for (int i = 0; i < pdf.PageCount; i++)
                {
                    double fin = margen;
                    foreach (var elemento in renderer.DocumentRenderer.GetRenderInfoFromPage(i + 1))
                    {
                        var area = elemento.LayoutInfo.ContentArea;
                        fin = Math.Max(fin, area.Y.Point + area.Height.Point);
                    }
                    var pagina = pdf.Pages[i];
                    double alto = pagina.Height.Point;
                    // Preserva el contenido dibujado desde arriba y recorta el sobrante inferior.
                    var caja = new PdfRectangle(new XPoint(0, Math.Max(0, alto - fin - margen)),
                        new XPoint(pagina.Width.Point, alto));
                    pagina.MediaBox = caja;
                    pagina.CropBox = caja;
                }
                pdf.Save(ruta);
            }
        }

        private static void Campo(Section seccion, string etiqueta, string valor)
        {
            var parrafo = seccion.AddParagraph();
            parrafo.AddFormattedText(etiqueta + ": ", TextFormat.Bold);
            parrafo.AddText(valor);
        }

        private static string Texto(object valor)
        {
            string texto = Convert.ToString(valor).Trim();
            return texto.Length == 0 ? "—" : texto;
        }
    }
}
