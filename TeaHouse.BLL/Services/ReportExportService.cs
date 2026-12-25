using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using TeaHouse.Interfaces.DTO;
using PdfSharp.Drawing;
using PdfSharp.Pdf;

namespace TeaHouse.BLL.Services
{
    public class ReportExportService
    {
        public void ExportToExcel(RevenueReportDto report, string path)
        {
            var sb = new StringBuilder();
            sb.AppendLine($"Период;с {report.DateFrom:dd.MM.yyyy} по {report.DateTo:dd.MM.yyyy}");
            sb.AppendLine($"Всего заказов;{report.OrdersCount}");
            sb.AppendLine($"Общая выручка;{report.TotalRevenue:N2}");
            sb.AppendLine();

            sb.AppendLine("Дата;Сумма выручки;Стоимость заказа");
            foreach (var o in report.Orders)
                sb.AppendLine($"{o.CreatedAt:dd.MM.yyyy HH:mm};{o.Revenue:N2};{o.TotalCost:N2}");

            sb.AppendLine();
            sb.AppendLine("График;");
            sb.AppendLine("Период;Выручка");
            foreach (var p in report.ChartPoints)
                sb.AppendLine($"{p.Label};{p.Revenue:N2}");

            // UTF-8 with BOM для корректного открытия в Excel
            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        public void ExportToPdf(RevenueReportDto report, string path)
        {
            var doc = new PdfDocument();
            var page = doc.AddPage();
            using (var gfx = XGraphics.FromPdfPage(page))
            {
                var font = new XFont("Arial", 12, XFontStyle.Regular);
                var y = 40;
                gfx.DrawString("Отчёт по выручке за период", font, XBrushes.Black, 40, y); y += 25;
                gfx.DrawString($"Период: {report.DateFrom:dd.MM.yyyy} — {report.DateTo:dd.MM.yyyy}", font, XBrushes.Black, 40, y); y += 20;
                gfx.DrawString($"Всего заказов: {report.OrdersCount}", font, XBrushes.Black, 40, y); y += 20;
                gfx.DrawString($"Итоговая выручка: {report.TotalRevenue:N2} руб.", font, XBrushes.Black, 40, y); y += 30;
                gfx.DrawString("График (период; выручка):", font, XBrushes.Black, 40, y); y += 20;
                foreach (var p in report.ChartPoints)
                {
                    gfx.DrawString($"{p.Label}; {p.Revenue:N2}", font, XBrushes.Black, 40, y);
                    y += 18;
                }
            }
            doc.Save(path);
        }

        private static void WriteSimplePdf(string filePath, List<string> lines)
        {
            var content = new StringBuilder();
            content.AppendLine("BT");
            content.AppendLine("/F1 12 Tf");
            content.AppendLine("50 800 Td");
            int y = 0;
            foreach (var line in lines)
            {
                if (y > 0) content.AppendLine("0 -20 Td");
                content.AppendLine($"({EscapePdf(line)}) Tj");
                y++;
            }
            content.AppendLine("ET");

            string contentStr = content.ToString();
            var objects = new List<string>
            {
                "1 0 obj << /Type /Catalog /Pages 2 0 R >> endobj",
                "2 0 obj << /Type /Pages /Kids [3 0 R] /Count 1 >> endobj",
                "3 0 obj << /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Contents 4 0 R /Resources << /Font << /F1 5 0 R >> >> >> endobj",
                $"4 0 obj << /Length {Encoding.ASCII.GetByteCount(contentStr)} >> stream\n{contentStr}\nendstream endobj",
                "5 0 obj << /Type /Font /Subtype /Type1 /BaseFont /Helvetica >> endobj"
            };

            var sb = new StringBuilder();
            sb.Append("%PDF-1.4\n");
            var offsets = new List<int>();
            foreach (var obj in objects)
            {
                offsets.Add(Encoding.ASCII.GetByteCount(sb.ToString()));
                sb.Append(obj).Append("\n");
            }

            int xrefPos = Encoding.ASCII.GetByteCount(sb.ToString());
            sb.Append($"xref\n0 {objects.Count + 1}\n");
            sb.Append("0000000000 65535 f \n");
            foreach (var off in offsets)
                sb.Append($"{off:0000000000} 00000 n \n");

            sb.Append($"trailer << /Size {objects.Count + 1} /Root 1 0 R >>\nstartxref\n{xrefPos}\n%%EOF");

            File.WriteAllText(filePath, sb.ToString(), Encoding.ASCII);
        }

        private static string EscapePdf(string s) =>
            s.Replace("\\", "\\\\").Replace("(", "\\(").Replace(")", "\\)");
    }
}