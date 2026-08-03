using System.ComponentModel.DataAnnotations;

namespace DBPractice.Validation
{
    public class CgpaValidation:ValidationAttribute
    {
        protected override ValidationResult IsValid(object? value, ValidationContext vc)
        {
            if (value != null && value.ToString().EndsWith("@tecch.com"))
            {
                return ValidationResult.Success;
            }
            else
            {
                return new ValidationResult("Error");
            }
        }
    }
}
