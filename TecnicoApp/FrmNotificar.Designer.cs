namespace TecnicoApp
{
    partial class FrmNotificar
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
            this.lblCliente = new System.Windows.Forms.Label();
            this.chkWhatsapp = new System.Windows.Forms.CheckBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.chkCorreo = new System.Windows.Forms.CheckBox();
            this.txtCorreo = new System.Windows.Forms.TextBox();
            this.cboWhatsapp = new System.Windows.Forms.ComboBox();
            this.cboCorreo = new System.Windows.Forms.ComboBox();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.txtMensaje = new System.Windows.Forms.TextBox();
            this.btnEnviar = new System.Windows.Forms.Button();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.lblHistorial = new System.Windows.Forms.Label();
            this.dgvHistorial = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).BeginInit();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.Location = new System.Drawing.Point(20, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Text = "NOTIFICAR AL CLIENTE";
            //
            // lblCliente
            //
            this.lblCliente.AutoSize = true;
            this.lblCliente.Location = new System.Drawing.Point(22, 55);
            this.lblCliente.Name = "lblCliente";
            this.lblCliente.Text = "Cliente";
            //
            // chkWhatsapp
            //
            this.chkWhatsapp.AutoSize = true;
            this.chkWhatsapp.Location = new System.Drawing.Point(22, 90);
            this.chkWhatsapp.Name = "chkWhatsapp";
            this.chkWhatsapp.TabIndex = 0;
            this.chkWhatsapp.Text = "WhatsApp";
            this.chkWhatsapp.UseVisualStyleBackColor = true;
            //
            // txtTelefono
            //
            this.txtTelefono.Location = new System.Drawing.Point(140, 87);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(200, 23);
            this.txtTelefono.TabIndex = 1;
            //
            // chkCorreo
            //
            this.chkCorreo.AutoSize = true;
            this.chkCorreo.Location = new System.Drawing.Point(22, 125);
            this.chkCorreo.Name = "chkCorreo";
            this.chkCorreo.TabIndex = 2;
            this.chkCorreo.Text = "Correo";
            this.chkCorreo.UseVisualStyleBackColor = true;
            //
            // txtCorreo
            //
            this.txtCorreo.Location = new System.Drawing.Point(140, 122);
            this.txtCorreo.Name = "txtCorreo";
            this.txtCorreo.Size = new System.Drawing.Size(320, 23);
            this.txtCorreo.TabIndex = 3;
            //
            // cboWhatsapp
            //
            this.cboWhatsapp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWhatsapp.FormattingEnabled = true;
            this.cboWhatsapp.Location = new System.Drawing.Point(350, 87);
            this.cboWhatsapp.Name = "cboWhatsapp";
            this.cboWhatsapp.Size = new System.Drawing.Size(268, 23);
            this.cboWhatsapp.TabIndex = 8;
            //
            // cboCorreo
            //
            this.cboCorreo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCorreo.FormattingEnabled = true;
            this.cboCorreo.Location = new System.Drawing.Point(470, 122);
            this.cboCorreo.Name = "cboCorreo";
            this.cboCorreo.Size = new System.Drawing.Size(148, 23);
            this.cboCorreo.TabIndex = 9;
            //
            // lblMensaje
            //
            this.lblMensaje.AutoSize = true;
            this.lblMensaje.Location = new System.Drawing.Point(22, 160);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Text = "Mensaje (puedes editarlo antes de enviar)";
            //
            // txtMensaje
            //
            this.txtMensaje.Location = new System.Drawing.Point(22, 182);
            this.txtMensaje.Multiline = true;
            this.txtMensaje.Name = "txtMensaje";
            this.txtMensaje.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMensaje.Size = new System.Drawing.Size(596, 200);
            this.txtMensaje.TabIndex = 4;
            //
            // btnEnviar
            //
            this.btnEnviar.Location = new System.Drawing.Point(22, 395);
            this.btnEnviar.Name = "btnEnviar";
            this.btnEnviar.Size = new System.Drawing.Size(160, 38);
            this.btnEnviar.TabIndex = 5;
            this.btnEnviar.Text = "Enviar aviso";
            this.btnEnviar.UseVisualStyleBackColor = true;
            //
            // btnCerrar
            //
            this.btnCerrar.Location = new System.Drawing.Point(192, 395);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(120, 38);
            this.btnCerrar.TabIndex = 6;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = true;
            //
            // lblHistorial
            //
            this.lblHistorial.AutoSize = true;
            this.lblHistorial.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblHistorial.Location = new System.Drawing.Point(22, 450);
            this.lblHistorial.Name = "lblHistorial";
            this.lblHistorial.Text = "Historial de avisos de esta reparación";
            //
            // dgvHistorial
            //
            this.dgvHistorial.AllowUserToAddRows = false;
            this.dgvHistorial.AllowUserToDeleteRows = false;
            this.dgvHistorial.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvHistorial.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvHistorial.Location = new System.Drawing.Point(22, 472);
            this.dgvHistorial.MultiSelect = false;
            this.dgvHistorial.Name = "dgvHistorial";
            this.dgvHistorial.ReadOnly = true;
            this.dgvHistorial.RowHeadersVisible = false;
            this.dgvHistorial.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvHistorial.Size = new System.Drawing.Size(596, 130);
            this.dgvHistorial.TabIndex = 7;
            //
            // FrmNotificar
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 620);
            this.Controls.Add(this.dgvHistorial);
            this.Controls.Add(this.lblHistorial);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.btnEnviar);
            this.Controls.Add(this.txtMensaje);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.cboCorreo);
            this.Controls.Add(this.cboWhatsapp);
            this.Controls.Add(this.txtCorreo);
            this.Controls.Add(this.chkCorreo);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.chkWhatsapp);
            this.Controls.Add(this.lblCliente);
            this.Controls.Add(this.lblTitulo);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FrmNotificar";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Notificar al cliente";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistorial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblCliente;
        private System.Windows.Forms.CheckBox chkWhatsapp;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.CheckBox chkCorreo;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.ComboBox cboWhatsapp;
        private System.Windows.Forms.ComboBox cboCorreo;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.TextBox txtMensaje;
        private System.Windows.Forms.Button btnEnviar;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Label lblHistorial;
        private System.Windows.Forms.DataGridView dgvHistorial;
    }
}
