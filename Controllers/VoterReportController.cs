using Microsoft.AspNetCore.Mvc;
using MVCReportExample.Repositories;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;

namespace MVCReportExample.Controllers
{
    public class VoterReportController : Controller
    {
        private readonly VoterRepository _repo;

        public VoterReportController(VoterRepository repo)
        {
            _repo = repo;
        }

        // ================= LIST =================
        public IActionResult Index(
            int lsid = 26,
            int vsid = 211,
            string year = "2020",
            int type = 1,
            int page = 1,
            string sortColumn = "BoothNumber",
            string sortDirection = "ASC")
        {
            int pageSize = 20;

            var data = _repo.GetDuplicateVoters(
                lsid, vsid, year, type, page, pageSize, sortColumn, sortDirection);

            ViewBag.CurrentPage = page;
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortDirection = sortDirection;

            ViewBag.LoksabhaID = lsid;
            ViewBag.VidhansabhaID = vsid;
            ViewBag.Year = year;
            ViewBag.Type = type;
            var totalRecords = data.FirstOrDefault()?.TotalRecords ?? 0;
            ViewBag.TotalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            return View(data);
        }

        // ================= PDF EXPORT (ADVANCED) =================
        public IActionResult ExportPdf(int lsid, int vsid, string year, int type)
        {
            var data = _repo.GetDuplicateVoters(lsid, vsid, year, type, 1, 100000, "BoothNumber", "ASC");

            using MemoryStream ms = new MemoryStream();

            Document document = new Document(PageSize.A4.Rotate(), 40, 40, 70, 50);
            PdfWriter writer = PdfWriter.GetInstance(document, ms);

            document.Open();

            // ✅ FONT SUPPORT (Hindi + English)
            string fontPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/fonts/NotoSansDevanagari-Regular.ttf"
            );

            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            Font titleFont = new Font(baseFont, 16, Font.BOLD);
            Font headerFont = new Font(baseFont, 10, Font.BOLD, BaseColor.WHITE);
            Font bodyFont = new Font(baseFont, 9);
            Font smallFont = new Font(baseFont, 8);

            // ================= HEADER =================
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

                headerTable.AddCell(new PdfPCell(logo) { Border = 0 });
            }
            else
            {
                headerTable.AddCell(new PdfPCell() { Border = 0 });
            }

            headerTable.AddCell(new PdfPCell(
                new Phrase("Duplicate Voters Report", titleFont))
            { Border = 0, VerticalAlignment = Element.ALIGN_MIDDLE });

            document.Add(headerTable);
            document.Add(new Paragraph("\n"));

            // ================= FILTER INFO =================
            document.Add(new Paragraph(
                $"Loksabha: {lsid} | Vidhansabha: {vsid} | Year: {year} | Type: {type}",
                smallFont));

            document.Add(new Paragraph("\n"));

            // ================= TABLE =================
            PdfPTable table = new PdfPTable(8);
            table.WidthPercentage = 100;

            string[] headers =
            {
                "Booth","Name","House","Relation",
                "Father Name","Age","Gender","Count"
            };

            BaseColor headerColor = new BaseColor(31, 78, 121);

            foreach (var h in headers)
            {
                table.AddCell(new PdfPCell(new Phrase(h, headerFont))
                {
                    BackgroundColor = headerColor,
                    HorizontalAlignment = Element.ALIGN_CENTER
                });
            }

            int i = 0;

            foreach (var item in data)
            {
                BaseColor bg = (i % 2 == 0) ? new BaseColor(245, 245, 245) : BaseColor.WHITE;

                table.AddCell(new PdfPCell(new Phrase(item.BoothNumber.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.VoterName, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.HouseNo, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Relation, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.FN_or_HName, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Age.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Gender, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Count.ToString(), bodyFont)) { BackgroundColor = bg });

                i++;
            }

            document.Add(table);

            // ================= SUMMARY =================
            int totalCount = data.Sum(x => x.Count);

            document.Add(new Paragraph("\n"));
            document.Add(new Paragraph("Summary", titleFont));

            PdfPTable summary = new PdfPTable(2);
            summary.WidthPercentage = 40;

            summary.AddCell("Total Duplicate Records");
            summary.AddCell(totalCount.ToString());

            document.Add(summary);

            document.Add(new Paragraph("\n"));
            document.Add(new Paragraph("Generated on: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt"), smallFont));

            document.Close();

            return File(ms.ToArray(), "application/pdf", "DuplicateVoters.pdf");
        }

        // ================= EXCEL EXPORT (ADVANCED) =================
        public IActionResult ExportExcel(int lsid, int vsid, string year, int type)
        {
            var data = _repo.GetDuplicateVoters(lsid, vsid, year, type, 1, 100000, "BoothNumber", "ASC");

            using XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("Duplicate Voters");

            int row = 1;

            // ✅ TITLE
            ws.Cell(row, 1).Value = "Duplicate Voters Report";
            ws.Range(row, 1, row, 8).Merge().Style
                .Font.SetBold().Font.SetFontSize(16)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

            row++;

            // ✅ FILTER INFO
            ws.Cell(row, 1).Value = $"Loksabha: {lsid}";
            ws.Cell(row, 3).Value = $"Vidhansabha: {vsid}";
            ws.Cell(row, 5).Value = $"Year: {year}";
            ws.Cell(row, 7).Value = $"Type: {type}";

            row += 2;

            // ✅ HEADER
            string[] headers =
            {
                "Booth","Name","House","Relation",
                "Father Name","Age","Gender","Count"
            };

            for (int i = 0; i < headers.Length; i++)
            {
                ws.Cell(row, i + 1).Value = headers[i];
            }

            var headerRange = ws.Range(row, 1, row, 8);
            headerRange.Style.Fill.BackgroundColor = XLColor.DarkBlue;
            headerRange.Style.Font.FontColor = XLColor.White;
            headerRange.Style.Font.Bold = true;

            row++;

            // ✅ DATA
            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = item.BoothNumber;
                ws.Cell(row, 2).Value = item.VoterName;
                ws.Cell(row, 3).Value = item.HouseNo;
                ws.Cell(row, 4).Value = item.Relation;
                ws.Cell(row, 5).Value = item.FN_or_HName;
                ws.Cell(row, 6).Value = item.Age;
                ws.Cell(row, 7).Value = item.Gender;
                ws.Cell(row, 8).Value = item.Count;
                row++;
            }

            int endRow = row - 1;

            // ✅ BORDERS + AUTO SIZE
            ws.Range(3, 1, endRow, 8).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Columns().AdjustToContents();

            // ✅ FREEZE HEADER
            ws.SheetView.FreezeRows(3);

            // ✅ SUMMARY
            row += 2;

            ws.Cell(row, 1).Value = "Summary";
            ws.Cell(row, 1).Style.Font.Bold = true;

            row++;

            int totalCount = data.Sum(x => x.Count);

            ws.Cell(row, 1).Value = "Total Duplicate Records";
            ws.Cell(row, 2).Value = totalCount;

            using MemoryStream stream = new MemoryStream();
            wb.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "DuplicateVoters.xlsx"
            );
        }
    }
}