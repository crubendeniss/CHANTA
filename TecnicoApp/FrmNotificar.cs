using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Net.Mail;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TecnicoApp
{
    // Avisa al cliente por WhatsApp y/o correo y guarda el historial
    public partial class FrmNotificar : Form
    {
        private DataRow cab;
        private DataTable det;
        private int idReparacion;
        private const int ModoWhatsAppWeb = 0;
        private const int ModoPdf = 2;
        private bool enviando;
        private string trabajoPdf = "";
        private string garantiaPdf = "";
        private NotificacionDatos datos = new NotificacionDatos();

        public FrmNotificar() : this(null, null)
        {
        }

        public FrmNotificar(DataRow cabecera, DataTable detalle)
        {
            InitializeComponent();
            Tema.Aplicar(this, "Notificar al cliente");
            cab = cabecera;
            det = detalle;
            // Eventos enlazados aqui: NO hagas doble clic en los controles
            this.Load += FrmNotificar_Load;
            btnEnviar.Click += btnEnviar_Click;
            btnCerrar.Click += btnCerrar_Click;
            FormClosing += (sender, e) => { if (enviando) e.Cancel = true; };
        }

        private string Valor(object v)
        {
            if (v == null || v == DBNull.Value) return "";
            return v.ToString().Trim();
        }

        private void FrmNotificar_Load(object sender, EventArgs e)
        {
            if (cab == null || det == null)
            {
                this.Close();
                return;
            }

            idReparacion = Convert.ToInt32(cab["idReparacion"]);
            lblCliente.Text = "Cliente: " + cab["cliente"] + "   |   Reparación N° " + idReparacion;

            txtTelefono.Text = Valor(cab["telefono"]);
            txtCorreo.Text = Valor(cab["correo"]);
            chkWhatsapp.Checked = txtTelefono.Text != "";
            chkCorreo.Checked = txtCorreo.Text != "";

            cboWhatsapp.Items.AddRange(new object[] { "Preparar PDF para WhatsApp Web", "Abrir con WhatsApp de escritorio", "Enviar PDF por WhatsApp Business" });
            cboWhatsapp.SelectedIndex = 0;
            cboCorreo.Items.AddRange(new object[] { "Gmail web", "App de correo", "Enviar PDF directo" });
            cboCorreo.SelectedIndex = 0;

            cboWhatsapp.SelectedIndexChanged += ActualizarModo;
            cboCorreo.SelectedIndexChanged += ActualizarModo;
            chkWhatsapp.CheckedChanged += ActualizarModo;
            chkCorreo.CheckedChanged += ActualizarModo;
            txtMensaje.Text = Notificador.ConstruirMensaje(cab, det);
            ActualizarModo(this, EventArgs.Empty);
            CargarHistorial();
        }

        private void ActualizarModo(object sender, EventArgs e)
        {
            bool pdf = (chkWhatsapp.Checked && cboWhatsapp.SelectedIndex == ModoPdf) ||
                       (chkCorreo.Checked && cboCorreo.SelectedIndex == ModoPdf);
            bool web = chkWhatsapp.Checked && cboWhatsapp.SelectedIndex == ModoWhatsAppWeb;
            btnEnviar.Text = pdf ? "Enviar PDF" : web ? "Preparar PDF" : "Enviar aviso";
        }

        private void CargarHistorial()
        {
            try
            {
                dgvHistorial.DataSource = datos.Listar(idReparacion);
                dgvHistorial.Columns["fecha"].HeaderText = "Fecha";
                dgvHistorial.Columns["fecha"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                dgvHistorial.Columns["medio"].HeaderText = "Medio";
                dgvHistorial.Columns["destino"].HeaderText = "Destino";
                dgvHistorial.Columns["estado"].HeaderText = "Resultado";
            }
            catch (SqlException)
            {
                // si todavia no existe la tabla NOTIFICACION, el historial queda vacio
            }
        }

        // Guarda el intento en el historial; devuelve false si no se pudo guardar
        private bool Guardar(string medio, string destino, string estado, string detalle)
        {
            try
            {
                datos.Registrar(idReparacion, medio, destino, estado, detalle);
                return true;
            }
            catch (SqlException)
            {
                return false;
            }
        }

        private async void btnEnviar_Click(object sender, EventArgs e)
        {
            if (enviando) return;
            bool porWhatsAppPdf = chkWhatsapp.Checked && cboWhatsapp.SelectedIndex == ModoPdf;
            bool porCorreoPdf = chkCorreo.Checked && cboCorreo.SelectedIndex == ModoPdf;
            bool porWhatsAppWeb = chkWhatsapp.Checked && cboWhatsapp.SelectedIndex == ModoWhatsAppWeb;
            if (porWhatsAppPdf || porCorreoPdf || porWhatsAppWeb)
            {
                if (!porWhatsAppWeb && ((chkWhatsapp.Checked && !porWhatsAppPdf) || (chkCorreo.Checked && !porCorreoPdf)))
                {
                    MessageBox.Show(this, "Elige un modo PDF para cada canal marcado o desmarca el canal que usarás para un aviso manual.");
                    return;
                }
                await EnviarPdfAsync(porWhatsAppPdf, porCorreoPdf, porWhatsAppWeb);
                return;
            }

            string mensaje = txtMensaje.Text.Trim();
            if (mensaje == "")
            {
                MessageBox.Show("El mensaje está vacío.");
                return;
            }
            if (!chkWhatsapp.Checked && !chkCorreo.Checked)
            {
                MessageBox.Show("Marca al menos un medio: WhatsApp o Correo.");
                return;
            }

            List<string> resultados = new List<string>();
            bool historialOk = true;

            if (chkWhatsapp.Checked)
            {
                string tel = Notificador.NormalizarTelefono(txtTelefono.Text);
                if (tel == "")
                {
                    resultados.Add("WhatsApp: el teléfono no es válido (deben ser 9 números).");
                }
                else
                {
                    try
                    {
                        Notificador.AbrirWhatsApp(tel, mensaje, cboWhatsapp.SelectedIndex == 1);
                        historialOk &= Guardar("WHATSAPP", tel, "ABIERTO", "Se abrió WhatsApp con el mensaje listo");
                        resultados.Add("WhatsApp: se abrió con el mensaje listo. Presiona Enviar dentro de WhatsApp.\n(Si WhatsApp Web dice que está abierto en otra ventana, presiona \"Usar aquí\".)");
                    }
                    catch (Exception ex)
                    {
                        historialOk &= Guardar("WHATSAPP", tel, "ERROR", ex.Message);
                        resultados.Add("WhatsApp: error - " + ex.Message);
                    }
                }
            }

            if (chkCorreo.Checked)
            {
                string correo = txtCorreo.Text.Trim();
                if (!Notificador.CorreoValido(correo))
                {
                    resultados.Add("Correo: la dirección no es válida.");
                }
                else
                {
                    try
                    {
                        Notificador.AbrirCorreo(correo, Marca.Nombre + " - Reparación N° " + idReparacion, mensaje, cboCorreo.SelectedIndex == 1);
                        historialOk &= Guardar("CORREO", correo, "ABIERTO", "Se abrió el correo con el mensaje listo");
                        resultados.Add("Correo: se abrió con el mensaje listo. Presiona Enviar dentro de tu correo.");
                    }
                    catch (Exception ex)
                    {
                        historialOk &= Guardar("CORREO", correo, "ERROR", ex.Message);
                        resultados.Add("Correo: error - " + ex.Message);
                    }
                }
            }

            if (!historialOk)
                resultados.Add("(No se pudo guardar el historial: ejecuta el script SQL de notificaciones.)");

            CargarHistorial();
            MessageBox.Show(string.Join("\n\n", resultados.ToArray()), "Resultado");
        }

        private async Task EnviarPdfAsync(bool porWhatsApp, bool porCorreo, bool porWhatsAppWeb)
        {
            bool correoManual = porWhatsAppWeb && chkCorreo.Checked && !porCorreo;
            bool appDeCorreo = cboCorreo.SelectedIndex == 1;
            string telefono = porWhatsApp || porWhatsAppWeb ? Notificador.NormalizarTelefono(txtTelefono.Text) : "";
            string correo = txtCorreo.Text.Trim();
            if ((porWhatsApp || porWhatsAppWeb) && telefono.Length == 0)
            {
                MessageBox.Show(this, "Ingresa un número peruano válido para WhatsApp.");
                return;
            }
            if ((porCorreo || correoManual) && !Notificador.CorreoValido(correo))
            {
                MessageBox.Show(this, "Ingresa un correo válido.");
                return;
            }

            var confirmacion = new List<string>();
            if (porCorreo) confirmacion.Add("Correo: " + correo);
            if (correoManual) confirmacion.Add("Aviso de correo manual: " + correo);
            if (porWhatsAppWeb) confirmacion.Add("WhatsApp Web: +" + telefono);
            if (porWhatsApp) confirmacion.Add("WhatsApp: +" + telefono);
            string destinos = string.Join(Environment.NewLine, confirmacion);
            if (porWhatsApp) destinos += Environment.NewLine + "Usa WhatsApp si el cliente autorizó el envío.";

            using (var campos = new FrmDatosComprobante(trabajoPdf, garantiaPdf, destinos, porWhatsAppWeb && !porCorreo))
            {
                if (campos.ShowDialog(this) != DialogResult.OK) return;
                trabajoPdf = campos.Trabajo;
                garantiaPdf = campos.Garantia;
            }

            string asunto = Marca.Nombre + " - Reparación N° " + idReparacion;
            string cuerpo = txtMensaje.Text.Trim();
            if (cuerpo.Length == 0) cuerpo = "Adjuntamos el comprobante de su reparación.";
            string nombreArchivo = ComprobantePdf.NombreArchivo(idReparacion);

            enviando = true;
            btnEnviar.Enabled = false;
            btnCerrar.Enabled = false;
            try
            {
                byte[] pdf;
                try
                {
                    pdf = await Task.Run(() => ComprobantePdf.Generar(cab, det, trabajoPdf, garantiaPdf));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "No se pudo generar el comprobante PDF (" + ex.GetType().Name + ").");
                    return;
                }

                var resultados = new List<string>();
                bool historialOk = true;
                if (porCorreo)
                {
                    try
                    {
                        await CorreoComprobante.EnviarAsync(correo, asunto, cuerpo, nombreArchivo, pdf);
                        historialOk &= Guardar("CORREO", correo, "ENVIADO", "PDF aceptado por el servidor SMTP");
                        resultados.Add("Correo: PDF aceptado por el servidor SMTP.");
                    }
                    catch (InvalidOperationException ex)
                    {
                        historialOk &= Guardar("CORREO", correo, "ERROR", "Configuración SMTP o datos de correo inválidos");
                        resultados.Add("Correo: " + ex.Message);
                    }
                    catch (SmtpException ex)
                    {
                        string detalle = "Error SMTP (" + ex.StatusCode + "). Revisa el buzón, las credenciales y la conexión.";
                        historialOk &= Guardar("CORREO", correo, "ERROR", detalle);
                        resultados.Add("Correo: " + detalle);
                    }
                    catch (Exception)
                    {
                        historialOk &= Guardar("CORREO", correo, "ERROR", "Fallo de conexión o envío SMTP");
                        resultados.Add("Correo: no se pudo confirmar el envío.");
                    }
                }

                if (porWhatsApp)
                {
                    try
                    {
                        string id = await WhatsAppComprobante.EnviarAsync(telefono, nombreArchivo, pdf);
                        historialOk &= Guardar("WHATSAPP", telefono, "ENVIADO", "PDF aceptado por Meta. ID: " + id);
                        resultados.Add("WhatsApp: Meta aceptó el PDF para su envío. La entrega al cliente aún no está confirmada.");
                    }
                    catch (InvalidOperationException ex)
                    {
                        historialOk &= Guardar("WHATSAPP", telefono, "ERROR", ex.Message);
                        resultados.Add("WhatsApp: " + ex.Message);
                    }
                    catch (Exception)
                    {
                        historialOk &= Guardar("WHATSAPP", telefono, "ERROR", "Sin confirmación de Meta");
                        resultados.Add("WhatsApp: no se pudo confirmar el envío. Comprueba antes de reintentar.");
                    }
                }

                if (correoManual)
                {
                    try
                    {
                        Notificador.AbrirCorreo(correo, asunto, cuerpo, appDeCorreo);
                        historialOk &= Guardar("CORREO", correo, "ABIERTO", "Se abrió el correo con el mensaje listo");
                        resultados.Add("Correo: el aviso quedó listo para envío manual.");
                    }
                    catch (Exception ex)
                    {
                        historialOk &= Guardar("CORREO", correo, "ERROR", ex.Message);
                        resultados.Add("Correo: no se pudo abrir el aviso.");
                    }
                }

                if (porWhatsAppWeb)
                {
                    string ruta = null;
                    try
                    {
                        ruta = GuardarTicketLocal(pdf, nombreArchivo);
                        Notificador.AbrirWhatsApp(telefono, cuerpo, false);
                        using (Process.Start(new ProcessStartInfo("explorer.exe", "/select,\"" + ruta + "\"")
                        {
                            UseShellExecute = false
                        })) { }

                        historialOk &= Guardar("WHATSAPP", telefono, "ABIERTO", "PDF preparado para adjuntar en WhatsApp Web");
                        resultados.Add("WhatsApp Web: arrastra el PDF seleccionado al chat, revisa el mensaje y envíalo.");
                    }
                    catch (Exception)
                    {
                        historialOk &= Guardar("WHATSAPP", telefono, "ERROR", "No se pudo completar la preparación para WhatsApp Web");
                        resultados.Add(ruta == null
                            ? "WhatsApp Web: no se pudo guardar el ticket en Documentos."
                            : "WhatsApp Web: no se pudieron abrir ambas ventanas. El PDF quedó en:\n" + ruta);
                    }
                }

                if (!historialOk) resultados.Add("No se pudo guardar parte del historial en SQL Server.");
                CargarHistorial();
                MessageBox.Show(this, string.Join("\n\n", resultados), "Resultado del envío de PDF");
            }
            finally
            {
                enviando = false;
                btnCerrar.Enabled = true;
                btnEnviar.Enabled = true;
            }
        }

        private static string GuardarTicketLocal(byte[] pdf, string nombreArchivo)
        {
            string documentos = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (string.IsNullOrWhiteSpace(documentos))
                throw new IOException("No se encontró la carpeta Documentos.");

            string carpeta = Path.Combine(documentos, "CHANTA_Tickets");
            Directory.CreateDirectory(carpeta);
            string sufijo = DateTime.Now.ToString("yyyyMMdd-HHmmss-fffffff", CultureInfo.InvariantCulture);
            string ruta = Path.Combine(carpeta, Path.GetFileNameWithoutExtension(nombreArchivo) + "-" + sufijo + ".pdf");
            using (var archivo = new FileStream(ruta, FileMode.CreateNew, FileAccess.Write))
                archivo.Write(pdf, 0, pdf.Length);
            return ruta;
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
