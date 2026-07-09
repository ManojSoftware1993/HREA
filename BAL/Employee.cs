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
    public class Employee
    {
        DAL.Employee empDAL = new DAL.Employee();

        public DataSet GetLogin(string username, string password)
        {
            return empDAL.GetLogin(username, password);
        }
        public DataSet GetEmployeeDetails(string employeeid)
        {

            return empDAL.GetEmployeeDetails(employeeid);

        }
        public List<Menus> GetMenus()
        {
            return empDAL.GetMenus();
        }

        public string UpsertEmployee(DOB.Employee emp, string type)
        {
            string ret = string.Empty;
            try
            {
                if (empDAL.UpsertEmployee(emp, type))
                {
                    ret = "Inserted Succesfully";
                }
            }
            catch (Exception ex)
            {
                ret = ex.Message;
            }
            return ret;
        }
        public DOB.Employee SearchForEmpMenu(string username)
        {
            return empDAL.SearchForEmpMenu(username);
        }
        public DataTable SearchForEmployee(string empNumber, string empName)
        {
            return empDAL.SearchForEmployee(empNumber, empName);
        }

        public string AssignMenus(Menus menus, string empNumber)
        {
            string ret = string.Empty;
            try
            {
                if (empDAL.AssignMenus(menus, empNumber))
                {
                    ret = "Assigned Menus to Employee(" + empNumber + ") Succesfully. Please search again to check";
                }

            }
            catch (Exception ex)
            {
                ret = ex.Message;
            }
            return ret;
        }
    }
}
