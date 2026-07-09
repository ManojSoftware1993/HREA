using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOB;
namespace DAL
{
    public class Employee
    {
     DBclass _DBClass;
     public Employee()
         {
             _DBClass = DBclass.GetInstance();
         }
       
        public DataSet GetLogin(string username, string password)
        {
            DataSet ds = new DataSet();           
            try
            {
                SqlParameter[] sqlParams = { 
                                               new SqlParameter("@Username", username),            
                                               new SqlParameter("@Password", password)                                              
                                            };
                ds = _DBClass.ExecuteProcedureWithParameterForDataSet("Login", sqlParams);
               
                if (ds.Tables.Count > 0)
                {
                    ds.Tables[0].TableName = "Employees";
                    ds.Tables[1].TableName = "Roles";
                    ds.Tables[2].TableName = "Menus";
                    
                }               

            }
            catch (Exception ex)
            {

            }
            return ds;
          
        }
        public DataSet GetEmployeeDetails(string employeeId)
        {

            List<DOB.Employee> listEmp = new List<DOB.Employee>();
            DataSet ds = new DataSet();
            try
            {

                SqlParameter[] sqlParams =  {
                                           new SqlParameter( "@Employeeid", employeeId ),


                                       };

                ds = _DBClass.ExecuteProcedureWithParameterForDataSet("Login", sqlParams);

                if (ds.Tables.Count > 0)
                {
                    ds.Tables[0].TableName = "Employees";
                    ds.Tables[1].TableName = "Roles";
                    ds.Tables[2].TableName = "Menus";

                }
            }
            catch (Exception e)
            {
                ds = null;
                throw new Exception(e.Message);
            }

            return ds;

        }

        public List<Menus> GetMenus()
        {
             DataSet ds = new DataSet();
            
                 ds = _DBClass.ExecuteProcedureForDataSet("GetMenus");
                 Menus objEmp = new Menus();
                 List<Menus> MenuList = new List<Menus>();
                 foreach (DataRow dr in ds.Tables[0].Rows)
                 {
                     MenuList.Add(new Menus { Menu = Convert.ToString(dr["Menu"]), MenuId = Convert.ToInt32(dr["MenuId"]), ParentMenuId = Convert.ToInt32(dr["ParentMenuId"]) });
                 }
                
                 return MenuList;
             
            
        }

        public DataTable SearchForEmployee(string empNum, string empName)
        {
            DataTable dt = new DataTable();
            try
            {
                SqlParameter[] sqlParams = { 
                                               new SqlParameter("@EmployeeNumber", empNum),            
                                               new SqlParameter("@EmpName", empName)                                              
                                            };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable("[GetEmployees]", sqlParams);
              

            }
            catch (Exception ex)
            {

            }

            return dt;
        }
        public DOB.Employee SearchForEmpMenu(string username)
        {
            DataSet ds = new DataSet();
            DOB.Employee objempsearch;
          
                SqlParameter[] Sqlparms ={
                                            new SqlParameter("@EmployeeNumber",username)
                                        };
                ds = _DBClass.ExecuteProcedureWithParameterForDataSet("SearchEmployeeMenus", Sqlparms);
                
                if (ds.Tables[0].Rows.Count > 0)
                {
                    objempsearch = new DOB.Employee { EmpNumber = Convert.ToString(ds.Tables[0].Rows[0]["EmpNumber"]), Name = Convert.ToString(ds.Tables[0].Rows[0]["Name"]), RoleName = Convert.ToString(ds.Tables[0].Rows[0]["RoleName"]) };
                    objempsearch.Menuss  = new List<Menus>();
                    if (ds.Tables.Count > 0)
                    {
                        foreach (DataRow dr in ds.Tables[1].Rows)
                        {
                            Menus menus = new Menus();
                            menus.MenuId = Convert.ToInt32(dr["MenuId"]);
                            menus.Menu = Convert.ToString(dr["Menu"]);
                            objempsearch.Menuss.Add(menus);
                        }
                    }
                     
                     return objempsearch;
                }
                   
                else
                {
                    return null;
                }

            
        }

        public bool UpsertEmployee(DOB.Employee emp, string type)
        {
            bool ret = false;
            try
            {
                SqlParameter[] sqlParams = { 
                                               new SqlParameter("@EmpNumber", emp.EmpNumber),            
                                               new SqlParameter("@Name", emp.Name),
                                               new SqlParameter("@Password", emp.Password),                                                
                                               new SqlParameter("@isActive", emp.IsActive),            
                                               new SqlParameter("@CreatedBy", emp.CreatedBy),
                                               new SqlParameter("@RoleName", emp.RoleName),
                                               new SqlParameter("@Action", type), 
                                               new SqlParameter("@ProfilePicture", emp.ProfilePicture),
                                               new SqlParameter("@Designation", emp.Designation)  
                                            };
                int result = Convert.ToInt16(_DBClass.ExecuteProcedureWithParameter("UpsertEmployees", sqlParams));
                ret = true;

            }
            catch (Exception ex)
            {

            }         

            return ret;
        }

        public bool AssignMenus(Menus menus, string empNumber)
        {
            bool ret = false;
          
                if(menus.SelectedGroups.Length>0)
                {
                    DataTable dtMenus = new DataTable("Menus");
                    dtMenus.Columns.Add("Id");
                    dtMenus.Columns.Add("MenuId");
                    int Uid = 1;
                    foreach(int mId in menus.SelectedGroups)
                    {
                        dtMenus.Rows.Add(Uid, mId);
                        Uid++;
                    }
                    SqlParameter[] parms ={
                                              new SqlParameter("@EmpNumber",empNumber),
                                              new SqlParameter("@MenuIdList",dtMenus)
                                         };
                    _DBClass.ExecuteProcedureWithParameter("AssignMenusToEmployee", parms);
                    

                    ret = true;
                }
            

            return ret;
        }
    
    }
}
