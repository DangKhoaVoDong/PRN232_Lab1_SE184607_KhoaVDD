namespace PRN232.LMS.Services.Models.Queries
{
    public class StudentListQuery
    {
        public string? Search { get; set; }
        public string? Sort { get; set; }
        public string? Fields { get; set; }
        public string? Expand { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
    }
}
