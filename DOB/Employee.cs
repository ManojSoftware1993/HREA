using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.Data;
namespace DOB
{
    public class Employee
    {
        public int EmpId { get; set; }
        [Required(ErrorMessage = "Employee Id is Required")]
        public string EmpNumber { get; set; }
        public string Name { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
        [Required(ErrorMessage = "Password is Required")]
        public string Password { get; set; }
        public string RoleName { get; set; }
        public List<Role> Roles { get; set; }
        public List<Menus> Menuss { get; set; }
        public string ProfilePicture { get; set; }
        public DataTable EmployeeList { get; set; }
        public string Designation { get; set; }

    }
    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
        public bool IsActive { get; set; }
        public string CreatedBy { get; set; }
        public string ModifiedBy { get; set; }
    }
}
