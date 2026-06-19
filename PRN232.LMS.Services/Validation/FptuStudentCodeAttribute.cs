using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace PRN232.LMS.Services.Validation
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public sealed class FptuStudentCodeAttribute : ValidationAttribute
    {
        private static readonly Regex Pattern = new(
            @"^(SE|CE|BA|SS|MC|IT|AI)\d{5}$",
            RegexOptions.Compiled | RegexOptions.CultureInvariant);

        public FptuStudentCodeAttribute()
            : base("Student code must follow FPTU format (e.g. SE19886, CE18793).")
        {
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is not string code || string.IsNullOrWhiteSpace(code))
            {
                return new ValidationResult(ErrorMessage);
            }

            return Pattern.IsMatch(code)
                ? ValidationResult.Success
                : new ValidationResult(ErrorMessage);
        }
    }
}
