using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ICourseService
    {
        Task<PagedResult<CourseResponse>> GetCoursesAsync(CourseListQuery query);
        Task<CourseResponse?> GetCourseByIdAsync(int id);
        Task<CourseResponse> CreateAsync(CourseRequest request);
        Task<CourseResponse?> UpdateAsync(int id, CourseRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
