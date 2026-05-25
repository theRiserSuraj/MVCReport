using Microsoft.Data.SqlClient;
using MVCReportExample.EntityLayer;
using System.Data;

namespace MVCReportExample.Repositories
{
    public class VoterRepository
    {
        private readonly IConfiguration _config;

        public VoterRepository(IConfiguration config)
        {
            _config = config;
        }

     public List<VoterList> GetDuplicateVoters(
        int lsid,
        int vsid,
        string year,
        int type,
        int page,
        int pageSize,
        string sortColumn,
        string sortDirection)
        {
            List<VoterList> fullList = new();

            using SqlConnection conn =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            using SqlCommand cmd = new SqlCommand("A_Spro_DuplicatevoteronAddress", conn);

            cmd.CommandType = CommandType.StoredProcedure;
            cmd.CommandTimeout = 180;

            cmd.Parameters.AddWithValue("@LoksabhaID", lsid);
            cmd.Parameters.AddWithValue("@VidhansabhaID", vsid);
            cmd.Parameters.AddWithValue("@year", year);
            cmd.Parameters.AddWithValue("@type", type);

            conn.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                fullList.Add(new VoterList
                {
                    VidhansabhaID = Convert.ToInt32(dr["VidhansabhaID"]),
                    BoothNumber = Convert.ToInt32(dr["BoothNumber"]),
                    BoothName = dr["बूथ नाम"]?.ToString(),
                    SectionNo = dr["सेक्शन न."]?.ToString(),
                    Section = dr["सेक्शन"]?.ToString(),
                    HouseNo = dr["घर न."]?.ToString(),
                    VoterName = dr["वोटर नाम"]?.ToString(),
                    Relation = dr["संबंध"]?.ToString(),
                    FN_or_HName = dr["पिता/पति का नाम"]?.ToString(),
                    Age = dr["आयु"] != DBNull.Value ? Convert.ToInt32(dr["आयु"]) : 0,
                    Gender = dr["लिंग"]?.ToString(),
                    Count = Convert.ToInt32(dr["count"]),
                    VoterNo = dr["मतदाता क्र."]?.ToString(),
                    VoterID = dr["वोटर आईडी"]?.ToString()
                });
            }

            // ✅ SORTING (Dynamic)
            fullList = sortColumn switch
            {
                "BoothNumber" => sortDirection == "DESC"
                    ? fullList.OrderByDescending(x => x.BoothNumber).ToList()
                    : fullList.OrderBy(x => x.BoothNumber).ToList(),

                "VoterName" => sortDirection == "DESC"
                    ? fullList.OrderByDescending(x => x.VoterName).ToList()
                    : fullList.OrderBy(x => x.VoterName).ToList(),

                "Age" => sortDirection == "DESC"
                    ? fullList.OrderByDescending(x => x.Age).ToList()
                    : fullList.OrderBy(x => x.Age).ToList(),

                _ => fullList
            };

            // ✅ PAGINATION
            int totalRecords = fullList.Count;

            var pagedData = fullList
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return pagedData;
        }
    }
}