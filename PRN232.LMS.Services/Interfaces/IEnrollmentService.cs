using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<PagedResult<EnrollmentResponse>> GetEnrollmentsAsync(EnrollmentListQuery query);
        Task<PagedResult<EnrollmentWithStudentResponse>> GetEnrollmentsByCourseIdAsync(int courseId, EnrollmentListQuery query, bool expandStudent = false);
        Task<EnrollmentResponse?> GetEnrollmentByIdAsync(int id);
        Task<EnrollmentResponse> CreateAsync(EnrollmentRequest request);
        Task<EnrollmentResponse?> UpdateAsync(int id, EnrollmentRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
