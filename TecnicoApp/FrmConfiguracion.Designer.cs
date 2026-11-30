namespace TecnicoApp
{
    partial class FrmConfiguracion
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
            this.btnRespaldar = new System.Windows.Forms.Button();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblEslogan = new System.Windows.Forms.Label();
            this.txtEslogan = new System.Windows.Forms.TextBox();
            this.lblTema = new System.Windows.Forms.Label();
            this.cboTema = new System.Windows.Forms.ComboBox();
            this.pnlMuestra = new System.Windows.Forms.Panel();
            this.lblPrevia = new System.Windows.Forms.Label();
            this.pnlVista = new System.Windows.Forms.Panel();
            this.lblVista = new System.Windows.Forms.Label();
            this.pnlFranja = new System.Windows.Forms.Panel();
            this.lblLogo = new System.Windows.Forms.Label();
            this.picLogoPrev = new System.Windows.Forms.PictureBox();
            this.btnLogo = new System.Windows.Forms.Button();
            this.btnQuitarLogo = new System.Windows.Forms.Button();
            this.chkDiseno = new System.Windows.Forms.CheckBox();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblNota = new System.Windows.Forms.Label();
            this.pnlVista.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoPrev)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "CONFIGURACIÓN";
            //
            // lblNombre
            //
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(22, 28);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Text = "Nombre del negocio";
            //
            // txtNombre
            //
            this.txtNombre.Location = new System.Drawing.Point(170, 25);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(310, 23);
            this.txtNombre.TabIndex = 0;
            //
            // lblEslogan
            //
            this.lblEslogan.AutoSize = true;
            this.lblEslogan.Location = new System.Drawing.Point(22, 68);
            this.lblEslogan.Name = "lblEslogan";
            this.lblEslogan.Text = "Eslogan";
            //
            // txtEslogan
            //
            this.txtEslogan.Location = new System.Drawing.Point(170, 65);
            this.txtEslogan.Name = "txtEslogan";
            this.txtEslogan.Size = new System.Drawing.Size(310, 23);
            this.txtEslogan.TabIndex = 1;
            //
            // lblTema
            //
            this.lblTema.AutoSize = true;
            this.lblTema.Location = new System.Drawing.Point(22, 108);
            this.lblTema.Name = "lblTema";
            this.lblTema.Text = "Colores del programa";
            //
            // cboTema
            //
            this.cboTema.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboTema.FormattingEnabled = true;
            this.cboTema.Location = new System.Drawing.Point(170, 105);
            this.cboTema.Name = "cboTema";
            this.cboTema.Size = new System.Drawing.Size(200, 23);
            this.cboTema.TabIndex = 2;
            //
            // pnlMuestra
            //
            this.pnlMuestra.Location = new System.Drawing.Point(380, 103);
            this.pnlMuestra.Name = "pnlMuestra";
            this.pnlMuestra.Size = new System.Drawing.Size(100, 26);
            //
            // lblPrevia
            //
            this.lblPrevia.AutoSize = true;
            this.lblPrevia.Location = new System.Drawing.Point(22, 150);
            this.lblPrevia.Name = "lblPrevia";
            this.lblPrevia.Text = "Vista previa del encabezado";
            //
            // pnlVista
            //
            this.pnlVista.Controls.Add(this.lblVista);
            this.pnlVista.Controls.Add(this.pnlFranja);
            this.pnlVista.Location = new System.Drawing.Point(22, 172);
            this.pnlVista.Name = "pnlVista";
            this.pnlVista.Size = new System.Drawing.Size(458, 62);
            //
            // lblVista
            //
            this.lblVista.AutoEllipsis = true;
            this.lblVista.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVista.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblVista.ForeColor = System.Drawing.Color.White;
            this.lblVista.Name = "lblVista";
            this.lblVista.Padding = new System.Windows.Forms.Padding(14, 0, 0, 0);
            this.lblVista.Text = "NOMBRE";
            this.lblVista.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlFranja
            //
            this.pnlFranja.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFranja.Height = 4;
            this.pnlFranja.Name = "pnlFranja";
            //
            // lblLogo
            //
            this.lblLogo.AutoSize = true;
            this.lblLogo.Location = new System.Drawing.Point(22, 270);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Text = "Logo";
            //
            // picLogoPrev
            //
            this.picLogoPrev.BackColor = System.Drawing.Color.FromArgb(20, 50, 92);
            this.picLogoPrev.Location = new System.Drawing.Point(170, 250);
            this.picLogoPrev.Name = "picLogoPrev";
            this.picLogoPrev.Size = new System.Drawing.Size(64, 64);
            this.picLogoPrev.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoPrev.TabStop = false;
            //
            // btnLogo
            //
            this.btnLogo.Location = new System.Drawing.Point(248, 266);
            this.btnLogo.Name = "btnLogo";
            this.btnLogo.Size = new System.Drawing.Size(130, 32);
            this.btnLogo.TabIndex = 3;
            this.btnLogo.Text = "Elegir imagen...";
            //
            // btnQuitarLogo
            //
            this.btnQuitarLogo.Location = new System.Drawing.Point(386, 266);
            this.btnQuitarLogo.Name = "btnQuitarLogo";
            this.btnQuitarLogo.Size = new System.Drawing.Size(100, 32);
            this.btnQuitarLogo.TabIndex = 4;
            this.btnQuitarLogo.Text = "Restaurar";
            //
            // chkDiseno
            //
            this.chkDiseno.AutoSize = true;
            this.chkDiseno.Location = new System.Drawing.Point(22, 334);
            this.chkDiseno.Name = "chkDiseno";
            this.chkDiseno.TabIndex = 5;
            this.chkDiseno.Text = "Usar el diseño automático (encabezado de color y botones coloridos)";
            this.chkDiseno.UseVisualStyleBackColor = true;
            //
            // btnGuardar
            //
            this.btnGuardar.Location = new System.Drawing.Point(22, 372);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(150, 38);
            this.btnGuardar.TabIndex = 6;
            this.btnGuardar.Text = "Guardar";
            //
            // btnCerrar
            //
            this.btnRespaldar.Location = new System.Drawing.Point(302, 372);
            this.btnRespaldar.Name = "btnRespaldar";
            this.btnRespaldar.Size = new System.Drawing.Size(180, 38);
            this.btnRespaldar.TabIndex = 10;
            this.btnRespaldar.Text = "Respaldar BD (.bak)";
            this.btnCerrar.Location = new System.Drawing.Point(182, 372);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(110, 38);
            this.btnCerrar.TabIndex = 7;
            this.btnCerrar.Text = "Cerrar";
            //
            // lblNota
            //
            this.lblNota.ForeColor = System.Drawing.Color.DimGray;
            this.lblNota.Location = new System.Drawing.Point(22, 424);
            this.lblNota.Name = "lblNota";
            this.lblNota.Size = new System.Drawing.Size(458, 40);
            this.lblNota.Text = "Los cambios se ven completos al cerrar sesión y volver a entrar. El logo se guarda en este equipo.";
            //
            // FrmConfiguracion
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(504, 470);
            this.Controls.Add(this.lblNota);
            this.Controls.Add(this.btnRespaldar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.chkDiseno);
            this.Controls.Add(this.btnQuitarLogo);
            this.Controls.Add(this.btnLogo);
            this.Controls.Add(this.picLogoPrev);
            this.Controls.Add(this.lblLogo);
            this.Controls.Add(this.pnlVista);
            this.Controls.Add(this.lblPrevia);
            this.Controls.Add(this.pnlMuestra);
            this.Controls.Add(this.cboTema);
            this.Controls.Add(this.lblTema);
            this.Controls.Add(this.txtEslogan);
            this.Controls.Add(this.lblEslogan);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblNombre);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmConfiguracion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Configuración";
            this.pnlVista.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogoPrev)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnRespaldar;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblEslogan;
        private System.Windows.Forms.TextBox txtEslogan;
        private System.Windows.Forms.Label lblTema;
        private System.Windows.Forms.ComboBox cboTema;
        private System.Windows.Forms.Panel pnlMuestra;
        private System.Windows.Forms.Label lblPrevia;
        private System.Windows.Forms.Panel pnlVista;
        private System.Windows.Forms.Label lblVista;
        private System.Windows.Forms.Panel pnlFranja;
        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.PictureBox picLogoPrev;
        private System.Windows.Forms.Button btnLogo;
        private System.Windows.Forms.Button btnQuitarLogo;
        private System.Windows.Forms.CheckBox chkDiseno;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblNota;
    }
}
