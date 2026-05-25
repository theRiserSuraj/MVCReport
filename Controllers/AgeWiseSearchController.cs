using Microsoft.AspNetCore.Mvc;
using MVCReportExample.Repositories;
using MVCReportExample.Models;
using iTextSharp.text;
using iTextSharp.text.pdf;
using ClosedXML.Excel;

namespace MVCReportExample.Controllers
{
    public class AgeWiseSearchController : Controller
    {
        private readonly AgeWiseRepo _repo;

        public AgeWiseSearchController(AgeWiseRepo repo)
        {
            _repo = repo;
        }

        // ================= MAIN REPORT =================
        public IActionResult AgeWiseReport(
            int vidhansabhaId,
            int year,
            int condition,
            int page = 1,
            string sortColumn = "BoothNumber",
            string sortDirection = "ASC")
        {
            int pageSize = 20;

            if (page < 1)
                page = 1;

            var data = _repo.GetAgeWiseVoters(
                vidhansabhaId,
                year,
                condition,
                page,
                pageSize,
                sortColumn,
                sortDirection);

            int totalRecords = data.Count > 0 ? data[0].TotalRecords : 0;
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);

            if (page > totalPages && totalPages > 0)
                page = totalPages;

            // Pagination
            ViewBag.TotalPages = totalPages;
            ViewBag.CurrentPage = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRecords = totalRecords;

            // Sorting
            ViewBag.SortColumn = sortColumn;
            ViewBag.SortDirection = sortDirection;
            ViewBag.ToggleDirection = sortDirection == "ASC" ? "DESC" : "ASC";

            // Filters
            ViewBag.SelectedCondition = condition;
            ViewBag.SelectedYear = year;
            ViewBag.SelectedVidhansabha = vidhansabhaId;

            // Condition dropdown
            ViewBag.Conditions = new List<(int, string)>
            {
                (1, "Below 20"),
                (2, "20-35"),
                (3, "36-50"),
                (4, "51-75"),
                (5, "Above 75")
            };

            // ================= DASHBOARD =================
            ViewBag.TotalVoters = data.Sum(x => x.TotalRecords);
            ViewBag.AvgAge = data.Count > 0 ? data.Average(x => x.Age) : 0;
            ViewBag.MaleCount = data.Count(x => x.Gender == "Male");
            ViewBag.FemaleCount = data.Count(x => x.Gender == "Female");

            return View(data);
        }

        // ================= PDF EXPORT =================
        public IActionResult ExportPdf(int vidhansabhaId, int year, int condition)
        {
            var data = _repo.GetAgeWiseVoters(
                vidhansabhaId, year, condition, 1, 100000, "BoothNumber", "ASC");

            using MemoryStream ms = new MemoryStream();

            Document document = new Document(PageSize.A4.Rotate(), 40, 40, 70, 50);

            PdfWriter writer = PdfWriter.GetInstance(document, ms);
            writer.PageEvent = new PdfPageEventHelperCustom();

            document.Open();

            // FONT
            string fontPath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "wwwroot/fonts/NotoSansDevanagari-Regular.ttf"
            );

            BaseFont baseFont = BaseFont.CreateFont(fontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);

            Font titleFont = new Font(baseFont, 18, Font.BOLD);
            Font headerFont = new Font(baseFont, 11, Font.BOLD, BaseColor.WHITE);
            Font bodyFont = new Font(baseFont, 10);
            Font smallFont = new Font(baseFont, 9, Font.ITALIC);

            // HEADER (LOGO)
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

            headerTable.AddCell(new PdfPCell(new Phrase("Age Wise Voter Report", titleFont))
            {
                Border = 0,
                VerticalAlignment = Element.ALIGN_MIDDLE
            });

            document.Add(headerTable);
            document.Add(new Paragraph("\n"));

            // FILTER
            document.Add(new Paragraph(
                $"Year: {year} | Condition: {condition}", smallFont));

            document.Add(new Paragraph("\n"));

            // TABLE
            PdfPTable table = new PdfPTable(11);
            table.WidthPercentage = 100;

            string[] headers =
            {
                "AC","Name","Booth","Anubhag","Nirwachan",
                "Voter Name","Relative","House","Age","Gender","Mobile"
            };

            foreach (var h in headers)
            {
                table.AddCell(new PdfPCell(new Phrase(h, headerFont))
                {
                    BackgroundColor = new BaseColor(31, 78, 121)
                });
            }

            int i = 0;
            foreach (var item in data)
            {
                BaseColor bg = (i % 2 == 0) ? new BaseColor(245, 245, 245) : BaseColor.WHITE;

                table.AddCell(new PdfPCell(new Phrase(item.VidhansabhaID.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Vidhansabha, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.BoothNumber.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Anubhag, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Nirwachan_No, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Voter_Name, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Relative_Name, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.House_No, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Age.ToString(), bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Gender, bodyFont)) { BackgroundColor = bg });
                table.AddCell(new PdfPCell(new Phrase(item.Mobile_No, bodyFont)) { BackgroundColor = bg });

                i++;
            }

            document.Add(table);

            // FOOTER
            document.Add(new Paragraph("\n"));
            document.Add(new Paragraph(
                "Generated on: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt"),
                smallFont));

            document.Close();

            return File(ms.ToArray(), "application/pdf", "AgeWiseReport.pdf");
        }

        // ================= EXCEL EXPORT =================
        public IActionResult ExportExcel(int vidhansabhaId, int year, int condition)
        {
            var data = _repo.GetAgeWiseVoters(
                vidhansabhaId, year, condition, 1, 100000, "BoothNumber", "ASC");

            using XLWorkbook wb = new XLWorkbook();
            var ws = wb.Worksheets.Add("AgeWise Report");

            int row = 1;

            // TITLE
            ws.Cell(row, 1).Value = "Age Wise Voter Report";
            ws.Range(row, 1, row, 11).Merge().Style
                .Font.SetBold().Font.SetFontSize(18)
                .Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
            row++;

            // FILTER
            ws.Cell(row, 1).Value = $"Year: {year}";
            ws.Cell(row, 3).Value = $"Condition: {condition}";
            row += 2;

            // HEADER
            string[] headers =
            {
                "AC","Name","Booth","Anubhag","Nirwachan",
                "Voter Name","Relative","House","Age","Gender","Mobile"
            };

            for (int i = 0; i < headers.Length; i++)
                ws.Cell(row, i + 1).Value = headers[i];

            ws.Range(row, 1, row, 11).Style
                .Fill.SetBackgroundColor(XLColor.DarkBlue)
                .Font.SetFontColor(XLColor.White)
                .Font.SetBold();

            row++;

            // DATA
            foreach (var item in data)
            {
                ws.Cell(row, 1).Value = item.VidhansabhaID;
                ws.Cell(row, 2).Value = item.Vidhansabha;
                ws.Cell(row, 3).Value = item.BoothNumber;
                ws.Cell(row, 4).Value = item.Anubhag;
                ws.Cell(row, 5).Value = item.Nirwachan_No;
                ws.Cell(row, 6).Value = item.Voter_Name;
                ws.Cell(row, 7).Value = item.Relative_Name;
                ws.Cell(row, 8).Value = item.House_No;
                ws.Cell(row, 9).Value = item.Age;
                ws.Cell(row, 10).Value = item.Gender;
                ws.Cell(row, 11).Value = item.Mobile_No;
                row++;
            }

            int dataEndRow = row - 1;

            ws.Range(3, 1, dataEndRow, 11).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
            ws.Range(3, 1, dataEndRow, 11).Style.Border.InsideBorder = XLBorderStyleValues.Thin;

            ws.Columns().AdjustToContents();
            ws.SheetView.FreezeRows(3);

            using MemoryStream stream = new MemoryStream();
            wb.SaveAs(stream);

            return File(
                stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "AgeWiseReport.xlsx");
        }
    }
}