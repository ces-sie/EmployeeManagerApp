using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EmployeeManagerApp.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Full Name")]
        public required string FullName { get; set; }

        [Required]
        public required string Department { get; set; }

        [Range (1, 1000000)]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Salary { get; set; }
    }
}
