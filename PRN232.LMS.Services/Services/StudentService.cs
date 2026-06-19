using Microsoft.EntityFrameworkCore;
using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Repositories.Interfaces;
using PRN232.LMS.Services.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Mappings;
using PRN232.LMS.Services.Models.Business;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Services;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _unitOfWork;

    public StudentService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<StudentResponse>> GetStudentsAsync(StudentListQuery query)
    {
        var page = query.Page < 1 ? 1 : query.Page;
        var size = query.PageSize < 1 ? 10 : query.PageSize;
        var includeEnrollments = ShouldExpand(query.Expand, "enrollments");

        IQueryable<Student> studentsQuery = includeEnrollments
            ? _unitOfWork.Students.GetAll(null, s => s.Enrollments)
            : _unitOfWork.Students.GetAll();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim().ToLower();
            studentsQuery = studentsQuery.Where(s =>
                s.FullName.ToLower().Contains(keyword) ||
                s.Email.ToLower().Contains(keyword) ||
                s.StudentCode.ToLower().Contains(keyword));
        }

        studentsQuery = ApplySorting(studentsQuery, query.Sort);

        var totalItems = await studentsQuery.CountAsync();
        var entities = await studentsQuery
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        var projected = entities.Select(e => e.ToBusiness(includeEnrollments).ToResponse()).ToList();
        if (!string.IsNullOrWhiteSpace(query.Fields))
        {
            projected = ApplyFields(projected, query.Fields, includeEnrollments);
        }

        return new PagedResult<StudentResponse>
        {
            Items = projected,
            Page = page,
            PageSize = size,
            TotalItems = totalItems
        };
    }

    public async Task<PagedResult<StudentV2Response>> GetStudentsV2Async(StudentListQuery query)
    {
        var result = await GetStudentsAsync(query);
        var v2Items = result.Items
            .Select(item => new StudentBusinessModel
            {
                StudentId = item.StudentId,
                StudentCode = item.StudentCode,
                FullName = item.FullName,
                Email = item.Email,
                Phone = item.Phone,
                DateOfBirth = item.DateOfBirth,
                Enrollments = item.Enrollments.Select(e => new EnrollmentBusinessModel
                {
                    EnrollmentId = e.EnrollmentId,
                    EnrollDate = e.EnrollDate,
                    Status = e.Status
                }).ToList()
            })
            .Select(m => m.ToV2Response())
            .ToList();

        return new PagedResult<StudentV2Response>
        {
            Items = v2Items,
            Page = result.Page,
            PageSize = result.PageSize,
            TotalItems = result.TotalItems
        };
    }

    public async Task<PagedResult<StudentResponse>> GetStudentsByCourseIdAsync(int courseId, StudentListQuery query)
    {
        var courseExists = await _unitOfWork.Courses.ExistsAsync(c => c.CourseId == courseId);
        if (!courseExists)
        {
            return new PagedResult<StudentResponse>
            {
                Items = new(),
                Page = query.Page,
                PageSize = query.PageSize,
                TotalItems = 0
            };
        }

        var page = query.Page < 1 ? 1 : query.Page;
        var size = query.PageSize < 1 ? 10 : query.PageSize;

        var studentsQuery = _unitOfWork.Enrollments.GetAll(e => e.CourseId == courseId)
            .Select(e => e.StudentId)
            .Distinct()
            .Join(
                _unitOfWork.Students.GetAll(),
                studentId => studentId,
                student => student.StudentId,
                (_, student) => student);

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var keyword = query.Search.Trim().ToLower();
            studentsQuery = studentsQuery.Where(s =>
                s.FullName.ToLower().Contains(keyword) ||
                s.Email.ToLower().Contains(keyword) ||
                s.StudentCode.ToLower().Contains(keyword));
        }

        studentsQuery = ApplySorting(studentsQuery, query.Sort);

        var totalItems = await studentsQuery.CountAsync();
        var entities = await studentsQuery
            .Skip((page - 1) * size)
            .Take(size)
            .ToListAsync();

        return new PagedResult<StudentResponse>
        {
            Items = entities.Select(e => e.ToBusiness().ToResponse()).ToList(),
            Page = page,
            PageSize = size,
            TotalItems = totalItems
        };
    }

    public async Task<StudentV2Response?> GetStudentV2ByIdAsync(int id, bool includeEnrollments = false)
    {
        Student? entity = includeEnrollments
            ? await _unitOfWork.Students.GetByIdAsync(id, s => s.Enrollments)
            : await _unitOfWork.Students.GetByIdAsync(id);

        return entity?.ToBusiness(includeEnrollments).ToV2Response();
    }

    public async Task<StudentResponse?> GetStudentByIdAsync(int id, bool includeEnrollments = false)
    {
        Student? entity = includeEnrollments
            ? await _unitOfWork.Students.GetByIdAsync(id, s => s.Enrollments)
            : await _unitOfWork.Students.GetByIdAsync(id);

        return entity?.ToBusiness(includeEnrollments).ToResponse();
    }

    public async Task<StudentResponse> CreateAsync(StudentRequest request)
    {
        var entity = request.ToEntity();
        await _unitOfWork.Students.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return entity.ToBusiness().ToResponse();
    }

    public async Task<StudentResponse?> UpdateAsync(int id, StudentRequest request)
    {
        var entity = await _unitOfWork.Students.GetByIdAsync(id);
        if (entity is null)
        {
            return null;
        }

        entity.UpdateEntity(request);
        _unitOfWork.Students.Update(entity);
        await _unitOfWork.SaveChangesAsync();
        return entity.ToBusiness().ToResponse();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _unitOfWork.Students.GetByIdAsync(id);
        if (entity is null)
        {
            return false;
        }

        _unitOfWork.Students.Remove(entity);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

    private static bool ShouldExpand(string? expand, string relation) =>
        !string.IsNullOrWhiteSpace(expand) &&
        expand.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Any(x => x.Equals(relation, StringComparison.OrdinalIgnoreCase));

    private static List<StudentResponse> ApplyFields(List<StudentResponse> items, string fields, bool includeEnrollments)
    {
        var selected = fields.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(x => x.ToLowerInvariant())
            .ToHashSet();

        return items.Select(item => new StudentResponse
        {
            StudentId = selected.Contains("studentid") ? item.StudentId : 0,
            StudentCode = selected.Contains("studentcode") ? item.StudentCode : string.Empty,
            FullName = selected.Contains("fullname") ? item.FullName : string.Empty,
            Email = selected.Contains("email") ? item.Email : string.Empty,
            Phone = selected.Contains("phone") ? item.Phone : null,
            DateOfBirth = selected.Contains("dateofbirth") ? item.DateOfBirth : default,
            Enrollments = selected.Contains("enrollments") || includeEnrollments ? item.Enrollments : new()
        }).ToList();
    }

    private static IQueryable<Student> ApplySorting(IQueryable<Student> query, string? sort)
    {
        if (string.IsNullOrWhiteSpace(sort))
        {
            return query.OrderBy(s => s.StudentId);
        }

        IOrderedQueryable<Student>? ordered = null;
        var fields = sort.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

        foreach (var field in fields)
        {
            var descending = field.StartsWith('-');
            var name = (descending ? field[1..] : field).ToLowerInvariant();

            ordered = (ordered, name) switch
            {
                (null, "fullname") => descending ? query.OrderByDescending(s => s.FullName) : query.OrderBy(s => s.FullName),
                (null, "email") => descending ? query.OrderByDescending(s => s.Email) : query.OrderBy(s => s.Email),
                (null, "dateofbirth") => descending ? query.OrderByDescending(s => s.DateOfBirth) : query.OrderBy(s => s.DateOfBirth),
                (null, "studentid") => descending ? query.OrderByDescending(s => s.StudentId) : query.OrderBy(s => s.StudentId),
                (null, "studentcode") => descending ? query.OrderByDescending(s => s.StudentCode) : query.OrderBy(s => s.StudentCode),
                (not null, "fullname") => descending ? ordered.ThenByDescending(s => s.FullName) : ordered.ThenBy(s => s.FullName),
                (not null, "email") => descending ? ordered.ThenByDescending(s => s.Email) : ordered.ThenBy(s => s.Email),
                (not null, "dateofbirth") => descending ? ordered.ThenByDescending(s => s.DateOfBirth) : ordered.ThenBy(s => s.DateOfBirth),
                (not null, "studentid") => descending ? ordered.ThenByDescending(s => s.StudentId) : ordered.ThenBy(s => s.StudentId),
                (not null, "studentcode") => descending ? ordered.ThenByDescending(s => s.StudentCode) : ordered.ThenBy(s => s.StudentCode),
                _ => ordered
            };
        }

        return ordered ?? query.OrderBy(s => s.StudentId);
    }
}
