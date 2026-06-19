using System.ComponentModel.DataAnnotations;
using PRN232.LMS.Services.Validation;

namespace PRN232.LMS.Services.Models.Requests
{
    public class StudentRequest
    {
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = null!;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = null!;

        [Required]
        [FptuStudentCode]
        public string StudentCode { get; set; } = null!;

        [Phone]
        [RegularExpression(@"^\+?[0-9]{10,15}$", ErrorMessage = "Phone number format is invalid.")]
        public string? Phone { get; set; }

        [Required]
        [Range(typeof(DateTime), "1/1/1990", "1/1/2010", ErrorMessage = "Date of birth must be between 1990 and 2010.")]
        public DateTime DateOfBirth { get; set; }
    }
}
