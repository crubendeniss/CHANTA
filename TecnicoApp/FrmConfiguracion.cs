using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TecnicoApp
{
    // Cambia el nombre del negocio, el eslogan, los colores, el logo y el diseno automatico (solo administrador)
    public partial class FrmConfiguracion : Form
    {
        public FrmConfiguracion()
        {
            InitializeComponent();
            Tema.Aplicar(this, "Configuración");
            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmConfiguracion_Load;
            cboTema.SelectedIndexChanged += Vista_Changed;
            txtNombre.TextChanged += Vista_Changed;
            btnLogo.Click += btnLogo_Click;
            btnQuitarLogo.Click += btnQuitarLogo_Click;
            btnGuardar.Click += btnGuardar_Click;
            btnRespaldar.Enabled = Sesion.Rol == Sesion.ADMINISTRADOR;
            btnRespaldar.Click += btnRespaldar_Click;
            btnCerrar.Click += btnCerrar_Click;
        }

        private async void btnRespaldar_Click(object sender, EventArgs e)
        {
            if (Sesion.Rol != Sesion.ADMINISTRADOR) return;

            btnRespaldar.Enabled = false;
            try
            {
                string ruta = await RespaldoDatos.CrearAsync();
                if (!IsDisposed)
                    MessageBox.Show(this, "Respaldo creado en el equipo que aloja SQL Server:\n" + ruta);
            }
            catch (SqlException ex)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, "SQL Server no pudo crear el respaldo. " + ex.Message);
            }
            finally
            {
                if (!IsDisposed) btnRespaldar.Enabled = true;
            }
        }

        private void FrmConfiguracion_Load(object sender, EventArgs e)
        {
            cboTema.Items.AddRange(Tema.Nombres);
            cboTema.SelectedItem = Marca.TemaActual;
            if (cboTema.SelectedIndex < 0) cboTema.SelectedIndex = 0;

            chkDiseno.Checked = Tema.Activo;
            txtNombre.Text = Marca.Nombre;
            txtEslogan.Text = Marca.Eslogan;
            MostrarLogo();
            ActualizarVista();
        }

        private void Vista_Changed(object sender, EventArgs e)
        {
            ActualizarVista();
        }

        private void MostrarLogo()
        {
            picLogoPrev.Image = Logos.Obtener();
            btnQuitarLogo.Enabled = Logos.TienePersonalizado;
        }

        // Vista previa del encabezado con el nombre y los colores elegidos
        private void ActualizarVista()
        {
            if (cboTema.SelectedItem == null) return;

            Color enc, prim, claro, acento;
            Tema.Paleta(cboTema.SelectedItem.ToString(), out enc, out prim, out claro, out acento);

            pnlVista.BackColor = enc;
            pnlFranja.BackColor = acento;
            lblVista.Text = txtNombre.Text.Trim() == "" ? "(escribe el nombre)" : txtNombre.Text.Trim().ToUpper();
            pnlMuestra.BackColor = prim;
        }

        private void btnLogo_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialogo = new OpenFileDialog())
            {
                dialogo.Title = "Elige la imagen del logo";
                dialogo.Filter = "Imágenes (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";
                if (dialogo.ShowDialog() != DialogResult.OK) return;

                try
                {
                    Logos.Elegir(dialogo.FileName);
                    MostrarLogo();
                    MessageBox.Show("Logo cambiado en este equipo.\nCierra sesión y vuelve a entrar para verlo en todo el programa.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("No se pudo usar esa imagen: " + ex.Message);
                }
            }
        }

        private void btnQuitarLogo_Click(object sender, EventArgs e)
        {
            try
            {
                Logos.Restablecer();
                MostrarLogo();
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo restablecer el logo: " + ex.Message);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string eslogan = txtEslogan.Text.Trim();

            if (nombre == "")
            {
                MessageBox.Show("Escribe el nombre del negocio.");
                txtNombre.Focus();
                return;
            }
            if (nombre.Length > 60)
            {
                MessageBox.Show("El nombre es muy largo (máximo 60 letras).");
                return;
            }
            if (eslogan.Length > 80)
            {
                MessageBox.Show("El eslogan es muy largo (máximo 80 letras).");
                return;
            }

            try
            {
                Marca.Guardar(nombre, eslogan, cboTema.SelectedItem.ToString(), chkDiseno.Checked);
                MessageBox.Show("Guardado.\nPara ver los cambios en todo el programa, cierra sesión y vuelve a entrar.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo guardar: " + ex.Message + "\n\n¿Ejecutaste el script SQL (sección CONFIGURACION)?");
            }
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
