using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TecnicoApp
{
    // Mantenimiento generico (solo administrador): permite ver, agregar, editar y eliminar
    // filas de una tabla (TECNICO, REPUESTO, PROVEEDOR) directamente en la grilla.
    public partial class FrmMantenimiento : Form
    {
        private string tabla;
        private SqlConnection cn;
        private SqlDataAdapter da;
        private SqlCommandBuilder cb;
        private DataTable dt;

        public FrmMantenimiento() : this("PROVEEDOR", "Proveedores")
        {
        }

        public FrmMantenimiento(string tabla, string titulo)
        {
            InitializeComponent();
            this.tabla = tabla;
            lblTitulo.Text = titulo;
            this.Text = titulo;
            Tema.Aplicar(this, titulo);
            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmMantenimiento_Load;
            this.FormClosed += FrmMantenimiento_FormClosed;
            btnGuardar.Click += btnGuardar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnCerrar.Click += btnCerrar_Click;
            dgvDatos.CellFormatting += dgvDatos_CellFormatting;
            dgvDatos.DataError += dgvDatos_DataError;
        }

        private void FrmMantenimiento_Load(object sender, EventArgs e)
        {
            lblAyuda.Text = "Edita las celdas o agrega una fila al final y presiona \"Guardar cambios\".";
            if (tabla == "REPUESTO")
                lblAyuda.Text += "  Filas en rojo = stock bajo (" + RepuestoDatos.STOCK_BAJO + " o menos).";
            Cargar();
        }

        private void FrmMantenimiento_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (cn != null) cn.Dispose();
        }

        private void Cargar()
        {
            if (cn == null) cn = Conexion.ObtenerConexion();

            da = new SqlDataAdapter("SELECT * FROM " + tabla, cn);
            da.MissingSchemaAction = MissingSchemaAction.AddWithKey;   // trae la llave primaria
            cb = new SqlCommandBuilder(da);                            // arma INSERT/UPDATE/DELETE solo

            dt = new DataTable();
            da.Fill(dt);
            dgvDatos.DataSource = dt;

            // Las columnas autonumericas (id) no se editan
            foreach (DataColumn c in dt.Columns)
            {
                if (c.AutoIncrement) dgvDatos.Columns[c.ColumnName].ReadOnly = true;
            }
        }

        private string MensajeError(Exception ex)
        {
            SqlException sql = ex as SqlException;
            if (sql != null && sql.Number == 547)
                return "No se puede guardar o eliminar: otro registro depende de este dato\n(por ejemplo, un repuesto usado en una reparación) o el valor no existe en la tabla relacionada.";
            return "Error: " + ex.Message;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            dgvDatos.EndEdit();
            try
            {
                da.Update(dt);
                MessageBox.Show("Cambios guardados.");
                Cargar();   // recarga para ver los ids nuevos
            }
            catch (Exception ex)
            {
                MessageBox.Show(MensajeError(ex));
                Cargar();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvDatos.CurrentRow == null || dgvDatos.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Selecciona una fila de la lista.");
                return;
            }
            DialogResult r = MessageBox.Show("¿Eliminar la fila seleccionada?", "Confirmar",
                                             MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (r != DialogResult.Yes) return;

            DataRowView fila = dgvDatos.CurrentRow.DataBoundItem as DataRowView;
            if (fila == null) return;

            try
            {
                fila.Row.Delete();
                da.Update(dt);
                Cargar();
            }
            catch (Exception ex)
            {
                MessageBox.Show(MensajeError(ex));
                Cargar();
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            Cargar();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // En la tabla REPUESTO, pinta de rojo las filas con stock bajo
        private void dgvDatos_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (tabla != "REPUESTO" || e.RowIndex < 0 || dt == null || !dt.Columns.Contains("stock")) return;

            object v = dgvDatos.Rows[e.RowIndex].Cells["stock"].Value;
            int stock;
            if (v != null && v != DBNull.Value && int.TryParse(v.ToString(), out stock) && stock <= RepuestoDatos.STOCK_BAJO)
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 199, 206);
            }
        }

        private void dgvDatos_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            MessageBox.Show("Dato no válido en la columna \"" + dgvDatos.Columns[e.ColumnIndex].HeaderText + "\".\nRevisa el tipo de dato (número, texto...).");
            e.ThrowException = false;
        }
    }
}
