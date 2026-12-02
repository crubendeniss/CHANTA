using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.Windows.Forms;

namespace TecnicoApp
{
    // Vista previa e impresión del comprobante de salida en rollo térmico.
    public class Comprobante
    {
        private const int AnchoPapel = 315; // Centésimas de pulgada, aproximadamente 80 mm.
        private const int AltoPapel = 1181; // Hasta 300 mm por página.
        private const int Margen = 5;
        private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-PE");

        private readonly DataRow cab;
        private readonly DataTable det;

        public Comprobante(DataRow cabecera, DataTable detalle)
        {
            cab = cabecera;
            det = detalle;
        }

        public void VistaPrevia()
        {
            List<Bloque> bloques = ConstruirBloques();
            int indice = 0;
            int consumidos = 0;
            using (var doc = new PrintDocument())
            using (var vista = new PrintPreviewDialog())
            {
                doc.DocumentName = "Comprobante de reparación N° " + cab["idReparacion"];
                doc.OriginAtMargins = true;
                var papel = new PaperSize("Ticket80mm", AnchoPapel, AltoPapel);
                doc.DefaultPageSettings.Landscape = false;
                doc.DefaultPageSettings.PaperSize = papel;
                doc.DefaultPageSettings.Margins = new Margins(Margen, Margen, Margen, Margen);
                doc.BeginPrint += (sender, e) => { indice = 0; consumidos = 0; };
                doc.PrintPage += (sender, e) => DibujarPagina(e, bloques, ref indice, ref consumidos);
                vista.Document = doc;
                vista.WindowState = FormWindowState.Maximized;
                vista.ShowDialog();
            }
        }

        private List<Bloque> ConstruirBloques()
        {
            var bloques = new List<Bloque>
            {
                new Bloque("CHANTA - CENTRO ESPECIALIZADO EN RED TECNICA", true, true),
                new Bloque("COMPROBANTE DE REPARACIÓN N° " + Texto(cab["idReparacion"]), true, true),
                new Bloque("Cliente: " + Texto(cab["cliente"])),
                new Bloque("DNI: " + Texto(cab["dni"])),
                new Bloque("Teléfono: " + Texto(cab["telefono"])),
                new Bloque("Equipo: " + Texto(cab["tipo"]) + " " + Texto(cab["marca"]) + " " + Texto(cab["modelo"])),
                new Bloque("Técnico: " + Texto(cab["tecnico"])),
                new Bloque("Sede: " + Texto(cab["sede"])),
                new Bloque("Estado: " + Texto(cab["estado"])),
                new Bloque("Ingreso: " + Fecha(cab["fecha"])),
                new Bloque("Inicio: " + Fecha(cab["fechaInicio"])),
                new Bloque("Entrega: " + Fecha(cab["fechaEntrega"])),
                new Bloque("Diagnóstico", true),
                new Bloque(Texto(cab["diagnostico"])),
                new Bloque("Repuestos utilizados", true)
            };

            if (det.Rows.Count == 0) bloques.Add(new Bloque("Sin repuestos registrados."));
            decimal repuestos = 0;
            foreach (DataRow fila in det.Rows)
            {
                decimal subtotal = Convert.ToDecimal(fila["subtotal"]);
                repuestos += subtotal;
                bloques.Add(new Bloque(Texto(fila["repuesto"]) + "\n" +
                    Texto(fila["cantidad"]) + " × " + Moneda(Convert.ToDecimal(fila["precioUnit"])) +
                    " = " + Moneda(subtotal)));
            }

            decimal mano = Convert.ToDecimal(cab["costoManoObra"]);
            bloques.Add(new Bloque("Mano de obra: " + Moneda(mano)));
            bloques.Add(new Bloque("Repuestos: " + Moneda(repuestos)));
            bloques.Add(new Bloque("TOTAL A PAGAR: " + Moneda(mano + repuestos), true, true));
            bloques.Add(new Bloque("Gracias por su preferencia.", false, true));
            return bloques;
        }

        private static void DibujarPagina(PrintPageEventArgs e, List<Bloque> bloques, ref int indice, ref int consumidos)
        {
            RectangleF papel = new RectangleF(Margen, Margen, AnchoPapel - 2 * Margen,
                Math.Min(AltoPapel, e.PageBounds.Height) - 2 * Margen);
            RectangleF area = RectangleF.Intersect(papel, e.PageSettings.PrintableArea);
            if (area.Width <= 0 || area.Height <= 0)
            {
                e.Cancel = true;
                return;
            }

            // OriginAtMargins sitúa 0,0 en el margen de la aplicación.
            float x = area.Left - e.MarginBounds.Left;
            float y = area.Top - e.MarginBounds.Top;
            float fondo = y + area.Height;
            using (var normal = new Font("Segoe UI", 9))
            using (var negrita = new Font("Segoe UI", 10, FontStyle.Bold))
            using (var formato = new StringFormat { FormatFlags = StringFormatFlags.LineLimit })
            {
                int indiceInicial = indice;
                int consumidosIniciales = consumidos;
                while (indice < bloques.Count && y < fondo)
                {
                    Bloque bloque = bloques[indice];
                    Font fuente = bloque.Negrita ? negrita : normal;
                    formato.Alignment = bloque.Centrado ? StringAlignment.Center : StringAlignment.Near;
                    string restante = bloque.Texto.Substring(consumidos);
                    var espacio = new SizeF(area.Width, fondo - y);
                    int caracteres;
                    int lineas;
                    SizeF medida = e.Graphics.MeasureString(restante, fuente, espacio, formato, out caracteres, out lineas);
                    if (caracteres == 0 || lineas == 0) break;

                    e.Graphics.DrawString(restante, fuente, Brushes.Black, new RectangleF(x, y, espacio.Width, espacio.Height), formato);
                    y += medida.Height + 4;
                    consumidos += caracteres;
                    if (consumidos < bloque.Texto.Length) break;
                    indice++;
                    consumidos = 0;
                }

                // Evita un bucle si el controlador no ofrece espacio ni para una línea.
                if (indice == indiceInicial && consumidos == consumidosIniciales)
                {
                    e.Cancel = true;
                    return;
                }
                e.HasMorePages = indice < bloques.Count;
            }
        }

        private static string Texto(object valor)
        {
            string texto = Convert.ToString(valor).Trim();
            return texto.Length == 0 ? "-" : texto;
        }

        private static string Fecha(object valor)
        {
            return valor == DBNull.Value ? "-" : Convert.ToDateTime(valor).ToString("dd/MM/yyyy", Cultura);
        }

        private static string Moneda(decimal valor)
        {
            return "S/ " + valor.ToString("N2", Cultura);
        }

        private sealed class Bloque
        {
            internal readonly string Texto;
            internal readonly bool Negrita;
            internal readonly bool Centrado;

            internal Bloque(string texto, bool negrita = false, bool centrado = false)
            {
                Texto = texto;
                Negrita = negrita;
                Centrado = centrado;
            }
        }
    }
}
