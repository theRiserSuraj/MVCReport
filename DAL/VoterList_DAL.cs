using Microsoft.Data.SqlClient;
using MVCReportExample.EntityLayer;
using System.Data;

namespace MVCReportExample.DAL
{
    public class VoterList_DAL
    {
         public string connectionstring = "Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=SanverDB211;Integrated Security=True";

        public List<VoterList> GetDuplicateVoters(int lsid,int vsid,string year,int type)
        {   List<VoterList> voterLists= new List<VoterList>();
            SqlConnection conn=new SqlConnection(connectionstring);
            conn.Open();

            SqlCommand cmd = new SqlCommand();
            cmd.Connection = conn;
            cmd.CommandType = System.Data.CommandType.StoredProcedure;
            cmd.CommandText = "A_Spro_DuplicatevoteronAddress";
            // 🔥 ADD THIS LINE
            cmd.CommandTimeout = 180; 
            cmd.Parameters.AddWithValue("@LoksabhaID",SqlDbType.Int).Value = lsid;
            cmd.Parameters.AddWithValue("@VidhansabhaID", SqlDbType.Int).Value = vsid;
            cmd.Parameters.AddWithValue("@year", SqlDbType.VarChar).Value = year;
            cmd.Parameters.AddWithValue("@type", SqlDbType.Int).Value = type;
            DataTable dt = new DataTable();
            SqlDataAdapter da=new SqlDataAdapter(cmd);
            da.Fill(dt);
           foreach(DataRow row in dt.Rows)
            {
                voterLists.Add(new VoterList
                {
                    // Available directly
                    VidhansabhaID = row["VidhansabhaID"] != DBNull.Value ? Convert.ToInt32(row["VidhansabhaID"]) : 0,
                    BoothNumber = row["BoothNumber"] != DBNull.Value ? Convert.ToInt32(row["BoothNumber"]) : 0,
                    BoothName = row["बूथ नाम"]?.ToString(),
                    SectionNo = row["सेक्शन न."]?.ToString(),
                    Section = row["सेक्शन"]?.ToString(),
                    HouseNo = row["घर न."]?.ToString(),
                    VoterName = row["वोटर नाम"]?.ToString(),
                    Relation = row["संबंध"]?.ToString(),
                    FN_or_HName = row["पिता/पति का नाम"]?.ToString(),
                    Age = row["आयु"] != DBNull.Value ? Convert.ToInt32(row["आयु"]) : 0,
                    Gender = row["लिंग"]?.ToString(),
                    Count = row["count"] != DBNull.Value ? Convert.ToInt32(row["count"]) : 0,
                    VoterNo = row["मतदाता क्र."]?.ToString(),
                    VoterID = row["वोटर आईडी"]?.ToString(),



                });
            }

            return voterLists;
        }

        public DataTable ConvertToDataTable(List<VoterList> list)
        {
            DataTable dt = new DataTable();

            dt.Columns.Add("BoothNumber", typeof(int));
            dt.Columns.Add("BoothName", typeof(string));
            dt.Columns.Add("SectionNo", typeof(string));
            dt.Columns.Add("Section", typeof(string));
            dt.Columns.Add("HouseNo", typeof(string));
            dt.Columns.Add("VoterName", typeof(string));
            dt.Columns.Add("Relation", typeof(string));
            dt.Columns.Add("FN_or_HName", typeof(string));
            dt.Columns.Add("Age", typeof(int));
            dt.Columns.Add("Gender", typeof(string));
            dt.Columns.Add("Count", typeof(int));
            dt.Columns.Add("VoterNo", typeof(string));
            dt.Columns.Add("VoterID", typeof(string));

            foreach (var item in list)
            {
                dt.Rows.Add(
                    item.BoothNumber,
                    item.BoothName,
                    item.SectionNo,
                    item.Section,
                    item.HouseNo,
                    item.VoterName,
                    item.Relation,
                    item.FN_or_HName,
                    item.Age,
                    item.Gender,
                    item.Count,
                    item.VoterNo,
                    item.VoterID
                );
            }

            return dt;
        }
    }
}
