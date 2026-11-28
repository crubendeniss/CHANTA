using System;
using System.Windows.Forms;

namespace TecnicoApp
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Login -> menu principal. Si cierra sesion, vuelve al login.
            while (true)
            {
                Marca.Cargar();                    // nombre, eslogan y tema guardados
                Tema.Establecer(Marca.TemaActual);

                using (FrmLogin login = new FrmLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK) break;
                }

                bool cerroSesion;
                using (FrmPrincipal principal = new FrmPrincipal())
                {
                    principal.ShowDialog();
                    cerroSesion = principal.CerroSesion;
                }
                if (!cerroSesion) break;
            }
        }
    }
}
