using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.API.Common;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [ApiVersion("2.0")]
    [Route("api/v{version:apiVersion}/students")]
    [Authorize]
    public class StudentsV2Controller : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsV2Controller(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents(
            [FromQuery] StudentListQuery query,
            [FromHeader(Name = "X-Request-Id")] string? requestId = null)
        {
            Response.Headers["X-Request-Id"] = requestId ?? Guid.NewGuid().ToString();

            var result = await _studentService.GetStudentsV2Async(query);
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Students retrieved successfully (v2).",
                Data = new PagedData<StudentV2Response>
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

        [HttpGet("{id:int}", Name = "GetStudentByIdV2")]
        public async Task<IActionResult> GetStudentById([FromRoute] int id, [FromQuery] string? expand = null)
        {
            var student = await _studentService.GetStudentV2ByIdAsync(id, expand?.Contains("enrollments", StringComparison.OrdinalIgnoreCase) == true);
            return student is null
                ? NotFound(new ApiResponse<object> { Success = false, Message = "Student not found.", Errors = new() { $"Student {id} was not found." } })
                : Ok(new ApiResponse<StudentV2Response> { Success = true, Message = "Student retrieved successfully (v2).", Data = student });
        }
    }
}
