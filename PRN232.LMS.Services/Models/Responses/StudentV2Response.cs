namespace PRN232.LMS.Services.Models.Responses
{
    public class StudentV2Response
    {
        public int StudentId { get; set; }
        public string StudentCode { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public int Age { get; set; }
        public List<EnrollmentBriefResponse> Enrollments { get; set; } = new();
    }
}
