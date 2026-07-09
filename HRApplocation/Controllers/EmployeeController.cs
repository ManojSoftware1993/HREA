using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DOB;
using BAL;
using HRApplocation.Util;
using System.Data;
using HRApplocation.Models;
namespace HRApplocation.Controllers
{
    [CheckSessionOut]
    public class EmployeeController : Controller
    {
        //
        // GET: /Employee/
        Operator objOperator = new Operator();
        BALOperator _OPerator = new BALOperator();
        Converters converter = new Converters();
        List<Course> listCourse = new List<Course>();
        List<District> listDistrict = new List<District>();
        List<Mandal> listMandal = new List<Mandal>();
        List<Village> listVillage = new List<Village>();
        List<BoardingPoint> listBoardingPoint = new List<BoardingPoint>();
        public ActionResult Index()
        {
                     
            objOperator.Educations = _OPerator.GetEducation();
            Session["Educations"] = objOperator.Educations;
            objOperator.Religions = _OPerator.GetReligion();
            Session["Religions"] = objOperator.Religions;
            objOperator.BloodGroups = _OPerator.GetBloodGroups();
            Session["BloodGroups"] = objOperator.BloodGroups;
            objOperator.Courses = listCourse;
            objOperator.States = _OPerator.GetState();
            Session["States"] = objOperator.States;
            objOperator.Routes = _OPerator.GetRoutes();
            Session["Routes"] = objOperator.Routes;
            objOperator.Univesities = _OPerator.GetUniversity();
            Session["University"] = objOperator.Univesities;
            objOperator.Districts = listDistrict;
            objOperator.Mandals = listMandal;
            objOperator.Villages = listVillage;
            objOperator.BoardingPoints = listBoardingPoint;
            return View(objOperator);
        }
        [HttpPost]
        public ActionResult Index(Operator opr)
        {
            opr.CreatedBy = Session["Name"].ToString();
            Operator Operetor = new Operator();
            Operetor.Educations = (List<Education>)Session["Educations"];
            Operetor.Religions = (List<Religion>)Session["Religions"];
            Operetor.BloodGroups = (List<BloodGroup>)Session["BloodGroups"];
            Operetor.States = (List<State>)Session["States"];
            Operetor.Courses = (List<Course>)Session["Courses"];
            Operetor.Routes = (List<Route>)Session["Routes"];
            Operetor.Univesities = (List<University>)Session["University"];
            Operetor.Courses = listCourse;
            Operetor.Districts = listDistrict;
            Operetor.Mandals = listMandal;
            Operetor.Villages = listVillage;
            Operetor.BoardingPoints = listBoardingPoint;
           
            if(ModelState.IsValid)
            {
              int i=  _OPerator.InsertOperatorDetails(opr);
                if(i>0)
                {
                    ModelState.AddModelError( "success", "Successfully Inserted operator Details !!!!" );
                    return View( "Index", Operetor );
                }else
                {
                    ModelState.AddModelError( "ERROR", " Faild Inserted operator Details !!!!" );
                }
                     
            }else
            {
               
            }
           
            return View("Index",Operetor);
        }
        [HttpPost]
        public ActionResult GetCourseByEducation(int EducationId)
        {
            string PlantCode = string.Empty;
            List<Course> Courselist = new List<Course>();
           


            DataTable EdtDt = _OPerator.GetCourse(EducationId);
            string retStr = string.Empty;
            if (EdtDt.Rows.Count > 0)
            {
                foreach (DataRow dr in EdtDt.Rows)
                {
                    Courselist.Add(new Course { CourseId = Convert.ToInt32(dr["id"]), CourseName = Convert.ToString(dr["Name"]) });
                }
                objOperator.Courses = Courselist;
                Session["Courses"] = Courselist;
                retStr = converter.ConvertToJson(EdtDt);
            }

            return Json(retStr, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult GetDistrictByState(int StateId)
        {
            string PlantCode = string.Empty;
            List<District> Districtlist = new List<District>();



            DataTable DISTDt = _OPerator.GetDistrict(StateId);
            string retStr = string.Empty;
            if (DISTDt.Rows.Count > 0)
            {
                foreach (DataRow dr in DISTDt.Rows)
                {
                    Districtlist.Add(new District { DistrictId = Convert.ToInt32(dr["ID"]), DistrictName = Convert.ToString(dr["DIST"]) });
                }
                objOperator.Districts = Districtlist;
                Session["Districts"] = Districtlist;
                retStr = converter.ConvertToJson(DISTDt);
            }

            return Json(retStr, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult GetMandalByDistrict(int DistrictId)
        {
            string PlantCode = string.Empty;
            List<Mandal> Mandallist = new List<Mandal>();



            DataTable MALDt = _OPerator.GetMandal(DistrictId);
            string retStr = string.Empty;
            if (MALDt.Rows.Count > 0)
            {
                foreach (DataRow dr in MALDt.Rows)
                {
                    Mandallist.Add(new Mandal { MandalId = Convert.ToInt32(dr["id"]), MandalName = Convert.ToString(dr["MANDAL"]) });
                }
                objOperator.Mandals = Mandallist;
                Session["Mandals"] = Mandallist;
                retStr = converter.ConvertToJson(MALDt);
            }

            return Json(retStr, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult GetVillageByMandal(int MandalId)
        {
            string PlantCode = string.Empty;
            List<Village> Villagelist = new List<Village>();



            DataTable VgeDt = _OPerator.GetVillage(MandalId);
            string retStr = string.Empty;
            if (VgeDt.Rows.Count > 0)
            {
                foreach (DataRow dr in VgeDt.Rows)
                {
                    Villagelist.Add(new Village { VillageId = Convert.ToInt32(dr["ID"]), VillageName = Convert.ToString(dr["VILLAGE"]) });
                }
                objOperator.Villages = Villagelist;
                Session["Villages"] = Villagelist;
                retStr = converter.ConvertToJson(VgeDt);
            }

            return Json(retStr, JsonRequestBehavior.AllowGet);
        }
        [HttpPost]
        public ActionResult GetDetailsByEmployeeid(string Employeeid)
        {
            string EmpName = _OPerator.GetDetailsbyOperator(Employeeid);
            return Json(EmpName, JsonRequestBehavior.AllowGet);
        }
        public ActionResult GetBoadingByRoute(int RouteId)
        {
            string PlantCode = string.Empty;
            List<BoardingPoint> BoardingPointlist = new List<BoardingPoint>();



            DataTable VgeDt = _OPerator.GetBoardingPoint(RouteId);
            string retStr = string.Empty;
            if (VgeDt.Rows.Count > 0)
            {
                foreach (DataRow dr in VgeDt.Rows)
                {
                    BoardingPointlist.Add(new BoardingPoint { BoardingId = Convert.ToInt32(dr["ID"]), BoardingName = Convert.ToString(dr["BoardingPoint"]) });
                }
                objOperator.BoardingPoints = BoardingPointlist;
                Session["BoardingPoint"] = BoardingPointlist;
                retStr = converter.ConvertToJson(VgeDt);
            }

            return Json(retStr, JsonRequestBehavior.AllowGet);
        }

    }
}
