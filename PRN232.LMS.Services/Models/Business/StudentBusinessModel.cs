namespace PRN232.LMS.Services.Models.Business
{
    public class StudentBusinessModel
    {
        public int StudentId { get; set; }
        public string StudentCode { get; set; } = null!;
        public string FullName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? Phone { get; set; }
        public DateTime DateOfBirth { get; set; }
        public List<EnrollmentBusinessModel> Enrollments { get; set; } = new();
    }
}
