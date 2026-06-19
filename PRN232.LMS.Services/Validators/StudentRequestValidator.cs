using FluentValidation;
using PRN232.LMS.Services.Models.Requests;

namespace PRN232.LMS.Services.Validators
{
    public class StudentRequestValidator : AbstractValidator<StudentRequest>
    {
        public StudentRequestValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty()
                .MaximumLength(100)
                .Must(name => !name.Any(char.IsDigit))
                .WithMessage("Full name must not contain digits.");

            RuleFor(x => x.Email)
                .NotEmpty()
                .EmailAddress()
                .MaximumLength(100);

            RuleFor(x => x.StudentCode)
                .NotEmpty()
                .Matches(@"^(SE|CE|BA|SS|MC|IT|AI)\d{5}$")
                .WithMessage("Student code must follow FPTU format (e.g. SE19886, CE18793).");

            RuleFor(x => x.DateOfBirth)
                .LessThan(DateTime.Today.AddYears(-16))
                .WithMessage("Student must be at least 16 years old.")
                .GreaterThan(new DateTime(1990, 1, 1))
                .WithMessage("Date of birth must be after 1990.");
        }
    }
}
