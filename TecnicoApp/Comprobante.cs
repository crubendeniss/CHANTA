using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace TecnicoApp
{
    public class Comprobante
    {
        private const int AnchoPapel = 315; // Centésimas de pulgada.
        private const int Margen = 5;
        private const int AltoParaMedir = 1181;
        private const int AltoMaximoPagina = 4000;
        private const string NombrePapel = "Ticket80mm";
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
            decimal mano = Convert.ToDecimal(cab["costoManoObra"]);
            decimal repuestos = 0;
            foreach (DataRow fila in det.Rows) repuestos += Convert.ToDecimal(fila["subtotal"]);

            using (var doc = new PrintDocument())
            using (var vista = new PrintPreviewDialog())
            using (var logo = Logos.Obtener() ?? SystemIcons.Application.ToBitmap())
            using (var datosQr = new MemoryStream(FichaComprobanteQr.Generar(cab, DateTime.Now, mano + repuestos)))
            using (var qr = Image.FromStream(datosQr))
            using (var normal = new Font("Segoe UI", 9))
            using (var negrita = new Font("Segoe UI", 9, FontStyle.Bold))
            using (var grande = new Font("Segoe UI", 11, FontStyle.Bold))
            using (var divisor = new Pen(Color.Black, 0.8f) { DashStyle = DashStyle.Dash })
            {
                doc.DocumentName = "Comprobante de reparación N° " + cab["idReparacion"];
                doc.OriginAtMargins = true;
                doc.DefaultPageSettings.Landscape = false;
                doc.DefaultPageSettings.Margins = new Margins(Margen, Margen, Margen, Margen);
                var papelMedicion = new PaperSize(NombrePapel, AnchoPapel, AltoParaMedir);
                doc.DefaultPageSettings.PaperSize = papelMedicion;

                List<Pagina> paginas = null;
                int indice = 0;
                float ancho = 0;
                float izquierda = 0;
                float arriba = 0;
                doc.BeginPrint += (sender, e) =>
                {
                    indice = 0;
                    var ajustes = doc.DefaultPageSettings;
                    ajustes.PaperSize = papelMedicion;
                    var imprimible = ajustes.PrintableArea;
                    izquierda = Math.Max(Margen, ajustes.HardMarginX);
                    arriba = Math.Max(Margen, ajustes.HardMarginY);
                    ancho = Math.Min(AnchoPapel - Margen, imprimible.Right) - izquierda;
                    float margenInferior = Math.Max(Margen,
                        ajustes.Bounds.Height - imprimible.Bottom);
                    if (ancho <= 0 || arriba + margenInferior >= AltoMaximoPagina)
                    {
                        e.Cancel = true;
                        return;
                    }

                    using (Graphics medicion = doc.PrinterSettings.CreateMeasurementGraphics(ajustes))
                    {
                        medicion.PageUnit = GraphicsUnit.Display;
                        var filas = PrepararFilas(medicion, ancho, logo, qr, normal, negrita, grande, divisor, mano, repuestos);
                        paginas = Paginar(filas, arriba, margenInferior);
                    }
                    ajustes.PaperSize = new PaperSize(NombrePapel, AnchoPapel, paginas[0].AltoPapel);
                };
                doc.QueryPageSettings += (sender, e) =>
                {
                    e.PageSettings.PaperSize = new PaperSize(NombrePapel, AnchoPapel, paginas[indice].AltoPapel);
                };
                doc.PrintPage += (sender, e) =>
                {
                    GraficarPagina(e.Graphics, paginas[indice], izquierda - Margen, arriba - Margen, ancho);
                    e.HasMorePages = ++indice < paginas.Count;
                };

                vista.Document = doc;
                vista.WindowState = FormWindowState.Maximized;
                vista.ShowDialog();
            }
        }

        private List<Fila> PrepararFilas(Graphics g, float ancho, Image logo, Image qr,
            Font normal, Font negrita, Font grande, Pen divisor, decimal mano, decimal repuestos)
        {
            var filas = new List<Fila>();

            void TextoFila(string texto, Font fuente, StringAlignment alineacion = StringAlignment.Near,
                bool fondoOscuro = false, bool recuadro = false)
            {
                float relleno = fondoOscuro || recuadro ? 7 : 3;
                float anchoTexto = ancho - 2 * relleno;
                string restante = texto;
                using (var formato = Formato(alineacion))
                {
                    do
                    {
                        int caracteres;
                        int lineas;
                        g.MeasureString(restante, fuente, new SizeF(anchoTexto, 350), formato, out caracteres, out lineas);
                        if (caracteres <= 0 || lineas <= 0)
                            throw new InvalidOperationException("El ancho imprimible no admite el texto del ticket.");

                        string fragmento = restante.Substring(0, caracteres);
                        float alto = g.MeasureString(fragmento, fuente, (int)anchoTexto, formato).Height + 2 * relleno;
                        filas.Add(new Fila(alto, (grafico, caja) =>
                        {
                            if (fondoOscuro) grafico.FillRectangle(Brushes.Black, caja);
                            if (recuadro) grafico.DrawRectangle(Pens.Black, caja.X, caja.Y, caja.Width, caja.Height);
                            caja.Inflate(-relleno, -relleno);
                            DibujarTexto(grafico, fragmento, fuente, caja, alineacion,
                                fondoOscuro ? Brushes.White : Brushes.Black);
                        }));
                        restante = restante.Substring(caracteres);
                    } while (restante.Length > 0);
                }
            }

            void Columnas(string etiqueta, string valor, float proporcion = 0.34f)
            {
                const float espacio = 5;
                float anchoEtiqueta = ancho * proporcion;
                float anchoValor = ancho - anchoEtiqueta - espacio;
                float alto = Math.Max(g.MeasureString(etiqueta, negrita, (int)anchoEtiqueta).Height,
                    g.MeasureString(valor, normal, (int)anchoValor).Height) + 4;
                filas.Add(new Fila(alto, (grafico, caja) =>
                {
                    DibujarTexto(grafico, etiqueta, negrita, new RectangleF(caja.X, caja.Y, anchoEtiqueta, alto),
                        StringAlignment.Near, Brushes.Black);
                    DibujarTexto(grafico, valor, normal, new RectangleF(caja.X + anchoEtiqueta + espacio, caja.Y, anchoValor, alto),
                        StringAlignment.Far, Brushes.Black);
                }));
            }

            void Separar()
            {
                filas.Add(new Fila(12, (grafico, caja) =>
                    grafico.DrawLine(divisor, caja.Left, caja.Top + 6, caja.Right, caja.Top + 6)));
            }

            float ladoLogo = Math.Min(65, ancho);
            filas.Add(new Fila(ladoLogo + 4, (grafico, caja) => DibujarImagen(grafico, logo, caja, ladoLogo)));
            TextoFila("CHANTA - CENTRO ESPECIALIZADO EN RED TÉCNICA", grande, StringAlignment.Center);
            string contacto = Environment.GetEnvironmentVariable("CHANTA_DATOS_NEGOCIO") ?? "";
            foreach (string linea in contacto.Split(new[] { '|', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries))
            {
                if (!string.IsNullOrWhiteSpace(linea)) TextoFila(linea.Trim(), normal, StringAlignment.Center);
            }
            TextoFila("Sede: " + Texto(cab["sede"]), normal, StringAlignment.Center);
            TextoFila("COMPROBANTE DE REPARACIÓN N° " + Texto(cab["idReparacion"]), negrita,
                StringAlignment.Center, fondoOscuro: true);
            Separar();

            Columnas("Cliente", Texto(cab["cliente"]));
            Columnas("DNI", Texto(cab["dni"]));
            Columnas("Teléfono", Texto(cab["telefono"]));
            string equipo = (Convert.ToString(cab["tipo"]) + " " + Convert.ToString(cab["marca"]) +
                " " + Convert.ToString(cab["modelo"])).Trim();
            Columnas("Equipo", Texto(equipo));
            Columnas("Técnico", Texto(cab["tecnico"]));
            Columnas("Estado", Texto(cab["estado"]));
            Columnas("Ingreso", Fecha(cab["fecha"]));
            Columnas("Inicio", Fecha(cab["fechaInicio"]));
            Columnas("Entrega", Fecha(cab["fechaEntrega"]));
            Separar();

            TextoFila("DIAGNÓSTICO", negrita);
            TextoFila(Texto(cab["diagnostico"]), normal);
            Separar();
            Columnas("Mano de obra", Moneda(mano), 0.65f);
            TextoFila("REPUESTOS UTILIZADOS", negrita);
            if (det.Rows.Count == 0) TextoFila("Sin repuestos registrados.", normal);
            foreach (DataRow fila in det.Rows)
            {
                Columnas(Texto(fila["repuesto"]) + "\n" + Texto(fila["cantidad"]) + " × " +
                    Moneda(Convert.ToDecimal(fila["precioUnit"])), Moneda(Convert.ToDecimal(fila["subtotal"])), 0.64f);
            }
            Columnas("Subtotal de repuestos", Moneda(repuestos), 0.65f);
            Separar();
            TextoFila("TOTAL A PAGAR: " + Moneda(mano + repuestos), grande, StringAlignment.Center, recuadro: true);

            const string pie = "Escanea para verificar tu comprobante";
            float ladoQr = Math.Min(166, ancho);
            float altoPie = g.MeasureString(pie, normal, (int)ancho).Height + 4;
            filas.Add(new Fila(ladoQr + altoPie + 8, (grafico, caja) =>
            {
                DibujarImagen(grafico, qr, new RectangleF(caja.X, caja.Y + 6, caja.Width, ladoQr), ladoQr);
                DibujarTexto(grafico, pie, normal, new RectangleF(caja.X, caja.Y + ladoQr + 7, caja.Width, altoPie),
                    StringAlignment.Center, Brushes.Black);
            }));
            return filas;
        }

        private static List<Pagina> Paginar(List<Fila> filas, float arriba, float abajo)
        {
            var paginas = new List<Pagina>();
            var pagina = new Pagina();
            foreach (Fila fila in filas)
            {
                if (pagina.Filas.Count > 0 && pagina.AltoContenido + fila.Alto + arriba + abajo > AltoMaximoPagina)
                {
                    pagina.AltoPapel = (int)Math.Ceiling(pagina.AltoContenido + arriba + abajo);
                    paginas.Add(pagina);
                    pagina = new Pagina();
                }
                pagina.Filas.Add(fila);
                pagina.AltoContenido += fila.Alto;
            }
            pagina.AltoPapel = (int)Math.Ceiling(pagina.AltoContenido + arriba + abajo);
            paginas.Add(pagina);
            return paginas;
        }

        private static void GraficarPagina(Graphics g, Pagina pagina, float x, float y, float ancho)
        {
            g.PageUnit = GraphicsUnit.Display;
            foreach (Fila fila in pagina.Filas)
            {
                fila.Dibujar(g, new RectangleF(x, y, ancho, fila.Alto));
                y += fila.Alto;
            }
        }

        private static StringFormat Formato(StringAlignment alineacion)
        {
            return new StringFormat { Alignment = alineacion, FormatFlags = StringFormatFlags.LineLimit };
        }

        private static void DibujarTexto(Graphics g, string texto, Font fuente, RectangleF caja,
            StringAlignment alineacion, Brush pincel)
        {
            using (var formato = Formato(alineacion))
                g.DrawString(texto, fuente, pincel, caja, formato);
        }

        private static void DibujarImagen(Graphics g, Image imagen, RectangleF caja, float lado)
        {
            float escala = lado / Math.Max(imagen.Width, imagen.Height);
            float ancho = imagen.Width * escala;
            float alto = imagen.Height * escala;
            var anterior = g.InterpolationMode;
            g.InterpolationMode = InterpolationMode.NearestNeighbor;
            g.DrawImage(imagen, caja.X + (caja.Width - ancho) / 2, caja.Y, ancho, alto);
            g.InterpolationMode = anterior;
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

        private sealed class Fila
        {
            internal readonly float Alto;
            internal readonly Action<Graphics, RectangleF> Dibujar;

            internal Fila(float alto, Action<Graphics, RectangleF> dibujar)
            {
                Alto = alto;
                Dibujar = dibujar;
            }
        }

        private sealed class Pagina
        {
            internal readonly List<Fila> Filas = new List<Fila>();
            internal float AltoContenido;
            internal int AltoPapel;
        }
    }
}
