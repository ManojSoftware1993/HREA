using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Data.SqlClient;

namespace DAL
{
    public class DALReports
    {
        DBclass _DBclass;
        public DALReports()
        {
            _DBclass = DBclass.GetInstance();
        }
        public DataTable GetBankDeteails(string PostedDate)
        {
            DataTable dt = new DataTable();

            try
            {
                SqlParameter[] parms={
                                         new SqlParameter("@PostedDate",PostedDate),
                                     };
                dt = _DBclass.ExecuteProcedureWithParameterForDataTable("GetEmployee", parms);
            }catch
            {

            }
            return dt;
        }
        public DataTable LeaveSurve(string Status)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] parms ={
                                          new SqlParameter("@UpdateStatus",Status),
                                     };
                dt = _DBclass.ExecuteProcedureWithParameterForDataTable1("LeaveSurveReport", parms);
            }catch
            {

            }
            return dt;
        }
          public DataTable GetOperator()
        {
            DataTable dt = new DataTable();
            DataSet ds = new DataSet();
            try
            {

                ds = _DBclass.ExecuteProcedureForDataSet1("HR_GetOperatorDetails");
                dt = ds.Tables[0];
            }catch
            {

            }
            return dt;
        }
    }
}
