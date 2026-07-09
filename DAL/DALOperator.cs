using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DOB;
using System.Data;
using System.Data.SqlClient;
namespace DAL
{
    public class DALOperator
    {
        DBclass _DBClass;
        public DALOperator()
        {
            _DBClass = DBclass.GetInstance();
        }
        public List<Education> GetEducation()
        {
            List<Education> ListEducation = new List<Education>();
            DataSet ds = new DataSet();
            try
            {
              
                ds = _DBClass.ExecuteProcedureForDataSet1("Usp_Qualification");

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ListEducation.Add(new DOB.Education
                    {
                        EducationId = Convert.ToInt32(dr["Id"]),
                        EducationName = Convert.ToString(dr["Name"]),
                    });
                }
            }catch(Exception ex)
            {

            }
            return ListEducation;
        }
        public DataTable GetCourse(int EducationId)
        {
            List<Course> ListCourse = new List<Course>();
            DataTable dt = new DataTable();
            try
            {
              SqlParameter[] parms={
                                       new SqlParameter("@Cid",EducationId)
                                   };
              dt = _DBClass.ExecuteProcedureWithParameterForDataTable1("Usp_Course", parms);

              
            }catch(Exception ex)
            {

            }
            return dt;
        }
          public List<State> GetState()
        {
            List<State> ListState = new List<State>();
            DataSet ds = new DataSet();
            try
            {
              
                ds = _DBClass.ExecuteProcedureForDataSet1("getstate");

                foreach (DataRow dr in ds.Tables[0].Rows)
                {
                    ListState.Add(new DOB.State
                    {
                        StateId = Convert.ToInt32(dr["Id"]),
                        StateName = Convert.ToString(dr["state"]),
                    });
                }
            }catch(Exception ex)
            {

            }
            return ListState;
        }
          public List<University> GetUniversity()
          {
              List<University> ListUniversity = new List<University>();
              DataSet ds = new DataSet();
              try
              {

                  ds = _DBClass.ExecuteProcedureForDataSet1("Usp_University");

                  foreach (DataRow dr in ds.Tables[0].Rows)
                  {
                      ListUniversity.Add(new DOB.University
                      {
                          UniversityId = Convert.ToInt32(dr["Id"]),
                          UniversityName = Convert.ToString(dr["Name"]),
                      });
                  }
              }
              catch (Exception ex)
              {

              }
              return ListUniversity;
          }
        public DataTable GetDistrict(int StateId)
        {
            List<District> ListDistrict=new List<District>();
            DataTable dt = new DataTable();
            try{
                SqlParameter[] parms={
                                       new SqlParameter("@stateid",StateId)
                                   };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable1("getdist", parms);

               
            }catch(Exception ex)
            {

            }
            return dt;
        }
          public DataTable GetMandal(int DistrictId)
        {
            List<Mandal> ListMandal=new List<Mandal>();
            DataTable dt = new DataTable();
            try{
                SqlParameter[] parms={
                                       new SqlParameter("@DistrictId",DistrictId)
                                   };
                dt = _DBClass.ExecuteProcedureWithParameterForDataTable1("getmandal", parms);

               
            }catch(Exception ex)
            {

            }
            return dt;
        }
          public DataTable GetVillage(int MandalId)
        {
            List<Village> ListVillage=new List<Village>();
            DataTable ds = new DataTable();
            try{
                SqlParameter[] parms={
                                       new SqlParameter("@MandelID",MandalId)
                                   };
                  ds = _DBClass.ExecuteProcedureWithParameterForDataTable1("getVillage",parms);

               
            }catch(Exception ex)
            {

            }
            return ds;
        }
          public List<Religion> GetReligions()
          {
              List<Religion> ListReligion = new List<Religion>();
              DataSet ds = new DataSet();
              try
              {

                  ds = _DBClass.ExecuteProcedureForDataSet1("GetReligions");

                  foreach (DataRow dr in ds.Tables[0].Rows)
                  {
                      ListReligion.Add(new DOB.Religion
                      {
                          id = Convert.ToInt32(dr["Id"]),
                          ReligionName = Convert.ToString(dr["Religions"]),
                      });
                  }
              }
              catch (Exception ex)
              {

              }
              return ListReligion;
          }
          public List<BloodGroup> GetBloodGroup()
          {
              List<BloodGroup> ListBloodGroup = new List<BloodGroup>();
              DataSet ds = new DataSet();
              try
              {

                  ds = _DBClass.ExecuteProcedureForDataSet1("GetBloodGroup");

                  foreach (DataRow dr in ds.Tables[0].Rows)
                  {
                      ListBloodGroup.Add(new DOB.BloodGroup
                      {
                          Id = Convert.ToInt32(dr["Id"]),
                          BloodGroupName = Convert.ToString(dr["BloodGroup"]),
                      });
                  }
              }
              catch (Exception ex)
              {

              }
              return ListBloodGroup;
          }
          public List<Route> GetRoute()
          {
              List<Route> ListRoute = new List<Route>();
              DataSet ds = new DataSet();
              try
              {

                  ds = _DBClass.ExecuteProcedureForDataSet1("Opr_GetRoutes");

                  foreach (DataRow dr in ds.Tables[0].Rows)
                  {
                      ListRoute.Add(new DOB.Route
                      {
                          RouteId = Convert.ToInt32(dr["Id"]),
                          RouteName = Convert.ToString(dr["RouteName"]),
                      });
                  }
              }
              catch (Exception ex)
              {

              }
              return ListRoute;
          }
          public DataTable GetBoardingPoint(int RouteId)
          {
            
              DataTable ds = new DataTable();
              try
              {
                  SqlParameter[] parms ={
                                       new SqlParameter("@Rountid",RouteId)
                                   };
                  ds = _DBClass.ExecuteProcedureWithParameterForDataTable1("Opr_BoardingPoint", parms);


              }
              catch (Exception ex)
              {

              }
              return ds;
          }
        public string GetDetailsbyOperator(string Operatorid)
          {
              string EmpName = string.Empty;
              DataTable dt = new DataTable();
              try
              {
                  SqlParameter[] parms ={
                                            new SqlParameter("@OperatorId",Operatorid)

                                       };
                  dt = _DBClass.ExecuteProcedureWithParameterForDataTable1("GetDetailsbyOperator", parms);
                  EmpName = dt.Rows[0][0].ToString();
              }catch(Exception ex)
              {

              }
              return EmpName;
          }
        public int InsertOperatorDetails(Operator RefOperator)
          {
              int i = 0;
            try
            {
                SqlParameter[] Parms ={
                                          new SqlParameter("@EmpID" ,RefOperator.EmpID),                  
                                                           new SqlParameter("@EmpName",RefOperator.EmpName),
                                                           new SqlParameter("@MaritalStatus",RefOperator.MaritalStatus),
                                                           new SqlParameter("@EmailID ",RefOperator.PersonalEmailID),
                                                           new SqlParameter("@ContactNo ",RefOperator.ContactNo),
                                                           new SqlParameter("@Qualification ",RefOperator.Educations[0].EducationId),
                                                           new SqlParameter("@Education ",RefOperator.Educations[0].EducationId),
                                                          // new SqlParameter("@EducationStatus",RefOperator.CourseType),
                                                           new SqlParameter("@Course",Convert.ToString(RefOperator.Courses[0].CourseId)),
                                                           new SqlParameter("@UniversityInstitute",RefOperator.UniversityInstitute),
                                                           new SqlParameter("@PassingOutYear",RefOperator.PassingOutYear),
                                                           new SqlParameter("@CourseType",RefOperator.CourseType),
                                                        //   new SqlParameter("@Major ",RefOperator.Major),
                                                           new SqlParameter("@FatherName",RefOperator.FatherName),
                                                           new SqlParameter("@MotherName",RefOperator.MotherName),
                                                           new SqlParameter("@Spousename",RefOperator.SpouseName),
                                                           new SqlParameter("@EmergencyContactNo",RefOperator.EmergencyContactNo),
                                                           new SqlParameter("@EmergencyContactPerson",RefOperator.EmergencyContactPerson),
                                                           new SqlParameter("@BloodGroup",RefOperator.BloodGroupid),
                                                           new SqlParameter("@Religion",RefOperator.Religionid),
                                                           new SqlParameter("@PresentAddress",RefOperator.PresentAddress),
                                                           new SqlParameter("@PresentState",RefOperator.PresentState),
                                                           new SqlParameter("@PresentDistrict",RefOperator.PresentDistrict),
                                                           new SqlParameter("@PresentMandal",RefOperator.PresentMandal),
                                                           new SqlParameter("@PresentCityVillage",RefOperator.PresentCityVillage),
                                                           new SqlParameter("@NearestMajorLocation ",RefOperator.NearestMajorLocation),
                                                           new SqlParameter("@NearestBustop",RefOperator.NearestBustop),
                                                           new SqlParameter("@PresentLandmark",RefOperator.Landmark),
                                                           new SqlParameter("@PresentPincode",RefOperator.PresentPincode),
                                                           new SqlParameter("@PermanentAddress",RefOperator.PermanentAddress),
                                                           new SqlParameter("@PermanentState",RefOperator.PermanentState),
                                                           new SqlParameter("@PermanentDistrict",RefOperator.PermanentDistrict),
                                                           new SqlParameter("@PermanentMandal",RefOperator.PermanentMandal),
                                                           new SqlParameter("@PermanentCityVillage",RefOperator.PermanentCityVillage),
                                                           new SqlParameter("@PNearestMajorLocation",RefOperator.PNearestMajorLocation),
                                                           new SqlParameter("@PNearestBustop",RefOperator.PNearestBustop),
                                                           new SqlParameter("@PermanentLandmark",RefOperator.PLandmark),
                                                           new SqlParameter("@PermanentPincode",RefOperator.PermanentPincode),
                                                           new SqlParameter("@BoardingPoint",RefOperator.BoardingPoint),
                                                           new SqlParameter("@RouteName",RefOperator.RouteName),
                                                           new SqlParameter("@AadharNo",RefOperator.AadharNo),
                                                           new SqlParameter("@CreatedBy",RefOperator.CreatedBy)
                                        };
                                   DataTable dt=_DBClass.ExecuteProcedureWithParameterForDataTable1("InsertOperator", Parms);
                                   i = Convert.ToInt32( dt.Rows[0][0] );
                        }catch(Exception ex)
                        {

                            throw ex;        
                        }               
                          return i;     
                      }
    }
}
