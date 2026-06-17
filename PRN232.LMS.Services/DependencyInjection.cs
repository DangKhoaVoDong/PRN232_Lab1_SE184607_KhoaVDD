using Microsoft.Extensions.DependencyInjection;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;
using PRN232.LMS.Services.Services;

namespace PRN232.LMS.Services
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddServiceDependencies(this IServiceCollection services)
        {
            services.AddScoped<IStudentService, StudentService>();
            services.AddScoped<ICrudService<CourseResponse, CourseRequest, CourseListQuery>, CourseService>();
            services.AddScoped<ICrudService<SemesterResponse, SemesterRequest, SemesterListQuery>, SemesterService>();
            services.AddScoped<ICrudService<SubjectResponse, SubjectRequest, SubjectListQuery>, SubjectService>();
            services.AddScoped<IEnrollmentService, EnrollmentService>();
            services.AddScoped<ICrudService<EnrollmentResponse, EnrollmentRequest, EnrollmentListQuery>, EnrollmentService>();
            return services;
        }
    }
}
