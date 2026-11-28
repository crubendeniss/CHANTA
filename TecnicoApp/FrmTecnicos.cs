using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TecnicoApp
{
    // Administracion de tecnicos y sedes (solo administrador)
    public partial class FrmTecnicos : Form
    {
        private const int MINIMO = 5;   // minimo de tecnicos que debe haber

        private TecnicoDatos datos = new TecnicoDatos();
        private int idSeleccionado = 0;

        public FrmTecnicos()
        {
            InitializeComponent();
            Tema.Aplicar(this, "Técnicos y sedes");
            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmTecnicos_Load;
            dgvTecnicos.CellClick += dgvTecnicos_CellClick;
            btnGuardar.Click += btnGuardar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnRotar.Click += btnRotar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }

        private void FrmTecnicos_Load(object sender, EventArgs e)
        {
            cboSede.DisplayMember = "nombre";
            cboSede.ValueMember = "idDistrito";
            cboSede.DataSource = datos.ListarSedes();
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            dgvTecnicos.DataSource = datos.Listar();
            dgvTecnicos.Columns["idDistrito"].Visible = false;
            dgvTecnicos.Columns["idTecnico"].HeaderText = "N°";
            dgvTecnicos.Columns["nombre"].HeaderText = "Nombre";
            dgvTecnicos.Columns["especialidad"].HeaderText = "Especialidad";
            dgvTecnicos.Columns["telefono"].HeaderText = "Teléfono";
            dgvTecnicos.Columns["sede"].HeaderText = "Sede";
            dgvTecnicos.Columns["usuario"].HeaderText = "Usuario";
            dgvTecnicos.Columns["usuario"].DefaultCellStyle.NullValue = "-";

            int n = dgvTecnicos.Rows.Count;
            lblConteo.Text = "Técnicos registrados: " + n + "   (mínimo " + MINIMO + ")";
        }

        private void Limpiar()
        {
            idSeleccionado = 0;
            txtNombre.Clear();
            txtEspecialidad.Clear();
            txtTelefono.Clear();
            if (cboSede.Items.Count > 0) cboSede.SelectedIndex = 0;
            dgvTecnicos.ClearSelection();
            txtNombre.Focus();
        }

        private bool SoloDigitos(string texto)
        {
            foreach (char c in texto)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        private bool Validar()
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingresa el nombre del técnico.");
                txtNombre.Focus();
                return false;
            }
            if (txtEspecialidad.Text.Trim() == "")
            {
                MessageBox.Show("Ingresa la especialidad.");
                txtEspecialidad.Focus();
                return false;
            }
            string tel = txtTelefono.Text.Trim();
            if (tel != "" && (tel.Length != 9 || !SoloDigitos(tel)))
            {
                MessageBox.Show("El teléfono debe tener 9 números (o déjalo vacío).");
                txtTelefono.Focus();
                return false;
            }
            if (cboSede.SelectedValue == null)
            {
                MessageBox.Show("Selecciona la sede.");
                return false;
            }
            return true;
        }

        private void dgvTecnicos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow fila = dgvTecnicos.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["idTecnico"].Value);
            txtNombre.Text = fila.Cells["nombre"].Value.ToString();
            txtEspecialidad.Text = fila.Cells["especialidad"].Value.ToString();
            txtTelefono.Text = fila.Cells["telefono"].Value.ToString().Trim();
            if (fila.Cells["idDistrito"].Value != DBNull.Value)
                cboSede.SelectedValue = Convert.ToInt32(fila.Cells["idDistrito"].Value);
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar()) return;
            try
            {
                datos.Insertar(txtNombre.Text.Trim(), txtEspecialidad.Text.Trim(),
                               txtTelefono.Text.Trim(), Convert.ToInt32(cboSede.SelectedValue));
                MessageBox.Show("Técnico registrado.\nSi va a iniciar sesión, créale una cuenta en la pantalla Usuarios.");
                CargarGrilla();
                Limpiar();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al guardar: " + ex.Message);
            }
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Primero selecciona un técnico de la lista.");
                return;
            }
            if (!Validar()) return;
            try
            {
                datos.Actualizar(idSeleccionado, txtNombre.Text.Trim(), txtEspecialidad.Text.Trim(),
                                 txtTelefono.Text.Trim(), Convert.ToInt32(cboSede.SelectedValue));
                MessageBox.Show("Técnico actualizado.");
                CargarGrilla();
                Limpiar();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al modificar: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Primero selecciona un técnico de la lista.");
                return;
            }
            if (datos.Contar() <= MINIMO)
            {
                MessageBox.Show("Debe haber como mínimo " + MINIMO + " técnicos. Agrega otro antes de eliminar este.");
                return;
            }
            DialogResult r = MessageBox.Show("¿Eliminar este técnico?", "Confirmar",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;
            try
            {
                datos.Eliminar(idSeleccionado);
                MessageBox.Show("Técnico eliminado.");
                CargarGrilla();
                Limpiar();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("No se puede eliminar: el técnico tiene reparaciones registradas.\nMejor cambia su nombre o su sede.");
                else
                    MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnRotar_Click(object sender, EventArgs e)
        {
            DialogResult r = MessageBox.Show(
                "Cada técnico pasará a la siguiente sede (el de la última sede pasa a la primera).\n¿Rotar ahora?",
                "Rotar sedes", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;
            try
            {
                datos.Rotar();
                CargarGrilla();
                Limpiar();
                MessageBox.Show("Los técnicos rotaron de sede.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al rotar: " + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
