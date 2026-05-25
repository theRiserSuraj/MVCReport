using Microsoft.Data.SqlClient;
using MVCReportExample.Models;
using System.Data;

namespace MVCReportExample.Repositories
{
    public class AgeWiseRepo
    {
        private readonly IConfiguration _config;

        public AgeWiseRepo(IConfiguration config)
        {
            _config = config;
        }

        public List<AgeWiseVoterModel> GetAgeWiseVoters(
            int vidhansabhaId,
            int year,
            int condition,
            int page,
            int pageSize,
            string sortColumn,
            string sortDirection)
        {
            List<AgeWiseVoterModel> fullList = new();

            using SqlConnection conn =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            using SqlCommand cmd =
                new SqlCommand("sp_EMS_AgeWise_VoterSearch", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 180;

            cmd.Parameters.AddWithValue("@VidhansabhaID", vidhansabhaId);
            cmd.Parameters.AddWithValue("@Year", year);
            cmd.Parameters.AddWithValue("@Condition", condition);

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                fullList.Add(new AgeWiseVoterModel
                {
                    VidhansabhaID = Convert.ToInt32(dr["AC No"]),
                    Vidhansabha = dr["AC Name"]?.ToString(),
                    BoothNumber = Convert.ToInt32(dr["Booth No"]),
                    Anubhag = dr["anubhag"]?.ToString(),
                    Nirwachan_No = dr["Nirwachan_No"]?.ToString(),
                    Voter_Name = dr["Voter_Name"]?.ToString(),
                    Relative_Name = dr["Relative Name"]?.ToString(),
                    House_No = dr["House_No"]?.ToString(),
                    Age = dr["Age"] != DBNull.Value ? Convert.ToInt32(dr["Age"]) : 0,
                    Gender = dr["Gender"]?.ToString(),
                    Mobile_No = dr["Mobile_No"]?.ToString()
                });
            }

            // ================= SORTING =================
            fullList = sortColumn switch
            {
                "BoothNumber" => sortDirection == "DESC"
                    ? fullList.OrderByDescending(x => x.BoothNumber).ToList()
                    : fullList.OrderBy(x => x.BoothNumber).ToList(),

                "Voter_Name" => sortDirection == "DESC"
                    ? fullList.OrderByDescending(x => x.Voter_Name).ToList()
                    : fullList.OrderBy(x => x.Voter_Name).ToList(),

                "Age" => sortDirection == "DESC"
                    ? fullList.OrderByDescending(x => x.Age).ToList()
                    : fullList.OrderBy(x => x.Age).ToList(),

                _ => fullList.OrderBy(x => x.BoothNumber).ToList()
            };

            // ================= PAGINATION =================
            int totalRecords = fullList.Count;

            var pagedData = fullList
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // attach total count
            foreach (var item in pagedData)
            {
                item.TotalRecords = totalRecords;
            }

            return pagedData;
        }
    }
}