using Asp.Versioning;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PRN232.LMS.Services.Interfaces;
using PRN232.LMS.Services.Models.Queries;
using PRN232.LMS.Services.Models.Requests;
using PRN232.LMS.Services.Models.Responses;

namespace PRN232.LMS.API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/v{version:apiVersion}/enrollments")]
    [Authorize]
    public class EnrollmentsController : ControllerBase
    {
        private readonly ICrudService<EnrollmentResponse, EnrollmentRequest, EnrollmentListQuery> _service;

        public EnrollmentsController(ICrudService<EnrollmentResponse, EnrollmentRequest, EnrollmentListQuery> service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetList([FromQuery] EnrollmentListQuery query)
        {
            var result = await _service.GetListAsync(query);
            return Ok(new PRN232.LMS.API.Common.ApiResponse<object>
            {
                Success = true,
                Message = "Enrollments retrieved successfully.",
                Data = new PRN232.LMS.API.Common.PagedData<EnrollmentResponse>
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
                ? NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Enrollment not found.", Errors = new() { $"Enrollment {id} was not found." } })
                : Ok(new PRN232.LMS.API.Common.ApiResponse<EnrollmentResponse> { Success = true, Message = "Enrollment retrieved successfully.", Data = result });
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] EnrollmentRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.EnrollmentId }, new PRN232.LMS.API.Common.ApiResponse<EnrollmentResponse>
            {
                Success = true,
                Message = "Enrollment created successfully.",
                Data = result
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] EnrollmentRequest request)
        {
            var result = await _service.UpdateAsync(id, request);
            return result is null
                ? NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Enrollment not found.", Errors = new() { $"Enrollment {id} was not found." } })
                : Ok(new PRN232.LMS.API.Common.ApiResponse<EnrollmentResponse> { Success = true, Message = "Enrollment updated successfully.", Data = result });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted
                ? Ok(new PRN232.LMS.API.Common.ApiResponse<object> { Success = true, Message = "Enrollment deleted successfully." })
                : NotFound(new PRN232.LMS.API.Common.ApiResponse<object> { Success = false, Message = "Enrollment not found.", Errors = new() { $"Enrollment {id} was not found." } });
        }
    }
}
