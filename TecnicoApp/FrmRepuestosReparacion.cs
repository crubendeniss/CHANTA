using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TecnicoApp
{
    public partial class FrmRepuestosReparacion : Form
    {
        private RepuestoDatos datos = new RepuestoDatos();
        private int idReparacion;

        public FrmRepuestosReparacion() : this(0)
        {
        }

        public FrmRepuestosReparacion(int idReparacion)
        {
            InitializeComponent();
            Tema.Aplicar(this, "Repuestos de la reparación");
            this.idReparacion = idReparacion;
            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmRepuestosReparacion_Load;
            btnAgregar.Click += btnAgregar_Click;
            btnQuitar.Click += btnQuitar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }

        private void FrmRepuestosReparacion_Load(object sender, EventArgs e)
        {
            lblTitulo.Text = "Repuestos de la reparación N° " + idReparacion;
            Tema.EstablecerTitulo(this, lblTitulo.Text);
            CargarCombo();
            Refrescar();
        }

        private void CargarCombo()
        {
            cboRepuesto.DisplayMember = "texto";
            cboRepuesto.ValueMember = "idRepuesto";
            cboRepuesto.DataSource = datos.ListarParaCombo();
        }

        private void Refrescar()
        {
            DataRow resumen = datos.ObtenerResumen(idReparacion);
            if (resumen == null)
            {
                MessageBox.Show("No se encontró la reparación.");
                this.Close();
                return;
            }

            dgvDetalle.DataSource = datos.ListarDetalle(idReparacion);
            dgvDetalle.Columns["idRepuesto"].Visible = false;
            dgvDetalle.Columns["repuesto"].HeaderText = "Repuesto";
            dgvDetalle.Columns["cantidad"].HeaderText = "Cantidad";
            dgvDetalle.Columns["precioUnit"].HeaderText = "Precio unit. (S/)";
            dgvDetalle.Columns["subtotal"].HeaderText = "Subtotal (S/)";
            dgvDetalle.Columns["precioUnit"].DefaultCellStyle.Format = "N2";
            dgvDetalle.Columns["subtotal"].DefaultCellStyle.Format = "N2";

            string estado = resumen["estado"].ToString().Trim();
            decimal mano = Convert.ToDecimal(resumen["costoManoObra"]);
            decimal rep = Convert.ToDecimal(resumen["repuestos"]);

            lblEstado.Text = "Estado: " + estado;
            lblManoObra.Text = "Mano de obra: S/ " + mano.ToString("N2");
            lblRepuestos.Text = "Repuestos: S/ " + rep.ToString("N2");
            lblTotal.Text = "TOTAL: S/ " + (mano + rep).ToString("N2");

            // Una reparacion entregada ya no se modifica; la recepcionista solo mira
            bool editable = (estado != "ENTREGADO") && (Sesion.Rol != Sesion.RECEPCIONISTA);
            btnAgregar.Enabled = editable;
            btnQuitar.Enabled = editable;
            if (estado == "ENTREGADO")
                lblEstado.Text += "  (ya entregada: no se pueden cambiar los repuestos)";
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (cboRepuesto.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un repuesto.");
                return;
            }

            int idRepuesto = Convert.ToInt32(cboRepuesto.SelectedValue);
            int cantidad = (int)nudCantidad.Value;

            try
            {
                datos.Agregar(idReparacion, idRepuesto, cantidad);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
                CargarCombo();
                Refrescar();
                return;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al agregar el repuesto: " + ex.Message);
                return;
            }

            // Vuelve a cargar el combo para ver el stock actualizado
            CargarCombo();
            cboRepuesto.SelectedValue = idRepuesto;
            nudCantidad.Value = 1;
            Refrescar();
        }

        private void btnQuitar_Click(object sender, EventArgs e)
        {
            if (dgvDetalle.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un repuesto de la lista.");
                return;
            }

            int idRepuesto = Convert.ToInt32(dgvDetalle.CurrentRow.Cells["idRepuesto"].Value);
            DialogResult r = MessageBox.Show("¿Quitar este repuesto? El stock se devolverá.", "Confirmar",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            try
            {
                datos.Quitar(idReparacion, idRepuesto);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message);
                CargarCombo();
                Refrescar();
                return;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al quitar el repuesto: " + ex.Message);
                return;
            }

            CargarCombo();
            Refrescar();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
