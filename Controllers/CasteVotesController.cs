using Microsoft.AspNetCore.Mvc;
using MVCReportExample.Repositories;
using MVCReportExample.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;

namespace MVCReportExample.Controllers
{
    public class CasteVotesController : Controller
    {
        private readonly CasteVotesRepo _repo;

        public CasteVotesController(CasteVotesRepo repo)
        {
            _repo = repo;
        }

        // ================= MAIN REPORT =================
        public IActionResult Index(int? vidhansabhaId, int? year, int page = 1)
        {
            int pageSize = 20;

            if (page < 1)
                page = 1;

            var data = _repo.GetCasteVotes(vidhansabhaId, year, page, pageSize);

            int totalRecords = data.Count; // if SP doesn’t return count

            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;

            ViewBag.SelectedYear = year;
            ViewBag.SelectedVidhansabha = vidhansabhaId;

            ViewBag.Years = _repo.GetYears();
            ViewBag.Vidhansabhas = _repo.GetVidhansabhas();

            ViewBag.TotalVotes = data.Sum(x => x.TotalVotes);

            return View(data);
        }

        // ================= PDF =================
        public IActionResult ExportPdf(int vidhansabhaId, int year)
        {
            var data = _repo.GetCasteVotes(vidhansabhaId, year);

            using MemoryStream ms = new MemoryStream();

            Document doc = new Document(PageSize.A4, 40, 40, 60, 50);
            PdfWriter.GetInstance(doc, ms);

            doc.Open();

            Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, BaseColor.WHITE);
            Font bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            doc.Add(new Paragraph("Caste Votes Report", titleFont));
            doc.Add(new Paragraph($"Vidhansabha: {vidhansabhaId} | Year: {year}"));
            doc.Add(new Paragraph("\n"));

            PdfPTable table = new PdfPTable(3);
            table.WidthPercentage = 100;

            BaseColor headerColor = new BaseColor(31, 78, 121);

            string[] headers = { "Caste", "Percentage", "Total Votes" };

            foreach (var h in headers)
            {
                table.AddCell(new PdfPCell(new Phrase(h, headerFont))
                {
                    BackgroundColor = headerColor
                });
            }

            foreach (var item in data)
            {
                table.AddCell(new Phrase(item.Caste, bodyFont));
                table.AddCell(new Phrase(item.CastePercentage + " %", bodyFont));
                table.AddCell(new Phrase(item.TotalVotes.ToString(), bodyFont));
            }

            doc.Add(table);

            doc.Add(new Paragraph("\n"));

            doc.Add(new Paragraph("Total Votes: " + data.Sum(x => x.TotalVotes), titleFont));

            doc.Close();

            return File(ms.ToArray(), "application/pdf", "CasteVotesReport.pdf");
        }

        // ================= EXCEL =================
        public IActionResult ExportExcel(int vidhansabhaId, int year)
        {
            var data = _repo.GetCasteVotes(vidhansabhaId, year);

            using XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Caste Votes");

            int row = 1;

            ws.Cell(row, 1).Value = "Caste Votes Report";
            ws.Range(row, 1, row, 3).Merge().Style
                .Font.SetBold().Font.SetFontSize(16)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            row++;

            ws.Cell(row, 1).Value = $"Vidhansabha: {vidhansabhaId}";
            ws.Cell(row, 2).Value = $"Year: {year}";
            row += 2;

            ws.Cell(row, 1).Value = "Caste";
            ws.Cell(row, 2).Value = "Percentage";
            ws.Cell(row, 3).Value = "Total Votes";

            var header = ws.Range(row, 1, row, 3);
            header.Style.Fill.BackgroundColor = XLColor.DarkBlue;
            header.Style.Font.FontColor = XLColor.White;
            header.Style.Font.Bold = true;

            row++;

            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = item.Caste;
                ws.Cell(row, 2).Value = item.CastePercentage;
                ws.Cell(row, 3).Value = item.TotalVotes;
                row++;
            }

            row++;

            ws.Cell(row, 2).Value = "Total";
            ws.Cell(row, 3).Value = data.Sum(x => x.TotalVotes);

            ws.Columns().AdjustToContents();

            using MemoryStream stream = new MemoryStream();
            wb.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "CasteVotes.xlsx"
            );
        }
    }
}