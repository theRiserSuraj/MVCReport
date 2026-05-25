using iTextSharp.text;
using iTextSharp.text.pdf;

public class PdfPageEventHelperCustom : PdfPageEventHelper
{
    public override void OnEndPage(PdfWriter writer, Document document)
    {
        PdfPTable footer = new PdfPTable(2);
        footer.TotalWidth = document.PageSize.Width - 80;

        PdfPCell left = new PdfPCell(new Phrase("Generated on: " + DateTime.Now.ToString("dd-MM-yyyy")));
        left.Border = 0;

        PdfPCell right = new PdfPCell(new Phrase("Page " + writer.PageNumber));
        right.HorizontalAlignment = Element.ALIGN_RIGHT;
        right.Border = 0;

        footer.AddCell(left);
        footer.AddCell(right);

        footer.WriteSelectedRows(0, -1, 40, 30, writer.DirectContent);
    }
}