using Microsoft.Data.SqlClient;
using MVCReportExample.Models;
using System.Data;

namespace MVCReportExample.Repositories
{
    public class VidhansabhaAllYearRepo
    {
        private readonly IConfiguration _config;

        public VidhansabhaAllYearRepo(IConfiguration config)
        {
            _config = config;
        }

        // ================= MAIN REPORT =================
        public List<VidhansabhaAllYearModel> GetReport(
            int mappingYear,
            int vidhansabhaId,
            int page = 1,
            int pageSize = 20,
            string sortColumn = "BoothNumber",
            string sortDirection = "ASC")
        {
            List<VidhansabhaAllYearModel> list = new();

            var connectionString = _config.GetConnectionString("DefaultConnection");

            if (string.IsNullOrEmpty(connectionString))
                throw new Exception("Database connection string is NULL!");

            using SqlConnection con = new SqlConnection(connectionString);
            using SqlCommand cmd = new SqlCommand("SP_EMS_VidhansabhaResultbyAllYear", con);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@MappingYear", mappingYear);
            cmd.Parameters.AddWithValue("@VidhansabhaID", vidhansabhaId);

            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new VidhansabhaAllYearModel
                {
                    BlockName = GetString(dr, "BlockName"),
                    Vidhansabha = GetString(dr, "Vidhansabha"),

                    BN = GetInt(dr, "BN"),
                    Year1 = GetInt(dr, "Year1"),

                    BoothNumber = GetInt(dr, "Booth Number"),

                    BoothName = GetString(dr, "BoothName"),
                    BoothPlace = GetString(dr, "BoothPlace"),

                    TotalVoters = GetInt(dr, "TotalVoters"),
                    MaleVoter = GetInt(dr, "MaleVoter"),
                    FemaleVoter = GetInt(dr, "FemaleVoter"),

                    APartyVotes = GetInt(dr, "APartyVotes"),
                    BPartyVotes = GetInt(dr, "BPartyVotes"),

                    VoteDiff = GetInt(dr, "VoteDiff"),
                    BoothStatus = GetString(dr, "BoothStatus"),
                    Party_Winn = GetString(dr, "Party_Winn"),

                    PerVoteDifference = GetDouble(dr, "PerVoteDifference")
                });
            }

            // ================= SORTING =================
            list = (sortColumn.ToLower(), sortDirection.ToUpper()) switch
            {
                ("year1", "ASC") => list.OrderBy(x => x.Year1).ToList(),
                ("year1", "DESC") => list.OrderByDescending(x => x.Year1).ToList(),

                ("boothnumber", "ASC") => list.OrderBy(x => x.BoothNumber).ToList(),
                ("boothnumber", "DESC") => list.OrderByDescending(x => x.BoothNumber).ToList(),

                ("totalvoters", "ASC") => list.OrderBy(x => x.TotalVoters).ToList(),
                ("totalvoters", "DESC") => list.OrderByDescending(x => x.TotalVoters).ToList(),

                ("apartvotes", "ASC") => list.OrderBy(x => x.APartyVotes).ToList(),
                ("apartvotes", "DESC") => list.OrderByDescending(x => x.APartyVotes).ToList(),

                ("bpartvotes", "ASC") => list.OrderBy(x => x.BPartyVotes).ToList(),
                ("bpartvotes", "DESC") => list.OrderByDescending(x => x.BPartyVotes).ToList(),

                _ => list.OrderBy(x => x.BoothNumber).ToList()
            };

            // ================= PAGINATION =================
            int totalRecords = list.Count;

            var pagedData = list
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            if (pagedData.Count > 0)
                pagedData[0].TotalRecords = totalRecords;

            return pagedData;
        }

        // ================= DASHBOARD SUMMARY =================
        public DashboardSummary GetSummary(int mappingYear, int vidhansabhaId)
        {
            var data = GetReport(mappingYear, vidhansabhaId, 1, 100000);

            return new DashboardSummary
            {
                TotalSeats = data.Count,
                CongressWins = data.Count(x => !string.IsNullOrEmpty(x.Party_Winn) && x.Party_Winn.Contains("Congress")),
                BJPWins = data.Count(x => !string.IsNullOrEmpty(x.Party_Winn) && x.Party_Winn.Contains("BJP")),
                AvgVoteDiff = data.Count > 0 ? data.Average(x => x.PerVoteDifference) : 0
            };
        }

        // ================= DROPDOWN SUPPORT =================
        public List<int> GetMappingYears()
        {
            List<int> years = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            using SqlCommand cmd =
                new SqlCommand("SELECT DISTINCT Year2 FROM mappingyear_tbl ORDER BY Year2 DESC", con);

            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                if (dr["Year2"] != DBNull.Value)
                    years.Add(Convert.ToInt32(dr["Year2"]));
            }

            return years;
        }

        public List<DropdownItem> GetVidhansabhas()
        {
            List<DropdownItem> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            using SqlCommand cmd =
                new SqlCommand("SELECT VidhansabhaID, Vidhansabha FROM Vidhansabha_Master_tbl", con);

            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new DropdownItem
                {
                    Id = dr["VidhansabhaID"] != DBNull.Value ? Convert.ToInt32(dr["VidhansabhaID"]) : 0,
                    Name = dr["Vidhansabha"]?.ToString() ?? ""
                });
            }

            return list;
        }

        // ================= SAFE HELPERS =================
        private string GetString(SqlDataReader dr, string col)
        {
            return dr.HasColumn(col) && dr[col] != DBNull.Value
                ? dr[col].ToString()
                : string.Empty;
        }

        private int GetInt(SqlDataReader dr, string col)
        {
            return dr.HasColumn(col) && dr[col] != DBNull.Value
                ? Convert.ToInt32(dr[col])
                : 0;
        }

        private double GetDouble(SqlDataReader dr, string col)
        {
            return dr.HasColumn(col) && dr[col] != DBNull.Value
                ? Convert.ToDouble(dr[col])
                : 0;
        }
    }

    // ================= EXTENSION =================
    public static class DataReaderExtensions
    {
        public static bool HasColumn(this SqlDataReader dr, string columnName)
        {
            for (int i = 0; i < dr.FieldCount; i++)
            {
                if (dr.GetName(i).Equals(columnName, StringComparison.OrdinalIgnoreCase))
                    return true;
            }
            return false;
        }
    }
}