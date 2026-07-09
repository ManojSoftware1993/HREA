using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOB;
using System.Data.SqlClient;
using System.Data;
namespace DAL
{
    public class DALBankDetails
    {
        DBclass _DBclass;
            public DALBankDetails()
            {
                _DBclass=DBclass.GetInstance();
            }
        public int InsertBankEmpDetails(DOB.BankEmployee bankEmpDetealis,string Createby)
        {


            int i = 0;

            try
            {
                SqlParameter[] sqlparams ={
                                           

                                            new SqlParameter("@Employeeid    ",bankEmpDetealis.Employeeid),
                                            new SqlParameter("@Name          ",bankEmpDetealis.Name),
                                            new SqlParameter("@AC            ",bankEmpDetealis.AcountNO),
                                            new SqlParameter("@IFScode       ",bankEmpDetealis.IFScode),
                                            new SqlParameter("@BankName      ",bankEmpDetealis.BankName),
                                            new SqlParameter("@VendorCode    ",bankEmpDetealis.VendorCode),
                                            new SqlParameter("@Remarks       ",bankEmpDetealis.Remarks),
                                            new SqlParameter("@MonthEnd      ",bankEmpDetealis.MonthEnd),
                                            new SqlParameter("@Salarystatus  ",bankEmpDetealis.Salarystatus),
                                            new SqlParameter("@Details       ",bankEmpDetealis.Details),
                                            new SqlParameter("@CreateBY      ",Createby),





                                        };
                object obj = _DBclass.ExecuteProcedureWithParameter("InsertEmpBankDeteails", sqlparams);
                i = Convert.ToInt32(obj);
            }
            catch
            {

            }
            return i;
        }
        public int InsertBulkuploadBankEmp(DataTable Banklist,string Emp)
        {
            int i = 0;
            if(Banklist.Rows.Count>0)
            {
                 DataTable dtBankEmp = new DataTable("BankEmp");
                    dtBankEmp.Columns.Add("Id");
                    dtBankEmp.Columns.Add( "Employeeid" );
                    dtBankEmp.Columns.Add( "Name" );
                    dtBankEmp.Columns.Add( "AC" );
                    dtBankEmp.Columns.Add( "IFScode" );
                    dtBankEmp.Columns.Add( "BankName" );
                    dtBankEmp.Columns.Add( "VendorCode" );
                    dtBankEmp.Columns.Add( "Remarks" );
                    dtBankEmp.Columns.Add( "MonthEnd" );
                    dtBankEmp.Columns.Add( "Salarystatus" );
                    dtBankEmp.Columns.Add( "Details" );
                    dtBankEmp.Columns.Add( "CreateBY" );


                    int Uid = 1;
                foreach(DataRow dr in Banklist.Rows)
                {
                    dtBankEmp.Rows.Add(Uid, 
                        
                        dr["Employeeid"],
                        dr["Name"],
                        dr["Accout Numver"],
                        dr["IFC Code"],
                        dr["BankName"],
                        dr["VenderCode"],
                        dr["Remarks"],
                        dr["MonthEnd"],
                        dr["SalaryStatus"],
                        dr["Details"],
                        dr["CreateBY"]);
                        Uid++;
                }
            
            try{
                SqlParameter[] parms={
                                         new SqlParameter("@BankEmpList",dtBankEmp),
                                         new SqlParameter("@Createby",Emp)
                                          
                                     };
                object obj = _DBclass.ExecuteProcedureWithParameter("InsertBulkupalodEmpBankDeteails", parms);
                i = Convert.ToInt32(obj);
            }catch
            {

            }
            }
            return i;
        }


    }
}
