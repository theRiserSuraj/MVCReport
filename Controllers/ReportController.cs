using Microsoft.AspNetCore.Mvc;
using MVCReportExample.Repositories;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;
using System.Data;

namespace MVCReportExample.Controllers
{
    public class ReportController : Controller
    {
        private readonly ElectionRepository _repo;

        public ReportController(ElectionRepository repo)
        {
            _repo = repo;
        }

        public IActionResult VidhansabhaReport(int? year, int? loksabhaId, int page = 1)
        {
            int pageSize = 20;

            if (page < 1)
                page = 1;

            var data = _repo.GetElectionReport(year, loksabhaId, page, pageSize);

            int totalRecords = 0;

            if (data != null && data.Count > 0)
                totalRecords = data[0].TotalRecords;

            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            if (page > totalPages && totalPages > 0)
                page = totalPages;

            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = totalRecords;

            ViewBag.Years = _repo.GetYears();
            ViewBag.Loksabhas = _repo.GetLoksabhas();

            ViewBag.SelectedYear = year;
            ViewBag.SelectedLoksabha = loksabhaId;
            ViewBag.Summary = _repo.GetSummary(year, loksabhaId);
            return View(data);
        }

        // ================= PDF EXPORT =================
        public IActionResult ExportPdf(int? year, int? loksabhaId)
        {
            var data = _repo.GetElectionReport(year, loksabhaId, 1, 100000);

            using MemoryStream ms = new MemoryStream();

            Document document = new Document(PageSize.A4.Rotate(), 40, 40, 70, 50);

            PdfWriter writer = PdfWriter.GetInstance(document, ms);

            writer.PageEvent = new PdfPageEventHelperCustom(); // keep existing

            document.Open();

            // ================= FONT =================
            string fontPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/fonts/NotoSansDevanagari-Regular.ttf"
            );

            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            Font titleFont = new Font(baseFont, 18, Font.BOLD);
            Font headerFont = new Font(baseFont, 11, Font.BOLD, BaseColor.WHITE);
            Font bodyFont = new Font(baseFont, 10, Font.NORMAL);
            Font smallFont = new Font(baseFont, 9, Font.ITALIC);

            // ================= HEADER (LOGO + TITLE) =================
            PdfPTable headerTable = new PdfPTable(2);
            headerTable.WidthPercentage = 100;
            headerTable.SetWidths(new float[] { 10, 90 });

            string logoPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/images/emslogo.png"
            );

            if (System.IO.File.Exists(logoPath))
            {
                Image logo = Image.GetInstance(logoPath);
                logo.ScaleAbsolute(50, 50);

                PdfPCell logoCell = new PdfPCell(logo)
                {
                    Border = 0,
                    VerticalAlignment = Element.ALIGN_MIDDLE
                };

                headerTable.AddCell(logoCell);
            }
            else
            {
                headerTable.AddCell(new PdfPCell() { Border = 0 });
            }

            PdfPCell titleCell = new PdfPCell(new Phrase("VidhanSabha Election Report", titleFont))
            {
                Border = 0,
                VerticalAlignment = Element.ALIGN_MIDDLE,
                HorizontalAlignment = Element.ALIGN_LEFT
            };

            headerTable.AddCell(titleCell);

            document.Add(headerTable);

            document.Add(new Paragraph("\n"));

            // ================= FILTER INFO =================
            Paragraph filter = new Paragraph(
                $"Year: {(year.HasValue ? year.ToString() : "All")}    |    Loksabha: {(loksabhaId.HasValue ? loksabhaId.ToString() : "All")}",
                smallFont
            );

            filter.Alignment = Element.ALIGN_LEFT;

            document.Add(filter);

            document.Add(new Paragraph("\n"));

            // ================= TABLE =================
            PdfPTable table = new PdfPTable(10);
            table.WidthPercentage = 100;

            table.SetWidths(new float[]
            {
        8, 20, 8, 10, 10, 10, 10, 10, 10, 8
            });

            BaseColor headerColor = new BaseColor(31, 78, 121);

            string[] headers =
            {
        "ID","Vidhansabha","Year","Congress",
        "BJP","Margin","VoteDiff %",
        "ValidVotes","Winner","Booths"
    };

            foreach (var h in headers)
            {
                PdfPCell cell = new PdfPCell(new Phrase(h, headerFont))
                {
                    BackgroundColor = headerColor,
                    HorizontalAlignment = Element.ALIGN_CENTER,
                    Padding = 6
                };

                table.AddCell(cell);
            }

            int i = 0;

            foreach (var item in data)
            {
                BaseColor bg = (i % 2 == 0) ? new BaseColor(245, 245, 245) : BaseColor.WHITE;

                table.AddCell(new PdfPCell(new Phrase(item.VidhansabhaID.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Vidhansabha, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Year.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Congreass.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.BJP.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Margin.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.PerVoteDifference.ToString("0.00") + " %", bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.ValidVotes.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Winner, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.TotalBooths.ToString(), bodyFont)) { BackgroundColor = bg });

                i++;
            }

            document.Add(table);

            document.Add(new Paragraph("\n"));

            // ================= DASHBOARD SUMMARY =================
            int totalCongress = data.Sum(x => x.Congreass);
            int totalBJP = data.Sum(x => x.BJP);
            int totalVotes = data.Sum(x => x.ValidVotes);

            Paragraph summaryTitle = new Paragraph("Dashboard Summary", titleFont);
            summaryTitle.Alignment = Element.ALIGN_LEFT;

            document.Add(summaryTitle);
            document.Add(new Paragraph("\n"));

            PdfPTable summaryTable = new PdfPTable(2);
            summaryTable.WidthPercentage = 40;

            summaryTable.AddCell("Total Congress Votes");
            summaryTable.AddCell(totalCongress.ToString());

            summaryTable.AddCell("Total BJP Votes");
            summaryTable.AddCell(totalBJP.ToString());

            summaryTable.AddCell("Total Valid Votes");
            summaryTable.AddCell(totalVotes.ToString());

            document.Add(summaryTable);

            document.Add(new Paragraph("\n"));

            // ================= FOOTER =================
            Paragraph footer = new Paragraph(
                "Generated on: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt"),
                smallFont
            );

            footer.Alignment = Element.ALIGN_RIGHT;

            document.Add(footer);

            document.Close();

            return File(ms.ToArray(), "application/pdf", "ElectionReport.pdf");
        }

        // ================= EXCEL EXPORT =================
        public IActionResult ExportExcel(int? year, int? loksabhaId)
        {
            var data = _repo.GetElectionReport(year, loksabhaId, 1, 100000);

            using XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Election Report");

            int row = 1;

            // ================= TITLE =================
            ws.Cell(row, 1).Value = "Election Analytics Report";
            ws.Range(row, 1, row, 10).Merge().Style
                .Font.SetBold().Font.SetFontSize(18)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            row++;

            // ================= FILTER INFO =================
            ws.Cell(row, 1).Value = $"Year: {(year.HasValue ? year.ToString() : "All")}";
            ws.Cell(row, 3).Value = $"Loksabha: {(loksabhaId.HasValue ? loksabhaId.ToString() : "All")}";
            row += 2;

            // ================= HEADER =================   
            string[] headers =
            {
        "ID","Vidhansabha","Year","Congress",
        "BJP","Margin","VoteDiff %",
        "ValidVotes","Winner","Booths"
    };

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(row, i + 1).Value = headers[i];
            }

            var headerRange = ws.Range(row, 1, row, 10);

            headerRange.Style.Fill.BackgroundColor = XLColor.DarkBlue;
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Font.Bold = true;
            headerRange.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

            row++;

            // ================= DATA =================
            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = item.VidhansabhaID;
                ws.Cell(row, 2).Value = item.Vidhansabha;
                ws.Cell(row, 3).Value = item.Year;
                ws.Cell(row, 4).Value = item.Congreass;
                ws.Cell(row, 5).Value = item.BJP;
                ws.Cell(row, 6).Value = item.Margin;
                ws.Cell(row, 7).Value = item.PerVoteDifference / 100; // Excel % format
                ws.Cell(row, 8).Value = item.ValidVotes;
                ws.Cell(row, 9).Value = item.Winner;
                ws.Cell(row, 10).Value = item.TotalBooths;

                row++;
            }

            int dataEndRow = row - 1;

            // ================= PERCENT FORMAT =================
            ws.Range(4, 7, dataEndRow, 7).Style.NumberFormat.Format = "0.00%";

            // ================= BORDERS =================
            ws.Range(3, 1, dataEndRow, 10).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(3, 1, dataEndRow, 10).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            // ================= AUTO WIDTH =================
            ws.Columns().AdjustToContents();

            // ================= FREEZE HEADER =================
            ws.SheetView.FreezeRows(3);

            // ================= SUMMARY DASHBOARD =================
            row += 2;

            ws.Cell(row, 1).Value = "Dashboard Summary";
            ws.Cell(row, 1).Style.Font.Bold = true;
            ws.Cell(row, 1).Style.Font.FontSize = 14;

            row++;

            int totalCongress = data.Sum(x => x.Congreass);
            int totalBJP = data.Sum(x => x.BJP);
            int totalVotes = data.Sum(x => x.ValidVotes);

            ws.Cell(row, 1).Value = "Total Congress Votes";
            ws.Cell(row, 2).Value = totalCongress;

            row++;
            ws.Cell(row, 1).Value = "Total BJP Votes";
            ws.Cell(row, 2).Value = totalBJP;

            row++;
            ws.Cell(row, 1).Value = "Total Valid Votes";
            ws.Cell(row, 2).Value = totalVotes;

            // ================= SAVE =================
            using MemoryStream stream = new MemoryStream();
            wb.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "ElectionReport.xlsx"
            );
        }
    }
}