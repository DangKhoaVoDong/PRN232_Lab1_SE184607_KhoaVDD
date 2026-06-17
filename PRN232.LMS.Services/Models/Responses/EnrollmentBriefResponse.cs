namespace PRN232.LMS.Services.Models.Responses
{
    public class EnrollmentBriefResponse
    {
        public int EnrollmentId { get; set; }
        public DateTime EnrollDate { get; set; }
        public string Status { get; set; } = null!;
    }
}
