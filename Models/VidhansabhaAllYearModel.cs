namespace MVCReportExample.Models
{
    public class VidhansabhaAllYearModel
    {
        public string BlockName { get; set; }
        public string Vidhansabha { get; set; }

        public int BN { get; set; }
        public int Year1 { get; set; }

        public int BoothNumber { get; set; }
        public string BoothName { get; set; }
        public string BoothPlace { get; set; }

        public int TotalVoters { get; set; }
        public int MaleVoter { get; set; }
        public int FemaleVoter { get; set; }

        public int APartyVotes { get; set; }
        public int BPartyVotes { get; set; }
        public int VoteDiff { get; set; }

        public string BoothStatus { get; set; }
        public string Party_Winn { get; set; }

        public double PerVoteDifference { get; set; }

        public int TotalRecords { get; set; }

    }
}
