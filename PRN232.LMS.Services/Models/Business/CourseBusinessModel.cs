namespace PRN232.LMS.Services.Models.Business
{
    public class CourseBusinessModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = null!;
        public int SemesterId { get; set; }
        public string? SemesterName { get; set; }
    }
}
