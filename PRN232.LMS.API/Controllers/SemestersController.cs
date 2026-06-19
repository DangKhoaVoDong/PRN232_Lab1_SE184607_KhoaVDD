using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;
using PRN232.LMS.Services.Interfaces;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/semesters")]
    [Authorize]
    public class SemestersController : ControllerBase
    {
        private readonly ICrudService<SemesterResponse, SemesterRequest, SemesterListQuery> _service;

        public SemestersController(ICrudService<SemesterResponse, SemesterRequest, SemesterListQuery> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] SemesterListQuery query)
        {
            var result = await _service.GetListAsync(query);
            return Ok(new PRN232.LMS.API.Common.ApiResponse<object>
            {
                Success = true,
                Message = "Semesters retrieved successfully.",
                Data = new PRN232.LMS.API.Common.PagedData<SemesterResponse>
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
                ? NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Semester not found.", Errors = new() { $"Semester {id} was not found." } })
                : Ok(new PRN232.LMS.API.Common.ApiResponse<SemesterResponse> { Success = true, Message = "Semester retrieved successfully.", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SemesterRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.SemesterId }, new PRN232.LMS.API.Common.ApiResponse<SemesterResponse>
            {
                Success = true,
                Message = "Semester created successfully.",
                Data = result
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SemesterRequest request)
        {
            var result = await _service.UpdateAsync(id, request);
            return result is null
                ? NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Semester not found.", Errors = new() { $"Semester {id} was not found." } })
                : Ok(new PRN232.LMS.API.Common.ApiResponse<SemesterResponse> { Success = true, Message = "Semester updated successfully.", Data = result });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted
                ? Ok(new PRN232.LMS.API.Common.ApiResponse<object> { Success = true, Message = "Semester deleted successfully." })
                : NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Semester not found.", Errors = new() { $"Semester {id} was not found." } });
        }
    }
}
