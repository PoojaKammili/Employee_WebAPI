using System.ComponentModel.DataAnnotations;
using Employee_Management_API.Custom_Validation;

namespace Employee_Management_API.DTOs
{
    public class CreateEmployeeDTO
    {
        [Required]
        [MinLength(5)]
        public string Name { get; set; }

        [AgeValidation]
        public int Age { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string Department { get; set; }

        [Range(1000, 100000)]
        public decimal Salary { get; set; }
    }
}