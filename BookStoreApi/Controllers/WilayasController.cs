using ApplicationLayer.DTOs.Wilaya;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class WilayasController(IWilayaService wilayas) : ControllerBase
{
    [HttpGet("ListWilayas", Name = "ListWilayas")]
    public async Task<ActionResult<List<WilayaDTO>>> GetAll(CancellationToken ct)
        => Ok(await wilayas.GetAllAsync(ct));

    [HttpGet("GetWilayaBy{id:int}", Name = "GetWilayaByID")]
    public async Task<ActionResult<WilayaDTO>> GetById(int id, CancellationToken ct)
        => Ok(await wilayas.GetByIdAsync(id, ct));

    [HttpPost("AddWilaya", Name = "AddWilaya")]
    public async Task<ActionResult<WilayaDTO>> Create(SaveWilayaRequest request, CancellationToken ct)
    {
        var created = await wilayas.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("UpdateWilaya{id:int}", Name = "UpdateWilayaByID")]
    public async Task<ActionResult<WilayaDTO>> Update(int id, SaveWilayaRequest request, CancellationToken ct)
        => Ok(await wilayas.UpdateAsync(id, request, ct));

    [HttpDelete("DeleteWilaya{id:int}", Name = "DeleteWilayaByID")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await wilayas.DeleteAsync(id, ct);
        return NoContent();
    }
}
