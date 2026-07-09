using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DOB
{
    public class BankEmployee
    {
    public  int  Id          { get;set; }
    public string Employeeid { get;set; }
    public string Name        { get;set; }
    public string AcountNO    { get;set; }
    public string IFScode     { get;set; }
    public string BankName    { get;set; }
    public string VendorCode  { get;set; }
    public string Remarks     { get;set; }
    public string MonthEnd    { get;set; }
    public string Salarystatus{ get;set; }
    public string Details     { get;set; }
    public DataTable BankEmplist { get; set; }
    public string ExportType { get; set; }
    public List<string> ExportTypes { get; set; }
    }
}
