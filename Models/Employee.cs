using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagementWinForms.Models
{
    public class Employee
    {
        [Key]
        public int Id { get; set; }
        public string NameAR { get; set; }
        public string NameEN { get; set; }
        public string Gender { get; set; }
        public string MobileNo { get; set; }
        public string Department { get; set; } // This is now a string
        public string Section { get; set; }    // This is now a string
    }
}