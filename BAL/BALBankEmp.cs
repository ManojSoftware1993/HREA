using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DOB;
using System.Data;
namespace BAL
{
    public class BALBankEmp
    {
      
        DALBankDetails _BankEmp = new DALBankDetails();
        public int InsertBankEmpDetails(DOB.BankEmployee bankEmp,string CreateBy)
        {
            return _BankEmp.InsertBankEmpDetails(bankEmp, CreateBy);
        }
        public int InsertBulkuploadBankEmp(DataTable BankEmp,string CreateBy)
        {
            return _BankEmp.InsertBulkuploadBankEmp(BankEmp, CreateBy);
        }
    }
}
