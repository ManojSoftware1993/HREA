using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BAL;
using DOB;
using System.IO;
using System.Configuration;
using System.Data.OleDb;
using System.Data;
using HRApplocation.Models;

namespace HRApplocation.Controllers
{
    [CheckSessionOut]
    public class HRBankController : Controller
    {
        //
        // GET: /HRBank/
        BALBankEmp _BankEmp = new BALBankEmp();
        public ActionResult EmployeeBank()
        {
            return View();
        }
        [HttpPost]
        public ActionResult EmployeeBank(DOB.BankEmployee BankEmp, HttpPostedFileBase file, string Command)
        {
            List<DOB.BankEmployee> BEmplist = new List<DOB.BankEmployee>();
            string filepath = string.Empty;
            //if(ModelState.IsValid)
            //{
              string EmpNumber = Session["EmpNumber"].ToString();
            switch (Command)
            {
                case "Upload":
                    if (file != null)
                    {
                        string path = Server.MapPath("~/Upload_Files/");
                        if (!Directory.Exists(path))
                        {
                            Directory.CreateDirectory(path);
                        }

                        filepath = path + "Temp";
                        string extension = Path.GetExtension(file.FileName);
                        file.SaveAs(filepath);

                        string conString = string.Empty;
                        switch (extension)
                        {
                            case ".xls": //Excel 97-03.
                                conString = ConfigurationManager.ConnectionStrings["Excel03ConString"].ConnectionString;
                                break;
                            case ".xlsx": //Excel 07 and above.
                                conString = ConfigurationManager.ConnectionStrings["Excel07ConString"].ConnectionString;
                                break;
                        }

                        conString = string.Format(conString, filepath);

                        using (OleDbConnection connExcel = new OleDbConnection(conString))
                        {
                            using (OleDbCommand cmdExcel = new OleDbCommand())
                            {
                                using (OleDbDataAdapter odaExcel = new OleDbDataAdapter())
                                {
                                    DataTable dt = new DataTable();
                                    cmdExcel.Connection = connExcel;

                                    //Get the name of First Sheet.
                                    connExcel.Open();
                                    DataTable dtExcelSchema;
                                    dtExcelSchema = connExcel.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                                    string sheetName = dtExcelSchema.Rows[0]["TABLE_NAME"].ToString();
                                    connExcel.Close();

                                    //Read Data from First Sheet.
                                    connExcel.Open();
                                    cmdExcel.CommandText = "SELECT * From [" + sheetName + "] WHERE [EmployeeID] IS NOT NULL";
                                    odaExcel.SelectCommand = cmdExcel;
                                    odaExcel.Fill(dt);
                                    connExcel.Close();

                                   
                                        //int j = 1;
                                    int j = _BankEmp.InsertBulkuploadBankEmp(dt, EmpNumber);
                                        if (j > 0)
                                        {
                                            ModelState.AddModelError("success", "Emp Bank Details Inserted Sucessfully");
                                        }
                                        else
                                        {
                                            ModelState.AddModelError("ERROR", "Emp Bank Details already Inserted");
                                        }
                                    

                                }
                            }
                        }

                    }
                    break;
                case "save":

                    DOB.BankEmployee bankEmployee = new DOB.BankEmployee();
                    bankEmployee.Employeeid = BankEmp.Employeeid;
                    bankEmployee.Name = BankEmp.Name;
                    bankEmployee.AcountNO = BankEmp.AcountNO;
                    bankEmployee.IFScode = BankEmp.IFScode;
                    bankEmployee.MonthEnd = BankEmp.MonthEnd;
                    bankEmployee.Salarystatus = BankEmp.Salarystatus;
                    bankEmployee.Remarks = BankEmp.Remarks;
                    bankEmployee.VendorCode = BankEmp.VendorCode;
                    bankEmployee.BankName = BankEmp.BankName;


                    int i = _BankEmp.InsertBankEmpDetails(bankEmployee, EmpNumber);
                    if (i > 0)
                    {
                        ModelState.AddModelError("success", "Emp Bank Details Inserted Sucessfully");
                    }
                    else
                    {
                        ModelState.AddModelError("ERROR", "Emp Bank Details already Inserted");
                    }



                    return View("EmployeeBank");

            }
            //}
            //else
            //{
            //    ModelState.AddModelError("RoomERROR", "Check All Fields");
            //}

           
            return View();
        }

    }
}
