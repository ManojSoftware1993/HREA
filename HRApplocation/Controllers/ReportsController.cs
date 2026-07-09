using HRApplocation.Util;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DOB;
using System.Data;
using BAL;
using System.Web.UI.WebControls;
using System.IO;
using System.Web.UI;

namespace HRApplocation.Controllers
{
    public class ReportsController : Controller
    {
        //
        // GET: /Reports/
        ExportTypes expClass = new ExportTypes();
        BALReports _Rpt = new BALReports();
        
        public ActionResult BankworgDetails()
        {
            DOB.BankEmployee Bakemp = new BankEmployee();
            DataTable dt = new DataTable();
            Bakemp.ExportTypes = expClass.GetExportTypes();
            Bakemp.BankEmplist = dt;
            return View(Bakemp);
        }
        [HttpPost]
        public ActionResult BankworgDetails(DOB.BankEmployee Bakemp, string PostedDate, string Command)
        {
             DataTable dt = new DataTable();
             Bakemp.ExportTypes = expClass.GetExportTypes();
             if (PostedDate != "")
            {
                switch (Command)
                {
                    case "Search":
                        dt = _Rpt.GetBankEmpDetails(PostedDate);
                        Session["Reportdata"] = dt;
                        Bakemp.BankEmplist = dt;
                        break;
                }

            }
            else
            {
                ModelState.AddModelError("ERROR", "Please Enter the PostedDate");
            }

             Bakemp.BankEmplist = dt;

             return View(Bakemp);
        }
        public ActionResult LeaveSurvey()
        {
            DOB.BankEmployee Bakemp = new BankEmployee();
            DataTable dt = new DataTable();
            Bakemp.ExportTypes = expClass.GetExportTypes();
            Bakemp.BankEmplist = dt;
            return View(Bakemp);
        }
        [HttpPost]
        public ActionResult LeaveSurvey(DOB.BankEmployee Bakemp, string Status, string Command)
        {
              DataTable dt = new DataTable();
             Bakemp.ExportTypes = expClass.GetExportTypes();
             if ( Status!=null)
            {
                switch (Command)
                {
                    case "Search":
                        dt = _Rpt.LeaveSurvey(Status);
                        Session["Reportdata"] = dt;
                        Bakemp.BankEmplist = dt;
                        break;
                }

            }
            else
            {
                ModelState.AddModelError("ERROR", "Please Enter the PostedDate");
            }

             Bakemp.BankEmplist = dt;

             return View("LeaveSurvey", Bakemp);
        }
        public FileResult getresults(string id, string RptName)
        {
            
            DataTable exportData = (DataTable)Session["Reportdata"];
            byte[] rendered;
            string mini = string.Empty;
            string fileext = string.Empty;
            //string ReportName = RptName;
            //string ReportFormate = Rpt.ExportType;
            string ReportFormate = string.Empty;
            if ((Convert.ToBoolean(Session["IsAdmin"])))
            {
                ReportFormate = id;
            }
            else
            {
                ReportFormate = "PDF";
            }


            //ReportFormate = id;
            string[] pdfdownload = RptName.Split('.');
            if (exportData != null)
            {
                _Rpt.generateReports(exportData, out rendered, out mini, out fileext, RptName, ReportFormate);
                return File(rendered, mini, pdfdownload[0] + '.' + fileext);

            }
            return null;
        }
        public ActionResult Operator()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Operator(string Command)
        {
            var gv = new GridView();
            gv.DataSource = _Rpt.GetOperator();
            gv.DataBind();

            Response.ClearContent();
            Response.Buffer = true;
            Response.AddHeader("content-disposition", "attachment; filename=UpdatedOperators.xls");
            Response.ContentType = "application/ms-excel";

            Response.Charset = "";
            StringWriter objStringWriter = new StringWriter();
            HtmlTextWriter objHtmlTextWriter = new HtmlTextWriter(objStringWriter);

            gv.RenderControl(objHtmlTextWriter);

            Response.Output.Write(objStringWriter.ToString());
            Response.Flush();
            Response.End();
            return View("Operator");
        }

    }
}
