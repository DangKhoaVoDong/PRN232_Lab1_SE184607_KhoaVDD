using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Mappings
{
    public static class StudentMappings
    {
        public static StudentResponse ToResponse(this Student entity, bool includeEnrollments = false)
        {
            if (entity == null) return null!;

            return new StudentResponse
            {
                StudentId = entity.StudentId,
                StudentCode = entity.StudentCode,
                FullName = entity.FullName,
                Email = entity.Email,
                Phone = entity.Phone,
                DateOfBirth = entity.DateOfBirth,
                Enrollments = includeEnrollments
                    ? entity.Enrollments?.Select(e => new EnrollmentBriefResponse
                    {
                        EnrollmentId = e.EnrollmentId,
                        EnrollDate = e.EnrollDate,
                        Status = e.Status
                    }).ToList() ?? new()
                    : new()
            };
        }

        public static Student ToEntity(this StudentRequest request)
        {
            return new Student
            {
                StudentCode = request.StudentCode,
                FullName = request.FullName,
                Email = request.Email,
                Phone = request.Phone,
                DateOfBirth = request.DateOfBirth
            };
        }

        public static void UpdateEntity(this Student entity, StudentRequest request)
        {
            entity.StudentCode = request.StudentCode;
            entity.FullName = request.FullName;
            entity.Email = request.Email;
            entity.Phone = request.Phone;
            entity.DateOfBirth = request.DateOfBirth;
        }
    }
}
