namespace MVCReportExample.Models
{
    public class AgeWiseVoterModel
    {
        public int VidhansabhaID { get; set; }
        public string Vidhansabha { get; set; }
        public int BoothNumber { get; set; }
        public string Anubhag { get; set; }
        public string Nirwachan_No { get; set; }
        public string Voter_Name { get; set; }
        public string Relative_Name { get; set; }
        public string House_No { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Mobile_No { get; set; }

        public int TotalRecords { get; set; } // pagination
    }
}