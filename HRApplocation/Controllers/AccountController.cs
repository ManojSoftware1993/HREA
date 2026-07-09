using Demo.Security;
using HRApplocation.Models;
using log4net;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using System.Web.Security;
using System.Web.UI.WebControls;

namespace HRApplocation.Controllers
{
    public class AccountController : Controller
    {
        private static readonly ILog Log = LogManager.GetLogger(typeof(AccountController));
        BAL.Employee empBL = new BAL.Employee();
       
     //   Permisions psm = new Permisions();
        //
        // GET: /Account/

        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            //ViewBag.ReturnUrl = returnUrl;
            //if (Session["Name"] != null)
            //    return RedirectToAction("Index", "Home");
            //else
            //    return View();
            try
            {
                EnsureLoggedOut();
                LoginViewModel objLogin = new LoginViewModel();
                Random objRandom = new Random();


                objLogin.hdrandomSeed = FormsAuthentication.HashPasswordForStoringInConfigFile(Convert.ToString(objRandom.Next()), "MD5");

                objLogin.ReturnUrl = returnUrl;

                return View(objLogin);


            }
            catch (Exception ex)
            {

                Log.Error("Hi I am log4net Error Level", ex);


            }
            return View();
        }
        [HttpPost]
        [AllowAnonymous]
        public ActionResult Login(LoginViewModel modelLogin, string returnUrl)
        {
            try
            {
                if (!ModelState.IsValid)
                    return View(modelLogin);

                DataSet ds = ReturnEnmployeeDeteails(modelLogin.UserId);

                if (ds.Tables.Count > 0)
                {

                    DataTable dt1 = ds.Tables["Employees"];
                    DataTable dt2 = ds.Tables["Roles"];
                    Session["MenusList"] = ds.Tables["Menus"];
                    string storedpassword = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == modelLogin.UserId.ToUpper()).Select(p => p.Field<string>("Password"))).FirstOrDefault();
                    if (ReturnHash(storedpassword, modelLogin.hdrandomSeed) == modelLogin.Password)
                    {

                        int UserId = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == modelLogin.UserId.ToUpper()).Select(p => p.Field<Int32>("EmpId"))).FirstOrDefault();
                        string Name = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == modelLogin.UserId.ToUpper()).Select(p => p.Field<string>("Name"))).FirstOrDefault();
                        string Picture = (dt1.AsEnumerable().Where(p => p.Field<string>("EmpNumber") == modelLogin.UserId.ToUpper()).Select(p => p.Field<string>("ProfilePicture"))).FirstOrDefault();

                        if (Picture != null && Picture != "")
                        {

                            Session["Picture"] = Picture;

                        }
                        else
                        {

                            Session["Picture"] = "";

                        }

                        Session["Name"] = Name;
                        Session["EmpNumber"] = modelLogin.UserId;

                        int RoleId = (dt2.AsEnumerable().Where(p => p.Field<string>("RoleName") == "Admin").Select(p => p.Field<int>("RoleId"))).FirstOrDefault();
                      

                        

                        if (RoleId > 0)
                        {
                            Session["IsAdmin"] = true;
                        }
                        else
                        {
                            Session["IsAdmin"] = false;
                        }


                        SignInRemember(modelLogin.UserId, modelLogin.IsRememberMe);
                        string strGuid = Convert.ToString(Guid.NewGuid());


                        Session["UserID"] = UserId;
                        Session["AuthenticationToken"] = strGuid;


                        Response.Cookies.Add(new HttpCookie("AuthenticationToken", strGuid));


                        return RedirectToLocal(modelLogin.ReturnUrl);

                    }
                    else
                    {
                        //Login Fail  

                        ModelState.AddModelError("ERROR", "The user name or password provided is incorrect.");


                    }

                }
                else
                {

                    ModelState.AddModelError("ERROR", "Access Denied! Invalid User");
                }
            }

            catch (Exception ex)
            {
                Log.Error("Hi I am log4net Error Level", ex);
                Log.Fatal("Hi I am log4net Fatal Level", ex);

            }
            return View(modelLogin);
        }


        #region --> Ensure Logged Out Get Method
        //GET: EnsureLoggedOut  
        private void EnsureLoggedOut()
        {

            if (Session["UserID"] != null)
                LogOff();
        }
        #endregion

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

    


     

        #region --> Logout POST Method

        [HttpPost]
        public ActionResult LogOff()
        {
           
            try
            {

                //Removing Session
                Session.Abandon();
                Session.Clear();
                Session.RemoveAll();
                FormsAuthentication.SignOut();
                //Removing ASP.NET_SessionId Cookie
                if (Request.Cookies["ASP.NET_SessionId"] != null)
                {
                    Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                    Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-10);
                }

                if (Request.Cookies["AuthenticationToken"] != null)
                {
                    Response.Cookies["AuthenticationToken"].Value = string.Empty;
                    Response.Cookies["AuthenticationToken"].Expires = DateTime.Now.AddMonths(-10);
                }

                return RedirectToAction("Login", "Account");
            }
            catch (Exception ex)
            {
                Log.Error("Hi I am log4net Error Level", ex);
                Log.Fatal("Hi I am log4net Fatal Level", ex);
                throw;
            }
        }
        #endregion

        public ActionResult Denied()
        {
            ViewBag.IsAdmin = false;
            return View("AccessDenied");
        }

        #region --> Sing IN Async GET Method
        //GET: SignInAsync     
        private void SignInRemember(string userName, bool isPersistent = false)
        {

            FormsAuthentication.SignOut();


            FormsAuthentication.SetAuthCookie(userName, isPersistent);
        }

        #endregion

        #region --> RedirectToLocal GET Method
        //GET: RedirectToLocal  
        private ActionResult RedirectToLocal(string returnUrl)
        {
            try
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

            catch (Exception ex)
            {
                Log.Error("Hi I am log4net Error Level", ex);
                Log.Fatal("Hi I am log4net Fatal Level", ex);
                throw;
            }
        }
        #endregion

        #region --> Campare
        // ReturnHash
        [NonAction]
        public string ReturnHash(string strPassword, string token)
        {

            string strHash = null;
            string RandomNo = token;
#pragma warning disable 618
            return strHash = FormsAuthentication.HashPasswordForStoringInConfigFile((RandomNo + strPassword.ToUpper()), "MD5");
#pragma warning restore 618
        }
        #endregion

        #region--> Get Mothed to EmployeeDetails
        public DataSet ReturnEnmployeeDeteails(string userName)
        {
            DataSet dsEmployeeDeatails = new DataSet();

            dsEmployeeDeatails = empBL.GetEmployeeDetails(userName);

            return dsEmployeeDeatails;
        }
        #endregion
    }
}
