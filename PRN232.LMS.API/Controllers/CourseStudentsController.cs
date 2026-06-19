using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/courses/{courseId:int}/students")]
    [Authorize]
    public class CourseStudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;
        private readonly ICrudService<CourseResponse, CourseRequest, CourseListQuery> _courseService;

        public CourseStudentsController(
            IStudentService studentService,
            ICrudService<CourseResponse, CourseRequest, CourseListQuery> courseService)
        {
            _studentService = studentService;
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudentsByCourse(
            [FromRoute] int courseId,
            [FromQuery] StudentListQuery query)
        {
            var course = await _courseService.GetByIdAsync(courseId);
            if (course is null)
            {
                return NotFound(new ApiResponse<object>
                {
                    Success = false,
                    Message = "Course not found.",
                    Errors = new() { $"Course {courseId} was not found." }
                });
            }

            var result = await _studentService.GetStudentsByCourseIdAsync(courseId, query);
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Course students retrieved successfully.",
                Data = new PagedData<StudentResponse>
                {
                    Items = result.Items,
                    Pagination = new PaginationMetadata
                    {
                        Page = result.Page,
                        PageSize = result.PageSize,
                        TotalItems = result.TotalItems,
                        TotalPages = result.TotalPages
                    }
                }
            });
        }
    }
}
