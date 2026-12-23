using ApplicationLayer.DTOs.Category;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/v1/categories")]
public class CategoriesController(ICategoryService categories) : ControllerBase
{
    [HttpGet("ListCategories", Name = "ListCategories")]
    public async Task<ActionResult<List<CategoryDTO>>> GetAll(CancellationToken ct)
        => Ok(await categories.GetAllAsync(ct));

    [HttpGet("GetCategoryBy{id:int}", Name = "GetCategoryByID")]
    public async Task<ActionResult<CategoryDTO>> GetById(int id, CancellationToken ct)
        => Ok(await categories.GetByIdAsync(id, ct));

    [HttpPost("AddCategory", Name = "AddCategory")]
    public async Task<ActionResult<CategoryDTO>> Create(SaveCategoryRequest request, CancellationToken ct)
    {
        var created = await categories.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("UpdateCategory{id:int}", Name = "UpdateCategoryByID")]
    public async Task<ActionResult<CategoryDTO>> Update(int id, SaveCategoryRequest request, CancellationToken ct)
        => Ok(await categories.UpdateAsync(id, request, ct));

    [HttpDelete("DeleteCategory{id:int}", Name = "DeleteCategoryByID")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await categories.DeleteAsync(id, ct);
        return NoContent();
    }
}
