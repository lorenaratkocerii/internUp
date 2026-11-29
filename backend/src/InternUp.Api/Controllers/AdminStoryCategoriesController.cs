using InternUp.Application.Ports.Inbound;
using InternUp.Application.StoryCategories.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/admin/blog/categories")]
[Produces("application/json")]
public sealed class AdminStoryCategoriesController(IStoryCategoryUseCases categories) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StoryCategoryDto>>> GetAll(CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await categories.GetAllAsync(activeOnly: false, cancellationToken));
    }

    [HttpPost]
    public async Task<ActionResult<StoryCategoryDto>> Create(SaveStoryCategoryRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        var category = await categories.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StoryCategoryDto>> GetById(string id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await categories.GetByIdAsync(id, cancellationToken));
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<StoryCategoryDto>> Update(string id, SaveStoryCategoryRequest request, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        return Ok(await categories.UpdateAsync(id, request, cancellationToken));
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        if (!User.IsInRole("admin")) return StatusCode(StatusCodes.Status403Forbidden);
        await categories.DeactivateAsync(id, cancellationToken);
        return NoContent();
    }
}
