using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace EmployeeManagementApp.Models;

public class AlphaOnlyAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value == null || string.IsNullOrWhiteSpace(value.ToString()))
        {
            return ValidationResult.Success;
        }

        var stringValue = value.ToString()!;
        if (Regex.IsMatch(stringValue, @"^[a-zA-Z\s]+$"))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult(ErrorMessage ?? "Only alphabets and spaces are allowed.");
    }
}

