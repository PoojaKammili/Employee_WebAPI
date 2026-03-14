using System.ComponentModel.DataAnnotations;

namespace Employee_Management_API.Custom_Validation
{
    public class AgeValidation : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value == null)
                return new ValidationResult("Age is required");

            int age = Convert.ToInt32(value);

            if (age < 50)
            {
                return ValidationResult.Success;
            }

            return new ValidationResult("Age of an employee should always be less than 50");
        }
    }
}