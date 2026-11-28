using System;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace TecnicoApp
{
    // Comprobante de reparacion: vista previa e impresion
    public class Comprobante
    {
        private DataRow cab;
        private DataTable det;

        public Comprobante(DataRow cabecera, DataTable detalle)
        {
            cab = cabecera;
            det = detalle;
        }

        public void VistaPrevia()
        {
            using (PrintDocument doc = new PrintDocument())
            using (PrintPreviewDialog vista = new PrintPreviewDialog())
            {
                doc.DocumentName = "Comprobante de reparacion";
                doc.PrintPage += Doc_PrintPage;
                vista.Document = doc;
                vista.WindowState = FormWindowState.Maximized;
                vista.ShowDialog();
            }
        }

        private string Texto(object v)
        {
            if (v == null || v == DBNull.Value) return "-";
            string s = v.ToString().Trim();
            return s == "" ? "-" : s;
        }

        private string Fecha(object v)
        {
            if (v == null || v == DBNull.Value) return "-";
            return Convert.ToDateTime(v).ToString("dd/MM/yyyy");
        }

        private float Fila(Graphics g, Font fBold, Font fTxt, string etiqueta, string valor, float x, float y)
        {
            g.DrawString(etiqueta, fBold, Brushes.Black, x, y);
            g.DrawString(valor, fTxt, Brushes.Black, x + 170, y);
            return y + 24;
        }

        private void Doc_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float x = 60;
            float derecha = 760;
            float y = 60;

            using (Font fTitulo = new Font("Segoe UI", Marca.Nombre.Length > 24 ? 14F : 22F, FontStyle.Bold))
            using (Font fSub = new Font("Segoe UI", 12, FontStyle.Bold))
            using (Font fTxt = new Font("Segoe UI", 10))
            using (Font fBold = new Font("Segoe UI", 10, FontStyle.Bold))
            using (Font fTotal = new Font("Segoe UI", 13, FontStyle.Bold))
            using (Pen lapiz = new Pen(Color.Black, 1))
            {
                g.DrawString(Marca.Nombre.ToUpper(), fTitulo, Brushes.Black, x, y);
                y += 45;
                g.DrawString("COMPROBANTE DE REPARACIÓN N° " + cab["idReparacion"], fSub, Brushes.Black, x, y);
                y += 30;
                g.DrawLine(lapiz, x, y, derecha, y);
                y += 15;

                y = Fila(g, fBold, fTxt, "Cliente:", Texto(cab["cliente"]), x, y);
                y = Fila(g, fBold, fTxt, "DNI:", Texto(cab["dni"]), x, y);
                y = Fila(g, fBold, fTxt, "Teléfono:", Texto(cab["telefono"]), x, y);
                y += 8;
                y = Fila(g, fBold, fTxt, "Equipo:", Texto(cab["tipo"]) + " " + Texto(cab["marca"]) + " " + Texto(cab["modelo"]), x, y);
                y = Fila(g, fBold, fTxt, "Técnico:", Texto(cab["tecnico"]), x, y);
                y = Fila(g, fBold, fTxt, "Sede:", Texto(cab["sede"]), x, y);
                y = Fila(g, fBold, fTxt, "Estado:", Texto(cab["estado"]), x, y);
                y += 8;
                y = Fila(g, fBold, fTxt, "Fecha de ingreso:", Fecha(cab["fecha"]), x, y);
                y = Fila(g, fBold, fTxt, "Fecha de inicio:", Fecha(cab["fechaInicio"]), x, y);
                y = Fila(g, fBold, fTxt, "Fecha de entrega:", Fecha(cab["fechaEntrega"]), x, y);
                y += 8;

                g.DrawString("Diagnóstico:", fBold, Brushes.Black, x, y);
                g.DrawString(Texto(cab["diagnostico"]), fTxt, Brushes.Black, new RectangleF(x + 170, y, derecha - x - 170, 70));
                y += 85;

                g.DrawLine(lapiz, x, y, derecha, y);
                y += 10;
                g.DrawString("REPUESTOS UTILIZADOS", fSub, Brushes.Black, x, y);
                y += 30;

                g.DrawString("Repuesto", fBold, Brushes.Black, x, y);
                g.DrawString("Cant.", fBold, Brushes.Black, x + 370, y);
                g.DrawString("P. unit.", fBold, Brushes.Black, x + 450, y);
                g.DrawString("Subtotal", fBold, Brushes.Black, x + 570, y);
                y += 24;

                decimal totalRepuestos = 0;
                if (det.Rows.Count == 0)
                {
                    g.DrawString("(sin repuestos)", fTxt, Brushes.Black, x, y);
                    y += 24;
                }
                foreach (DataRow r in det.Rows)
                {
                    decimal sub = Convert.ToDecimal(r["subtotal"]);
                    totalRepuestos += sub;
                    g.DrawString(Texto(r["repuesto"]), fTxt, Brushes.Black, x, y);
                    g.DrawString(Convert.ToString(r["cantidad"]), fTxt, Brushes.Black, x + 370, y);
                    g.DrawString(Convert.ToDecimal(r["precioUnit"]).ToString("N2"), fTxt, Brushes.Black, x + 450, y);
                    g.DrawString(sub.ToString("N2"), fTxt, Brushes.Black, x + 570, y);
                    y += 22;
                }

                y += 8;
                g.DrawLine(lapiz, x, y, derecha, y);
                y += 12;

                decimal mano = Convert.ToDecimal(cab["costoManoObra"]);
                g.DrawString("Mano de obra:", fBold, Brushes.Black, x + 370, y);
                g.DrawString("S/ " + mano.ToString("N2"), fTxt, Brushes.Black, x + 530, y);
                y += 24;
                g.DrawString("Repuestos:", fBold, Brushes.Black, x + 370, y);
                g.DrawString("S/ " + totalRepuestos.ToString("N2"), fTxt, Brushes.Black, x + 530, y);
                y += 30;
                g.DrawString("TOTAL A PAGAR:", fTotal, Brushes.Black, x + 300, y);
                g.DrawString("S/ " + (mano + totalRepuestos).ToString("N2"), fTotal, Brushes.Black, x + 530, y);
                y += 60;

                g.DrawString("Gracias por su preferencia.", fTxt, Brushes.Black, x, y);
            }

            e.HasMorePages = false;
        }
    }
}
