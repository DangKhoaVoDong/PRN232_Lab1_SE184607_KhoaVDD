using PRN232.LMS.Services.Common;

namespace PRN232.LMS.Services.Interfaces
{
    public interface ICrudService<TEntityResponse, TEntityRequest, TQuery>
    {
        Task<PagedResult<TEntityResponse>> GetListAsync(TQuery query);
        Task<TEntityResponse?> GetByIdAsync(int id);
        Task<TEntityResponse> CreateAsync(TEntityRequest request);
        Task<TEntityResponse?> UpdateAsync(int id, TEntityRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
