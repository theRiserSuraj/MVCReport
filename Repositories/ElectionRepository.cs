using MVCReportExample.Models;
using Microsoft.Data.SqlClient;

namespace MVCReportExample.Repositories
{
    public class ElectionRepository
    {
        private readonly IConfiguration _config;

        public ElectionRepository(IConfiguration config)
        {
            _config = config;
        }

        // MAIN REPORT
        public List<ElectionReportModel> GetElectionReport(
            int? year,
            int? loksabhaId,
            int page = 1,
            int pageSize = 20,
            string sortColumn = "VidhansabhaID",
            string sortDirection = "ASC")
        {
            List<ElectionReportModel> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            int startRow = ((page - 1) * pageSize) + 1;
            int endRow = page * pageSize;

            // SAFE SORT COLUMN
            string sortColumnSafe = sortColumn switch
            {
                "Vidhansabha" => "v.Vidhansabha",
                "Year" => "t.Year",
                "Congreass" => "t.Congreass",
                "BJP" => "t.BJP",
                "Margin" => "t.Margin",
                _ => "t.VidhansabhaID"
            };

                    string query = $@"
        WITH ResultData AS
        (
            SELECT
                t.VidhansabhaID,
                t.TotalBooths,
                v.Vidhansabha,
                t.Year,
                t.Congreass,
                t.BJP,
                t.Margin,
                t.PerVoteDifference,
                t.ValidVotes,
                t.Winner,

                ROW_NUMBER() OVER (ORDER BY {sortColumnSafe} {sortDirection}) AS RowNum,
                COUNT(*) OVER() AS TotalRecords

            FROM
            (
                SELECT
                    VidhansabhaID,
                    Year,

                    SUM(APartyVotes) AS Congreass,
                    SUM(BPartyVotes) AS BJP,

                    SUM(APartyVotes) - SUM(BPartyVotes) AS Margin,

                    SUM(ValidVotes) AS ValidVotes,

                    dbo.fn_get_boothcounts_on_vs(1,VidhansabhaID,Year) AS TotalBooths,

                    -- Percentage Vote Difference
                    CASE 
                        WHEN SUM(ValidVotes) = 0 THEN 0
                        ELSE 
                        (ABS(SUM(APartyVotes) - SUM(BPartyVotes)) * 100.0) 
                        / SUM(ValidVotes)
                    END AS PerVoteDifference,

                    CASE
                        WHEN SUM(APartyVotes) > SUM(BPartyVotes) THEN 'Congress Win'
                        WHEN SUM(BPartyVotes) > SUM(APartyVotes) THEN 'BJP Win'
                        ELSE 'Tie'
                    END AS Winner

                FROM Result_Master_tbl
                GROUP BY VidhansabhaID, Year
            ) t

            JOIN Vidhansabha_Master_tbl v
            ON t.VidhansabhaID = v.VidhansabhaID

            WHERE 1=1
";

            if (year != null)
                query += " AND t.Year = @Year ";

            if (loksabhaId != null)
                query += " AND v.LoksabhaID = @LoksabhaID ";

            query += @"
            )
            SELECT *
            FROM ResultData
            WHERE RowNum BETWEEN @StartRow AND @EndRow
            ";

            SqlCommand cmd = new SqlCommand(query, con);

            if (year != null)
                cmd.Parameters.AddWithValue("@Year", year);

            if (loksabhaId != null)
                cmd.Parameters.AddWithValue("@LoksabhaID", loksabhaId);

            cmd.Parameters.AddWithValue("@StartRow", startRow);
            cmd.Parameters.AddWithValue("@EndRow", endRow);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new ElectionReportModel
                {
                    VidhansabhaID = Convert.ToInt32(dr["VidhansabhaID"]),
                    Vidhansabha = dr["Vidhansabha"].ToString(),
                    TotalBooths = Convert.ToInt32(dr["TotalBooths"]),

                    Year = Convert.ToInt32(dr["Year"]),
                    Congreass = Convert.ToInt32(dr["Congreass"]),
                    BJP = Convert.ToInt32(dr["BJP"]),
                    Margin = Convert.ToInt32(dr["Margin"]),
                    PerVoteDifference = Convert.ToDouble(dr["PerVoteDifference"]),

                    ValidVotes = Convert.ToInt32(dr["ValidVotes"]),
                    Winner = dr["Winner"].ToString(),
                    TotalRecords = Convert.ToInt32(dr["TotalRecords"])
                });
            }

            return list;
        }

        // YEAR DROPDOWN
        public List<int> GetYears()
        {
            List<int> years = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = "SELECT DISTINCT Year FROM Result_Master_tbl ORDER BY Year";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                years.Add(Convert.ToInt32(dr["Year"]));
            }

            return years;
        }

        // LOKSABHA DROPDOWN
        public List<LoksabhaModel> GetLoksabhas()
        {
            List<LoksabhaModel> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = "SELECT LoksabhaID, Loksabha FROM Loksabha_Master_tbl ORDER BY Loksabha";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new LoksabhaModel
                {
                    LoksabhaID = Convert.ToInt32(dr["LoksabhaID"]),
                    Loksabha = dr["Loksabha"].ToString()
                });
            }

            return list;
        }

        //Dashboard Summary 

                public DashboardSummary GetSummary(int? year, int? loksabhaId)
                {
                    DashboardSummary summary = new();

                    using SqlConnection con =
                        new SqlConnection(_config.GetConnectionString("DefaultConnection"));

                            string query = @"
                    SELECT 
                        COUNT(*) AS TotalSeats,
                        SUM(CASE WHEN Winner = 'Congress Win' THEN 1 ELSE 0 END) AS CongressWins,
                        SUM(CASE WHEN Winner = 'BJP Win' THEN 1 ELSE 0 END) AS BJPWins,
                        AVG(PerVoteDifference) AS AvgVoteDiff
                    FROM
                    (
                        SELECT 
                            VidhansabhaID,
                            Year,
                            CASE
                                WHEN SUM(APartyVotes) > SUM(BPartyVotes) THEN 'Congress Win'
                                WHEN SUM(BPartyVotes) > SUM(APartyVotes) THEN 'BJP Win'
                                ELSE 'Tie'
                                END AS Winner,
                            CASE 
                                WHEN SUM(ValidVotes) = 0 THEN 0
                                ELSE (ABS(SUM(APartyVotes) - SUM(BPartyVotes)) * 100.0) / SUM(ValidVotes)
                            END AS PerVoteDifference
                        FROM Result_Master_tbl
                        GROUP BY VidhansabhaID, Year
                    ) t
                    WHERE 1=1
                    ";

                    if (year != null)
                        query += " AND Year = @Year";

                    SqlCommand cmd = new SqlCommand(query, con);

                    if (year != null)
                        cmd.Parameters.AddWithValue("@Year", year);

                    con.Open();
                    var dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        summary.TotalSeats = Convert.ToInt32(dr["TotalSeats"]);
                        summary.CongressWins = Convert.ToInt32(dr["CongressWins"]);
                        summary.BJPWins = Convert.ToInt32(dr["BJPWins"]);
                        summary.AvgVoteDiff = Convert.ToDouble(dr["AvgVoteDiff"]);
                    }

                    return summary;
                }
    }
}