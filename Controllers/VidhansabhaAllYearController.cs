using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using Microsoft.AspNetCore.Mvc;
using MVCReportExample.Models;
using MVCReportExample.Repositories;

namespace MVCReportExample.Controllers
{
    public class VidhansabhaAllYearController : Controller
    {
        private readonly VidhansabhaAllYearRepo _repo;

        public VidhansabhaAllYearController(VidhansabhaAllYearRepo repo)
        {
            _repo = repo;
        }

        // ================= MAIN REPORT =================
        public IActionResult Index(
            int? mappingYear,
            int? vidhansabhaId,
            int page = 1,
            string sortColumn = "BoothNumber",
            string sortDirection = "ASC")
        {
            int pageSize = 20;

            ViewBag.Years = _repo.GetMappingYears();
            ViewBag.Vidhansabhas = _repo.GetVidhansabhas();

            if (!mappingYear.HasValue || !vidhansabhaId.HasValue)
            {
                ViewBag.Error = "Please select Mapping Year and Vidhansabha";
                return View(new List<VidhansabhaAllYearModel>());
            }

            if (page < 1) page = 1;

            var data = _repo.GetReport(
                mappingYear.Value,
                vidhansabhaId.Value,
                page,
                pageSize,
                sortColumn,
                sortDirection
            );

            int totalRecords = data.Count > 0 ? data[0].TotalRecords : 0;
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            if (page > totalPages && totalPages > 0)
                page = totalPages;
            ViewBag.CurrentPage = page;
            ViewBag.TotalRecords = totalRecords;

            ViewBag.SortColumn = sortColumn;
            ViewBag.SortDirection = sortDirection;


            ViewBag.TotalPages = totalPages;
            ViewBag.SelectedYear = mappingYear;
            ViewBag.SelectedVidhansabha = vidhansabhaId;

            ViewBag.Summary = _repo.GetSummary(
                mappingYear.Value,
                vidhansabhaId.Value
            );

            return View(data);
        }

        // ================= PDF EXPORT =================
        public IActionResult ExportPdf(int mappingYear, int vidhansabhaId)
        {
            var data = _repo.GetReport(mappingYear, vidhansabhaId, 1, 100000);
            var summary = _repo.GetSummary(mappingYear, vidhansabhaId);

            using MemoryStream ms = new MemoryStream();

            Document doc = new Document(PageSize.A4.Rotate(), 40, 40, 60, 50);
            PdfWriter.GetInstance(doc, ms);

            doc.Open();

            Font titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 16);
            Font headerFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 10, BaseColor.WHITE);
            Font bodyFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);
            Font smallFont = FontFactory.GetFont(FontFactory.HELVETICA, 9);

            // ===== TITLE =====
            doc.Add(new Paragraph("Vidhansabha Booth Detailed Report", titleFont));
            doc.Add(new Paragraph($"Year: {mappingYear} | Vidhansabha: {vidhansabhaId}", smallFont));
            doc.Add(new Paragraph("\n"));

            // ===== TABLE =====
            PdfPTable table = new PdfPTable(8);
            table.WidthPercentage = 100;

            string[] headers =
            {
                "Year","Booth","Block","Voters",
                "Congress","BJP","Winner","VoteDiff %"
            };

            foreach (var h in headers)
            {
                table.AddCell(new PdfPCell(new Phrase(h, headerFont))
                {
                    BackgroundColor = new BaseColor(31, 78, 121),
                    HorizontalAlignment = Element.ALIGN_CENTER
                });
            }

            int i = 0;

            foreach (var item in data)
            {
                BaseColor bg = (i++ % 2 == 0) ? new BaseColor(245, 245, 245) : BaseColor.WHITE;

                table.AddCell(new PdfPCell(new Phrase(item.Year1.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.BoothNumber.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.BlockName, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.TotalVoters.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.APartyVotes.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.BPartyVotes.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Party_Winn, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.PerVoteDifference.ToString("0.00") + " %", bodyFont)) { BackgroundColor = bg });
            }

            doc.Add(table);

            // ===== SUMMARY =====
            doc.Add(new Paragraph("\nDashboard Summary\n", titleFont));

            PdfPTable summaryTable = new PdfPTable(2);
            summaryTable.WidthPercentage = 40;

            summaryTable.AddCell("Total Booths");
            summaryTable.AddCell(summary.TotalSeats.ToString());

            summaryTable.AddCell("Congress Wins");
            summaryTable.AddCell(summary.CongressWins.ToString());

            summaryTable.AddCell("BJP Wins");
            summaryTable.AddCell(summary.BJPWins.ToString());

            summaryTable.AddCell("Avg Vote Diff");
            summaryTable.AddCell(summary.AvgVoteDiff.ToString("0.00"));

            doc.Add(summaryTable);

            doc.Add(new Paragraph("\nGenerated on: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt"), smallFont));

            doc.Close();

            return File(ms.ToArray(), "application/pdf", "VidhansabhaReport.pdf");
        }

        // ================= EXCEL EXPORT =================
        public IActionResult ExportExcel(int mappingYear, int vidhansabhaId)
        {
            var data = _repo.GetReport(mappingYear, vidhansabhaId, 1, 100000);
            var summary = _repo.GetSummary(mappingYear, vidhansabhaId);

            using XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Booth Report");

            int row = 1;

            // ===== TITLE =====
            ws.Cell(row, 1).Value = "Vidhansabha Booth Analytics";
            ws.Range(row, 1, row, 8).Merge().Style
                .Font.SetBold().Font.SetFontSize(16)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            row++;

            ws.Cell(row, 1).Value = $"Year: {mappingYear}";
            ws.Cell(row, 3).Value = $"Vidhansabha: {vidhansabhaId}";

            row += 2;

            // ===== HEADERS =====
            string[] headers =
            {
                "Year","Booth","Block","Total Voters",
                "Congress","BJP","Winner","VoteDiff %"
            };

            for (int i = 0; i < headers.Length; i++)
                ws.Cell(row, i + 1).Value = headers[i];

            var headerRange = ws.Range(row, 1, row, 8);
            headerRange.Style.Fill.BackgroundColor = XLColor.DarkBlue;
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Font.Bold = true;

            row++;

            // ===== DATA =====
            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = item.Year1;
                ws.Cell(row, 2).Value = item.BoothNumber;
                ws.Cell(row, 3).Value = item.BlockName;
                ws.Cell(row, 4).Value = item.TotalVoters;
                ws.Cell(row, 5).Value = item.APartyVotes;
                ws.Cell(row, 6).Value = item.BPartyVotes;
                ws.Cell(row, 7).Value = item.Party_Winn;
                ws.Cell(row, 8).Value = item.PerVoteDifference / 100;

                row++;
            }

            int endRow = row - 1;

            ws.Range(4, 8, endRow, 8).Style.NumberFormat.Format = "0.00%";
            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(4);
            ws.Range(3, 1, endRow, 8).SetAutoFilter();

            // ===== SUMMARY =====
            row += 2;

            ws.Cell(row, 1).Value = "Dashboard Summary";
            ws.Cell(row, 1).Style.Font.Bold = true;

            row++;
            ws.Cell(row, 1).Value = "Total Booths";
            ws.Cell(row, 2).Value = summary.TotalSeats;

            row++;
            ws.Cell(row, 1).Value = "Congress Wins";
            ws.Cell(row, 2).Value = summary.CongressWins;

            row++;
            ws.Cell(row, 1).Value = "BJP Wins";
            ws.Cell(row, 2).Value = summary.BJPWins;

            row++;
            ws.Cell(row, 1).Value = "Avg Vote Diff";
            ws.Cell(row, 2).Value = summary.AvgVoteDiff;

            using MemoryStream stream = new MemoryStream();
            wb.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "BoothReport.xlsx"
            );
        }
    }
}