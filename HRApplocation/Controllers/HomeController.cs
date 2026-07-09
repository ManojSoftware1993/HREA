using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BAL;
using DOB;
using System.Data;
using System.IO;
using System.Security.Claims;
using HRApplocation.Util;
using System.Web.Security;
using log4net;

namespace HRApplocation.Controllers
{
    public class HomeController : Controller
    {
        //
        // GET: /Home/
        // Permisions psm = new Permisions();

        private static readonly ILog Log = LogManager.GetLogger(typeof(HomeController));

        BAL.Employee emp = new BAL.Employee();
        
      
       
        public ActionResult Index()
        {
            if (Session["EmpNumber"] != null)
                return View();
            else
                return RedirectToAction("Login", "Account", new { area = "" });
        }
        public ActionResult NewID()
        {
            DOB.Employee model = new DOB.Employee();
            DataTable emptyTable = new DataTable();
            model.EmployeeList = emptyTable;
            return View(model);
        }

        public ActionResult UserProfile()
        {
            DOB.Employee model = new DOB.Employee();
            string EmpNumber = Session["EmpNumber"].ToString();
            DataTable empTable = emp.SearchForEmployee(EmpNumber, "");
            model.EmpNumber = EmpNumber;
            if (empTable.Rows.Count > 0)
            {
                foreach (DataRow dr in empTable.Rows)
                {
                    model.Name = dr["Name"].ToString();
                    model.Password = dr["Password"].ToString();
                    model.RoleName = dr["RoleName"].ToString();
                    model.Designation = dr["Designation"].ToString();
                    model.ProfilePicture = dr["ProfilePicture"].ToString();
                }
            }
            return View(model);
        }
        public ActionResult UpdateUserProfile(DOB.Employee empModel, HttpPostedFileBase file)
        {
            DOB.Employee model = new DOB.Employee();
            if (file != null)
            {
                MemoryStream target = new MemoryStream();
                file.InputStream.CopyTo(target);
                byte[] data = target.ToArray();
                String profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;
                empModel.ProfilePicture = profilePic;
            }
            string ret = emp.UpsertEmployee(empModel, "Update");

            DataTable empTable = emp.SearchForEmployee(empModel.EmpNumber, "");
            model.EmpNumber = empModel.EmpNumber;
            if (empTable.Rows.Count > 0)
            {
                foreach (DataRow dr in empTable.Rows)
                {
                    model.Name = dr["Name"].ToString();
                    model.Password = dr["Password"].ToString();
                    model.RoleName = dr["RoleName"].ToString();
                    model.Designation = dr["Designation"].ToString();
                    model.ProfilePicture = dr["ProfilePicture"].ToString();
                }
            }

            return View("UserProfile", model);
        }
        public ActionResult RegisterUser(DOB.Employee model, HttpPostedFileBase file)
        {
          
            //DOB.Employee model = new DOB.Employee();
            //DataTable emptyTable = new DataTable();
            //model.EmployeeList = emptyTable;

          //  return View("NewID", model);


            try
            {

                if (!ModelState.IsValid)
                    return View(model);

                DOB.Employee objEmp = new DOB.Employee();

                MemoryStream target = new MemoryStream();
                file.InputStream.CopyTo(target);
                byte[] data = target.ToArray();
                String profilePic = Convert.ToBase64String(data);
                profilePic = "data:image/jpeg;base64," + profilePic;

                

                objEmp.Password = FormsAuthentication.HashPasswordForStoringInConfigFile(Convert.ToString(model.Password), "MD5");

                objEmp.RoleName = model.RoleName;
                objEmp.Designation = model.Designation;
                objEmp.EmpNumber=model.EmpNumber;
                objEmp.Name = model.Name;
                objEmp.ProfilePicture = profilePic;
                objEmp.IsActive = true;
                objEmp.CreatedBy = model.EmpNumber; //Session["EmpNumber"].ToString();

                string ret = emp.UpsertEmployee(objEmp, "Insert");
                if (ret!="")
                {
                    TempData["mgs"] = "Sucess";
                    TempData["Alert"] = "Sucessfully User Created!!!";
                    return RedirectToAction("NewID");
                }
                else
                {
                    ModelState.AddModelError("ERROR", "Already Exists This Employee !!!");
                }


            }
            catch (Exception ex)
            {
                Log.Error("Error Level", ex);
                Log.Fatal("Fatal Level", ex);
            }
          
            return View(model);
        }

        public ActionResult SearchForEmployee(DOB.Employee model)
        {
            DataTable emptyTable = emp.SearchForEmployee(model.EmpNumber, model.Name);
            model.EmployeeList = emptyTable;
            return View("NewID", model);
        }
        [HttpPost]
        public ActionResult DeleteEmployee(string EmpNumber, string roleName)
        {
            DOB.Employee model = new DOB.Employee();
            string retStr = string.Empty;
            if (EmpNumber != null)
            {
                model.EmpNumber = EmpNumber;
                model.RoleName = roleName;
                model.IsActive = false;
                emp.UpsertEmployee(model, "Delete");
                retStr = "Deleted Succesfully";
            }
            return Json(retStr, JsonRequestBehavior.AllowGet);
        }
        public ActionResult Menus()
        {
            ViewBag.ResultMessage = "";
            var identity = (System.Security.Claims.ClaimsIdentity)User.Identity;
            if ((Convert.ToBoolean(Session["IsAdmin"])))
            {
                ViewBag.IsAdmin = true;
                var menus = emp.GetMenus();
                return View(menus);
            }
            else
            {
                return RedirectToAction("Denied", "Account", new { area = "" });
            }

        }
        [HttpPost]
        public ActionResult AssignMenus(Menus menus, string search)
        {
            ViewBag.ResultMessage = "";
            if (!(Convert.ToBoolean(Session["IsAdmin"])))
            {
                // We restricted that Admin can't able to change Menu's to another Admin.
                return RedirectToAction("Denied", "Account", new { area = "" });
            }
            else
            {
                string ret = emp.AssignMenus(menus, search);
                var menu = emp.GetMenus();
                ViewBag.ResultMessage = ret;
                return View("Menus", menu);
            }

        }
        public ActionResult SearchForEmp(string ID)
        {
            ViewBag.ResultMessage = "";
            Session["SearchAdmin"] = "";
            DOB.Employee Empacces = emp.SearchForEmpMenu(ID);
            if (Empacces != null)
            {
                if (Empacces.RoleName == "Admin")
                {
                    Session["SearchAdmin"] = "Admin";
                }
            }
            return Json(Empacces, JsonRequestBehavior.AllowGet);

        }

    }
}
