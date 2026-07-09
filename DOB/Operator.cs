using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DOB
{
   public class Operator
    {  
       [Required]
        public string EmpID                   { get;set; }
       [Required]
        public string EmpName                 { get;set; }
        public string MaritalStatus           { get;set; }
        public string PersonalEmailID         { get;set; }
        public string ContactNo               { get;set; }
        public string Education               { get;set; }
        public string Course                  { get; set; }
        public string CourseType              { get; set; }
        public string UniversityInstitute     { get; set; }
        public string PassingOutYear          { get; set; }
        public string Major                   { get;set; }
        public string FatherName              { get;set; }
        public string MotherName              { get;set; }
        public string SpouseName              { get;set; }
        public string EmergencyContactNo      { get;set; }
        public string EmergencyContactPerson  { get;set; }
        public int BloodGroupid              { get;set; }
        public int Religionid                { get;set; }
        public string PresentAddress          { get;set; }
        public int PresentState           { get;set; }
        public int PresentDistrict        { get;set; }
        public int PresentMandal           { get;set; }
        public int PresentCityVillage      { get;set; }
        public string NearestMajorLocation    { get;set; }
        public string NearestBustop           { get;set; }
        public string Landmark                { get;set; }
        public string PresentPincode          { get;set; }
        public string PermanentAddress        { get;set; }
        public int PermanentState          { get;set; }
        public int PermanentDistrict       { get;set; }
        public int PermanentMandal         { get;set; }
        public int PermanentCityVillage    { get;set; }
        public string PNearestMajorLocation   { get;set; }
        public string PNearestBustop          { get;set; }
        public string PLandmark               { get;set; }
        public string PermanentPincode        { get;set; }
        public string BoardingPoint           { get;set; }
        public string RouteName               { get;set; }
        public string AadharNo                { get; set; }
        public string CreatedBy { get; set; }

        public List<State> States             { get; set; }
        public List<Mandal> Mandals           { get; set; }
        public List<District> Districts       { get; set; }
        public List<Village> Villages         { get; set; }
        public List<Education> Educations     { get; set; }
        public List<Course> Courses           { get; set; }
        public List<Religion> Religions       { get; set; }
        public List<BloodGroup> BloodGroups   { get; set; }

        public List<Route> Routes                 { get; set; }
        public List<BoardingPoint> BoardingPoints { get; set; }
        public List<University> Univesities { get; set; }

    }
    public class State
    {
        public int StateId        { get; set; }
        public string StateName   { get; set; }
    }
    public class District
    {
        public int DistrictId      { get; set; }
        public string DistrictName { get; set; }
    }
    public class Mandal
    {
        public int MandalId       { get; set; }
        public string MandalName  { get; set; }
    }
    public class Village
    {
        public int VillageId { get; set; }
        public string VillageName { get; set; }

    }
    public class Education
    {
        public int EducationId      { get; set; }
        public string EducationName { get; set; }
    }
    public class Course
    {
        public int CourseId        { get; set; }
        public string CourseName { get; set; }
         
    }
    public class Route
    {
        public int RouteId { get; set; }
        public String RouteName { get; set; }
    }
    public class University
    {
        public int UniversityId {get;set;}
        public String UniversityName { get; set; }
    }
    public class BoardingPoint
    {
        public int BoardingId { get; set; }
        public string BoardingName { get; set; }
    }
    public class BloodGroup
    {
        public int Id { get;set; }
        public string BloodGroupName { get; set; }
    }
    public class Religion
    {
        public int id { get; set; }
        public string ReligionName { get; set; }
    }

}
