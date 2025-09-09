using ClosedXML.Excel;
using SistemaGestionEscolar.Models.DTOs;
using System.Data;
using System.Drawing;

namespace SistemaGestionEscolar.Helpers
{
    public static class ReportHelper
    {
        public static byte[] ExportarAsistenciasAExcel(IEnumerable<ReporteAsistenciaDto> datos, string titulo = "Reporte de Asistencias")
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Asistencias");

            // Título
            worksheet.Cell(1, 1).Value = titulo;
            worksheet.Cell(1, 1).Style.Font.Bold = true;
            worksheet.Cell(1, 1).Style.Font.FontSize = 16;
            worksheet.Range(1, 1, 1, 12).Merge();

            // Fecha de generación
            worksheet.Cell(2, 1).Value = $"Generado el: {DateTime.Now:dd/MM/yyyy HH:mm}";
            worksheet.Range(2, 1, 2, 12).Merge();

            // Encabezados
            var encabezados = new[]
            {
                "Evento", "Fecha", "Tipo", "Lugar", "Padre", "DUI", "Alumno",
                "Carnet", "Nivel", "Sección", "Estado", "Observaciones"
            };

            for (int i = 0; i < encabezados.Length; i++)
            {
                var cell = worksheet.Cell(4, i + 1);
                cell.Value = encabezados[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            }

            // Datos
            int fila = 5;
            foreach (var item in datos)
            {
                worksheet.Cell(fila, 1).Value = item.EventoNombre;
                worksheet.Cell(fila, 2).Value = item.EventoFecha.ToString("dd/MM/yyyy");
                worksheet.Cell(fila, 3).Value = item.TipoEventoNombre;
                worksheet.Cell(fila, 4).Value = item.EventoLugar;
                worksheet.Cell(fila, 5).Value = item.PadreNombre;
                worksheet.Cell(fila, 6).Value = item.PadreDto;
                worksheet.Cell(fila, 7).Value = item.AlumnoNombre;
                worksheet.Cell(fila, 8).Value = item.AlumnoCarnet;
                worksheet.Cell(fila, 9).Value = item.NivelNombre;
                worksheet.Cell(fila, 10).Value = item.SeccionNombre;
                worksheet.Cell(fila, 11).Value = item.Estado;
                worksheet.Cell(fila, 12).Value = item.Observaciones;

                // Colorear según estado
                var estadoCell = worksheet.Cell(fila, 11);
                switch (item.Estado)
                {
                    case "Presente":
                        estadoCell.Style.Fill.BackgroundColor = XLColor.LightGreen;
                        break;
                    case "Ausente":
                        estadoCell.Style.Fill.BackgroundColor = XLColor.LightPink;
                        break;
                    case "Justificado":
                        estadoCell.Style.Fill.BackgroundColor = XLColor.LightYellow;
                        break;
                }

                fila++;
            }

            // Ajustar ancho de columnas
            worksheet.ColumnsUsed().AdjustToContents();

            // Convertir a bytes
            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public static string GenerarNombreArchivoReporte(string tipoReporte, DateTime? fechaInicio = null, DateTime? fechaFin = null)
        {
            var fechas = "";
            if (fechaInicio.HasValue && fechaFin.HasValue)
            {
                fechas = $"_{fechaInicio.Value:yyyyMMdd}-{fechaFin.Value:yyyyMMdd}";
            }
            else if (fechaInicio.HasValue)
            {
                fechas = $"_{fechaInicio.Value:yyyyMMdd}";
            }

            return $"{tipoReporte}{fechas}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
        }
    }
}
