using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Business;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/courses")]
    [Authorize]
    public class CoursesController : ControllerBase
    {
        private readonly ICrudService<CourseResponse, CourseRequest, CourseListQuery> _service;
        private readonly IEnrollmentService _enrollmentService;

        public CoursesController(
            ICrudService<CourseResponse, CourseRequest, CourseListQuery> service,
            IEnrollmentService enrollmentService)
        {
            _service = service;
            _enrollmentService = enrollmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] CourseListQuery query)
        {
            var result = await _service.GetListAsync(query);
            return Ok(new PRN232.LMS.API.Common.ApiResponse<object>
            {
                Success = true,
                Message = "Courses retrieved successfully.",
                Data = new PRN232.LMS.API.Common.PagedData<CourseResponse>
                {
                    Items = result.Items,
                    Pagination = new PRN232.LMS.API.Common.PaginationMetadata
                    {
                        Page = result.Page,
                        PageSize = result.PageSize,
                        TotalItems = result.TotalItems,
                        TotalPages = result.TotalPages
                    }
                }
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result is null
                ? NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Course not found.", Errors = new() { $"Course {id} was not found." } })
                : Ok(new PRN232.LMS.API.Common.ApiResponse<CourseResponse> { Success = true, Message = "Course retrieved successfully.", Data = result });
        }

        [HttpGet("{id:int}/enrollments")]
        public async Task<IActionResult> GetEnrollmentsByCourseId(int id, [FromQuery] EnrollmentListQuery query, [FromQuery] string? expand = null)
        {
            var course = await _service.GetByIdAsync(id);
            if (course is null)
            {
                return NotFound(new PRN232.LMS.API.Common.ApiResponse<object>
                {
                    Success = false,
                    Message = "Course not found.",
                    Errors = new() { $"Course {id} was not found." }
                });
            }

            var expandStudent = !string.IsNullOrWhiteSpace(expand) && expand.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Any(x => x.Equals("student", StringComparison.OrdinalIgnoreCase));

            var enrollments = await _enrollmentService.GetEnrollmentsByCourseIdAsync(id, query, expandStudent);
            return Ok(new PRN232.LMS.API.Common.ApiResponse<object>
            {
                Success = true,
                Message = "Course enrollments retrieved successfully.",
                Data = new PRN232.LMS.API.Common.PagedData<EnrollmentWithStudentResponse>
                {
                    Items = enrollments.Items,
                    Pagination = new PRN232.LMS.API.Common.PaginationMetadata
                    {
                        Page = enrollments.Page,
                        PageSize = enrollments.PageSize,
                        TotalItems = enrollments.TotalItems,
                        TotalPages = enrollments.TotalPages
                    }
                }
            });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CourseRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.CourseId }, new PRN232.LMS.API.Common.ApiResponse<CourseResponse>
            {
                Success = true,
                Message = "Course created successfully.",
                Data = result
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] CourseRequest request)
        {
            var result = await _service.UpdateAsync(id, request);
            return result is null
                ? NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Course not found.", Errors = new() { $"Course {id} was not found." } })
                : Ok(new PRN232.LMS.API.Common.ApiResponse<CourseResponse> { Success = true, Message = "Course updated successfully.", Data = result });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted
                ? Ok(new PRN232.LMS.API.Common.ApiResponse<object> { Success = true, Message = "Course deleted successfully." })
                : NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Course not found.", Errors = new() { $"Course {id} was not found." } });
        }
    }
}
