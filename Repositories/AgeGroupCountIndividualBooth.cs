using MVCReportExample.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MVCReportExample.Repositories
{
    public class AgeGroupCountIndividualBooth
    {
        private readonly IConfiguration _config;

        public AgeGroupCountIndividualBooth(IConfiguration config)
        {
            _config = config;
        }

        public AgeGroupCountModel GetAgeGroupCount(int vidhansabhaId, int boothNumber)
        {
            AgeGroupCountModel model = new();

            using SqlConnection con =
                new SqlConnection(_config.GetConnectionString("DefaultConnection"));

            using SqlCommand cmd =
                new SqlCommand("sp_EMS_AgeWiseVotersCount_on_IndivisualBooth", con);

            cmd.CommandType = CommandType.StoredProcedure;

            // Parameters
            cmd.Parameters.AddWithValue("@VidhansabhaID", vidhansabhaId);
            cmd.Parameters.AddWithValue("@BoothNumber", boothNumber);

            con.Open();

            using SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                model.Under20 = dr["AGE Under 20"] != DBNull.Value ? Convert.ToInt32(dr["AGE Under 20"]) : 0;
                model.Age21To35 = dr["AGE 21-35"] != DBNull.Value ? Convert.ToInt32(dr["AGE 21-35"]) : 0;
                model.Age36To50 = dr["AGE 36-50"] != DBNull.Value ? Convert.ToInt32(dr["AGE 36-50"]) : 0;
                model.Age51To65 = dr["AGE 51-65"] != DBNull.Value ? Convert.ToInt32(dr["AGE 51-65"]) : 0;
                model.Age66To80 = dr["AGE 66-80"] != DBNull.Value ? Convert.ToInt32(dr["AGE 66-80"]) : 0;
                model.Above80 = dr["AGE Above 80"] != DBNull.Value ? Convert.ToInt32(dr["AGE Above 80"]) : 0;
            }

            return model;
        }
    }
}