namespace MVCReportExample.Models
{
    public class VoterDetailsModel
    {
        public int VoterId { get; set; }
        public string State { get; set; }
        public string Region { get; set; }
        public string Loksabha { get; set; }
        public string Vidhansabha { get; set; }
        public int BoothNumber { get; set; }
        public string BoothName { get; set; }
        public int Year { get; set; }
        public string VoterName { get; set; }
        public string FatherName { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Cast { get; set; }
        public string Category { get; set; }
        public string Religion { get; set; }
        public string Mobile { get; set; }
        public string HouseNo { get; set; }
        public int TotalRecords { get; set; }
    }
}