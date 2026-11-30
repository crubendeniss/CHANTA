using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Diagnostics;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace TecnicoApp
{
    public partial class FrmReparaciones : Form
    {
        private ReparacionDatos datos = new ReparacionDatos();
        private RepuestoDatos repuestos = new RepuestoDatos();
        private DataTable tabla;
        private DataView vista;
        private bool cargando = true;   // evita filtrar mientras se arma la pantalla

        public FrmReparaciones()
        {
            InitializeComponent();
            Tema.Aplicar(this, "Reparaciones");
            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmReparaciones_Load;
            btnEnProceso.Click += btnEnProceso_Click;
            btnEntregado.Click += btnEntregado_Click;
            btnRepuestos.Click += btnRepuestos_Click;
            btnTicketIngreso.Click += btnTicketIngreso_Click;
            btnComprobante.Click += btnComprobante_Click;
            btnNotificar.Click += btnNotificar_Click;
            btnLimpiarFiltros.Click += btnLimpiarFiltros_Click;
            dgvReparaciones.CellFormatting += dgvReparaciones_CellFormatting;
            txtBuscar.TextChanged += Filtro_Changed;
            cboEstadoF.SelectedIndexChanged += Filtro_Changed;
            cboSedeF.SelectedIndexChanged += Filtro_Changed;
            chkFechas.CheckedChanged += chkFechas_CheckedChanged;
            dtpDesde.ValueChanged += Filtro_Changed;
            dtpHasta.ValueChanged += Filtro_Changed;

            // Permisos segun el rol
            if (Sesion.Rol == Sesion.RECEPCIONISTA)
            {
                btnEnProceso.Enabled = false;
                btnEntregado.Enabled = false;
                btnRepuestos.Enabled = false;
                lblAyuda.Text = "Modo solo lectura.";
            }
            if (Sesion.Rol == Sesion.TECNICO)
            {
                this.Text = "Reparaciones - Sede " + Sesion.Sede;
            }
        }

        private void FrmReparaciones_Load(object sender, EventArgs e)
        {
            cboEstadoF.Items.AddRange(new object[] { "Todos", "PENDIENTE", "EN PROCESO", "ENTREGADO" });
            cboEstadoF.SelectedIndex = 0;

            dtpDesde.Value = DateTime.Today.AddMonths(-1);
            dtpHasta.Value = DateTime.Today;
            dtpDesde.Enabled = false;
            dtpHasta.Enabled = false;

            CargarDatos(0);

            // Sedes disponibles para filtrar
            cboSedeF.Items.Add("Todas");
            foreach (DataRow r in tabla.DefaultView.ToTable(true, "sede").Rows)
            {
                if (r["sede"] != DBNull.Value) cboSedeF.Items.Add(r["sede"].ToString());
            }
            cboSedeF.SelectedIndex = 0;
            if (Sesion.Rol == Sesion.TECNICO) cboSedeF.Enabled = false;

            cargando = false;
            AplicarFiltros();
        }

        // ---------- Carga de datos ----------

        private void CargarDatos(int idSeleccionar)
        {
            // El tecnico solo ve las reparaciones de su sede; los demas roles ven todas
            int idSede = (Sesion.Rol == Sesion.TECNICO) ? Sesion.IdSede : 0;
            tabla = datos.Listar(idSede);
            vista = new DataView(tabla);
            dgvReparaciones.DataSource = vista;

            dgvReparaciones.Columns["dni"].Visible = false;
            dgvReparaciones.Columns["idReparacion"].HeaderText = "N°";
            dgvReparaciones.Columns["fechaIngreso"].HeaderText = "Ingreso";
            dgvReparaciones.Columns["fechaInicio"].HeaderText = "Inicio";
            dgvReparaciones.Columns["fechaEntrega"].HeaderText = "Entrega";
            dgvReparaciones.Columns["dias"].HeaderText = "Días";

            foreach (string col in new string[] { "fechaIngreso", "fechaInicio", "fechaEntrega" })
            {
                dgvReparaciones.Columns[col].DefaultCellStyle.Format = "dd/MM/yyyy";
                dgvReparaciones.Columns[col].DefaultCellStyle.NullValue = "-";
            }
            dgvReparaciones.Columns["dias"].DefaultCellStyle.NullValue = "-";
            dgvReparaciones.Columns["total"].DefaultCellStyle.Format = "N2";
            dgvReparaciones.Columns["diagnostico"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvReparaciones.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            AplicarFiltros();

            // Vuelve a seleccionar la fila que se acaba de modificar
            if (idSeleccionar > 0)
            {
                foreach (DataGridViewRow fila in dgvReparaciones.Rows)
                {
                    if (Convert.ToInt32(fila.Cells["idReparacion"].Value) == idSeleccionar)
                    {
                        dgvReparaciones.ClearSelection();
                        fila.Selected = true;
                        dgvReparaciones.CurrentCell = fila.Cells["cliente"];
                        break;
                    }
                }
            }
        }

        // ---------- Filtros y resumen ----------

        private string Limpiar(string texto)
        {
            return texto.Trim().Replace("'", "''").Replace("[", "").Replace("]", "")
                               .Replace("*", "").Replace("%", "");
        }

        private void AplicarFiltros()
        {
            if (vista == null) return;

            List<string> f = new List<string>();

            string busqueda = FiltroRapido.Contiene(txtBuscar.Text, "dni", "cliente", "estado");
            if (busqueda.Length > 0) f.Add(busqueda);

            if (cboEstadoF.SelectedIndex > 0)
                f.Add("estado = '" + cboEstadoF.Text + "'");

            if (cboSedeF.SelectedIndex > 0)
                f.Add("sede = '" + Limpiar(cboSedeF.Text) + "'");

            if (chkFechas.Checked)
            {
                string desde = dtpDesde.Value.Date.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
                string hasta = dtpHasta.Value.Date.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);
                f.Add("fechaIngreso >= #" + desde + "# AND fechaIngreso <= #" + hasta + "#");
            }

            vista.RowFilter = string.Join(" AND ", f);
            ActualizarResumen();
        }

        private void ActualizarResumen()
        {
            int pendientes = 0, enProceso = 0, entregadas = 0;
            decimal generado = 0;

            foreach (DataRowView r in vista)
            {
                string estado = r["estado"].ToString().Trim();
                if (estado == "PENDIENTE") pendientes++;
                else if (estado == "EN PROCESO") enProceso++;
                else if (estado == "ENTREGADO")
                {
                    entregadas++;
                    generado += Convert.ToDecimal(r["total"]);
                }
            }

            lblPend.Text = "Pendientes: " + pendientes;
            lblProc.Text = "En proceso: " + enProceso;
            lblEntr.Text = "Entregadas: " + entregadas;
            lblTotal.Text = "Total generado (entregadas): S/ " + generado.ToString("N2");
        }

        private void Filtro_Changed(object sender, EventArgs e)
        {
            if (cargando) return;
            AplicarFiltros();
        }

        private void chkFechas_CheckedChanged(object sender, EventArgs e)
        {
            dtpDesde.Enabled = chkFechas.Checked;
            dtpHasta.Enabled = chkFechas.Checked;
            if (cargando) return;
            AplicarFiltros();
        }

        private void btnLimpiarFiltros_Click(object sender, EventArgs e)
        {
            cargando = true;
            txtBuscar.Clear();
            cboEstadoF.SelectedIndex = 0;
            if (cboSedeF.Items.Count > 0) cboSedeF.SelectedIndex = 0;
            chkFechas.Checked = false;
            cargando = false;
            AplicarFiltros();
        }

        // ---------- Colores por estado ----------

        private void dgvReparaciones_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            object v = dgvReparaciones.Rows[e.RowIndex].Cells["estado"].Value;
            if (v == null) return;

            string estado = v.ToString().Trim();
            if (estado == "PENDIENTE") e.CellStyle.BackColor = Color.FromArgb(255, 243, 176);        // amarillo
            else if (estado == "EN PROCESO") e.CellStyle.BackColor = Color.FromArgb(255, 213, 153);  // naranja
            else if (estado == "ENTREGADO") e.CellStyle.BackColor = Color.FromArgb(198, 239, 206);   // verde
        }

        // ---------- Acciones ----------

        private bool ObtenerSeleccion(out int id, out string estado)
        {
            id = 0;
            estado = "";
            if (dgvReparaciones.CurrentRow == null)
            {
                MessageBox.Show("Selecciona una reparación de la lista.");
                return false;
            }
            id = Convert.ToInt32(dgvReparaciones.CurrentRow.Cells["idReparacion"].Value);
            estado = dgvReparaciones.CurrentRow.Cells["estado"].Value.ToString().Trim();
            return true;
        }

        private void btnEnProceso_Click(object sender, EventArgs e)
        {
            int id;
            string estado;
            if (!ObtenerSeleccion(out id, out estado)) return;

            if (estado != "PENDIENTE")
            {
                MessageBox.Show("La reparación N° " + id + " está " + estado + ".\nSolo se puede pasar a EN PROCESO una reparación PENDIENTE.");
                return;
            }
            try
            {
                datos.PasarAEnProceso(id);
                CargarDatos(id);
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cambiar el estado: " + ex.Message);
            }
        }

        private void btnEntregado_Click(object sender, EventArgs e)
        {
            int id;
            string estado;
            if (!ObtenerSeleccion(out id, out estado)) return;

            if (estado != "EN PROCESO")
            {
                MessageBox.Show("La reparación N° " + id + " está " + estado + ".\nSolo se puede marcar como ENTREGADO una reparación que esté EN PROCESO.");
                return;
            }
            try
            {
                datos.MarcarEntregado(id);
                CargarDatos(id);
                PreguntarAviso(id, "La reparación quedó ENTREGADA.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cambiar el estado: " + ex.Message);
            }
        }

        private void btnRepuestos_Click(object sender, EventArgs e)
        {
            int id;
            string estado;
            if (!ObtenerSeleccion(out id, out estado)) return;

            using (FrmRepuestosReparacion frm = new FrmRepuestosReparacion(id))
            {
                frm.ShowDialog();
            }
            CargarDatos(id);   // el total cambia al agregar o quitar repuestos
        }

        // Pregunta si se quiere avisar al cliente por WhatsApp o correo
        private void PreguntarAviso(int id, string motivo)
        {
            DialogResult r = MessageBox.Show(motivo + "\n¿Deseas avisar al cliente por WhatsApp o correo?",
                                             "Notificar al cliente", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r == DialogResult.Yes) AbrirNotificacion(id);
        }

        private void AbrirNotificacion(int id)
        {
            try
            {
                DataRow cabecera = datos.ObtenerComprobante(id);
                if (cabecera == null)
                {
                    MessageBox.Show("No se encontró la reparación.");
                    return;
                }
                DataTable detalle = repuestos.ListarDetalle(id);
                using (FrmNotificar frm = new FrmNotificar(cabecera, detalle))
                {
                    frm.ShowDialog();
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al preparar el aviso: " + ex.Message);
            }
        }

        private void btnNotificar_Click(object sender, EventArgs e)
        {
            int id;
            string estado;
            if (!ObtenerSeleccion(out id, out estado)) return;
            AbrirNotificacion(id);
        }

        private void btnTicketIngreso_Click(object sender, EventArgs e)
        {
            int id;
            string estado;
            if (!ObtenerSeleccion(out id, out estado)) return;

            using (var dialogo = new SaveFileDialog
            {
                Filter = "Documento PDF (*.pdf)|*.pdf",
                DefaultExt = "pdf",
                FileName = "CHANTA-Ingreso-" + id + ".pdf"
            })
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    DataRow reparacion = datos.ObtenerComprobante(id);
                    if (reparacion == null)
                    {
                        MessageBox.Show(this, "La reparación ya no está disponible.");
                        return;
                    }
                    DataRow resumen = repuestos.ObtenerResumen(id);
                    if (resumen == null)
                    {
                        MessageBox.Show(this, "La reparación ya no está disponible.");
                        return;
                    }
                    decimal total = Convert.ToDecimal(resumen["costoManoObra"]) + Convert.ToDecimal(resumen["repuestos"]);
                    TicketIngresoPdf.Guardar(dialogo.FileName, reparacion, total);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo generar el ticket de ingreso. " + ex.Message);
                    return;
                }

                try
                {
                    using (Process.Start(new ProcessStartInfo(dialogo.FileName) { UseShellExecute = true })) { }
                }
                catch (Win32Exception)
                {
                    MessageBox.Show(this, "El ticket se guardó. Ábrelo desde:\n" + dialogo.FileName);
                }
            }
        }

        private void btnComprobante_Click(object sender, EventArgs e)
        {
            int id;
            string estado;
            if (!ObtenerSeleccion(out id, out estado)) return;

            try
            {
                DataRow cabecera = datos.ObtenerComprobante(id);
                if (cabecera == null)
                {
                    MessageBox.Show("No se encontró la reparación.");
                    return;
                }
                DataTable detalle = repuestos.ListarDetalle(id);
                new Comprobante(cabecera, detalle).VistaPrevia();
                PreguntarAviso(id, "Comprobante listo.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al preparar el comprobante: " + ex.Message);
            }
        }
    }
}
