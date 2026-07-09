using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using System.Data;
using System.IO;
using Microsoft.Reporting.WebForms;
using System.Web;
namespace BAL
{
    public class BALReports
    {
        DALReports _Rpt = new DALReports();
        public DataTable GetBankEmpDetails( string PostedDate)
        {
            return _Rpt.GetBankDeteails(PostedDate);
        }
        public DataTable LeaveSurvey(string Status)
        {
            return _Rpt.LeaveSurve(Status);
        }
        public DataTable GetOperator()
        {
            return _Rpt.GetOperator();
        }
        public void generateReports(DataTable rfcDetails, out byte[] rendered, out string mini, out string fileext, string ReportName, string ReportFormate)
        {
            LocalReport lr = new LocalReport();
            string path = Path.Combine(HttpContext.Current.Server.MapPath("~/Reports"), ReportName);
            if (System.IO.File.Exists(path))
            {
                lr.ReportPath = path;
            }


            ReportDataSource rd = new ReportDataSource("DataSet1", rfcDetails);
            lr.DataSources.Add(rd);
            string reportType = ReportFormate;
            string mimeType;
            string encoding;
            string fileNameExtension;
            string deviceInfo = "<DeviceInfo>" + "<OutputForma>" + ReportFormate + "</OutputForma>" +
                //"<PageWidth>9in</PageWidth>" +
                //"<PageHeight>10in</PageHeight>" +
                //"<MarginTop>0.5in</MarginTop>" +
                //"<MarginRight>0.0in</MarginRight>" +
                //"<MarginBottom>0.5in</MarginBottom>o.5in" +
                "</DeviceInfo>";
            Warning[] warning;
            string[] streams;
            byte[] renderedBytes;
            renderedBytes = lr.Render(
                reportType,
                deviceInfo,
                out mimeType,
                out encoding,
                out fileNameExtension,
                out streams,

                out warning
                );
            rendered = renderedBytes;
            mini = mimeType;
            fileext = fileNameExtension;

        }
    }
}
