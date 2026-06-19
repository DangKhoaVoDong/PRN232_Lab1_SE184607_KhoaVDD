using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Services.Models.Business;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Mappings
{
    public static class BusinessMappings
    {
        public static CourseBusinessModel ToBusiness(this Course entity) => new()
        {
            CourseId = entity.CourseId,
            CourseName = entity.CourseName,
            SemesterId = entity.SemesterId,
            SemesterName = entity.Semester?.SemesterName
        };

        public static CourseResponse ToResponse(this CourseBusinessModel model) => new()
        {
            CourseId = model.CourseId,
            CourseName = model.CourseName,
            SemesterId = model.SemesterId,
            SemesterName = model.SemesterName
        };

        public static SemesterBusinessModel ToBusiness(this Semester entity) => new()
        {
            SemesterId = entity.SemesterId,
            SemesterName = entity.SemesterName,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate
        };

        public static SemesterResponse ToResponse(this SemesterBusinessModel model) => new()
        {
            SemesterId = model.SemesterId,
            SemesterName = model.SemesterName,
            StartDate = model.StartDate,
            EndDate = model.EndDate
        };

        public static SubjectBusinessModel ToBusiness(this Subject entity) => new()
        {
            SubjectId = entity.SubjectId,
            SubjectCode = entity.SubjectCode,
            SubjectName = entity.SubjectName,
            Credit = entity.Credit
        };

        public static SubjectResponse ToResponse(this SubjectBusinessModel model) => new()
        {
            SubjectId = model.SubjectId,
            SubjectCode = model.SubjectCode,
            SubjectName = model.SubjectName,
            Credit = model.Credit
        };

        public static StudentBusinessModel ToBusiness(this Student entity, bool includeEnrollments = false) => new()
        {
            StudentId = entity.StudentId,
            StudentCode = entity.StudentCode,
            FullName = entity.FullName,
            Email = entity.Email,
            Phone = entity.Phone,
            DateOfBirth = entity.DateOfBirth,
            Enrollments = includeEnrollments
                ? entity.Enrollments?.Select(e => e.ToBusiness()).ToList() ?? new()
                : new()
        };

        public static StudentResponse ToResponse(this StudentBusinessModel model) => new()
        {
            StudentId = model.StudentId,
            StudentCode = model.StudentCode,
            FullName = model.FullName,
            Email = model.Email,
            Phone = model.Phone,
            DateOfBirth = model.DateOfBirth,
            Enrollments = model.Enrollments.Select(e => e.ToBriefResponse()).ToList()
        };

        public static StudentV2Response ToV2Response(this StudentBusinessModel model)
        {
            var today = DateTime.Today;
            var age = today.Year - model.DateOfBirth.Year;
            if (model.DateOfBirth.Date > today.AddYears(-age))
            {
                age--;
            }

            return new StudentV2Response
            {
                StudentId = model.StudentId,
                StudentCode = model.StudentCode,
                FullName = model.FullName,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Age = age,
                Enrollments = model.Enrollments.Select(e => e.ToBriefResponse()).ToList()
            };
        }

        public static EnrollmentBusinessModel ToBusiness(this Enrollment entity) => new()
        {
            EnrollmentId = entity.EnrollmentId,
            StudentId = entity.StudentId,
            CourseId = entity.CourseId,
            EnrollDate = entity.EnrollDate,
            Status = entity.Status
        };

        public static EnrollmentResponse ToResponse(this EnrollmentBusinessModel model) => new()
        {
            EnrollmentId = model.EnrollmentId,
            StudentId = model.StudentId,
            CourseId = model.CourseId,
            EnrollDate = model.EnrollDate,
            Status = model.Status
        };

        public static EnrollmentBriefResponse ToBriefResponse(this EnrollmentBusinessModel model) => new()
        {
            EnrollmentId = model.EnrollmentId,
            EnrollDate = model.EnrollDate,
            Status = model.Status
        };
    }
}
