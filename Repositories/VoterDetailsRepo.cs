using Microsoft.Data.SqlClient;
using MVCReportExample.Models;
using System.Data;

namespace MVCReportExample.Repositories
{
    public class VoterDetailsRepo
    {
        private readonly IConfiguration _config;

        public VoterDetailsRepo(IConfiguration config)
        {
            _config = config;
        }

        // ================= MAIN REPORT (FAST + COMPLETE) =================
        public (List<VoterDetailsModel> Data, int TotalRecords) GetReport(
            int? stateId,
            int? regionId,
            int? loksabhaId,
            int? vidhansabhaId,
            int? boothNumber,
            int? year,
            int page = 1,
            int pageSize = 20,
            string sortColumn = "VoterName",
            string sortDirection = "ASC",
            string? search = null
        )
        {
            var list = new List<VoterDetailsModel>();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            int offset = (page - 1) * pageSize;

            // ✅ SAFE SORTING
            string sortColumnSafe = sortColumn switch
            {
                "Age" => "Age",
                "BoothNumber" => "BoothNumber",
                "Year" => "Year",
                _ => "ID"
            };

            string sortDirSafe = sortDirection?.ToUpper() == "DESC" ? "DESC" : "ASC";

            // 🔥 BASE QUERY (ALL FILTERS INCLUDED)
            string baseQuery = @"
                FROM tbl_Voter_Details WITH (NOLOCK)
                WHERE 1=1
                AND (@StateID IS NULL OR StateID = @StateID)
                AND (@RegionID IS NULL OR RegionID = @RegionID)
                AND (@LoksabhaID IS NULL OR LoksabhaID = @LoksabhaID)
                AND (@VidhansabhaID IS NULL OR VidhansabhaID = @VidhansabhaID)
                AND (@BoothNumber IS NULL OR BoothNumber = @BoothNumber)
                AND (@Year IS NULL OR Year = @Year)
                AND (@Search IS NULL OR Voter_Name LIKE '%' + @Search + '%')
            ";

            // 🔥 DATA QUERY (FAST PAGINATION)
            string dataQuery = $@"
                SELECT 
                    ID,
                    Voter_Name,
                    Father_Name,
                    Age,
                    Gender,
                    BoothNumber,
                    Year,
                    Mobile_No
                {baseQuery}
                ORDER BY {sortColumnSafe} {sortDirSafe}
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY
            ";

            // 🔥 COUNT QUERY
            string countQuery = $"SELECT COUNT(1) {baseQuery}";

            using SqlCommand cmd = new SqlCommand(dataQuery, con);

            // ✅ PARAMETERS
            cmd.Parameters.Add("@Offset", SqlDbType.Int).Value = offset;
            cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

            cmd.Parameters.Add("@StateID", SqlDbType.Int).Value = (object?)stateId ?? DBNull.Value;
            cmd.Parameters.Add("@RegionID", SqlDbType.Int).Value = (object?)regionId ?? DBNull.Value;
            cmd.Parameters.Add("@LoksabhaID", SqlDbType.Int).Value = (object?)loksabhaId ?? DBNull.Value;
            cmd.Parameters.Add("@VidhansabhaID", SqlDbType.Int).Value = (object?)vidhansabhaId ?? DBNull.Value;
            cmd.Parameters.Add("@BoothNumber", SqlDbType.Int).Value = (object?)boothNumber ?? DBNull.Value;
            cmd.Parameters.Add("@Year", SqlDbType.Int).Value = (object?)year ?? DBNull.Value;

            cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100)
                .Value = (object?)search ?? DBNull.Value;

            con.Open();

            // ✅ FETCH DATA
            using (SqlDataReader dr = cmd.ExecuteReader())
            {
                while (dr.Read())
                {
                    list.Add(new VoterDetailsModel
                    {
                        VoterId = dr["ID"] != DBNull.Value ? Convert.ToInt32(dr["ID"]) : 0,
                        VoterName = dr["Voter_Name"]?.ToString(),
                        FatherName = dr["Father_Name"]?.ToString(),
                        Age = dr["Age"] != DBNull.Value ? Convert.ToInt32(dr["Age"]) : 0,
                        Gender = dr["Gender"]?.ToString(),
                        BoothNumber = dr["BoothNumber"] != DBNull.Value ? Convert.ToInt32(dr["BoothNumber"]) : 0,
                        Year = dr["Year"] != DBNull.Value ? Convert.ToInt32(dr["Year"]) : 0,
                        Mobile = dr["Mobile_No"]?.ToString()
                    });
                }
            }

            // ✅ FETCH COUNT
            int totalRecords = 0;

            using (SqlCommand countCmd = new SqlCommand(countQuery, con))
            {
                // reuse parameters
                foreach (SqlParameter p in cmd.Parameters)
                    countCmd.Parameters.AddWithValue(p.ParameterName, p.Value);

                totalRecords = Convert.ToInt32(countCmd.ExecuteScalar());
            }

            return (list, totalRecords);
        }

        // ================= YEAR DROPDOWN =================
        public List<int> GetYears()
        {
            List<int> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                "SELECT DISTINCT Year FROM tbl_Voter_Details ORDER BY Year DESC", con);

            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
                list.Add(Convert.ToInt32(dr["Year"]));

            return list;
        }

        // ================= LOKSABHA DROPDOWN =================
        public List<LoksabhaModel> GetLoksabhas()
        {
            List<LoksabhaModel> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            SqlCommand cmd = new SqlCommand(
                "SELECT LoksabhaID, Loksabha FROM Loksabha_Master_tbl ORDER BY Loksabha", con);

            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new LoksabhaModel
                {
                    LoksabhaID = Convert.ToInt32(dr["LoksabhaID"]),
                    Loksabha = dr["Loksabha"]?.ToString()
                });
            }

            return list;
        }
    }
}