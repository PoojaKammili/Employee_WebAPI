using System.ComponentModel.DataAnnotations;

namespace Employee_Management_API.DTOs
{
    public class UpdateEmployeeDTO
    {
        public int? Age { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string? Email { get; set; }

        public string? Department { get; set; }

        [Range(1000, 100000, ErrorMessage = "Salary should be between 1000 and 100000")]
        public decimal? Salary { get; set; }
    }
}
