namespace TecnicoApp
{
    partial class FrmLogin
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
            this.pnlMarca = new System.Windows.Forms.Panel();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblMarcaNombre = new System.Windows.Forms.Label();
            this.lblMarcaSub = new System.Windows.Forms.Label();
            this.pnlFranja = new System.Windows.Forms.Panel();
            this.lblBienvenida = new System.Windows.Forms.Label();
            this.lblSub = new System.Windows.Forms.Label();
            this.lblUsuario = new System.Windows.Forms.Label();
            this.txtUsuario = new System.Windows.Forms.TextBox();
            this.lblClave = new System.Windows.Forms.Label();
            this.txtClave = new System.Windows.Forms.TextBox();
            this.btnIngresar = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.pnlMarca.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
            //
            // pnlMarca
            //
            this.pnlMarca.BackColor = System.Drawing.Color.FromArgb(20, 50, 92);
            this.pnlMarca.Controls.Add(this.lblMarcaSub);
            this.pnlMarca.Controls.Add(this.lblMarcaNombre);
            this.pnlMarca.Controls.Add(this.picLogo);
            this.pnlMarca.Controls.Add(this.pnlFranja);
            this.pnlMarca.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlMarca.Location = new System.Drawing.Point(0, 0);
            this.pnlMarca.Name = "pnlMarca";
            this.pnlMarca.Size = new System.Drawing.Size(300, 440);
            this.pnlMarca.TabIndex = 0;
            //
            // picLogo
            //
            this.picLogo.BackColor = System.Drawing.Color.Transparent;
            this.picLogo.Location = new System.Drawing.Point(70, 70);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(160, 160);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabStop = false;
            //
            // lblMarcaNombre
            //
            this.lblMarcaNombre.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblMarcaNombre.ForeColor = System.Drawing.Color.White;
            this.lblMarcaNombre.Location = new System.Drawing.Point(10, 248);
            this.lblMarcaNombre.Name = "lblMarcaNombre";
            this.lblMarcaNombre.Size = new System.Drawing.Size(280, 44);
            this.lblMarcaNombre.Text = "NOMBRE";
            this.lblMarcaNombre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblMarcaSub
            //
            this.lblMarcaSub.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMarcaSub.ForeColor = System.Drawing.Color.FromArgb(200, 215, 240);
            this.lblMarcaSub.Location = new System.Drawing.Point(20, 296);
            this.lblMarcaSub.Name = "lblMarcaSub";
            this.lblMarcaSub.Size = new System.Drawing.Size(260, 70);
            this.lblMarcaSub.Text = "";
            this.lblMarcaSub.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            //
            // pnlFranja
            //
            this.pnlFranja.BackColor = System.Drawing.Color.FromArgb(245, 166, 35);
            this.pnlFranja.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFranja.Location = new System.Drawing.Point(0, 434);
            this.pnlFranja.Name = "pnlFranja";
            this.pnlFranja.Size = new System.Drawing.Size(300, 6);
            this.pnlFranja.TabIndex = 3;
            //
            // lblBienvenida
            //
            this.lblBienvenida.AutoSize = true;
            this.lblBienvenida.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblBienvenida.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.lblBienvenida.Location = new System.Drawing.Point(338, 62);
            this.lblBienvenida.Name = "lblBienvenida";
            this.lblBienvenida.Text = "Bienvenido";
            //
            // lblSub
            //
            this.lblSub.AutoSize = true;
            this.lblSub.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.lblSub.Location = new System.Drawing.Point(342, 112);
            this.lblSub.Name = "lblSub";
            this.lblSub.Text = "Inicia sesión para continuar";
            //
            // lblUsuario
            //
            this.lblUsuario.AutoSize = true;
            this.lblUsuario.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblUsuario.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblUsuario.Location = new System.Drawing.Point(342, 166);
            this.lblUsuario.Name = "lblUsuario";
            this.lblUsuario.Text = "Usuario";
            //
            // txtUsuario
            //
            this.txtUsuario.BackColor = System.Drawing.Color.White;
            this.txtUsuario.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtUsuario.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtUsuario.Location = new System.Drawing.Point(342, 190);
            this.txtUsuario.Name = "txtUsuario";
            this.txtUsuario.Size = new System.Drawing.Size(340, 27);
            this.txtUsuario.TabIndex = 0;
            //
            // lblClave
            //
            this.lblClave.AutoSize = true;
            this.lblClave.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblClave.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblClave.Location = new System.Drawing.Point(342, 238);
            this.lblClave.Name = "lblClave";
            this.lblClave.Text = "Contraseña";
            //
            // txtClave
            //
            this.txtClave.BackColor = System.Drawing.Color.White;
            this.txtClave.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtClave.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.txtClave.Location = new System.Drawing.Point(342, 262);
            this.txtClave.Name = "txtClave";
            this.txtClave.Size = new System.Drawing.Size(340, 27);
            this.txtClave.TabIndex = 1;
            this.txtClave.UseSystemPasswordChar = true;
            //
            // btnIngresar
            //
            this.btnIngresar.Location = new System.Drawing.Point(342, 326);
            this.btnIngresar.Name = "btnIngresar";
            this.btnIngresar.Size = new System.Drawing.Size(165, 44);
            this.btnIngresar.TabIndex = 2;
            this.btnIngresar.Text = "Ingresar";
            this.btnIngresar.UseVisualStyleBackColor = true;
            //
            // btnSalir
            //
            this.btnSalir.Location = new System.Drawing.Point(517, 326);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(165, 44);
            this.btnSalir.TabIndex = 3;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = true;
            //
            // FrmLogin
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(720, 440);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnIngresar);
            this.Controls.Add(this.txtClave);
            this.Controls.Add(this.lblClave);
            this.Controls.Add(this.txtUsuario);
            this.Controls.Add(this.lblUsuario);
            this.Controls.Add(this.lblSub);
            this.Controls.Add(this.lblBienvenida);
            this.Controls.Add(this.pnlMarca);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Iniciar sesión";
            this.pnlMarca.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Panel pnlMarca;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblMarcaNombre;
        private System.Windows.Forms.Label lblMarcaSub;
        private System.Windows.Forms.Panel pnlFranja;
        private System.Windows.Forms.Label lblBienvenida;
        private System.Windows.Forms.Label lblSub;
        private System.Windows.Forms.Label lblUsuario;
        private System.Windows.Forms.TextBox txtUsuario;
        private System.Windows.Forms.Label lblClave;
        private System.Windows.Forms.TextBox txtClave;
        private System.Windows.Forms.Button btnIngresar;
        private System.Windows.Forms.Button btnSalir;
    }
}
