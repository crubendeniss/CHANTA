using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace TecnicoApp
{
    // Logo e icono del programa. El logo por defecto viene dentro del programa;
    // se puede cambiar desde Configuracion y se guarda en tu usuario de Windows.
    public static class Logos
    {
        private static Icon icono;
        private static bool iconoCargado = false;

        public static string RutaPersonal
        {
            get
            {
                string carpeta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "TecnicoApp");
                return Path.Combine(carpeta, "logo.png");
            }
        }

        public static bool TienePersonalizado
        {
            get { return File.Exists(RutaPersonal); }
        }

        // Busca un archivo incrustado en el programa por su terminacion (logo.png, icono.ico)
        private static Stream Recurso(string terminacion)
        {
            Assembly ensamblado = Assembly.GetExecutingAssembly();
            foreach (string nombre in ensamblado.GetManifestResourceNames())
            {
                if (nombre.EndsWith(terminacion, StringComparison.OrdinalIgnoreCase))
                    return ensamblado.GetManifestResourceStream(nombre);
            }
            return null;
        }

        // Copia independiente de la imagen (no deja el archivo bloqueado)
        private static Image DeBytes(byte[] datos)
        {
            using (MemoryStream ms = new MemoryStream(datos))
            using (Image img = Image.FromStream(ms))
            {
                return new Bitmap(img);
            }
        }

        // Logo personalizado o el logo por defecto. Puede devolver null si no hay ninguno.
        public static Image Obtener()
        {
            try
            {
                if (File.Exists(RutaPersonal)) return DeBytes(File.ReadAllBytes(RutaPersonal));
            }
            catch
            {
                // si el archivo personalizado falla, se usa el de fabrica
            }

            try
            {
                using (Stream s = Recurso("logo.png"))
                {
                    if (s == null) return null;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        s.CopyTo(ms);
                        return DeBytes(ms.ToArray());
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        // Elige una imagen (png, jpg, bmp) como logo; se guarda como png
        public static void Elegir(string archivoOrigen)
        {
            byte[] datos = File.ReadAllBytes(archivoOrigen);
            using (Image img = DeBytes(datos))
            {
                Directory.CreateDirectory(Path.GetDirectoryName(RutaPersonal));
                img.Save(RutaPersonal, ImageFormat.Png);
            }
        }

        public static void Restablecer()
        {
            if (File.Exists(RutaPersonal)) File.Delete(RutaPersonal);
        }

        // Pone el icono del programa en la ventana
        public static void AplicarIcono(Form f)
        {
            try
            {
                if (!iconoCargado)
                {
                    iconoCargado = true;
                    using (Stream s = Recurso("icono.ico"))
                    {
                        if (s != null) icono = new Icon(s);
                    }
                }
                if (icono != null) f.Icon = icono;
            }
            catch
            {
                // sin icono, la ventana usa el predeterminado
            }
        }
    }
}
