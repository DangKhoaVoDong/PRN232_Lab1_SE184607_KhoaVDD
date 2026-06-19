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
    [Route("api/v{version:apiVersion}/students")]
    [Authorize]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents(
            [FromQuery] StudentListQuery query,
            [FromHeader(Name = "X-Request-Id")] string? requestId = null)
        {
            Response.Headers["X-Request-Id"] = requestId ?? Guid.NewGuid().ToString();

            var result = await _studentService.GetStudentsAsync(query);
            return Ok(new ApiResponse<object>
            {
                Success = true,
                Message = "Students retrieved successfully.",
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

        [HttpGet("{id:int}", Name = "GetStudentById")]
        public async Task<IActionResult> GetStudentById([FromRoute] int id, [FromQuery] string? expand = null)
        {
            var student = await _studentService.GetStudentByIdAsync(id, expand?.Contains("enrollments", StringComparison.OrdinalIgnoreCase) == true);
            return student is null
                ? NotFound(new ApiResponse<object> { Success = false, Message = "Student not found.", Errors = new() { $"Student {id} was not found." } })
                : Ok(new ApiResponse<StudentResponse> { Success = true, Message = "Student retrieved successfully.", Data = student });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentRequest request)
        {
            var created = await _studentService.CreateAsync(request);
            return CreatedAtRoute("GetStudentById", new { id = created.StudentId, version = "1.0" }, new ApiResponse<StudentResponse>
            {
                Success = true,
                Message = "Student created successfully.",
                Data = created
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] StudentRequest request)
        {
            var updated = await _studentService.UpdateAsync(id, request);
            return updated is null
                ? NotFound(new ApiResponse<object> { Success = false, Message = "Student not found.", Errors = new() { $"Student {id} was not found." } })
                : Ok(new ApiResponse<StudentResponse> { Success = true, Message = "Student updated successfully.", Data = updated });
        }

        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete([FromRoute] int id)
        {
            var deleted = await _studentService.DeleteAsync(id);
            return deleted
                ? Ok(new ApiResponse<object> { Success = true, Message = "Student deleted successfully." })
                : NotFound(new ApiResponse<object> { Success = false, Message = "Student not found.", Errors = new() { $"Student {id} was not found." } });
        }
    }
}
