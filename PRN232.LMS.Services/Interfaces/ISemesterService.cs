using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ISemesterService
    {
        Task<PagedResult<SemesterResponse>> GetSemestersAsync(SemesterListQuery query);
        Task<SemesterResponse?> GetSemesterByIdAsync(int id);
        Task<SemesterResponse> CreateAsync(SemesterRequest request);
        Task<SemesterResponse?> UpdateAsync(int id, SemesterRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
