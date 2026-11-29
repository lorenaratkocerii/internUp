using InternUp.Application.Ports.Inbound;
using InternUp.Application.StoryCategories.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace InternUp.Api.Controllers;

[ApiController]
[Route("api/blog/categories")]
[Produces("application/json")]
public sealed class StoryCategoriesController(IStoryCategoryUseCases categories) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<StoryCategoryDto>>> GetAll(CancellationToken cancellationToken) =>
        Ok(await categories.GetAllAsync(activeOnly: true, cancellationToken));

    [HttpGet("{id}")]
    public async Task<ActionResult<StoryCategoryDto>> GetById(string id, CancellationToken cancellationToken)
    {
        var category = await categories.GetByIdAsync(id, cancellationToken);
        return category.IsActive ? Ok(category) : NotFound();
    }
}
