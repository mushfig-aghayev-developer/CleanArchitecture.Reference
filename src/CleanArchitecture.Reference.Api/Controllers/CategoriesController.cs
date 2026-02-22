using MediatR;
using Microsoft.AspNetCore.Mvc;
using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.Features.Categories.Commands.CreateCategory;
using CleanArchitecture.Application.Features.Categories.Commands.DeleteCategory;
using CleanArchitecture.Application.Features.Categories.Commands.UpdateCategory;
using CleanArchitecture.Application.Features.Categories.Queries;

namespace CleanArchitecture.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Route("api/category")]
    [Produces("application/json")]
    public class CategoriesController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<CategoriesController> _logger;

        public CategoriesController(IMediator mediator, ILogger<CategoriesController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet]
        [ProducesResponseType(typeof(IReadOnlyList<CategoryDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetCategories([FromQuery] bool? activeOnly)
        {
            _logger.LogInformation("Getting categories, activeOnly: {ActiveOnly}", activeOnly);
            var result = await _mediator.Send(new GetCategoriesQuery { ActiveOnly = activeOnly });

            if (!result.IsSuccess)
                return BadRequest(result.Error);

            return Ok(result.Data);
        }

        [HttpGet("{id:int}")]
        [ProducesResponseType(typeof(CategoryWithProductsDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryWithProductsDto>> GetCategoryById(int id, [FromQuery] bool includeProducts = false)
        {
            _logger.LogInformation("Getting category by ID: {CategoryId}, includeProducts: {IncludeProducts}", id, includeProducts);
            var result = await _mediator.Send(new GetCategoryByIdQuery(id, includeProducts));

            if (!result.IsSuccess)
                return NotFound(result.Error);

            return Ok(result.Data);
        }

        [HttpPost]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<ActionResult<CategoryDto>> CreateCategory([FromBody] CreateCategoryCommand command)
        {
            _logger.LogInformation("Creating category: {@Command}", command);
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return BadRequest(result.Error);

            return CreatedAtAction(nameof(GetCategoryById), new { id = result.Data!.Id }, result.Data);
        }

        [HttpPut("{id:int}")]
        [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<CategoryDto>> UpdateCategory(int id, [FromBody] UpdateCategoryCommand command)
        {
            if (id != command.Id)
                return BadRequest("ID mismatch");

            _logger.LogInformation("Updating category {CategoryId}: {@Command}", id, command);
            var result = await _mediator.Send(command);

            if (!result.IsSuccess)
                return NotFound(result.Error);

            return Ok(result.Data);
        }

        [HttpDelete("{id:int}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            _logger.LogInformation("Deleting category: {CategoryId}", id);
            var result = await _mediator.Send(new DeleteCategoryCommand(id));

            if (!result.IsSuccess)
            {
                if (result.Error?.Contains("not found") == true)
                    return NotFound(result.Error);
                return BadRequest(result.Error);
            }

            return NoContent();
        }
    }
}
