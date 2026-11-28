using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace TecnicoApp
{
    // Administracion de usuarios (solo administrador). Las claves se guardan cifradas.
    public partial class FrmUsuarios : Form
    {
        private UsuarioDatos datos = new UsuarioDatos();

        public FrmUsuarios()
        {
            InitializeComponent();
            Tema.Aplicar(this, "Usuarios");
            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmUsuarios_Load;
            cboRol.SelectedIndexChanged += cboRol_SelectedIndexChanged;
            btnCrear.Click += btnCrear_Click;
            btnCambiarClave.Click += btnCambiarClave_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }

        private void FrmUsuarios_Load(object sender, EventArgs e)
        {
            cboRol.Items.AddRange(new object[] { Sesion.ADMINISTRADOR, Sesion.RECEPCIONISTA, Sesion.TECNICO });
            cboRol.SelectedIndex = 0;
            cboTecnico.Enabled = false;
            Recargar();
        }

        private void Recargar()
        {
            dgvUsuarios.DataSource = datos.Listar();
            dgvUsuarios.Columns["idUsuario"].HeaderText = "N°";
            dgvUsuarios.Columns["usuario"].HeaderText = "Usuario";
            dgvUsuarios.Columns["rol"].HeaderText = "Rol";
            dgvUsuarios.Columns["tecnico"].HeaderText = "Técnico vinculado";
            dgvUsuarios.Columns["tecnico"].DefaultCellStyle.NullValue = "-";

            cboTecnico.DisplayMember = "nombre";
            cboTecnico.ValueMember = "idTecnico";
            cboTecnico.DataSource = datos.ListarTecnicosSinUsuario();
        }

        private void cboRol_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Solo las cuentas TECNICO se vinculan a un tecnico
            cboTecnico.Enabled = (cboRol.Text == Sesion.TECNICO);
        }

        private bool ObtenerSeleccion(out int id, out string usuario, out string rol)
        {
            id = 0;
            usuario = "";
            rol = "";
            if (dgvUsuarios.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un usuario de la lista.");
                return false;
            }
            id = Convert.ToInt32(dgvUsuarios.CurrentRow.Cells["idUsuario"].Value);
            usuario = dgvUsuarios.CurrentRow.Cells["usuario"].Value.ToString();
            rol = dgvUsuarios.CurrentRow.Cells["rol"].Value.ToString().Trim().ToUpper();
            return true;
        }

        private void btnCrear_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (usuario.Length < 3)
            {
                MessageBox.Show("El usuario debe tener al menos 3 caracteres.");
                txtUsuario.Focus();
                return;
            }
            if (clave.Length < 4)
            {
                MessageBox.Show("La clave debe tener al menos 4 caracteres.");
                txtClave.Focus();
                return;
            }

            int idTecnico = 0;
            if (cboRol.Text == Sesion.TECNICO)
            {
                if (cboTecnico.SelectedValue == null)
                {
                    MessageBox.Show("No hay técnicos sin cuenta. Primero agrega el técnico en la pantalla Técnicos.");
                    return;
                }
                idTecnico = Convert.ToInt32(cboTecnico.SelectedValue);
            }

            try
            {
                if (datos.ExisteUsuario(usuario))
                {
                    MessageBox.Show("Ese nombre de usuario ya existe.");
                    return;
                }
                datos.Crear(usuario, clave, cboRol.Text, idTecnico);
                MessageBox.Show("Usuario creado.");
                txtUsuario.Clear();
                txtClave.Clear();
                Recargar();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al crear el usuario: " + ex.Message);
            }
        }

        private void btnCambiarClave_Click(object sender, EventArgs e)
        {
            int id;
            string usuario, rol;
            if (!ObtenerSeleccion(out id, out usuario, out rol)) return;

            if (txtClave.Text.Length < 4)
            {
                MessageBox.Show("Escribe la nueva clave (mínimo 4 caracteres) en el campo Clave.");
                txtClave.Focus();
                return;
            }
            try
            {
                datos.CambiarClave(id, txtClave.Text);
                MessageBox.Show("Clave de \"" + usuario + "\" actualizada.");
                txtClave.Clear();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al cambiar la clave: " + ex.Message);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            int id;
            string usuario, rol;
            if (!ObtenerSeleccion(out id, out usuario, out rol)) return;

            if (id == Sesion.IdUsuario)
            {
                MessageBox.Show("No puedes eliminar tu propio usuario.");
                return;
            }

            // Siempre debe quedar al menos un administrador
            if (rol == Sesion.ADMINISTRADOR)
            {
                int admins = 0;
                foreach (DataGridViewRow fila in dgvUsuarios.Rows)
                {
                    if (fila.Cells["rol"].Value.ToString().Trim().ToUpper() == Sesion.ADMINISTRADOR) admins++;
                }
                if (admins <= 1)
                {
                    MessageBox.Show("Debe quedar al menos un administrador.");
                    return;
                }
            }

            DialogResult r = MessageBox.Show("¿Eliminar el usuario \"" + usuario + "\"?", "Confirmar",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            try
            {
                datos.Eliminar(id);
                Recargar();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Error al eliminar: " + ex.Message);
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
