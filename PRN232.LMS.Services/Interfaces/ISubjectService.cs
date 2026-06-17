using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ISubjectService
    {
        Task<PagedResult<SubjectResponse>> GetSubjectsAsync(SubjectListQuery query);
        Task<SubjectResponse?> GetSubjectByIdAsync(int id);
        Task<SubjectResponse> CreateAsync(SubjectRequest request);
        Task<SubjectResponse?> UpdateAsync(int id, SubjectRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
