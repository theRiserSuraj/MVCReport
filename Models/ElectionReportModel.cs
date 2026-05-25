namespace MVCReportExample.Models
{
    public class ElectionReportModel
    {
        public int VidhansabhaID { get; set; }

        public string Vidhansabha { get; set; } = string.Empty;

        public int Year { get; set; }

        public int Congreass { get; set; }

        public int BJP { get; set; }
        public int Margin { get; set; }
        public Double PerVoteDifference { get; set; }
        public int TotalBooths { get; set; }

        public int ValidVotes { get; set; }

        public string Winner { get; set; } = string.Empty;
        public int TotalRecords { get; set; }   // For pagination
    }
}
