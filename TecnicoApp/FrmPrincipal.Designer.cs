namespace TecnicoApp
{
    partial class FrmPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSesion = new System.Windows.Forms.Label();
            this.lblAlerta = new System.Windows.Forms.Label();
            this.btnClientes = new System.Windows.Forms.Button();
            this.btnNuevaReparacion = new System.Windows.Forms.Button();
            this.btnReparaciones = new System.Windows.Forms.Button();
            this.btnTecnicos = new System.Windows.Forms.Button();
            this.btnRepuestos = new System.Windows.Forms.Button();
            this.btnProveedores = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnDistritos = new System.Windows.Forms.Button();
            this.btnUsuarios = new System.Windows.Forms.Button();
            this.btnConfiguracion = new System.Windows.Forms.Button();
            this.btnCerrarSesion = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "TALLER PC - MENÚ PRINCIPAL";
            //
            // lblSesion
            //
            this.lblSesion.AutoSize = true;
            this.lblSesion.Location = new System.Drawing.Point(22, 60);
            this.lblSesion.Name = "lblSesion";
            this.lblSesion.Text = "Usuario";
            //
            // lblAlerta
            //
            this.lblAlerta.AutoSize = true;
            this.lblAlerta.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAlerta.ForeColor = System.Drawing.Color.Firebrick;
            this.lblAlerta.Location = new System.Drawing.Point(22, 88);
            this.lblAlerta.Name = "lblAlerta";
            this.lblAlerta.Text = "";
            this.lblAlerta.Visible = false;
            //
            // btnClientes
            //
            this.btnClientes.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnClientes.Location = new System.Drawing.Point(60, 125);
            this.btnClientes.Name = "btnClientes";
            this.btnClientes.Size = new System.Drawing.Size(360, 42);
            this.btnClientes.TabIndex = 0;
            this.btnClientes.Text = "Clientes";
            this.btnClientes.UseVisualStyleBackColor = true;
            //
            // btnNuevaReparacion
            //
            this.btnNuevaReparacion.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnNuevaReparacion.Location = new System.Drawing.Point(60, 177);
            this.btnNuevaReparacion.Name = "btnNuevaReparacion";
            this.btnNuevaReparacion.Size = new System.Drawing.Size(360, 42);
            this.btnNuevaReparacion.TabIndex = 1;
            this.btnNuevaReparacion.Text = "Nueva reparación";
            this.btnNuevaReparacion.UseVisualStyleBackColor = true;
            //
            // btnReparaciones
            //
            this.btnReparaciones.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnReparaciones.Location = new System.Drawing.Point(60, 229);
            this.btnReparaciones.Name = "btnReparaciones";
            this.btnReparaciones.Size = new System.Drawing.Size(360, 42);
            this.btnReparaciones.TabIndex = 2;
            this.btnReparaciones.Text = "Reparaciones";
            this.btnReparaciones.UseVisualStyleBackColor = true;
            //
            // btnTecnicos
            //
            this.btnTecnicos.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnTecnicos.Location = new System.Drawing.Point(60, 281);
            this.btnTecnicos.Name = "btnTecnicos";
            this.btnTecnicos.Size = new System.Drawing.Size(360, 42);
            this.btnTecnicos.TabIndex = 3;
            this.btnTecnicos.Text = "Técnicos y sedes";
            this.btnTecnicos.UseVisualStyleBackColor = true;
            //
            // btnRepuestos
            //
            this.btnRepuestos.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnRepuestos.Location = new System.Drawing.Point(60, 333);
            this.btnRepuestos.Name = "btnRepuestos";
            this.btnRepuestos.Size = new System.Drawing.Size(360, 42);
            this.btnRepuestos.TabIndex = 4;
            this.btnRepuestos.Text = "Repuestos (stock)";
            this.btnRepuestos.UseVisualStyleBackColor = true;
            //
            // btnProveedores
            //
            this.btnProveedores.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnProveedores.Location = new System.Drawing.Point(60, 385);
            this.btnProveedores.Name = "btnProveedores";
            this.btnProveedores.Size = new System.Drawing.Size(360, 42);
            this.btnProveedores.TabIndex = 5;
            this.btnProveedores.Text = "Proveedores";
            this.btnProveedores.UseVisualStyleBackColor = true;
            //
            // btnDistritos
            //
            this.btnDistritos.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnDistritos.Location = new System.Drawing.Point(60, 541);
            this.btnDistritos.Name = "btnDistritos";
            this.btnDistritos.Size = new System.Drawing.Size(360, 38);
            this.btnDistritos.TabIndex = 9;
            this.btnDistritos.Text = "Distritos (sedes)";
            this.btnDistritos.UseVisualStyleBackColor = true;
            //
            // btnReportes
            //
            this.btnReportes.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnReportes.Location = new System.Drawing.Point(60, 437);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(360, 42);
            this.btnReportes.TabIndex = 6;
            this.btnReportes.Text = "Reportes y gráficos";
            this.btnReportes.UseVisualStyleBackColor = true;
            //
            // btnUsuarios
            //
            this.btnUsuarios.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnUsuarios.Location = new System.Drawing.Point(60, 489);
            this.btnUsuarios.Name = "btnUsuarios";
            this.btnUsuarios.Size = new System.Drawing.Size(360, 42);
            this.btnUsuarios.TabIndex = 7;
            this.btnUsuarios.Text = "Usuarios";
            this.btnUsuarios.UseVisualStyleBackColor = true;
            //
            // btnConfiguracion
            //
            this.btnConfiguracion.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnConfiguracion.Location = new System.Drawing.Point(60, 593);
            this.btnConfiguracion.Name = "btnConfiguracion";
            this.btnConfiguracion.Size = new System.Drawing.Size(360, 38);
            this.btnConfiguracion.TabIndex = 10;
            this.btnConfiguracion.Text = "Configuración";
            this.btnConfiguracion.UseVisualStyleBackColor = true;
            //
            // btnCerrarSesion
            //
            this.btnCerrarSesion.Location = new System.Drawing.Point(60, 450);
            this.btnCerrarSesion.Name = "btnCerrarSesion";
            this.btnCerrarSesion.Size = new System.Drawing.Size(360, 38);
            this.btnCerrarSesion.TabIndex = 8;
            this.btnCerrarSesion.Text = "Cerrar sesión";
            this.btnCerrarSesion.UseVisualStyleBackColor = true;
            //
            // FrmPrincipal
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 520);
            this.Controls.Add(this.btnCerrarSesion);
            this.Controls.Add(this.btnConfiguracion);
            this.Controls.Add(this.btnUsuarios);
            this.Controls.Add(this.btnReportes);
            this.Controls.Add(this.btnDistritos);
            this.Controls.Add(this.btnProveedores);
            this.Controls.Add(this.btnRepuestos);
            this.Controls.Add(this.btnTecnicos);
            this.Controls.Add(this.btnReparaciones);
            this.Controls.Add(this.btnNuevaReparacion);
            this.Controls.Add(this.btnClientes);
            this.Controls.Add(this.lblAlerta);
            this.Controls.Add(this.lblSesion);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Taller PC";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSesion;
        private System.Windows.Forms.Label lblAlerta;
        private System.Windows.Forms.Button btnClientes;
        private System.Windows.Forms.Button btnNuevaReparacion;
        private System.Windows.Forms.Button btnReparaciones;
        private System.Windows.Forms.Button btnTecnicos;
        private System.Windows.Forms.Button btnRepuestos;
        private System.Windows.Forms.Button btnProveedores;
        private System.Windows.Forms.Button btnReportes;
        private System.Windows.Forms.Button btnDistritos;
        private System.Windows.Forms.Button btnUsuarios;
        private System.Windows.Forms.Button btnConfiguracion;
        private System.Windows.Forms.Button btnCerrarSesion;
    }
}
