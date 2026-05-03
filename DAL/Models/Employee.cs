using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace DAL.Models
{
    public class Employee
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
