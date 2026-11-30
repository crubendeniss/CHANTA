using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TecnicoApp
{
    public partial class FrmClientes : Form
    {
        private ClienteDatos datos = new ClienteDatos();
        private int idSeleccionado = 0;
        private int versionFicha;

        public FrmClientes()
        {
            InitializeComponent();
            Tema.Aplicar(this, "Clientes");
            btnBuscarDni.Click += btnBuscarDni_Click;
            txtDni.KeyDown += (sender, e) =>
            {
                if (e.KeyCode != Keys.Enter) return;
                e.SuppressKeyPress = true;
                btnBuscarDni.PerformClick();
            };
            txtDni.TextChanged += (sender, e) => versionFicha++;
            txtNombre.TextChanged += (sender, e) => versionFicha++;
            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmClientes_Load;
            btnGuardar.Click += btnGuardar_Click;
            btnModificar.Click += btnModificar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnLimpiar.Click += btnLimpiar_Click;
            btnReparaciones.Click += btnReparaciones_Click;
            btnNuevaReparacion.Click += btnNuevaReparacion_Click;
            txtFiltroClientes.TextChanged += (sender, e) => FiltrarClientes();
            dgvClientes.CellClick += dgvClientes_CellClick;

            // La recepcionista puede registrar y modificar, pero no eliminar clientes
            if (Sesion.Rol == Sesion.RECEPCIONISTA) btnEliminar.Enabled = false;
        }

        private async void btnBuscarDni_Click(object sender, EventArgs e)
        {
            string dni = txtDni.Text.Trim();
            if (!IdentidadDni.EsValido(dni))
            {
                MessageBox.Show(this, "Ingresa los ocho dígitos del DNI.");
                txtDni.Focus();
                return;
            }

            int version = versionFicha;
            btnBuscarDni.Enabled = false;
            try
            {
                string nombre = await IdentidadDni.ConsultarAsync(dni);
                if (!IsDisposed && version == versionFicha)
                {
                    txtNombre.Text = nombre;
                    txtTelefono.Focus();
                }
            }
            catch (InvalidOperationException ex)
            {
                if (!IsDisposed && version == versionFicha) MessageBox.Show(this, ex.Message);
            }
            catch (Exception)
            {
                if (!IsDisposed && version == versionFicha)
                    MessageBox.Show(this, "No se pudo consultar el DNI. Revisa la conexión o ingresa el nombre manualmente.");
            }
            finally
            {
                if (!IsDisposed) btnBuscarDni.Enabled = true;
            }
        }

        private void FrmClientes_Load(object sender, EventArgs e)
        {
            cboDistrito.DataSource = datos.ListarDistritos();
            cboDistrito.DisplayMember = "nombre";
            cboDistrito.ValueMember = "idDistrito";
            CargarGrilla();
        }

        private void CargarGrilla()
        {
            dgvClientes.DataSource = datos.Listar().DefaultView;
            FiltrarClientes();
            dgvClientes.Columns["idDistrito"].Visible = false;
        }

        private void FiltrarClientes()
        {
            var vista = dgvClientes.DataSource as System.Data.DataView;
            if (vista != null) vista.RowFilter = FiltroRapido.Contiene(txtFiltroClientes.Text, "dni", "nombre");
        }

        private bool SoloDigitos(string texto)
        {
            foreach (char c in texto)
            {
                if (!char.IsDigit(c)) return false;
            }
            return true;
        }

        private bool Validar(int idExcluir)
        {
            if (txtNombre.Text.Trim() == "")
            {
                MessageBox.Show("Ingresa el nombre del cliente.");
                txtNombre.Focus();
                return false;
            }
            if (txtDni.Text.Trim().Length != 8)
            {
                MessageBox.Show("El DNI debe tener 8 digitos.");
                txtDni.Focus();
                return false;
            }
            if (!SoloDigitos(txtDni.Text.Trim()))
            {
                MessageBox.Show("El DNI solo debe tener números.");
                txtDni.Focus();
                return false;
            }
            if (datos.ExisteDni(txtDni.Text.Trim(), idExcluir))
            {
                MessageBox.Show("Ya existe un cliente con ese DNI.");
                txtDni.Focus();
                return false;
            }
            if (!SoloDigitos(txtTelefono.Text.Trim()))
            {
                MessageBox.Show("El teléfono solo debe tener números.");
                txtTelefono.Focus();
                return false;
            }
            if (txtTelefono.Text.Trim().Length != 9)
            {
                MessageBox.Show("El telefono debe tener 9 digitos.");
                txtTelefono.Focus();
                return false;
            }
            if (txtCorreo.Text.Trim() != "" && !Notificador.CorreoValido(txtCorreo.Text))
            {
                MessageBox.Show("El correo no es válido (ejemplo: nombre@gmail.com) o déjalo vacío.");
                txtCorreo.Focus();
                return false;
            }
            if (cboDistrito.SelectedValue == null)
            {
                MessageBox.Show("Selecciona un distrito.");
                return false;
            }
            return true;
        }

        private Cliente LeerFormulario()
        {
            Cliente c = new Cliente();
            c.IdCliente = idSeleccionado;
            c.Nombre = txtNombre.Text.Trim();
            c.Dni = txtDni.Text.Trim();
            c.Telefono = txtTelefono.Text.Trim();
            c.Correo = txtCorreo.Text.Trim();
            c.IdDistrito = Convert.ToInt32(cboDistrito.SelectedValue);
            return c;
        }

        private void Limpiar()
        {
            versionFicha++;
            idSeleccionado = 0;
            txtNombre.Clear();
            txtDni.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            if (cboDistrito.Items.Count > 0) cboDistrito.SelectedIndex = 0;
            dgvClientes.ClearSelection();
            txtNombre.Focus();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (!Validar(0)) return;
            try
            {
                datos.Insertar(LeerFormulario());
                MessageBox.Show("Cliente registrado.");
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
                MessageBox.Show("Primero selecciona un cliente de la lista.");
                return;
            }
            if (!Validar(idSeleccionado)) return;
            try
            {
                datos.Actualizar(LeerFormulario());
                MessageBox.Show("Cliente actualizado.");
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
                MessageBox.Show("Primero selecciona un cliente de la lista.");
                return;
            }
            DialogResult r = MessageBox.Show("¿Eliminar este cliente?", "Confirmar",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;
            try
            {
                datos.Eliminar(idSeleccionado);
                MessageBox.Show("Cliente eliminado.");
                CargarGrilla();
                Limpiar();
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547)
                    MessageBox.Show("No se puede eliminar: el cliente tiene equipos o reparaciones registradas.");
                else
                    MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            Limpiar();
        }

        private void btnNuevaReparacion_Click(object sender, EventArgs e)
        {
            // Si hay un cliente seleccionado en la lista, aparece ya elegido en el formulario
            FrmNuevaReparacion frm = new FrmNuevaReparacion(idSeleccionado);
            frm.ShowDialog();
        }

        private void btnReparaciones_Click(object sender, EventArgs e)
        {
            FrmReparaciones frm = new FrmReparaciones();
            frm.ShowDialog();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            versionFicha++;
            DataGridViewRow fila = dgvClientes.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["idCliente"].Value);
            txtNombre.Text = fila.Cells["nombre"].Value.ToString();
            txtDni.Text = fila.Cells["dni"].Value.ToString();
            txtTelefono.Text = fila.Cells["telefono"].Value.ToString();
            txtCorreo.Text = (fila.Cells["correo"].Value == DBNull.Value) ? "" : fila.Cells["correo"].Value.ToString();
            cboDistrito.SelectedValue = Convert.ToInt32(fila.Cells["idDistrito"].Value);
        }
    }
}
