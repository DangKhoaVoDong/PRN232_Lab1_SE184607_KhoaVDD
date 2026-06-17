using PRN232.LMS.Repositories.Entities;
using PRN232.LMS.Services.Models.Business;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.Services.Mappings
{
    public static class CrudMappings
    {
        public static CourseResponse ToResponse(this Course entity) => new()
        {
            CourseId = entity.CourseId,
            CourseName = entity.CourseName,
            SemesterId = entity.SemesterId
        };

        public static Course ToEntity(this CourseRequest request) => new()
        {
            CourseName = request.CourseName,
            SemesterId = request.SemesterId
        };

        public static void UpdateEntity(this Course entity, CourseRequest request)
        {
            entity.CourseName = request.CourseName;
            entity.SemesterId = request.SemesterId;
        }

        public static SemesterResponse ToResponse(this Semester entity) => new()
        {
            SemesterId = entity.SemesterId,
            SemesterName = entity.SemesterName,
            StartDate = entity.StartDate,
            EndDate = entity.EndDate
        };

        public static Semester ToEntity(this SemesterRequest request) => new()
        {
            SemesterName = request.SemesterName,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };

        public static void UpdateEntity(this Semester entity, SemesterRequest request)
        {
            entity.SemesterName = request.SemesterName;
            entity.StartDate = request.StartDate;
            entity.EndDate = request.EndDate;
        }

        public static SubjectResponse ToResponse(this Subject entity) => new()
        {
            SubjectId = entity.SubjectId,
            SubjectCode = entity.SubjectCode,
            SubjectName = entity.SubjectName,
            Credit = entity.Credit
        };

        public static Subject ToEntity(this SubjectRequest request) => new()
        {
            SubjectCode = request.SubjectCode,
            SubjectName = request.SubjectName,
            Credit = request.Credit
        };

        public static void UpdateEntity(this Subject entity, SubjectRequest request)
        {
            entity.SubjectCode = request.SubjectCode;
            entity.SubjectName = request.SubjectName;
            entity.Credit = request.Credit;
        }

        public static EnrollmentResponse ToResponse(this Enrollment entity) => new()
        {
            EnrollmentId = entity.EnrollmentId,
            StudentId = entity.StudentId,
            CourseId = entity.CourseId,
            EnrollDate = entity.EnrollDate,
            Status = entity.Status
        };

        public static Enrollment ToEntity(this EnrollmentRequest request) => new()
        {
            StudentId = request.StudentId,
            CourseId = request.CourseId,
            EnrollDate = request.EnrollDate,
            Status = request.Status
        };

        public static void UpdateEntity(this Enrollment entity, EnrollmentRequest request)
        {
            entity.StudentId = request.StudentId;
            entity.CourseId = request.CourseId;
            entity.EnrollDate = request.EnrollDate;
            entity.Status = request.Status;
        }
    }
}
