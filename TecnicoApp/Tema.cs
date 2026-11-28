using System;
using System.Drawing;
using System.Windows.Forms;

namespace TecnicoApp
{
    // Diseno comun de todas las pantallas: encabezado con logo y nombre del negocio,
    // botones de colores, tablas con encabezado de color y fondo suave.
    public static class Tema
    {
        public const int AlturaEncabezado = 62;

        // Interruptor general: si es false, NINGUNA pantalla usa el diseno automatico
        // y se ven exactamente como las dibujaste en Visual Studio.
        public static bool Activo = true;

        public static int AlturaActual
        {
            get { return Activo ? AlturaEncabezado : 0; }
        }

        public static readonly string[] Nombres = new string[] { "Azul", "Verde", "Morado", "Naranja", "Rojo" };

        public static Color Encabezado = Color.FromArgb(20, 50, 92);
        public static Color Primario = Color.FromArgb(30, 111, 217);
        public static Color PrimarioClaro = Color.FromArgb(214, 229, 250);
        public static Color Acento = Color.FromArgb(245, 166, 35);
        public static Color Fondo = Color.FromArgb(243, 246, 251);

        // ---------- Paletas ----------

        public static void Paleta(string nombre, out Color encabezado, out Color primario, out Color claro, out Color acento)
        {
            switch (nombre)
            {
                case "Verde":
                    encabezado = Color.FromArgb(15, 76, 58);
                    primario = Color.FromArgb(30, 158, 106);
                    claro = Color.FromArgb(210, 240, 226);
                    acento = Color.FromArgb(242, 201, 76);
                    break;
                case "Morado":
                    encabezado = Color.FromArgb(59, 31, 107);
                    primario = Color.FromArgb(123, 79, 209);
                    claro = Color.FromArgb(230, 220, 250);
                    acento = Color.FromArgb(255, 138, 76);
                    break;
                case "Naranja":
                    encabezado = Color.FromArgb(122, 52, 16);
                    primario = Color.FromArgb(232, 116, 30);
                    claro = Color.FromArgb(252, 229, 207);
                    acento = Color.FromArgb(45, 156, 219);
                    break;
                case "Rojo":
                    encabezado = Color.FromArgb(107, 16, 32);
                    primario = Color.FromArgb(214, 51, 74);
                    claro = Color.FromArgb(250, 215, 220);
                    acento = Color.FromArgb(255, 200, 87);
                    break;
                default:
                    encabezado = Color.FromArgb(20, 50, 92);
                    primario = Color.FromArgb(30, 111, 217);
                    claro = Color.FromArgb(214, 229, 250);
                    acento = Color.FromArgb(245, 166, 35);
                    break;
            }
        }

        public static void Establecer(string nombre)
        {
            Color e, p, c, a;
            Paleta(nombre, out e, out p, out c, out a);
            Encabezado = e;
            Primario = p;
            PrimarioClaro = c;
            Acento = a;
        }

        // ---------- Aplicar el diseno a una pantalla ----------

        public static void Aplicar(Form f, string pantalla)
        {
            Logos.AplicarIcono(f);
            if (!Activo) return;

            f.SuspendLayout();
            f.BackColor = Fondo;
            f.Text = Marca.Nombre + " - " + pantalla;

            // El titulo viejo de cada pantalla se oculta: ahora el titulo va en el encabezado
            foreach (Control c in f.Controls.Find("lblTitulo", true))
                c.Visible = false;

            // Todo el contenido original pasa a un panel que queda debajo del encabezado
            Panel cont = new Panel();
            cont.BackColor = Fondo;
            cont.Location = new Point(0, 0);
            cont.Size = f.ClientSize;

            Control[] actuales = new Control[f.Controls.Count];
            f.Controls.CopyTo(actuales, 0);
            cont.Controls.AddRange(actuales);

            f.ClientSize = new Size(f.ClientSize.Width, f.ClientSize.Height + AlturaEncabezado);
            cont.Dock = DockStyle.Fill;

            f.Controls.Add(cont);
            f.Controls.Add(CrearEncabezado(f, pantalla));

            Estilizar(cont);
            f.ResumeLayout(true);
        }

        // Cambia el titulo del encabezado (por ejemplo "Repuestos de la reparacion N° 7")
        public static void EstablecerTitulo(Form f, string texto)
        {
            foreach (Control c in f.Controls.Find("lblPantallaTema", true))
                c.Text = texto;
        }

        private static Control CrearEncabezado(Form f, string pantalla)
        {
            Panel p = new Panel();
            p.Dock = DockStyle.Top;
            p.Height = AlturaEncabezado;
            p.BackColor = Encabezado;

            Panel franja = new Panel();
            franja.Dock = DockStyle.Bottom;
            franja.Height = 4;
            franja.BackColor = Acento;

            // Logo (imagen). Si no hay ninguna, se muestran las iniciales del nombre
            Control logo;
            Image imagenLogo = Logos.Obtener();
            if (imagenLogo != null)
            {
                PictureBox foto = new PictureBox();
                foto.Size = new Size(46, 46);
                foto.Location = new Point(12, 8);
                foto.SizeMode = PictureBoxSizeMode.Zoom;
                foto.BackColor = Color.Transparent;
                foto.Image = imagenLogo;
                logo = foto;
            }
            else
            {
                Label iniciales = new Label();
                iniciales.AutoSize = false;
                iniciales.Size = new Size(44, 44);
                iniciales.Location = new Point(14, 7);
                iniciales.BackColor = Acento;
                iniciales.ForeColor = Encabezado;
                iniciales.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
                iniciales.TextAlign = ContentAlignment.MiddleCenter;
                iniciales.Text = Marca.Iniciales;
                logo = iniciales;
            }

            // Si el nombre trae " - " (ejemplo: "CHANTA - CENTRO ESPECIALIZADO ..."), la primera parte
            // va grande y el resto va debajo, como subtitulo
            string principal = Marca.Nombre.Trim();
            string secundaria = Marca.Eslogan.Trim();
            int corte = principal.IndexOf(" - ");
            if (corte > 0)
            {
                string resto = principal.Substring(corte + 3).Trim();
                principal = principal.Substring(0, corte).Trim();
                secundaria = (secundaria == "") ? resto : resto + "  |  " + secundaria;
            }

            int ancho = f.ClientSize.Width >= 700 ? 380 : (f.ClientSize.Width >= 560 ? 240 : 160);
            int disponible = Math.Max(60, f.ClientSize.Width - 68 - ancho - 6);

            Label nombre = new Label();
            nombre.AutoSize = false;
            nombre.AutoEllipsis = true;
            nombre.Location = new Point(66, 4);
            nombre.Size = new Size(disponible, 30);
            nombre.ForeColor = Color.White;
            nombre.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            nombre.Text = principal.ToUpper();

            Label eslogan = new Label();
            eslogan.AutoSize = false;
            eslogan.AutoEllipsis = true;
            eslogan.Location = new Point(68, 34);
            eslogan.Size = new Size(disponible, 20);
            eslogan.ForeColor = Color.FromArgb(200, 215, 240);
            eslogan.Font = new Font("Segoe UI", 8.5F);
            eslogan.Text = secundaria;

            Label titulo = new Label();
            titulo.Name = "lblPantallaTema";
            titulo.Dock = DockStyle.Right;
            titulo.AutoSize = false;
            titulo.Width = ancho;
            titulo.TextAlign = ContentAlignment.MiddleRight;
            titulo.ForeColor = Color.White;
            titulo.Font = new Font("Segoe UI", ancho >= 240 ? 12F : 10F, FontStyle.Bold);
            titulo.Padding = new Padding(0, 0, 16, 4);
            titulo.Text = pantalla;

            p.Controls.Add(logo);
            p.Controls.Add(nombre);
            p.Controls.Add(eslogan);
            p.Controls.Add(titulo);
            p.Controls.Add(franja);
            return p;
        }

        // ---------- Estilo de controles ----------

        public static void Estilizar(Control padre)
        {
            foreach (Control c in padre.Controls)
            {
                Button b = c as Button;
                if (b != null) EstilizarBoton(b);

                DataGridView g = c as DataGridView;
                if (g != null) EstilizarGrid(g);

                TextBox t = c as TextBox;
                if (t != null) t.BorderStyle = BorderStyle.FixedSingle;

                if (c.HasChildren) Estilizar(c);
            }
        }

        private static Color ColorBoton(string nombre)
        {
            string n = nombre.ToLower();
            switch (n)
            {
                case "btnclientes": return Primario;
                case "btnnuevareparacion": return Color.FromArgb(46, 158, 91);
                case "btnreparaciones": return Color.FromArgb(240, 140, 40);
                case "btntecnicos": return Color.FromArgb(124, 77, 209);
                case "btndistritos": return Color.FromArgb(20, 160, 170);
                case "btnrepuestos": return Color.FromArgb(230, 90, 120);
                case "btnproveedores": return Color.FromArgb(88, 110, 150);
                case "btnreportes": return Color.FromArgb(79, 70, 229);
                case "btnusuarios": return Color.FromArgb(51, 65, 85);
                case "btnconfiguracion": return Color.FromArgb(180, 120, 20);
            }

            if (n.Contains("eliminar")) return Color.FromArgb(214, 69, 69);
            if (n.Contains("cerrar") || n.Contains("cancelar") || n.Contains("salir") || n.Contains("limpiar"))
                return Color.FromArgb(110, 120, 140);
            if (n.Contains("guardar") || n.Contains("ingresar") || n.Contains("enviar") || n.Contains("crear") || n.Contains("entregado"))
                return Color.FromArgb(46, 158, 91);
            if (n.Contains("enproceso")) return Color.FromArgb(240, 140, 40);
            if (n.Contains("rotar")) return Color.FromArgb(124, 77, 209);
            if (n.Contains("notificar")) return Color.FromArgb(37, 150, 90);
            if (n.Contains("comprobante") || n.Contains("repuestos")) return Color.FromArgb(20, 160, 170);
            return Primario;
        }

        private static Color Mezclar(Color c, Color con, double p)
        {
            return Color.FromArgb(
                (int)(c.R + (con.R - c.R) * p),
                (int)(c.G + (con.G - c.G) * p),
                (int)(c.B + (con.B - c.B) * p));
        }

        private static void EstilizarBoton(Button b)
        {
            Color color = ColorBoton(b.Name);
            Color apagado = Color.FromArgb(190, 196, 208);

            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Mezclar(color, Color.White, 0.18);
            b.FlatAppearance.MouseDownBackColor = Mezclar(color, Color.Black, 0.18);
            b.ForeColor = Color.White;
            b.Cursor = Cursors.Hand;

            float tamano = b.Font.Size >= 10.5F ? b.Font.Size : 9.5F;
            b.Font = new Font("Segoe UI", tamano, FontStyle.Bold);

            b.BackColor = b.Enabled ? color : apagado;
            b.EnabledChanged += delegate (object s, EventArgs e)
            {
                b.BackColor = b.Enabled ? color : apagado;
            };

            // Icono a la izquierda del texto (solo en los botones del menu)
            string icono = Iconos.PorBoton(b.Name);
            if (icono != null)
            {
                b.Image = Iconos.Crear(icono, Color.White, 24);
                b.ImageAlign = ContentAlignment.MiddleLeft;
                b.TextAlign = ContentAlignment.MiddleCenter;
                b.TextImageRelation = TextImageRelation.ImageBeforeText;
                b.Padding = new Padding(10, 0, 6, 0);
            }
        }

        private static void EstilizarGrid(DataGridView g)
        {
            g.EnableHeadersVisualStyles = false;
            g.BackgroundColor = Color.White;
            g.BorderStyle = BorderStyle.None;
            g.GridColor = Color.FromArgb(225, 230, 240);
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;

            g.ColumnHeadersDefaultCellStyle.BackColor = Primario;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Primario;
            g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = 36;

            g.RowTemplate.Height = 28;
            g.DefaultCellStyle.SelectionBackColor = PrimarioClaro;
            g.DefaultCellStyle.SelectionForeColor = Color.Black;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(246, 249, 253);
        }
    }
}
