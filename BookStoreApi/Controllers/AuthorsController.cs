using ApplicationLayer.DTOs.Authors;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class AuthorsController(IAuthorService authors) : ControllerBase
{
    [HttpGet("ListAuthors", Name = "ListAuthors")]
    public async Task<ActionResult<List<AuthorDto>>> GetAllAuthors(CancellationToken ct)
        => Ok(await authors.GetAllAsync(ct));

    [HttpGet("GetAuthorBy{id:int}", Name = "GetAuthorByID")]
    public async Task<ActionResult<AuthorDto>> GetById(int id, CancellationToken ct)
        => Ok(await authors.GetByIdAsync(id, ct));

    [HttpPost("AddAuthor", Name = "AddAuthor")]
    public async Task<ActionResult<AuthorDto>> Create(SaveAuthorRequest request, CancellationToken ct)
    {
        var created = await authors.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("UpdateAuthor{id:int}", Name = "UpdateAuthorbyID")]
    public async Task<ActionResult<AuthorDto>> Update(int id, SaveAuthorRequest request, CancellationToken ct)
        => Ok(await authors.UpdateAsync(id, request, ct));

    [HttpDelete("DeleteAuthor{id:int}", Name = "DeleteAuthorbyID")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await authors.DeleteAsync(id, ct);
        return NoContent();
    }
}