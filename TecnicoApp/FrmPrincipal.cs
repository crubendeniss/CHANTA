using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TecnicoApp
{
    public partial class FrmPrincipal : Form
    {
        // true si se cerro con el boton "Cerrar sesion" (vuelve al login)
        public bool CerroSesion { get; private set; }

        public FrmPrincipal()
        {
            InitializeComponent();
            Tema.Aplicar(this, "Menú principal");
            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmPrincipal_Load;
            btnClientes.Click += btnClientes_Click;
            btnNuevaReparacion.Click += btnNuevaReparacion_Click;
            btnReparaciones.Click += btnReparaciones_Click;
            btnTecnicos.Click += btnTecnicos_Click;
            btnDistritos.Click += btnDistritos_Click;
            btnRepuestos.Click += btnRepuestos_Click;
            btnProveedores.Click += btnProveedores_Click;
            btnReportes.Click += btnReportes_Click;
            btnUsuarios.Click += btnUsuarios_Click;
            btnConfiguracion.Click += btnConfiguracion_Click;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            string texto = "Usuario: " + Sesion.Usuario + "   |   Rol: " + Sesion.Rol;
            if (Sesion.Sede != "") texto += "   |   Sede: " + Sesion.Sede;
            lblSesion.Text = texto;
            if (Tema.Activo)
            {
                lblSesion.Location = new Point(24, 14);
                lblAlerta.Location = new Point(24, 40);
            }

            // Que ve cada rol
            bool admin = Sesion.Rol == Sesion.ADMINISTRADOR;
            bool recepcion = Sesion.Rol == Sesion.RECEPCIONISTA;

            btnClientes.Visible = admin || recepcion;
            btnNuevaReparacion.Visible = admin || recepcion;
            btnReparaciones.Visible = true;   // todos; el tecnico solo ve su sede
            btnTecnicos.Visible = admin;
            btnDistritos.Visible = admin;
            btnRepuestos.Visible = admin;
            btnProveedores.Visible = admin;
            btnReportes.Visible = admin;
            btnUsuarios.Visible = admin;
            btnConfiguracion.Visible = admin;

            // Los botones visibles se acomodan en dos columnas
            int inicioY = Tema.Activo ? 78 : 125;
            int i = 0;
            foreach (Button b in new Button[] { btnClientes, btnNuevaReparacion, btnReparaciones,
                                                btnTecnicos, btnDistritos, btnRepuestos, btnProveedores,
                                                btnReportes, btnUsuarios, btnConfiguracion })
            {
                if (!b.Visible) continue;
                b.Width = 210;
                b.Height = 46;
                b.Left = 24 + (i % 2) * 226;
                b.Top = inicioY + (i / 2) * 56;
                i++;
            }

            int filas = (i + 1) / 2;
            btnCerrarSesion.Width = 436;
            btnCerrarSesion.Height = 40;
            btnCerrarSesion.Left = 24;
            btnCerrarSesion.Top = inicioY + filas * 56 + 8;

            this.ClientSize = new Size(484, btnCerrarSesion.Bottom + 24 + Tema.AlturaActual);

            ActualizarAlerta();
        }

        // Aviso de repuestos con poco stock (solo administrador)
        private void ActualizarAlerta()
        {
            lblAlerta.Visible = false;
            if (Sesion.Rol != Sesion.ADMINISTRADOR) return;
            try
            {
                int n = new RepuestoDatos().ContarStockBajo();
                if (n > 0)
                {
                    lblAlerta.Text = "ATENCIÓN: " + n + " repuesto(s) con stock bajo (" + RepuestoDatos.STOCK_BAJO + " o menos)";
                    lblAlerta.Visible = true;
                }
            }
            catch (SqlException)
            {
                // si no se puede consultar, simplemente no se muestra el aviso
            }
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            new FrmClientes().ShowDialog();
        }

        private void btnNuevaReparacion_Click(object sender, EventArgs e)
        {
            new FrmNuevaReparacion().ShowDialog();
        }

        private void btnReparaciones_Click(object sender, EventArgs e)
        {
            new FrmReparaciones().ShowDialog();
            ActualizarAlerta();   // el stock pudo cambiar al usar repuestos
        }

        private void btnTecnicos_Click(object sender, EventArgs e)
        {
            new FrmTecnicos().ShowDialog();
        }

        private void btnDistritos_Click(object sender, EventArgs e)
        {
            new FrmMantenimiento("DISTRITO", "Distritos (sedes)").ShowDialog();
        }

        private void btnRepuestos_Click(object sender, EventArgs e)
        {
            new FrmMantenimiento("REPUESTO", "Repuestos (stock)").ShowDialog();
            ActualizarAlerta();
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            new FrmMantenimiento("PROVEEDOR", "Proveedores").ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            new FrmReportes().ShowDialog();
        }

        private void btnUsuarios_Click(object sender, EventArgs e)
        {
            new FrmUsuarios().ShowDialog();
        }

        private void btnConfiguracion_Click(object sender, EventArgs e)
        {
            new FrmConfiguracion().ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            CerroSesion = true;
            Sesion.Cerrar();
            this.Close();
        }
    }
}
