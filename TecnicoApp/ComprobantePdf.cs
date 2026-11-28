using System;
using System.Data;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;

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

        private static string Fecha(object valor)
        {
            return valor == DBNull.Value ? "—" : Convert.ToDateTime(valor).ToString("dd/MM/yyyy");
        }

        private static string Moneda(decimal valor)
        {
            return "S/ " + valor.ToString("N2", CultureInfo.GetCultureInfo("es-PE"));
        }

        private static void Campo(Section seccion, string etiqueta, string valor)
        {
            Paragraph p = seccion.AddParagraph();
            p.AddFormattedText(etiqueta + "  ", TextFormat.Bold);
            p.AddText(valor);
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
            var documento = new Document();
            documento.Info.Title = "Comprobante de reparación N° " + cab["idReparacion"];
            documento.Info.Author = Marca.Nombre;
            documento.Styles["Normal"].Font.Name = "Arial";
            documento.Styles["Normal"].Font.Size = 10;
            documento.Styles["Normal"].ParagraphFormat.SpaceAfter = Unit.FromPoint(4);

            var seccion = documento.AddSection();
            seccion.PageSetup.PageFormat = PageFormat.A4;
            seccion.PageSetup.LeftMargin = Unit.FromCentimeter(2);
            seccion.PageSetup.RightMargin = Unit.FromCentimeter(2);
            seccion.PageSetup.TopMargin = Unit.FromCentimeter(2);
            seccion.PageSetup.BottomMargin = Unit.FromCentimeter(2);

            if (logoPng.Length != 0)
            {
                var imagen = seccion.AddImage("base64:" + Convert.ToBase64String(logoPng));
                imagen.LockAspectRatio = true;
                imagen.Height = Unit.FromCentimeter(1.6);
            }

            var marca = seccion.AddParagraph(Marca.Nombre);
            marca.Format.Font.Bold = true;
            marca.Format.Font.Size = 13;
            if (!string.IsNullOrWhiteSpace(Marca.Eslogan)) seccion.AddParagraph(Marca.Eslogan);
            string contacto = Environment.GetEnvironmentVariable("CHANTA_DATOS_NEGOCIO");
            if (!string.IsNullOrWhiteSpace(contacto)) seccion.AddParagraph(contacto.Trim());

            var titulo = seccion.AddParagraph(documento.Info.Title, "Heading1");
            titulo.Format.Font.Color = Colors.DarkBlue;
            titulo.Format.SpaceBefore = Unit.FromPoint(12);

            Campo(seccion, "Cliente", Texto(cab["cliente"]));
            Campo(seccion, "DNI", Texto(cab["dni"]));
            Campo(seccion, "Equipo", Texto(cab["tipo"]) + " " + Texto(cab["marca"]) +
                (string.IsNullOrWhiteSpace(Convert.ToString(cab["modelo"])) ? "" : " " + Texto(cab["modelo"])));
            Campo(seccion, "Técnico y sede", Texto(cab["tecnico"]) + " / " + Texto(cab["sede"]));
            Campo(seccion, "Estado", Texto(cab["estado"]));
            Campo(seccion, "Ingreso", Fecha(cab["fecha"]));
            Campo(seccion, "Inicio", Fecha(cab["fechaInicio"]));
            Campo(seccion, "Entrega", Fecha(cab["fechaEntrega"]));

            seccion.AddParagraph("Diagnóstico", "Heading2");
            seccion.AddParagraph(Texto(cab["diagnostico"]));
            seccion.AddParagraph("Trabajo realizado", "Heading2");
            seccion.AddParagraph(trabajo);
            seccion.AddParagraph("Repuestos utilizados", "Heading2");

            decimal totalRepuestos = 0;
            if (det.Rows.Count == 0)
            {
                seccion.AddParagraph("Sin repuestos registrados.");
            }
            else
            {
                var tabla = seccion.AddTable();
                tabla.Borders.Width = Unit.FromPoint(0.4);
                tabla.Borders.Color = Colors.LightGray;
                tabla.AddColumn(Unit.FromCentimeter(8));
                tabla.AddColumn(Unit.FromCentimeter(2));
                tabla.AddColumn(Unit.FromCentimeter(3.5));
                tabla.AddColumn(Unit.FromCentimeter(3.5));
                Row encabezado = tabla.AddRow();
                encabezado.HeadingFormat = true;
                encabezado.Shading.Color = Colors.DarkBlue;
                encabezado.Format.Font.Color = Colors.White;
                encabezado.Format.Font.Bold = true;
                encabezado.Cells[0].AddParagraph("Repuesto");
                encabezado.Cells[1].AddParagraph("Cant.");
                encabezado.Cells[2].AddParagraph("Precio unitario");
                encabezado.Cells[3].AddParagraph("Subtotal");

                foreach (DataRow repuesto in det.Rows)
                {
                    decimal subtotal = Convert.ToDecimal(repuesto["subtotal"]);
                    totalRepuestos += subtotal;
                    Row fila = tabla.AddRow();
                    fila.Cells[0].AddParagraph(Texto(repuesto["repuesto"]));
                    fila.Cells[1].AddParagraph(Texto(repuesto["cantidad"]));
                    fila.Cells[2].AddParagraph(Moneda(Convert.ToDecimal(repuesto["precioUnit"])));
                    fila.Cells[3].AddParagraph(Moneda(subtotal));
                }
            }

            decimal manoDeObra = Convert.ToDecimal(cab["costoManoObra"]);
            seccion.AddParagraph("Importe", "Heading2");
            Campo(seccion, "Mano de obra", Moneda(manoDeObra));
            Campo(seccion, "Repuestos", Moneda(totalRepuestos));
            Campo(seccion, "Total", Moneda(manoDeObra + totalRepuestos));

            seccion.AddParagraph("Garantía", "Heading2");
            seccion.AddParagraph(garantia);
            var pie = seccion.Footers.Primary.AddParagraph("CHANTA · Comprobante de servicio técnico   |   ");
            pie.Format.Alignment = ParagraphAlignment.Right;
            pie.AddPageField();

            var renderer = new PdfDocumentRenderer { Document = documento };
            renderer.RenderDocument();
            using (var salida = new MemoryStream())
            using (var pdf = renderer.PdfDocument)
            {
                pdf.Save(salida, false);
                return salida.ToArray();
            }
        }
    }
}
