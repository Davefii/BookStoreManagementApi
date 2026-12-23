using ApplicationLayer.DTOs.Publisher;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/v1/publishers")]
public class PublishersController(IPublisherService publishers) : ControllerBase
{
    [HttpGet("ListPublishers", Name = "ListPublishers")]
    public async Task<ActionResult<List<PublisherDTO>>> GetAll(CancellationToken ct)
        => Ok(await publishers.GetAllAsync(ct));

    [HttpGet("GetPublisherBy{id:int}", Name = "GetPublisherByID")]
    public async Task<ActionResult<PublisherDTO>> GetById(int id, CancellationToken ct)
        => Ok(await publishers.GetByIdAsync(id, ct));

    [HttpPost("AddPublisher", Name = "AddPublisher")]
    public async Task<ActionResult<PublisherDTO>> Create(SavePublisherRequest request, CancellationToken ct)
    {
        var created = await publishers.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("UpdatePublisher{id:int}", Name = "UpdatePublisherByID")]
    public async Task<ActionResult<PublisherDTO>> Update(int id, SavePublisherRequest request, CancellationToken ct)
        => Ok(await publishers.UpdateAsync(id, request, ct));

    [HttpDelete("DeletePublisher{id:int}", Name = "DeletePublisherByID")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await publishers.DeleteAsync(id, ct);
        return NoContent();
    }
}
