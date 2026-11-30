using System;
using System.Data;
using System.IO;
using ClosedXML.Excel;

namespace TecnicoApp
{
    internal static class ReporteExcel
    {
        internal static void Guardar(string ruta, DataView filas, string titulo, DateTime fechaGeneracion,
            bool esMonto, Stream imagenGrafico)
        {
            using (var libro = new XLWorkbook())
            {
                var hoja = libro.Worksheets.Add("Reporte");
                var azul = XLColor.FromHtml("#17365D");
                var borde = XLColor.FromHtml("#CAD7E5");
                var encabezado = hoja.Range("A1:D2");
                hoja.Range("A1:D1").Merge().Value = "CHANTA - CENTRO ESPECIALIZADO EN RED TECNICA";
                hoja.Range("A2:D2").Merge().Value = titulo;
                encabezado.Style.Fill.BackgroundColor = azul;
                encabezado.Style.Font.FontColor = XLColor.White;
                encabezado.Style.Font.Bold = true;
                hoja.Cell("A1").Style.Font.FontSize = 14;
                hoja.Row(1).Height = 24;
                hoja.Row(2).Height = 21;

                hoja.Range("A3:B3").Merge().Value = "Fecha y hora de generación";
                hoja.Range("C3:D3").Merge().Value = fechaGeneracion;
                hoja.Cell("C3").Style.NumberFormat.Format = "dd/mm/yyyy hh:mm:ss";
                hoja.Cell("C3").Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;

                const int filaEncabezado = 5;
                hoja.Cell(filaEncabezado, 1).Value = "N°";
                hoja.Cell(filaEncabezado, 2).Value = "Detalle / Concepto";
                hoja.Cell(filaEncabezado, 3).Value = "Cantidad / Monto";
                hoja.Cell(filaEncabezado, 4).Value = "Porcentaje (%)";
                var titulos = hoja.Range(filaEncabezado, 1, filaEncabezado, 4);
                titulos.Style.Fill.BackgroundColor = azul;
                titulos.Style.Font.FontColor = XLColor.White;
                titulos.Style.Font.Bold = true;
                hoja.Row(filaEncabezado).Height = 21;

                decimal total = 0;
                int filaTotal = filaEncabezado + filas.Count + 1;
                for (int i = 0; i < filas.Count; i++)
                {
                    int filaExcel = filaEncabezado + i + 1;
                    decimal valor = Convert.ToDecimal(filas[i]["valor"]);
                    total += valor;
                    hoja.Cell(filaExcel, 1).Value = i + 1;
                    hoja.Cell(filaExcel, 2).Value = Convert.ToString(filas[i]["etiqueta"]);
                    hoja.Cell(filaExcel, 3).Value = valor;
                    if (i % 2 == 0)
                        hoja.Range(filaExcel, 1, filaExcel, 4).Style.Fill.BackgroundColor = XLColor.FromHtml("#EDF4FB");
                }

                for (int i = 0; i < filas.Count; i++)
                    hoja.Cell(filaEncabezado + i + 1, 4).Value =
                        total == 0 ? 0m : Convert.ToDecimal(filas[i]["valor"]) / total;

                hoja.Cell(filaTotal, 2).Value = "TOTAL GENERAL";
                hoja.Cell(filaTotal, 3).Value = total;
                hoja.Cell(filaTotal, 4).Value = 1;
                var totales = hoja.Range(filaTotal, 1, filaTotal, 4);
                totales.Style.Font.Bold = true;
                totales.Style.Fill.BackgroundColor = XLColor.FromHtml("#D7E8F8");

                hoja.Range(filaEncabezado + 1, 3, filaTotal, 3).Style.NumberFormat.Format = esMonto ? "#,##0.00" : "#,##0";
                hoja.Range(filaEncabezado + 1, 4, filaTotal, 4).Style.NumberFormat.Format = "0.0%";
                var tabla = hoja.Range(filaEncabezado, 1, filaTotal, 4);
                tabla.Style.Border.InsideBorder = XLBorderStyleValues.Thin;
                tabla.Style.Border.InsideBorderColor = borde;
                tabla.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                tabla.Style.Border.OutsideBorderColor = borde;

                hoja.Column(1).AdjustToContents(filaEncabezado, filaTotal, 7, 14);
                hoja.Column(2).AdjustToContents(filaEncabezado, filaTotal, 30, 60);
                hoja.Column(3).AdjustToContents(filaEncabezado, filaTotal, 22, 40);
                hoja.Column(4).AdjustToContents(filaEncabezado, filaTotal, 19, 30);
                hoja.Range(filaEncabezado + 1, 2, filaTotal, 2).Style.Alignment.WrapText = true;
                hoja.Rows(filaEncabezado + 1, filaTotal).AdjustToContents(2, 2);

                var grafico = hoja.AddPicture(imagenGrafico, "Gráfico del reporte");
                grafico.MoveTo(hoja.Cell("F5")).Scale(650d / grafico.OriginalWidth);
                libro.SaveAs(ruta);
            }
        }
    }
}
