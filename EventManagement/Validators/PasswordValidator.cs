using System.ComponentModel.DataAnnotations;

namespace EventManagement.Validators
{
    [AttributeUsage(AttributeTargets.Property)]
    public class PasswordValidator : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if(value is string password)
            {
                if (!password.Any(char.IsUpper)) return new ValidationResult("Password must contain at least 1 uppercase");
                if (!password.Any(char.IsLower)) return new ValidationResult("Password must contain at least 1 lowercase");
                if (!password.Any(char.IsDigit)) return new ValidationResult("Password must contain at least 1 digit");


                return ValidationResult.Success;
            }

            return new ValidationResult("PasswordValidator can only be used on a string!");

        }
    }
}
