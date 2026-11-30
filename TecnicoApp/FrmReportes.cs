using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace TecnicoApp
{
    public partial class FrmReportes : Form
    {
        private ReportesDatos datos = new ReportesDatos();
        private Chart chart;
        private bool cargando = true;

        private static readonly Color[] COLORES = new Color[]
        {
            Color.SteelBlue, Color.SeaGreen, Color.Orange, Color.IndianRed,
            Color.MediumPurple, Color.Teal, Color.Goldenrod, Color.SlateGray
        };

        public FrmReportes()
        {
            InitializeComponent();
            Tema.Aplicar(this, "Reportes y gráficos");

            // El grafico se crea por codigo
            chart = new Chart();
            chart.Dock = DockStyle.Fill;
            ChartArea area = new ChartArea("area");
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisX.Interval = 1;
            chart.ChartAreas.Add(area);
            chart.Legends.Add(new Legend("leyenda"));
            pnlGrafico.Controls.Add(chart);

            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmReportes_Load;
            btnExportar.Enabled = false;
            btnExportar.Click += btnExportar_Click;
            cboReporte.SelectedIndexChanged += cboReporte_SelectedIndexChanged;
        }

        private void FrmReportes_Load(object sender, EventArgs e)
        {
            cboReporte.Items.AddRange(ReportesDatos.Nombres);
            cargando = false;
            cboReporte.SelectedIndex = 0;   // dispara el primer reporte
        }

        private void cboReporte_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cargando || cboReporte.SelectedIndex < 0) return;
            btnExportar.Enabled = false;
            try
            {
                Mostrar(cboReporte.SelectedIndex);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al generar el reporte: " + ex.Message);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {
            var tabla = dgvDatos.DataSource as DataTable;
            if (tabla == null || tabla.Rows.Count == 0) return;
            DateTime fechaGeneracion = DateTime.Now;
            using (var dialogo = new SaveFileDialog
            {
                Filter = "CSV compatible con Excel (*.csv)|*.csv",
                DefaultExt = "csv",
                FileName = "CHANTA-Reporte-" + fechaGeneracion.ToString("yyyyMMdd-HHmmss") + ".csv"
            })
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var archivo = new StreamWriter(dialogo.FileName, false, new UTF8Encoding(true)))
                        EscribirReporteCsv(archivo, tabla.DefaultView, cboReporte.Text, fechaGeneracion, CultureInfo.CurrentCulture);
                    MessageBox.Show(this, "Reporte exportado.");
                }
                catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
                {
                    MessageBox.Show(this, "No se pudo guardar el CSV. " + ex.Message);
                }
            }
        }

        internal static void EscribirReporteCsv(TextWriter archivo, DataView filas, string titulo,
            DateTime fechaGeneracion, CultureInfo cultura)
        {
            string separador = cultura.TextInfo.ListSeparator;
            decimal total = 0;
            foreach (DataRowView fila in filas)
                total += Convert.ToDecimal(fila["valor"], cultura);

            archivo.WriteLine(string.Join(separador, CeldaCsv("CHANTA - CENTRO ESPECIALIZADO EN RED TECNICA"), "", "", ""));
            archivo.WriteLine(string.Join(separador, CeldaCsv(titulo), "", "", ""));
            archivo.WriteLine(string.Join(separador, CeldaCsv("Fecha y hora de generación"),
                CeldaCsv(fechaGeneracion.ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture)), "", ""));
            archivo.WriteLine(string.Join(separador, "", "", "", ""));
            archivo.WriteLine(string.Join(separador, "N°", "Detalle / Concepto", "Cantidad / Monto", "Porcentaje (%)"));

            int numero = 0;
            foreach (DataRowView fila in filas)
            {
                decimal valor = Convert.ToDecimal(fila["valor"], cultura);
                decimal porcentaje = total == 0 ? 0 : valor / total * 100;
                archivo.WriteLine(string.Join(separador, (++numero).ToString(cultura),
                    CeldaCsv(Convert.ToString(fila["etiqueta"], cultura)), valor.ToString(cultura),
                    porcentaje.ToString("0.0", cultura) + "%"));
            }

            archivo.WriteLine(string.Join(separador, "", "TOTAL GENERAL", total.ToString(cultura),
                100m.ToString("0.0", cultura) + "%"));
        }

        private static string CeldaCsv(string texto)
        {
            string limpio = texto.TrimStart();
            if (limpio.Length > 0 && "=+-@".IndexOf(limpio[0]) >= 0) texto = "'" + texto;
            return "\"" + texto.Replace("\"", "\"\"") + "\"";
        }

        private Color ColorEstado(string estado, int posicion)
        {
            switch (estado.Trim())
            {
                case "PENDIENTE": return Color.Gold;
                case "EN PROCESO": return Color.Orange;
                case "ENTREGADO": return Color.SeaGreen;
                default: return COLORES[posicion % COLORES.Length];
            }
        }

        private void Mostrar(int indice)
        {
            DataTable dt = datos.Obtener(indice);

            dgvDatos.DataSource = dt;
            dgvDatos.Columns["etiqueta"].HeaderText = "Detalle";
            dgvDatos.Columns["valor"].HeaderText = "Valor";

            bool torta = (indice == 2);
            bool dinero = (indice == 3 || indice == 4);
            if (dinero) dgvDatos.Columns["valor"].DefaultCellStyle.Format = "N2";

            chart.Series.Clear();
            chart.Titles.Clear();
            chart.Titles.Add(new Title(ReportesDatos.Nombres[indice], Docking.Top,
                                       new Font("Segoe UI", 12, FontStyle.Bold), Color.Black));

            if (dt.Rows.Count == 0)
            {
                chart.Titles.Add(new Title("(todavía no hay datos para este reporte)", Docking.Top,
                                           new Font("Segoe UI", 10), Color.Gray));
                return;
            }

            Series serie = new Series("datos");
            serie.ChartType = torta ? SeriesChartType.Pie : SeriesChartType.Column;
            serie.IsValueShownAsLabel = true;
            serie.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            if (torta) serie.Label = "#VALX: #VAL";
            else serie.Label = dinero ? "S/ #VAL{N2}" : "#VAL";
            if (!torta) serie["PointWidth"] = "0.6";

            int i = 0;
            foreach (DataRow r in dt.Rows)
            {
                string etiqueta = r["etiqueta"].ToString();
                int p = serie.Points.AddXY(etiqueta, Convert.ToDouble(r["valor"]));
                serie.Points[p].Color = torta ? ColorEstado(etiqueta, i) : COLORES[i % COLORES.Length];
                if (torta) serie.Points[p].LegendText = etiqueta;
                i++;
            }

            chart.Series.Add(serie);
            btnExportar.Enabled = true;
            chart.Legends["leyenda"].Enabled = torta;
        }
    }
}
