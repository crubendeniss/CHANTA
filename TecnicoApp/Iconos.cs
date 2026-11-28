using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace TecnicoApp
{
    // Iconos dibujados por codigo (siempre nitidos y del mismo estilo), para los botones del menu
    public static class Iconos
    {
        // Nombre del icono que le toca a cada boton (null = sin icono)
        public static string PorBoton(string nombre)
        {
            switch (nombre)
            {
                case "btnClientes": return "clientes";
                case "btnNuevaReparacion": return "nueva";
                case "btnReparaciones": return "lista";
                case "btnTecnicos": return "engranaje";
                case "btnDistritos": return "mapa";
                case "btnRepuestos": return "caja";
                case "btnProveedores": return "camion";
                case "btnReportes": return "grafico";
                case "btnUsuarios": return "candado";
                case "btnConfiguracion": return "ajustes";
                case "btnCerrarSesion": return "salir";
                default: return null;
            }
        }

        public static Bitmap Crear(string nombre, Color color, int tamano)
        {
            Bitmap bmp = new Bitmap(tamano, tamano);
            using (Graphics g = Graphics.FromImage(bmp))
            using (Pen lapiz = new Pen(color, 2f))
            using (SolidBrush pincel = new SolidBrush(color))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.ScaleTransform(tamano / 24f, tamano / 24f);   // se dibuja en una cuadricula de 24 x 24
                lapiz.StartCap = LineCap.Round;
                lapiz.EndCap = LineCap.Round;
                lapiz.LineJoin = LineJoin.Round;
                Dibujar(g, nombre, lapiz, pincel);
            }
            return bmp;
        }

        private static void Dibujar(Graphics g, string nombre, Pen lapiz, SolidBrush pincel)
        {
            switch (nombre)
            {
                case "clientes":
                    g.DrawEllipse(lapiz, 8f, 3.5f, 8f, 8f);
                    g.DrawArc(lapiz, 4f, 14f, 16f, 14f, 180f, 180f);
                    break;

                case "nueva":
                    g.DrawEllipse(lapiz, 3f, 3f, 18f, 18f);
                    g.DrawLine(lapiz, 12f, 7.5f, 12f, 16.5f);
                    g.DrawLine(lapiz, 7.5f, 12f, 16.5f, 12f);
                    break;

                case "lista":
                    g.DrawRectangle(lapiz, 5f, 3f, 14f, 18f);
                    g.DrawLine(lapiz, 8.5f, 9f, 15.5f, 9f);
                    g.DrawLine(lapiz, 8.5f, 13f, 15.5f, 13f);
                    g.DrawLine(lapiz, 8.5f, 17f, 12.5f, 17f);
                    break;

                case "engranaje":
                    g.DrawEllipse(lapiz, 6.5f, 6.5f, 11f, 11f);
                    g.FillEllipse(pincel, 10.5f, 10.5f, 3f, 3f);
                    for (int i = 0; i < 8; i++)
                    {
                        double ang = i * Math.PI / 4.0;
                        float x1 = 12f + 5.5f * (float)Math.Cos(ang);
                        float y1 = 12f + 5.5f * (float)Math.Sin(ang);
                        float x2 = 12f + 9.5f * (float)Math.Cos(ang);
                        float y2 = 12f + 9.5f * (float)Math.Sin(ang);
                        g.DrawLine(lapiz, x1, y1, x2, y2);
                    }
                    break;

                case "mapa":
                    g.DrawEllipse(lapiz, 6f, 3f, 12f, 12f);
                    g.DrawLine(lapiz, 7.2f, 13.6f, 12f, 21f);
                    g.DrawLine(lapiz, 16.8f, 13.6f, 12f, 21f);
                    g.FillEllipse(pincel, 10f, 7f, 4f, 4f);
                    break;

                case "caja":
                    g.DrawRectangle(lapiz, 4f, 9f, 16f, 11f);
                    g.DrawRectangle(lapiz, 3f, 5f, 18f, 4f);
                    g.DrawLine(lapiz, 10f, 13.5f, 14f, 13.5f);
                    break;

                case "camion":
                    g.DrawRectangle(lapiz, 2f, 7f, 12f, 9f);
                    g.DrawPolygon(lapiz, new PointF[]
                    {
                        new PointF(14f, 10f), new PointF(18.5f, 10f), new PointF(22f, 13f),
                        new PointF(22f, 16f), new PointF(14f, 16f)
                    });
                    g.FillEllipse(pincel, 5f, 15.5f, 4.5f, 4.5f);
                    g.FillEllipse(pincel, 16f, 15.5f, 4.5f, 4.5f);
                    break;

                case "grafico":
                    g.DrawLine(lapiz, 3f, 21f, 21f, 21f);
                    g.FillRectangle(pincel, 5f, 12f, 3.5f, 9f);
                    g.FillRectangle(pincel, 10.25f, 7f, 3.5f, 14f);
                    g.FillRectangle(pincel, 15.5f, 3f, 3.5f, 18f);
                    break;

                case "candado":
                    g.DrawRectangle(lapiz, 6f, 11f, 12f, 10f);
                    g.DrawArc(lapiz, 8f, 3f, 8f, 10f, 180f, 180f);
                    g.DrawLine(lapiz, 8f, 8f, 8f, 11f);
                    g.DrawLine(lapiz, 16f, 8f, 16f, 11f);
                    g.FillEllipse(pincel, 11f, 15f, 2f, 2f);
                    break;

                case "ajustes":
                    g.DrawLine(lapiz, 4f, 6f, 20f, 6f);
                    g.DrawLine(lapiz, 4f, 12f, 20f, 12f);
                    g.DrawLine(lapiz, 4f, 18f, 20f, 18f);
                    g.FillEllipse(pincel, 7f, 3.5f, 5f, 5f);
                    g.FillEllipse(pincel, 14f, 9.5f, 5f, 5f);
                    g.FillEllipse(pincel, 6f, 15.5f, 5f, 5f);
                    break;

                case "salir":
                    g.DrawLines(lapiz, new PointF[]
                    {
                        new PointF(10f, 4f), new PointF(5f, 4f), new PointF(5f, 20f), new PointF(10f, 20f)
                    });
                    g.DrawLine(lapiz, 9f, 12f, 20f, 12f);
                    g.DrawLines(lapiz, new PointF[]
                    {
                        new PointF(16f, 8f), new PointF(20f, 12f), new PointF(16f, 16f)
                    });
                    break;

                default:
                    g.DrawEllipse(lapiz, 4f, 4f, 16f, 16f);
                    break;
            }
        }
    }
}
