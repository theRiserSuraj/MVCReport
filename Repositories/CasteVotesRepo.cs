using Microsoft.Data.SqlClient;
using MVCReportExample.Models;
using System.Data;

namespace MVCReportExample.Repositories
{
    public class CasteVotesRepo
    {
        private readonly IConfiguration _config;

        public CasteVotesRepo(IConfiguration config)
        {
            _config = config;
        }

        public List<CasteVotesModel> GetCasteVotes(
    int? vidhansabhaId,
    int? year,
    int page = 1,
    int pageSize = 20)
        {
            List<CasteVotesModel> list = new();

            using SqlConnection conn =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            using SqlCommand cmd =
                new SqlCommand("Sp_ems_Calculate_CasteVotes", conn);

            cmd.CommandType = CommandType.StoredProcedure;

            // ✅ FIXED PARAMS
            cmd.Parameters.AddWithValue("@VidhansabhaID",
                vidhansabhaId ?? (object)DBNull.Value);

            cmd.Parameters.AddWithValue("@Year",
                year ?? (object)DBNull.Value);

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new CasteVotesModel
                {
                    Caste = dr["Caste"]?.ToString(),
                    CastePercentage = dr["CastePercentage"] != DBNull.Value
                        ? Convert.ToDecimal(dr["CastePercentage"]) : 0,
                    TotalVotes = dr["TotalVotes"] != DBNull.Value
                        ? Convert.ToDecimal(dr["TotalVotes"]) : 0
                });
            }

            return list;
        }
        // DROPDOWN DATA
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

        public List<int> GetVidhansabhas()
        {
            List<int> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            string query = "SELECT DISTINCT VidhansabhaID FROM Result_Master_tbl";

            SqlCommand cmd = new SqlCommand(query, con);

            con.Open();

            SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(Convert.ToInt32(dr["VidhansabhaID"]));
            }

            return list;
        }
    }
}