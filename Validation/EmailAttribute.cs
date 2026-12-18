using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace LmsApi.Validation;
public class EmailAttribute : ValidationAttribute
{
    private static readonly Regex pattern = new(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");

    public EmailAttribute()
    {
        ErrorMessage ="Enter valid email";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if(value is null)
        {
            return ValidationResult.Success;
        }
        if(value is not string Email || !pattern.IsMatch(Email))
        {
            return new ValidationResult(ErrorMessage);
        }
        return ValidationResult.Success;
    }
    
}