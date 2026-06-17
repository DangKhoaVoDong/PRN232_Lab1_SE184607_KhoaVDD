using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Mappings;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Business;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Services
{
    public class CourseService : ICrudService<CourseResponse, CourseRequest, CourseListQuery>
    {
        private readonly IUnitOfWork _unitOfWork;

        public CourseService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<CourseResponse>> GetListAsync(CourseListQuery query)
        {
            var page = query.Page < 1 ? 1 : query.Page;
            var size = query.PageSize < 1 ? 10 : query.PageSize;
            var q = _unitOfWork.Courses.GetAll(null, c => c.Semester);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.Trim().ToLower();
                q = q.Where(x => x.CourseName.ToLower().Contains(keyword));
            }

            q = string.IsNullOrWhiteSpace(query.Sort) ? q.OrderBy(x => x.CourseId) : q.OrderBy(x => x.CourseName);

            var totalItems = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();
            var projected = items.Select(x => x.ToBusiness().ToResponse()).ToList();

            if (!string.IsNullOrWhiteSpace(query.Fields))
            {
                projected = ApplyFields(projected, query.Fields);
            }

            return new PagedResult<CourseResponse>
            {
                Items = projected,
                Page = page,
                PageSize = size,
                TotalItems = totalItems
            };
        }

        private static List<CourseResponse> ApplyFields(List<CourseResponse> items, string fields)
        {
            var selected = fields.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(x => x.ToLowerInvariant())
                .ToHashSet();

            return items.Select(item => new CourseResponse
            {
                CourseId = selected.Contains("courseid") ? item.CourseId : 0,
                CourseName = selected.Contains("coursename") ? item.CourseName : string.Empty,
                SemesterId = selected.Contains("semesterid") ? item.SemesterId : 0,
                SemesterName = selected.Contains("semestername") ? item.SemesterName : null
            }).ToList();
        }

        public async Task<CourseResponse?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Courses.GetByIdAsync(id, c => c.Semester);
            return entity?.ToBusiness().ToResponse();
        }

        public async Task<CourseResponse> CreateAsync(CourseRequest request)
        {
            var entity = request.ToEntity();
            await _unitOfWork.Courses.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return entity.ToBusiness().ToResponse();
        }

        public async Task<CourseResponse?> UpdateAsync(int id, CourseRequest request)
        {
            var entity = await _unitOfWork.Courses.GetByIdAsync(id);
            if (entity is null) return null;
            entity.UpdateEntity(request);
            _unitOfWork.Courses.Update(entity);
            await _unitOfWork.SaveChangesAsync();
            return entity.ToBusiness().ToResponse();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Courses.GetByIdAsync(id);
            if (entity is null) return false;
            _unitOfWork.Courses.Remove(entity);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
