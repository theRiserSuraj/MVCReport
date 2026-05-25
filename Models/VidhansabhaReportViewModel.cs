namespace MVCReportExample.Models
{
    public class VidhansabhaReportViewModel
    {
        public PagedResult<ElectionReportModel>? Reports { get; set; }

        public int? Year { get; set; }

        public int? LoksabhaId { get; set; }

        public string SortBy { get; set; } = "VidhansabhaID";

        public bool Descending { get; set; }
    }
}