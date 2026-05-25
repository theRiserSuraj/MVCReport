using Microsoft.AspNetCore.Mvc;
using MVCReportExample.DAL;
using MVCReportExample.EntityLayer;
using System.Data;

namespace MVCReportExample.Controllers
{
    public class TestController : Controller
    {
        public IActionResult Index()
        {
            VoterList_DAL objdal = new VoterList_DAL();

            // Get List
            List<VoterList> voterList = objdal.GetDuplicateVoters(26, 211, "2018", 1);

            // Convert List → DataTable
            DataTable dataTable = objdal.ConvertToDataTable(voterList);

            return View(dataTable);
        }
    }
}