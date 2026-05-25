namespace MVCReportExample.Models
{
    public class PartyWiseBoothModel
    {
        public int Year { get; set; }
        public int TotalBooths { get; set; }
        public int Congress { get; set; }
        public int BJP { get; set; }

        public int TotalRecords { get; set; } // for pagination
    }
}
