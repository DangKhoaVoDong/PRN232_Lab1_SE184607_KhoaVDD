using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Mappings;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Services
{
    public class SubjectService : ICrudService<SubjectResponse, SubjectRequest, SubjectListQuery>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SubjectService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<SubjectResponse>> GetListAsync(SubjectListQuery query)
        {
            var page = query.Page < 1 ? 1 : query.Page;
            var size = query.PageSize < 1 ? 10 : query.PageSize;
            var q = _unitOfWork.Subjects.GetAll();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.Trim().ToLower();
                q = q.Where(x => x.SubjectCode.ToLower().Contains(keyword) || x.SubjectName.ToLower().Contains(keyword));
            }

            q = string.IsNullOrWhiteSpace(query.Sort) ? q.OrderBy(x => x.SubjectId) : q.OrderBy(x => x.SubjectCode);

            var totalItems = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();

            return new PagedResult<SubjectResponse>
            {
                Items = items.Select(x => x.ToBusiness().ToResponse()).ToList(),
                Page = page,
                PageSize = size,
                TotalItems = totalItems
            };
        }

        public async Task<SubjectResponse?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Subjects.GetByIdAsync(id);
            return entity?.ToBusiness().ToResponse();
        }

        public async Task<SubjectResponse> CreateAsync(SubjectRequest request)
        {
            var entity = request.ToEntity();
            await _unitOfWork.Subjects.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return entity.ToBusiness().ToResponse();
        }

        public async Task<SubjectResponse?> UpdateAsync(int id, SubjectRequest request)
        {
            var entity = await _unitOfWork.Subjects.GetByIdAsync(id);
            if (entity is null) return null;
            entity.UpdateEntity(request);
            _unitOfWork.Subjects.Update(entity);
            await _unitOfWork.SaveChangesAsync();
            return entity.ToBusiness().ToResponse();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Subjects.GetByIdAsync(id);
            if (entity is null) return false;
            _unitOfWork.Subjects.Remove(entity);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
