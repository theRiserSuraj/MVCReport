using Microsoft.AspNetCore.Mvc;
using MVCReportExample.Repositories;
using MVCReportExample.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;

namespace MVCReportExample.Controllers
{
    public class VoterDetailsController : Controller
    {
        private readonly VoterDetailsRepo _repo;

        public VoterDetailsController(VoterDetailsRepo repo)
        {
            _repo = repo;
        }

        // ================= MAIN REPORT =================
        public IActionResult Index(
            int? stateId,
            int? regionId,
            int? loksabhaId,
            int? vidhansabhaId,
            int? boothNumber,
            int? year,
            int page = 1,
            string sortColumn = "VoterName",
            string sortDirection = "ASC")
        {
            int pageSize = 20;

            if (page < 1) page = 1;

            // ✅ FIX: get tuple result
            var result = _repo.GetReport(
                stateId, regionId, loksabhaId,
                vidhansabhaId, boothNumber, year,
                page, pageSize, sortColumn, sortDirection
            );

            // ✅ FIX: extract values
            var data = result.Data;
            int totalRecords = result.TotalRecords;

            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            if (page > totalPages && totalPages > 0)
                page = totalPages;

            // ===== ViewBag =====
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;
            ViewBag.TotalRecords = totalRecords;

            ViewBag.SortColumn = sortColumn;
            ViewBag.SortDirection = sortDirection;

            ViewBag.SelectedState = stateId;
            ViewBag.SelectedRegion = regionId;
            ViewBag.SelectedLoksabha = loksabhaId;
            ViewBag.SelectedVidhansabha = vidhansabhaId;
            ViewBag.SelectedBooth = boothNumber;
            ViewBag.SelectedYear = year;

            ViewBag.Years = _repo.GetYears();
            ViewBag.Loksabhas = _repo.GetLoksabhas();

            return View(data); // ✅ pass only Data
        }

        // ================= PDF EXPORT =================
        public IActionResult ExportPdf(
            int? stateId,
            int? regionId,
            int? loksabhaId,
            int? vidhansabhaId,
            int? boothNumber,
            int? year,
            string sortColumn = "VoterName",
            string sortDirection = "ASC")
        {
            // ✅ FIX
            var result = _repo.GetReport(
                stateId, regionId, loksabhaId,
                vidhansabhaId, boothNumber, year,
                1, 100000, sortColumn, sortDirection
            );

            var data = result.Data;

            using MemoryStream ms = new MemoryStream();

            Document document = new Document(PageSize.A4.Rotate(), 40, 40, 70, 50);
            PdfWriter.GetInstance(document, ms);

            document.Open();

            Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);

            document.Add(new Paragraph("Voter Details Report", titleFont)
            {
                Alignment = Element.ALIGN_CENTER
            });

            document.Add(new Paragraph("\n"));

            PdfPTable table = new PdfPTable(8) { WidthPercentage = 100 };

            string[] headers = { "ID", "Voter Name", "Father", "Age", "Gender", "Booth", "Year", "Mobile" };

            foreach (var h in headers)
                table.AddCell(new Phrase(h, headerFont));

            // ✅ FIX: now foreach works
            foreach (var item in data)
            {
                table.AddCell(item.VoterId.ToString());
                table.AddCell(item.VoterName ?? "");
                table.AddCell(item.FatherName ?? "");
                table.AddCell(item.Age.ToString());
                table.AddCell(item.Gender ?? "");
                table.AddCell(item.BoothNumber.ToString());
                table.AddCell(item.Year.ToString());
                table.AddCell(item.Mobile ?? "");
            }

            document.Add(table);
            document.Close();

            return File(ms.ToArray(), "application/pdf", "VoterReport.pdf");
        }

        // ================= EXCEL EXPORT =================
        public IActionResult ExportExcel(
            int? stateId,
            int? regionId,
            int? loksabhaId,
            int? vidhansabhaId,
            int? boothNumber,
            int? year,
            string sortColumn = "VoterName",
            string sortDirection = "ASC")
        {
            // ✅ FIX
            var result = GetResult(stateId, regionId, loksabhaId, vidhansabhaId, boothNumber, year, sortColumn, sortDirection);

            var data = result.Data;

            using XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Voter Report");

            int row = 1;

            ws.Cell(row, 1).Value = "Voter Details Report";
            ws.Range(row, 1, row, 8).Merge();

            row += 2;

            string[] headers = { "ID", "Voter Name", "Father", "Age", "Gender", "Booth", "Year", "Mobile" };

            for (int i = 0; i < headers.Length; i++)
                ws.Cell(row, i + 1).Value = headers[i];

            row++;

            // ✅ FIX
            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = item.VoterId;
                ws.Cell(row, 2).Value = item.VoterName;
                ws.Cell(row, 3).Value = item.FatherName;
                ws.Cell(row, 4).Value = item.Age;
                ws.Cell(row, 5).Value = item.Gender;
                ws.Cell(row, 6).Value = item.BoothNumber;
                ws.Cell(row, 7).Value = item.Year;
                ws.Cell(row, 8).Value = item.Mobile;
                row++;
            }

            using MemoryStream stream = new MemoryStream();
            wb.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "VoterReport.xlsx"
            );
        }

        private (List<VoterDetailsModel> Data, int TotalRecords) GetResult(int? stateId, int? regionId, int? loksabhaId, int? vidhansabhaId, int? boothNumber, int? year, string sortColumn, string sortDirection)
        {
            return _repo.GetReport(
                            stateId, regionId, loksabhaId,
                            vidhansabhaId, boothNumber, year,
                            1, 100000, sortColumn, sortDirection
                        );
        }
    }
}