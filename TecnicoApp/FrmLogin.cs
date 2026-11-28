using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TecnicoApp
{
    public partial class FrmLogin : Form
    {
        private UsuarioDatos datos = new UsuarioDatos();
        private int intentos = 0;

        public FrmLogin()
        {
            InitializeComponent();
            Logos.AplicarIcono(this);
            this.Text = Marca.Nombre + " - Iniciar sesión";
            PintarMarca();
            if (Tema.Activo) Tema.Estilizar(this);   // botones de colores y cajas de texto

            // Eventos enlazados aqui: NO hagas doble clic en los controles
            btnIngresar.Click += btnIngresar_Click;
            btnSalir.Click += btnSalir_Click;
            this.AcceptButton = btnIngresar;   // Enter = Ingresar
            this.CancelButton = btnSalir;      // Esc = Salir
        }

        // Panel izquierdo: logo, nombre y subtitulo del negocio con los colores del tema
        private void PintarMarca()
        {
            pnlMarca.BackColor = Tema.Encabezado;
            pnlFranja.BackColor = Tema.Acento;

            Image logo = Logos.Obtener();
            if (logo != null) picLogo.Image = logo;
            else picLogo.Visible = false;

            string principal, secundaria;
            Marca.Dividir(out principal, out secundaria);
            lblMarcaNombre.Text = principal.ToUpper();
            lblMarcaSub.Text = secundaria;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string clave = txtClave.Text;

            if (usuario == "" || clave == "")
            {
                MessageBox.Show("Ingresa usuario y contraseña.");
                return;
            }

            try
            {
                if (!datos.IniciarSesion(usuario, clave))
                {
                    intentos++;
                    if (intentos >= 3)
                    {
                        MessageBox.Show("Demasiados intentos fallidos. El programa se cerrará.");
                        this.DialogResult = DialogResult.Cancel;
                        this.Close();
                        return;
                    }
                    MessageBox.Show("Usuario o contraseña incorrectos. Intento " + intentos + " de 3.");
                    txtClave.Clear();
                    txtClave.Focus();
                    return;
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo conectar con la base de datos: " + ex.Message);
                return;
            }

            // Un tecnico necesita estar vinculado a su fila de TECNICO y tener sede
            if (Sesion.Rol == Sesion.TECNICO && (Sesion.IdTecnico == 0 || Sesion.IdSede == 0))
            {
                MessageBox.Show("Tu usuario es TECNICO pero no está vinculado a un técnico con sede asignada.\nAvisa al administrador.");
                Sesion.Cerrar();
                txtClave.Clear();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
