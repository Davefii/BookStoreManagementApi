using ApplicationLayer.DTOs.Books;
using ApplicationLayer.DTOs.Common;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class BooksController(IBookService books) : ControllerBase
{

    [HttpGet(Name = "GetBooks")]
    [ProducesResponseType(typeof(PagedResult<BookDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResult<BookDto>>> GetAll([FromQuery] BookQuery query, CancellationToken ct)
        => Ok(await books.GetAllAsync(query, ct));


    [HttpGet("{id:int}", Name = "GetBookById")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<BookDto>> GetById(int id, CancellationToken ct)
        => Ok(await books.GetByIdAsync(id, ct));


    [HttpPost(Name = "CreateBook")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookDto>> Create([FromBody] SaveBookRequest request, CancellationToken ct)
    {
        var created = await books.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    
    [HttpPut("{id:int}", Name = "UpdateBook")]
    [ProducesResponseType(typeof(BookDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<BookDto>> Update(int id, [FromBody] SaveBookRequest request, CancellationToken ct)
        => Ok(await books.UpdateAsync(id, request, ct));


    [HttpDelete("{id:int}", Name = "DeleteBook")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await books.DeleteAsync(id, ct);
        return NoContent();
    }
}
