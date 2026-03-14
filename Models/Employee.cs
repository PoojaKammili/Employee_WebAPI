using System.ComponentModel.DataAnnotations;
using Employee_Management_API.Custom_Validation;

namespace Employee_Management_API.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [MinLength(5, ErrorMessage = "Name should contain minimum 5 characters.")]
        public string Name { get; set; }

        [AgeValidation]
        public int Age { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Email address is important to send the details.")]
        public string Email { get; set; }

        public string Department { get; set; }

        [Range(1000, 100000, ErrorMessage = "Salary should be between 1000 and 100000")]
        public decimal Salary { get; set; }
    }
}