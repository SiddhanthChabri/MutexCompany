using System.ComponentModel.DataAnnotations;

namespace MutexCompany.Models
{
    public class Employees
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string EmpName { get; set; }
        [Required]
        public string EmpDept { get; set; }
        public int EmpSalary { get; set; }
        public string Location { get; set; }
    }
}
