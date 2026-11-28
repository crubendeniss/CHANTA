using System;
using System.Drawing;
using System.Windows.Forms;

namespace TecnicoApp
{
    internal sealed class FrmDatosComprobante : Form
    {
        private readonly TextBox trabajo = new TextBox();
        private readonly TextBox garantia = new TextBox();

        public string Trabajo => trabajo.Text.Trim();
        public string Garantia => garantia.Text.Trim();

        public FrmDatosComprobante(string trabajoInicial, string garantiaInicial, string destinos, bool prepararMensaje = false)
        {
            Text = prepararMensaje ? "Datos del resumen de WhatsApp" : "Datos del comprobante PDF";
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MinimizeBox = false;
            MaximizeBox = false;
            ClientSize = new Size(520, 345);

            var lblDestinos = new Label { Text = destinos, Location = new Point(16, 12), Size = new Size(488, 60) };
            var lblTrabajo = new Label { Text = "Trabajo realizado", AutoSize = true, Location = new Point(16, 76) };
            var lblGarantia = new Label { Text = "Garantía aplicable", AutoSize = true, Location = new Point(16, 185) };
            foreach (TextBox campo in new[] { trabajo, garantia })
            {
                campo.Multiline = true;
                campo.ScrollBars = ScrollBars.Vertical;
                campo.MaxLength = 2000;
            }

            trabajo.SetBounds(16, 97, 488, 72);
            garantia.SetBounds(16, 206, 488, 72);
            trabajo.Text = trabajoInicial;
            garantia.Text = garantiaInicial;

            var continuar = new Button { Text = prepararMensaje ? "Abrir chat" : "Enviar PDF", Location = new Point(310, 295), Size = new Size(94, 30) };
            var cancelar = new Button { Text = "Cancelar", DialogResult = DialogResult.Cancel, Location = new Point(410, 295), Size = new Size(94, 30) };
            continuar.Click += Continuar_Click;
            AcceptButton = continuar;
            CancelButton = cancelar;
            Controls.AddRange(new Control[] { lblDestinos, lblTrabajo, trabajo, lblGarantia, garantia, continuar, cancelar });
            Tema.Aplicar(this, Text);
        }

        private void Continuar_Click(object sender, EventArgs e)
        {
            if (Trabajo.Length == 0 || Garantia.Length == 0)
            {
                MessageBox.Show(this, "Completa el trabajo realizado y la garantía aplicable.");
                (Trabajo.Length == 0 ? trabajo : garantia).Focus();
                return;
            }
            DialogResult = DialogResult.OK;
        }
    }
}
