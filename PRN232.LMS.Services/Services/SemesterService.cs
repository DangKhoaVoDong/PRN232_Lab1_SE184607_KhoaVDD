using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Mappings;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Services
{
    public class SemesterService : ICrudService<SemesterResponse, SemesterRequest, SemesterListQuery>
    {
        private readonly IUnitOfWork _unitOfWork;

        public SemesterService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<SemesterResponse>> GetListAsync(SemesterListQuery query)
        {
            var page = query.Page < 1 ? 1 : query.Page;
            var size = query.PageSize < 1 ? 10 : query.PageSize;

            var q = _unitOfWork.Semesters.GetAll();
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.Trim().ToLower();
                q = q.Where(x => x.SemesterName.ToLower().Contains(keyword));
            }

            q = string.IsNullOrWhiteSpace(query.Sort) ? q.OrderBy(x => x.SemesterId) : q.OrderBy(x => x.SemesterName);

            var totalItems = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();

            return new PagedResult<SemesterResponse>
            {
                Items = items.Select(x => x.ToBusiness().ToResponse()).ToList(),
                Page = page,
                PageSize = size,
                TotalItems = totalItems
            };
        }

        public async Task<SemesterResponse?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Semesters.GetByIdAsync(id);
            return entity?.ToBusiness().ToResponse();
        }

        public async Task<SemesterResponse> CreateAsync(SemesterRequest request)
        {
            var entity = request.ToEntity();
            await _unitOfWork.Semesters.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return entity.ToBusiness().ToResponse();
        }

        public async Task<SemesterResponse?> UpdateAsync(int id, SemesterRequest request)
        {
            var entity = await _unitOfWork.Semesters.GetByIdAsync(id);
            if (entity is null) return null;
            entity.UpdateEntity(request);
            _unitOfWork.Semesters.Update(entity);
            await _unitOfWork.SaveChangesAsync();
            return entity.ToBusiness().ToResponse();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Semesters.GetByIdAsync(id);
            if (entity is null) return false;
            _unitOfWork.Semesters.Remove(entity);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
