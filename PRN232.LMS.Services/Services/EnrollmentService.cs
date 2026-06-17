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
    public class EnrollmentService : IEnrollmentService, ICrudService<EnrollmentResponse, EnrollmentRequest, EnrollmentListQuery>
    {
        private readonly IUnitOfWork _unitOfWork;

        public EnrollmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public Task<PagedResult<EnrollmentResponse>> GetEnrollmentsAsync(EnrollmentListQuery query)
            => GetListAsync(query);

        public Task<EnrollmentResponse?> GetEnrollmentByIdAsync(int id)
            => GetByIdAsync(id);

        public async Task<PagedResult<EnrollmentResponse>> GetListAsync(EnrollmentListQuery query)
        {
            var page = query.Page < 1 ? 1 : query.Page;
            var size = query.PageSize < 1 ? 10 : query.PageSize;
            var q = _unitOfWork.Enrollments.GetAll();

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.Trim().ToLower();
                q = q.Where(x => x.Status.ToLower().Contains(keyword));
            }

            q = string.IsNullOrWhiteSpace(query.Sort) ? q.OrderBy(x => x.EnrollmentId) : q.OrderBy(x => x.EnrollDate);

            var totalItems = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();

            return new PagedResult<EnrollmentResponse>
            {
                Items = items.Select(x => x.ToBusiness().ToResponse()).ToList(),
                Page = page,
                PageSize = size,
                TotalItems = totalItems
            };
        }

        public async Task<PagedResult<EnrollmentWithStudentResponse>> GetEnrollmentsByCourseIdAsync(int courseId, EnrollmentListQuery query, bool expandStudent = false)
        {
            var page = query.Page < 1 ? 1 : query.Page;
            var size = query.PageSize < 1 ? 10 : query.PageSize;

            var q = expandStudent
                ? _unitOfWork.Enrollments.GetAll(x => x.CourseId == courseId, e => e.Student)
                : _unitOfWork.Enrollments.GetAll(x => x.CourseId == courseId);

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var keyword = query.Search.Trim().ToLower();
                q = q.Where(x => x.Status.ToLower().Contains(keyword));
            }

            q = string.IsNullOrWhiteSpace(query.Sort) ? q.OrderBy(x => x.EnrollmentId) : q.OrderBy(x => x.EnrollDate);

            var totalItems = await q.CountAsync();
            var items = await q.Skip((page - 1) * size).Take(size).ToListAsync();

            return new PagedResult<EnrollmentWithStudentResponse>
            {
                Items = items.Select(x => new EnrollmentWithStudentResponse
                {
                    EnrollmentId = x.EnrollmentId,
                    StudentId = x.StudentId,
                    CourseId = x.CourseId,
                    EnrollDate = x.EnrollDate,
                    Status = x.Status,
                    Student = expandStudent && x.Student != null
                        ? new StudentBriefResponse
                        {
                            StudentId = x.Student.StudentId,
                            FullName = x.Student.FullName,
                            Email = x.Student.Email
                        }
                        : null
                }).ToList(),
                Page = page,
                PageSize = size,
                TotalItems = totalItems
            };
        }

        public async Task<EnrollmentResponse?> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Enrollments.GetByIdAsync(id);
            return entity?.ToBusiness().ToResponse();
        }

        public async Task<EnrollmentResponse> CreateAsync(EnrollmentRequest request)
        {
            var entity = request.ToEntity();
            await _unitOfWork.Enrollments.AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return entity.ToBusiness().ToResponse();
        }

        public async Task<EnrollmentResponse?> UpdateAsync(int id, EnrollmentRequest request)
        {
            var entity = await _unitOfWork.Enrollments.GetByIdAsync(id);
            if (entity is null) return null;
            entity.UpdateEntity(request);
            _unitOfWork.Enrollments.Update(entity);
            await _unitOfWork.SaveChangesAsync();
            return entity.ToBusiness().ToResponse();
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _unitOfWork.Enrollments.GetByIdAsync(id);
            if (entity is null) return false;
            _unitOfWork.Enrollments.Remove(entity);
            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
