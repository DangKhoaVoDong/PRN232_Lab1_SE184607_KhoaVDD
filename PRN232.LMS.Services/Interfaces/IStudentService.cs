using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IStudentService
    {
        Task<PagedResult<StudentResponse>> GetStudentsAsync(StudentListQuery queryParam);
        Task<PagedResult<StudentV2Response>> GetStudentsV2Async(StudentListQuery queryParam);
        Task<PagedResult<StudentResponse>> GetStudentsByCourseIdAsync(int courseId, StudentListQuery queryParam);
        Task<StudentResponse?> GetStudentByIdAsync(int id, bool includeEnrollments = false);
        Task<StudentV2Response?> GetStudentV2ByIdAsync(int id, bool includeEnrollments = false);
        Task<StudentResponse> CreateAsync(StudentRequest request);
        Task<StudentResponse?> UpdateAsync(int id, StudentRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
