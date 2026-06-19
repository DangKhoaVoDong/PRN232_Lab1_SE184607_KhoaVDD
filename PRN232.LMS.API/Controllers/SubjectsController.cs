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
    [Route("api/v{version:apiVersion}/subjects")]
    [Authorize]
    public class SubjectsController : ControllerBase
    {
        private readonly ICrudService<SubjectResponse, SubjectRequest, SubjectListQuery> _service;

        public SubjectsController(ICrudService<SubjectResponse, SubjectRequest, SubjectListQuery> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] SubjectListQuery query)
        {
            var result = await _service.GetListAsync(query);
            return Ok(new PRN232.LMS.API.Common.ApiResponse<object>
            {
                Success = true,
                Message = "Subjects retrieved successfully.",
                Data = new PRN232.LMS.API.Common.PagedData<SubjectResponse>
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
                ? NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Subject not found.", Errors = new() { $"Subject {id} was not found." } })
                : Ok(new PRN232.LMS.API.Common.ApiResponse<SubjectResponse> { Success = true, Message = "Subject retrieved successfully.", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SubjectRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.SubjectId }, new PRN232.LMS.API.Common.ApiResponse<SubjectResponse>
            {
                Success = true,
                Message = "Subject created successfully.",
                Data = result
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] SubjectRequest request)
        {
            var result = await _service.UpdateAsync(id, request);
            return result is null
                ? NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Subject not found.", Errors = new() { $"Subject {id} was not found." } })
                : Ok(new PRN232.LMS.API.Common.ApiResponse<SubjectResponse> { Success = true, Message = "Subject updated successfully.", Data = result });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted
                ? Ok(new PRN232.LMS.API.Common.ApiResponse<object> { Success = true, Message = "Subject deleted successfully." })
                : NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Subject not found.", Errors = new() { $"Subject {id} was not found." } });
        }
    }
}
