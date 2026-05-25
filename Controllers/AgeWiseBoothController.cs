using Microsoft.AspNetCore.Mvc;
using MVCReportExample.Repositories;
using MVCReportExample.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;

namespace MVCReportExample.Controllers
{
    public class AgeWiseBoothController : Controller
    {
        private readonly AgeGroupCountIndividualBooth _repo;

        public AgeWiseBoothController(AgeGroupCountIndividualBooth repo)
        {
            _repo = repo;
        }

        // ================= MAIN REPORT =================
        public IActionResult BoothAgeReport(int vidhansabhaId, int boothNumber)
        {
            var data = _repo.GetAgeGroupCount(vidhansabhaId, boothNumber);

            ViewBag.Vidhansabha = vidhansabhaId;
            ViewBag.Booth = boothNumber;

            ViewBag.Total =
                data.Under20 + data.Age21To35 + data.Age36To50 +
                data.Age51To65 + data.Age66To80 + data.Above80;

            return View(data);
        }

        // ================= PDF EXPORT =================
        public IActionResult ExportPdf(int vidhansabhaId, int boothNumber)
        {
            var data = _repo.GetAgeGroupCount(vidhansabhaId, boothNumber);

            using MemoryStream ms = new MemoryStream();

            Document document = new Document(PageSize.A4, 40, 40, 70, 50);
            PdfWriter.GetInstance(document, ms);

            document.Open();

            // FONT
            string fontPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/fonts/NotoSansDevanagari-Regular.ttf"
            );

            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            Font titleFont = new Font(baseFont, 16, Font.BOLD);
            Font headerFont = new Font(baseFont, 11, Font.BOLD, BaseColor.WHITE);
            Font bodyFont = new Font(baseFont, 10);
            Font smallFont = new Font(baseFont, 9, Font.ITALIC);

            // HEADER
            document.Add(new Paragraph("Booth Age Distribution Report", titleFont));
            document.Add(new Paragraph("\n"));

            document.Add(new Paragraph(
                $"Vidhansabha: {vidhansabhaId} | Booth: {boothNumber}",
                smallFont));

            document.Add(new Paragraph("\n"));

            PdfPTable table = new PdfPTable(2);
            table.WidthPercentage = 60;

            BaseColor headerColor = new BaseColor(31, 78, 121);

            table.AddCell(new PdfPCell(new Phrase("Age Group", headerFont)) { BackgroundColor = headerColor });
            table.AddCell(new PdfPCell(new Phrase("Count", headerFont)) { BackgroundColor = headerColor });

            void AddRow(string label, int value)
            {
                table.AddCell(new Phrase(label, bodyFont));
                table.AddCell(new Phrase(value.ToString(), bodyFont));
            }

            AddRow("Under 20", data.Under20);
            AddRow("21-35", data.Age21To35);
            AddRow("36-50", data.Age36To50);
            AddRow("51-65", data.Age51To65);
            AddRow("66-80", data.Age66To80);
            AddRow("Above 80", data.Above80);

            document.Add(table);

            int total =
                data.Under20 + data.Age21To35 + data.Age36To50 +
                data.Age51To65 + data.Age66To80 + data.Above80;

            document.Add(new Paragraph("\nTotal Voters: " + total, titleFont));

            document.Close();

            return File(ms.ToArray(), "application/pdf", "BoothAgeReport.pdf");
        }

        // ================= EXCEL EXPORT =================
        public IActionResult ExportExcel(int vidhansabhaId, int boothNumber)
        {
            var data = _repo.GetAgeGroupCount(vidhansabhaId, boothNumber);

            using XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Booth Age Report");

            int row = 1;

            ws.Cell(row, 1).Value = "Booth Age Distribution Report";
            ws.Range(row, 1, row, 2).Merge();

            row++;

            ws.Cell(row, 1).Value = $"Vidhansabha: {vidhansabhaId}";
            ws.Cell(row, 2).Value = $"Booth: {boothNumber}";
            row += 2;

            ws.Cell(row, 1).Value = "Age Group";
            ws.Cell(row, 2).Value = "Count";
            row++;

            void AddRow(string label, int value)
            {
                ws.Cell(row, 1).Value = label;
                ws.Cell(row, 2).Value = value;
                row++;
            }

            AddRow("Under 20", data.Under20);
            AddRow("21-35", data.Age21To35);
            AddRow("36-50", data.Age36To50);
            AddRow("51-65", data.Age51To65);
            AddRow("66-80", data.Age66To80);
            AddRow("Above 80", data.Above80);

            int total =
                data.Under20 + data.Age21To35 + data.Age36To50 +
                data.Age51To65 + data.Age66To80 + data.Above80;

            row++;
            ws.Cell(row, 1).Value = "Total Voters";
            ws.Cell(row, 2).Value = total;

            ws.Columns().AdjustToContents();

            using MemoryStream stream = new MemoryStream();
            wb.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "BoothAgeReport.xlsx"
            );
        }
    }
}