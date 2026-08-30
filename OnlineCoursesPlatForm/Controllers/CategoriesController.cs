using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnlineCoursesPlatForm.Api.Models;
using OnlineCoursesPlatForm.Application.Features.Categories.Commands.CreateCategory;
using OnlineCoursesPlatForm.Application.Features.Categories.Commands.DeleteCategory;
using OnlineCoursesPlatForm.Application.Features.Categories.Commands.UpdateCategory;
using OnlineCoursesPlatForm.Application.Features.Categories.Queries.GetCategories;
using OnlineCoursesPlatForm.Application.Features.Categories.Queries.GetCategoryById;

namespace OnlineCoursesPlatForm.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CategoriesController(IMediator mediator) => _mediator = mediator;

        [HttpGet]
        [AllowAnonymous]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetCategoriesQuery());
            return Ok(ApiResponse<object>.SuccessResponse(result.Data!));
        }

        [HttpGet("{id:guid}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _mediator.Send(new GetCategoryByIdQuery(id));
            return result.Succeeded
                ? Ok(ApiResponse<object>.SuccessResponse(result.Data!))
                : NotFound(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create(CreateCategoryCommand command)
        {
            var result = await _mediator.Send(command);
            return result.Succeeded
                ? CreatedAtAction(nameof(GetById), new { id = result.Data }, ApiResponse<object>.SuccessResponse(result.Data!))
                : BadRequest(ApiResponse<object>.FailureResponse(result.Errors));
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(Guid id, UpdateCategoryCommand command)
        {
            if (id != command.Id) return BadRequest(ApiResponse.FailureResponse(new[] { "Route id and body id must match." }));
            var result = await _mediator.Send(command);
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("Category updated."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _mediator.Send(new DeleteCategoryCommand(id));
            return result.Succeeded
                ? Ok(ApiResponse.SuccessResponse("Category deleted."))
                : BadRequest(ApiResponse.FailureResponse(result.Errors));
        }
    }
}
