namespace PRN232.LMS.Services.Models.Responses
{
    public class CourseDetailResponse
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = null!;
        public int SemesterId { get; set; }
        public string? SemesterName { get; set; }
        public List<EnrollmentBriefResponse> Enrollments { get; set; } = new();
    }
}
