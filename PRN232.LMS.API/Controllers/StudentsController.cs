using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetStudents([FromQuery] StudentListQuery query)
        {
            var result = await _studentService.GetStudentsAsync(query);
            return Ok(new PRN232.LMS.API.Common.ApiResponse<object>
            {
                Success = true,
                Message = "Students retrieved successfully.",
                Data = new PRN232.LMS.API.Common.PagedData<PRN232.LMS.Services.Models.Responses.StudentResponse>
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
        public async Task<IActionResult> GetStudentById(int id, [FromQuery] string? expand = null)
        {
            var student = await _studentService.GetStudentByIdAsync(id, expand?.Contains("enrollments", StringComparison.OrdinalIgnoreCase) == true);
            return student is null
                ? NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Student not found.", Errors = new() { $"Student {id} was not found." } })
                : Ok(new PRN232.LMS.API.Common.ApiResponse<PRN232.LMS.Services.Models.Responses.StudentResponse> { Success = true, Message = "Student retrieved successfully.", Data = student });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] StudentRequest request)
        {
            var created = await _studentService.CreateAsync(request);
            return CreatedAtAction(nameof(GetStudentById), new { id = created.StudentId }, new PRN232.LMS.API.Common.ApiResponse<PRN232.LMS.Services.Models.Responses.StudentResponse>
            {
                Success = true,
                Message = "Student created successfully.",
                Data = created
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] StudentRequest request)
        {
            var updated = await _studentService.UpdateAsync(id, request);
            return updated is null
                ? NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Student not found.", Errors = new() { $"Student {id} was not found." } })
                : Ok(new PRN232.LMS.API.Common.ApiResponse<PRN232.LMS.Services.Models.Responses.StudentResponse> { Success = true, Message = "Student updated successfully.", Data = updated });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _studentService.DeleteAsync(id);
            return deleted
                ? Ok(new PRN232.LMS.API.Common.ApiResponse<object> { Success = true, Message = "Student deleted successfully." })
                : NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Student not found.", Errors = new() { $"Student {id} was not found." } });
        }
    }
}
