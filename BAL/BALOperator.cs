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
    public class BALOperator
    {
        DALOperator _Operator = new DALOperator();
        public List<Education> GetEducation()
        {
            return _Operator.GetEducation();
        }
        public DataTable GetCourse(int EducationId)
        {
            return _Operator.GetCourse(EducationId);
        }
        public List<State> GetState()
        {
            return _Operator.GetState();
        }
        public DataTable GetDistrict(int StateId)
        {
            return _Operator.GetDistrict(StateId);
        }
        public DataTable GetMandal(int DistrictId)
        {
            return _Operator.GetMandal(DistrictId);
        }
        public DataTable GetVillage(int MandalId)
        {
            return _Operator.GetVillage(MandalId);
        }
        public List<Religion> GetReligion()
        {
            return _Operator.GetReligions();
        }
        public List<BloodGroup> GetBloodGroups()
        {
            return _Operator.GetBloodGroup();
        }
        public int InsertOperatorDetails(Operator Obj)
        {
            return _Operator.InsertOperatorDetails(Obj);
        }
        public string GetDetailsbyOperator(string Operatorid)
        {
            return _Operator.GetDetailsbyOperator(Operatorid);
        }
        public List<Route> GetRoutes()
        {
            return _Operator.GetRoute();
        }
        public DataTable GetBoardingPoint(int RouteId)
        {
            return _Operator.GetBoardingPoint(RouteId);
        }
        public List<University> GetUniversity()
        {
            return _Operator.GetUniversity();
        }
    }
}
