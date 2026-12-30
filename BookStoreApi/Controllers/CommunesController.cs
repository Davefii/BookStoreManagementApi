using ApplicationLayer.DTOs.Commune;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class CommunesController(ICommuneService communes) : ControllerBase
{
    [HttpGet("ListCommunes", Name = "ListCommunes")]
    public async Task<ActionResult<List<CommuneDTO>>> GetAll(CancellationToken ct)
        => Ok(await communes.GetAllAsync(ct));

    [HttpGet("GetCommuneBy{id:int}", Name = "GetCommuneByID")]
    public async Task<ActionResult<CommuneDTO>> GetById(int id, CancellationToken ct)
        => Ok(await communes.GetByIdAsync(id, ct));

    [HttpPost("AddCommune", Name = "AddCommune")]
    public async Task<ActionResult<CommuneDTO>> Create(SaveCommuneRequest request, CancellationToken ct)
    {
        var created = await communes.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("UpdateCommune{id:int}", Name = "UpdateCommuneByID")]
    public async Task<ActionResult<CommuneDTO>> Update(int id, SaveCommuneRequest request, CancellationToken ct)
        => Ok(await communes.UpdateAsync(id, request, ct));

    [HttpDelete("DeleteCommune{id:int}", Name = "DeleteCommuneByID")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await communes.DeleteAsync(id, ct);
        return NoContent();
    }
}
