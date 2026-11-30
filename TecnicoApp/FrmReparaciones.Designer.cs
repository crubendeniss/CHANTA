namespace TecnicoApp
{
    partial class FrmReparaciones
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
            this.btnTicketIngreso = new System.Windows.Forms.Button();
            this.dgvReparaciones = new System.Windows.Forms.DataGridView();
            this.pnlResumen = new System.Windows.Forms.Panel();
            this.lblPend = new System.Windows.Forms.Label();
            this.lblProc = new System.Windows.Forms.Label();
            this.lblEntr = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.pnlFiltros = new System.Windows.Forms.Panel();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.txtBuscar = new System.Windows.Forms.TextBox();
            this.lblEstadoF = new System.Windows.Forms.Label();
            this.cboEstadoF = new System.Windows.Forms.ComboBox();
            this.lblSedeF = new System.Windows.Forms.Label();
            this.cboSedeF = new System.Windows.Forms.ComboBox();
            this.chkFechas = new System.Windows.Forms.CheckBox();
            this.dtpDesde = new System.Windows.Forms.DateTimePicker();
            this.lblAl = new System.Windows.Forms.Label();
            this.dtpHasta = new System.Windows.Forms.DateTimePicker();
            this.btnLimpiarFiltros = new System.Windows.Forms.Button();
            this.pnlBotones = new System.Windows.Forms.Panel();
            this.btnEnProceso = new System.Windows.Forms.Button();
            this.btnEntregado = new System.Windows.Forms.Button();
            this.btnRepuestos = new System.Windows.Forms.Button();
            this.btnComprobante = new System.Windows.Forms.Button();
            this.btnNotificar = new System.Windows.Forms.Button();
            this.lblAyuda = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReparaciones)).BeginInit();
            this.pnlResumen.SuspendLayout();
            this.pnlFiltros.SuspendLayout();
            this.pnlBotones.SuspendLayout();
            this.SuspendLayout();
            //
            // dgvReparaciones
            //
            this.dgvReparaciones.AllowUserToAddRows = false;
            this.dgvReparaciones.AllowUserToDeleteRows = false;
            this.dgvReparaciones.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvReparaciones.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReparaciones.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReparaciones.Location = new System.Drawing.Point(0, 95);
            this.dgvReparaciones.MultiSelect = false;
            this.dgvReparaciones.Name = "dgvReparaciones";
            this.dgvReparaciones.ReadOnly = true;
            this.dgvReparaciones.RowHeadersVisible = false;
            this.dgvReparaciones.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvReparaciones.TabIndex = 0;
            //
            // pnlResumen
            //
            this.pnlResumen.Controls.Add(this.lblTotal);
            this.pnlResumen.Controls.Add(this.lblEntr);
            this.pnlResumen.Controls.Add(this.lblProc);
            this.pnlResumen.Controls.Add(this.lblPend);
            this.pnlResumen.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlResumen.Location = new System.Drawing.Point(0, 0);
            this.pnlResumen.Name = "pnlResumen";
            this.pnlResumen.Size = new System.Drawing.Size(1250, 45);
            this.pnlResumen.TabIndex = 1;
            //
            // lblPend
            //
            this.lblPend.BackColor = System.Drawing.Color.FromArgb(255, 243, 176);
            this.lblPend.Location = new System.Drawing.Point(15, 8);
            this.lblPend.Name = "lblPend";
            this.lblPend.Size = new System.Drawing.Size(170, 30);
            this.lblPend.Text = "Pendientes: 0";
            this.lblPend.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblProc
            //
            this.lblProc.BackColor = System.Drawing.Color.FromArgb(255, 213, 153);
            this.lblProc.Location = new System.Drawing.Point(195, 8);
            this.lblProc.Name = "lblProc";
            this.lblProc.Size = new System.Drawing.Size(170, 30);
            this.lblProc.Text = "En proceso: 0";
            this.lblProc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblEntr
            //
            this.lblEntr.BackColor = System.Drawing.Color.FromArgb(198, 239, 206);
            this.lblEntr.Location = new System.Drawing.Point(375, 8);
            this.lblEntr.Name = "lblEntr";
            this.lblEntr.Size = new System.Drawing.Size(170, 30);
            this.lblEntr.Text = "Entregadas: 0";
            this.lblEntr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblTotal
            //
            this.lblTotal.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(565, 8);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(420, 30);
            this.lblTotal.Text = "Total generado (entregadas): S/ 0.00";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // pnlFiltros
            //
            this.pnlFiltros.Controls.Add(this.btnLimpiarFiltros);
            this.pnlFiltros.Controls.Add(this.dtpHasta);
            this.pnlFiltros.Controls.Add(this.lblAl);
            this.pnlFiltros.Controls.Add(this.dtpDesde);
            this.pnlFiltros.Controls.Add(this.chkFechas);
            this.pnlFiltros.Controls.Add(this.cboSedeF);
            this.pnlFiltros.Controls.Add(this.lblSedeF);
            this.pnlFiltros.Controls.Add(this.cboEstadoF);
            this.pnlFiltros.Controls.Add(this.lblEstadoF);
            this.pnlFiltros.Controls.Add(this.txtBuscar);
            this.pnlFiltros.Controls.Add(this.lblBuscar);
            this.pnlFiltros.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFiltros.Location = new System.Drawing.Point(0, 45);
            this.pnlFiltros.Name = "pnlFiltros";
            this.pnlFiltros.Size = new System.Drawing.Size(1250, 50);
            this.pnlFiltros.TabIndex = 2;
            //
            // lblBuscar
            //
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(15, 2);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Text = "DNI, nombre o estado";
            this.txtBuscar.AccessibleName = "Buscar por DNI, nombre o estado";
            //
            // txtBuscar
            //
            this.txtBuscar.Location = new System.Drawing.Point(15, 21);
            this.txtBuscar.Name = "txtBuscar";
            this.txtBuscar.Size = new System.Drawing.Size(200, 23);
            this.txtBuscar.TabIndex = 0;
            //
            // lblEstadoF
            //
            this.lblEstadoF.AutoSize = true;
            this.lblEstadoF.Location = new System.Drawing.Point(230, 17);
            this.lblEstadoF.Name = "lblEstadoF";
            this.lblEstadoF.Text = "Estado";
            //
            // cboEstadoF
            //
            this.cboEstadoF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEstadoF.FormattingEnabled = true;
            this.cboEstadoF.Location = new System.Drawing.Point(280, 14);
            this.cboEstadoF.Name = "cboEstadoF";
            this.cboEstadoF.Size = new System.Drawing.Size(120, 23);
            this.cboEstadoF.TabIndex = 1;
            //
            // lblSedeF
            //
            this.lblSedeF.AutoSize = true;
            this.lblSedeF.Location = new System.Drawing.Point(415, 17);
            this.lblSedeF.Name = "lblSedeF";
            this.lblSedeF.Text = "Sede";
            //
            // cboSedeF
            //
            this.cboSedeF.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSedeF.FormattingEnabled = true;
            this.cboSedeF.Location = new System.Drawing.Point(455, 14);
            this.cboSedeF.Name = "cboSedeF";
            this.cboSedeF.Size = new System.Drawing.Size(160, 23);
            this.cboSedeF.TabIndex = 2;
            //
            // chkFechas
            //
            this.chkFechas.AutoSize = true;
            this.chkFechas.Location = new System.Drawing.Point(635, 16);
            this.chkFechas.Name = "chkFechas";
            this.chkFechas.TabIndex = 3;
            this.chkFechas.Text = "Fecha de ingreso:";
            this.chkFechas.UseVisualStyleBackColor = true;
            //
            // dtpDesde
            //
            this.dtpDesde.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDesde.Location = new System.Drawing.Point(765, 14);
            this.dtpDesde.Name = "dtpDesde";
            this.dtpDesde.Size = new System.Drawing.Size(105, 23);
            this.dtpDesde.TabIndex = 4;
            //
            // lblAl
            //
            this.lblAl.AutoSize = true;
            this.lblAl.Location = new System.Drawing.Point(878, 17);
            this.lblAl.Name = "lblAl";
            this.lblAl.Text = "al";
            //
            // dtpHasta
            //
            this.dtpHasta.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHasta.Location = new System.Drawing.Point(900, 14);
            this.dtpHasta.Name = "dtpHasta";
            this.dtpHasta.Size = new System.Drawing.Size(105, 23);
            this.dtpHasta.TabIndex = 5;
            //
            // btnLimpiarFiltros
            //
            this.btnLimpiarFiltros.Location = new System.Drawing.Point(1025, 10);
            this.btnLimpiarFiltros.Name = "btnLimpiarFiltros";
            this.btnLimpiarFiltros.Size = new System.Drawing.Size(130, 30);
            this.btnLimpiarFiltros.TabIndex = 6;
            this.btnLimpiarFiltros.Text = "Limpiar filtros";
            this.btnLimpiarFiltros.UseVisualStyleBackColor = true;
            //
            // pnlBotones
            //
            this.pnlBotones.Controls.Add(this.lblAyuda);
            this.pnlBotones.Controls.Add(this.btnTicketIngreso);
            this.pnlBotones.Controls.Add(this.btnNotificar);
            this.pnlBotones.Controls.Add(this.btnComprobante);
            this.pnlBotones.Controls.Add(this.btnRepuestos);
            this.pnlBotones.Controls.Add(this.btnEntregado);
            this.pnlBotones.Controls.Add(this.btnEnProceso);
            this.pnlBotones.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBotones.Location = new System.Drawing.Point(0, 540);
            this.pnlBotones.Name = "pnlBotones";
            this.pnlBotones.Size = new System.Drawing.Size(1250, 72);
            this.pnlBotones.TabIndex = 3;
            //
            // btnEnProceso
            //
            this.btnEnProceso.Location = new System.Drawing.Point(15, 13);
            this.btnEnProceso.Name = "btnEnProceso";
            this.btnEnProceso.Size = new System.Drawing.Size(190, 34);
            this.btnEnProceso.TabIndex = 0;
            this.btnEnProceso.Text = "Pasar a EN PROCESO";
            this.btnEnProceso.UseVisualStyleBackColor = true;
            //
            // btnEntregado
            //
            this.btnEntregado.Location = new System.Drawing.Point(215, 13);
            this.btnEntregado.Name = "btnEntregado";
            this.btnEntregado.Size = new System.Drawing.Size(200, 34);
            this.btnEntregado.TabIndex = 1;
            this.btnEntregado.Text = "Marcar como ENTREGADO";
            this.btnEntregado.UseVisualStyleBackColor = true;
            //
            // btnRepuestos
            //
            this.btnRepuestos.Location = new System.Drawing.Point(425, 13);
            this.btnRepuestos.Name = "btnRepuestos";
            this.btnRepuestos.Size = new System.Drawing.Size(180, 34);
            this.btnRepuestos.TabIndex = 2;
            this.btnRepuestos.Text = "Repuestos usados";
            this.btnRepuestos.UseVisualStyleBackColor = true;
            //
            // btnComprobante
            //
            this.btnComprobante.Location = new System.Drawing.Point(615, 13);
            this.btnComprobante.Name = "btnComprobante";
            this.btnComprobante.Size = new System.Drawing.Size(170, 34);
            this.btnComprobante.TabIndex = 3;
            this.btnComprobante.Text = "Comprobante / Imprimir";
            this.btnComprobante.UseVisualStyleBackColor = true;
            //
            // btnNotificar
            //
            this.btnTicketIngreso.Location = new System.Drawing.Point(965, 13);
            this.btnTicketIngreso.Name = "btnTicketIngreso";
            this.btnTicketIngreso.Size = new System.Drawing.Size(175, 34);
            this.btnTicketIngreso.TabIndex = 5;
            this.btnTicketIngreso.Text = "Ticket de ingreso PDF";
            this.btnNotificar.Location = new System.Drawing.Point(795, 13);
            this.btnNotificar.Name = "btnNotificar";
            this.btnNotificar.Size = new System.Drawing.Size(160, 34);
            this.btnNotificar.TabIndex = 4;
            this.btnNotificar.Text = "Notificar al cliente";
            this.btnNotificar.UseVisualStyleBackColor = true;
            //
            // lblAyuda
            //
            this.lblAyuda.AutoSize = true;
            this.lblAyuda.Location = new System.Drawing.Point(15, 50);
            this.lblAyuda.Name = "lblAyuda";
            this.lblAyuda.Text = "Selecciona una reparación de la lista.";
            //
            // FrmReparaciones
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1250, 600);
            this.Controls.Add(this.dgvReparaciones);
            this.Controls.Add(this.pnlFiltros);
            this.Controls.Add(this.pnlResumen);
            this.Controls.Add(this.pnlBotones);
            this.Name = "FrmReparaciones";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Reparaciones";
            ((System.ComponentModel.ISupportInitialize)(this.dgvReparaciones)).EndInit();
            this.pnlResumen.ResumeLayout(false);
            this.pnlFiltros.ResumeLayout(false);
            this.pnlFiltros.PerformLayout();
            this.pnlBotones.ResumeLayout(false);
            this.pnlBotones.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Button btnTicketIngreso;
        private System.Windows.Forms.DataGridView dgvReparaciones;
        private System.Windows.Forms.Panel pnlResumen;
        private System.Windows.Forms.Label lblPend;
        private System.Windows.Forms.Label lblProc;
        private System.Windows.Forms.Label lblEntr;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Panel pnlFiltros;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.TextBox txtBuscar;
        private System.Windows.Forms.Label lblEstadoF;
        private System.Windows.Forms.ComboBox cboEstadoF;
        private System.Windows.Forms.Label lblSedeF;
        private System.Windows.Forms.ComboBox cboSedeF;
        private System.Windows.Forms.CheckBox chkFechas;
        private System.Windows.Forms.DateTimePicker dtpDesde;
        private System.Windows.Forms.Label lblAl;
        private System.Windows.Forms.DateTimePicker dtpHasta;
        private System.Windows.Forms.Button btnLimpiarFiltros;
        private System.Windows.Forms.Panel pnlBotones;
        private System.Windows.Forms.Button btnEnProceso;
        private System.Windows.Forms.Button btnEntregado;
        private System.Windows.Forms.Button btnRepuestos;
        private System.Windows.Forms.Button btnComprobante;
        private System.Windows.Forms.Button btnNotificar;
        private System.Windows.Forms.Label lblAyuda;
    }
}
