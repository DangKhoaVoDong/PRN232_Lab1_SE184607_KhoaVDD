namespace PRN232.LMS.Services.Models.Requests
{
    public class CourseRequest
    {
        public string CourseName { get; set; } = null!;
        public int SemesterId { get; set; }
    }
}
