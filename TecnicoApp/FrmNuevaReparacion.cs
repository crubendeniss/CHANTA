using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TecnicoApp
{
    public partial class FrmNuevaReparacion : Form
    {
        private ReparacionDatos datos = new ReparacionDatos();
        private int idClienteInicial;

        public FrmNuevaReparacion() : this(0)
        {
        }

        // Si viene idCliente > 0, el cliente aparece ya seleccionado
        public FrmNuevaReparacion(int idCliente)
        {
            InitializeComponent();
            Tema.Aplicar(this, "Nueva reparación");
            idClienteInicial = idCliente;
            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmNuevaReparacion_Load;
            btnGuardar.Click += btnGuardar_Click;
            btnCancelar.Click += btnCancelar_Click;
        }

        private void FrmNuevaReparacion_Load(object sender, EventArgs e)
        {
            // Primero Display/Value y luego DataSource, para evitar valores raros al cargar
            cboCliente.DisplayMember = "nombre";
            cboCliente.ValueMember = "idCliente";
            cboCliente.DataSource = datos.ListarClientes();
            if (idClienteInicial > 0) cboCliente.SelectedValue = idClienteInicial;

            cboSede.DisplayMember = "nombre";
            cboSede.ValueMember = "idDistrito";
            cboSede.DataSource = datos.ListarSedes();

            cboTipo.Items.AddRange(new object[] { "PC", "Laptop" });
            cboTipo.SelectedIndex = 0;

            cboEstado.Items.AddRange(new object[] { "PENDIENTE", "EN PROCESO", "ENTREGADO" });
            cboEstado.SelectedIndex = 0;

            // No se permiten fechas futuras
            dtpFecha.Value = DateTime.Today;
            dtpFecha.MaxDate = DateTime.Today.AddDays(1).AddTicks(-1);

            cboCliente.SelectedIndexChanged += cboCliente_SelectedIndexChanged;
            cboEquipo.SelectedIndexChanged += cboEquipo_SelectedIndexChanged;
            cboSede.SelectedIndexChanged += cboSede_SelectedIndexChanged;

            CargarTecnicos();
            CargarEquipos();
        }

        // ---------- Equipos del cliente ----------

        private void CargarEquipos()
        {
            cboEquipo.DisplayMember = "texto";
            cboEquipo.ValueMember = "idEquipo";
            if (cboCliente.SelectedValue == null)
            {
                cboEquipo.DataSource = null;
                return;
            }
            cboEquipo.DataSource = datos.ListarEquiposDeCliente(Convert.ToInt32(cboCliente.SelectedValue));
            // La primera opcion es "(Registrar equipo nuevo)"
        }

        private void cboCliente_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarEquipos();
        }

        private void cboEquipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataRowView fila = cboEquipo.SelectedItem as DataRowView;
            if (fila == null) return;

            int idEquipo = Convert.ToInt32(fila["idEquipo"]);
            bool esNuevo = (idEquipo == 0);

            cboTipo.Enabled = esNuevo;
            txtMarca.Enabled = esNuevo;
            txtModelo.Enabled = esNuevo;

            if (esNuevo)
            {
                txtMarca.Clear();
                txtModelo.Clear();
                if (cboTipo.Items.Count > 0) cboTipo.SelectedIndex = 0;
            }
            else
            {
                cboTipo.SelectedItem = fila["tipo"].ToString();
                txtMarca.Text = fila["marca"].ToString();
                txtModelo.Text = fila["modelo"].ToString();
            }
        }

        // ---------- Sede y tecnico ----------

        // Cada sede muestra solo el tecnico que atiende ahi
        private void CargarTecnicos()
        {
            cboTecnico.DisplayMember = "nombre";
            cboTecnico.ValueMember = "idTecnico";
            if (cboSede.SelectedValue == null)
            {
                cboTecnico.DataSource = null;
                return;
            }
            cboTecnico.DataSource = datos.ListarTecnicosPorSede(Convert.ToInt32(cboSede.SelectedValue));
        }

        private void cboSede_SelectedIndexChanged(object sender, EventArgs e)
        {
            CargarTecnicos();
        }

        // ---------- Guardar ----------

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (cboCliente.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un cliente.");
                return;
            }
            if (cboTecnico.SelectedValue == null)
            {
                MessageBox.Show("Esta sede no tiene un tecnico asignado.");
                return;
            }

            int idEquipoExistente = 0;
            if (cboEquipo.SelectedValue != null)
                idEquipoExistente = Convert.ToInt32(cboEquipo.SelectedValue);

            if (idEquipoExistente == 0 && txtMarca.Text.Trim() == "")
            {
                MessageBox.Show("Ingresa la marca del equipo.");
                txtMarca.Focus();
                return;
            }
            if (txtDiagnostico.Text.Trim() == "")
            {
                MessageBox.Show("Ingresa el diagnostico.");
                txtDiagnostico.Focus();
                return;
            }
            if (dtpFecha.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha no puede ser futura.");
                return;
            }
            decimal costo;
            if (!decimal.TryParse(txtCosto.Text.Trim(), out costo) || costo < 0)
            {
                MessageBox.Show("Ingresa un costo de mano de obra valido (ejemplo: 80 o 80.50).");
                txtCosto.Focus();
                return;
            }

            try
            {
                int idReparacion = datos.Registrar(
                    Convert.ToInt32(cboCliente.SelectedValue),
                    idEquipoExistente,
                    cboTipo.Text,
                    txtMarca.Text.Trim(),
                    txtModelo.Text.Trim(),
                    Convert.ToInt32(cboTecnico.SelectedValue),
                    Convert.ToInt32(cboSede.SelectedValue),
                    dtpFecha.Value,
                    txtDiagnostico.Text.Trim(),
                    cboEstado.Text,
                    costo);

                MessageBox.Show("Reparacion N° " + idReparacion + " registrada.\nPuedes verla en \"Reparaciones\".");
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al registrar: " + ex.Message);
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
