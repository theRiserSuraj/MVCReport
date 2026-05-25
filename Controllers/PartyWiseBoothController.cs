using Microsoft.AspNetCore.Mvc;
using MVCReportExample.Repositories;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;

namespace MVCReportExample.Controllers
{
    public class PartyWiseBoothController : Controller
    {
        private readonly PartyWiseBoothRepository _repo;

        public PartyWiseBoothController(PartyWiseBoothRepository repo)
        {
            _repo = repo;
        }

        // ================= MAIN REPORT =================
        public IActionResult Index(
            int? loksabhaId,
            int? vidhansabhaId,
            int? stateId,
            int? regionId,
            int? year,
            int page = 1)
        {
            int pageSize = 20;

            if (page < 1)
                page = 1;

            var data = _repo.GetReport(
                loksabhaId,
                vidhansabhaId,
                stateId,
                regionId,
                year,
                page,
                pageSize
            );

            int totalRecords = data.Count > 0 ? data[0].TotalRecords : 0;

            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            if (page > totalPages && totalPages > 0)
                page = totalPages;

            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = totalRecords;

            // Filters
            ViewBag.SelectedYear = year;
            ViewBag.SelectedLoksabha = loksabhaId;
            ViewBag.SelectedVidhansabha = vidhansabhaId;
            ViewBag.SelectedState = stateId;
            ViewBag.SelectedRegion = regionId;

            return View(data);
        }

        // ================= PDF EXPORT =================
        public IActionResult ExportPdf(
            int? loksabhaId,
            int? vidhansabhaId,
            int? stateId,
            int? regionId,
            int? year)
        {
            var data = _repo.GetReport(
                loksabhaId,
                vidhansabhaId,
                stateId,
                regionId,
                year,
                1,
                100000
            );

            using MemoryStream ms = new MemoryStream();

            Document document = new Document(PageSize.A4, 40, 40, 60, 50);
            PdfWriter.GetInstance(document, ms);

            document.Open();

            Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 11, BaseColor.WHITE);
            Font bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            // Title
            document.Add(new Paragraph("Party Wise Booth Status Report", titleFont));
            document.Add(new Paragraph(
                $"Year: {(year.HasValue ? year.ToString() : "All")} | Loksabha: {(loksabhaId.HasValue ? loksabhaId.ToString() : "All")}"
            ));
            document.Add(new Paragraph("\n"));

            // Table
            PdfPTable table = new PdfPTable(4);
            table.WidthPercentage = 100;

            BaseColor headerColor = new BaseColor(31, 78, 121);

            string[] headers = { "Year", "Total Booths", "Congress", "BJP" };

            foreach (var h in headers)
            {
                table.AddCell(new PdfPCell(new Phrase(h, headerFont))
                {
                    BackgroundColor = headerColor
                });
            }

            foreach (var item in data)
            {
                table.AddCell(new Phrase(item.Year.ToString(), bodyFont));
                table.AddCell(new Phrase(item.TotalBooths.ToString(), bodyFont));
                table.AddCell(new Phrase(item.Congress.ToString(), bodyFont));
                table.AddCell(new Phrase(item.BJP.ToString(), bodyFont));
            }

            document.Add(table);

            document.Add(new Paragraph("\n"));

            document.Add(new Paragraph(
                "Total Congress: " + data.Sum(x => x.Congress), titleFont));
            document.Add(new Paragraph(
                "Total BJP: " + data.Sum(x => x.BJP), titleFont));

            document.Close();

            return File(ms.ToArray(), "application/pdf", "PartyWiseBoothReport.pdf");
        }

        // ================= EXCEL EXPORT =================
        public IActionResult ExportExcel(
            int? loksabhaId,
            int? vidhansabhaId,
            int? stateId,
            int? regionId,
            int? year)
        {
            var data = _repo.GetReport(
                loksabhaId,
                vidhansabhaId,
                stateId,
                regionId,
                year,
                1,
                100000
            );

            using XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Party Booth Status");

            int row = 1;

            // Title
            ws.Cell(row, 1).Value = "Party Wise Booth Status Report";
            ws.Range(row, 1, row, 4).Merge().Style
                .Font.SetBold().Font.SetFontSize(16)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            row++;

            // Filters
            ws.Cell(row, 1).Value = $"Year: {(year.HasValue ? year.ToString() : "All")}";
            ws.Cell(row, 2).Value = $"Loksabha: {(loksabhaId.HasValue ? loksabhaId.ToString() : "All")}";
            row += 2;

            // Header
            ws.Cell(row, 1).Value = "Year";
            ws.Cell(row, 2).Value = "Total Booths";
            ws.Cell(row, 3).Value = "Congress";
            ws.Cell(row, 4).Value = "BJP";

            var header = ws.Range(row, 1, row, 4);
            header.Style.Fill.BackgroundColor = XLColor.DarkBlue;
            header.Style.Font.FontColor = XLColor.White;
            header.Style.Font.Bold = true;

            row++;

            // Data
            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = item.Year;
                ws.Cell(row, 2).Value = item.TotalBooths;
                ws.Cell(row, 3).Value = item.Congress;
                ws.Cell(row, 4).Value = item.BJP;
                row++;
            }

            row++;

            ws.Cell(row, 2).Value = "Total";
            ws.Cell(row, 3).Value = data.Sum(x => x.Congress);
            ws.Cell(row, 4).Value = data.Sum(x => x.BJP);

            ws.Columns().AdjustToContents();

            using MemoryStream stream = new MemoryStream();
            wb.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "PartyWiseBooth.xlsx"
            );
        }
    }
}