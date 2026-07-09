using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BAL;
using HREA.Models;
using System.Data;
using System.Security.Claims;
using Demo.Security;
using System.Web.Security;

namespace HREA.Controllers
{
    public class AccountController : Controller
    {
        BAL.Employee empBL = new BAL.Employee();
       
     //   Permisions psm = new Permisions();
        //
        // GET: /Account/

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            if (Session["Name"] != null)
                return RedirectToAction("Index", "Home");
            else
                return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            if (ModelState.IsValid)
            {
                DataSet ds = empBL.GetLogin(model.UserName, model.Password);

                if (ds.Tables.Count > 0)
                {
                    DataTable dt1 = ds.Tables["Employees"];
                    DataTable dt2 = ds.Tables["Roles"];
                    Session["MenusList"] = ds.Tables["Menus"];

                    string Name = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == model.UserName).Select(p => p.Field<string>("Name"))).FirstOrDefault();
                    string Picture = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == model.UserName).Select(p => p.Field<string>("ProfilePicture"))).FirstOrDefault();
                    bool isKitting = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == model.UserName).Select(p => p.Field<bool>("IsKitting"))).FirstOrDefault();
                    if (Picture != null && Picture != "")
                    {
                        Session["Picture"] = Picture;
                    }
                    else
                    {
                        Session["Picture"] = "";
                    }
                    Session["Name"] = Name;
                    Session["EmpNumber"] = model.UserName;
                    Session["IsKitting"] = isKitting;
                    int RoleId = (dt2.AsEnumerable().Where(p => p.Field<string>("RoleName") == "Admin").Select(p => p.Field<int>("RoleId"))).FirstOrDefault();

                    if (RoleId > 0)
                    {
                        Session["IsAdmin"] = true;
                    }
                    else
                    {
                        Session["IsAdmin"] = false;
                    }

                    string UserRole = dt2.Rows[0][2].ToString();
                    FormsAuthentication.SetAuthCookie(model.UserName, false);
                    if (Url.IsLocalUrl(returnUrl) && returnUrl.Length > 1 && returnUrl.StartsWith("/")
                        && !returnUrl.StartsWith("//") && !returnUrl.StartsWith("/\\"))
                    {
                        return Redirect(returnUrl);
                    }
                    else
                    {

                        if (Session["UserRole"].ToString() == "Common")
                        {
                            return RedirectToAction("DormCompliants", "Dorm");
                        }
                        else
                        {
                            return RedirectToAction("Index", "Dorm");
                        }

                    }

                }
                else
                {
                    ModelState.AddModelError("ERROR", "Invalid Password Or UserName");
                }
            }
            else
            {
                ModelState.AddModelError("ERROR", "Please Enter UserName and Password");
            }

            return View("Login");
        }

        private List<Claim> GetClaims(DataSet ds)
        {
            var claims = new List<Claim>();
            string dummyEmail = string.Empty;

            foreach (DataRow dr in ds.Tables["Employees"].Rows)
            {
                claims.Add(new Claim(ClaimTypes.Name, dr["Name"].ToString()));
                claims.Add(new Claim(ClaimTypes.Sid, dr["EmpNumber"].ToString()));
                dummyEmail = dr["EmpNumber"].ToString();
            }

            dummyEmail = dummyEmail + "@gmail.com";
            claims.Add(new Claim(ClaimTypes.Email, dummyEmail));

            string[] roles = new string[3];

            foreach (DataRow dr in ds.Tables["Roles"].Rows)
            {
                claims.Add(new Claim(DemoIdentity.RolesClaimType, dr["RoleName"].ToString()));
            }

            return claims;
        }

    


        private ActionResult RedirectToLocal(string returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpPost]
        public ActionResult LogOff()
        {
            Session.Clear();
            Session.Abandon();
            return View("Login");
        }

        public ActionResult Denied()
        {
            ViewBag.IsAdmin = false;
            return View("AccessDenied");
        }
    }
}
