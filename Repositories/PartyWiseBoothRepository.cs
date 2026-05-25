using Microsoft.Data.SqlClient;
using System.Data;
using MVCReportExample.Models;

namespace MVCReportExample.Repositories
{
    public class PartyWiseBoothRepository
    {
        private readonly IConfiguration _config;

        public PartyWiseBoothRepository(IConfiguration config)
        {
            _config = config;
        }

        public List<PartyWiseBoothModel> GetReport(
             int? loksabhaId,
             int? vidhansabhaId,
             int? stateId,
             int? regionId,
             int? year,
             int page = 1,
             int pageSize = 20)
        {
            List<PartyWiseBoothModel> list = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            using SqlCommand cmd =
                new SqlCommand("SP_ems_partywise_boothstatus", con);

            cmd.CommandType = CommandType.StoredProcedure;

            // ✅ FORCE DEFAULT VALUES (VERY IMPORTANT)
            cmd.Parameters.AddWithValue("@LoksabhaID", loksabhaId ?? 0);
            cmd.Parameters.AddWithValue("@VidhansabhaID", vidhansabhaId ?? 0);
            cmd.Parameters.AddWithValue("@stateid", stateId ?? 0);
            cmd.Parameters.AddWithValue("@regionid", regionId ?? 0);
            cmd.Parameters.AddWithValue("@year", year ?? 0);

            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                list.Add(new PartyWiseBoothModel
                {
                    Year = Convert.ToInt32(dr["वर्ष"]),
                    TotalBooths = Convert.ToInt32(dr["कुल बूथ"]),
                    Congress = Convert.ToInt32(dr["कांग्रेस"]),
                    BJP = Convert.ToInt32(dr["भाजपा"])
                });
            }

            // ✅ Pagination (Manual)
            int totalRecords = list.Count;

            var pagedData = list
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            if (pagedData.Count > 0)
                pagedData[0].TotalRecords = totalRecords;

            return pagedData;
        }
    }
}