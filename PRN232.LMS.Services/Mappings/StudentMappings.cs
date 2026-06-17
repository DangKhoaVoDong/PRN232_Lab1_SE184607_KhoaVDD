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
                FullName = entity.FullName,
                Email = entity.Email,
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
                FullName = request.FullName,
                Email = request.Email,
                DateOfBirth = request.DateOfBirth
            };
        }

        public static void UpdateEntity(this Student entity, StudentRequest request)
        {
            entity.FullName = request.FullName;
            entity.Email = request.Email;
            entity.DateOfBirth = request.DateOfBirth;
        }
    }
}
