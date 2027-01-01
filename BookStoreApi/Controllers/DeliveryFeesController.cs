using ApplicationLayer.DTOs.DeliveryFee;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DeliveryFeesController(IDeliveryFeeService deliveryFees) : ControllerBase
{
    /// <summary>Returns all delivery fees.</summary>
    [HttpGet("GetDeliveryFees", Name = "GetDeliveryFees")]
    [ProducesResponseType(typeof(List<DeliveryFeeDTO>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<DeliveryFeeDTO>>> GetAll(CancellationToken ct)
        => Ok(await deliveryFees.GetAllAsync(ct));

    /// <summary>Returns the delivery fee assigned to a Wilaya.</summary>
    /// <response code="404">No delivery fee exists for the specified Wilaya.</response>
    [HttpGet("GetDeliveryFeeByWilayaId{wilayaId:int}", Name = "GetDeliveryFeeByWilayaId")]
    [ProducesResponseType(typeof(DeliveryFeeDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeliveryFeeDTO>> GetByWilayaId(int wilayaId, CancellationToken ct)
        => Ok(await deliveryFees.GetByWilayaIdAsync(wilayaId, ct));

    /// <summary>Creates a delivery fee for a Wilaya.</summary>
    /// <response code="201">The delivery fee was created.</response>
    /// <response code="400">The request body is invalid.</response>
    /// <response code="404">The specified Wilaya does not exist.</response>
    /// <response code="409">A delivery fee already exists for the Wilaya.</response>
    [HttpPost("CreateDeliveryFee", Name = "CreateDeliveryFee")]
    [ProducesResponseType(typeof(DeliveryFeeDTO), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<DeliveryFeeDTO>> Create([FromBody] CreateDeliveryFeeRequest request, CancellationToken ct)
    {
        var created = await deliveryFees.CreateAsync(request, ct);
        return CreatedAtRoute("GetDeliveryFeeByWilayaId", new { wilayaId = created.WilayaId }, created);
    }

    /// <summary>Updates the delivery fee for a Wilaya.</summary>
    /// <response code="404">No delivery fee exists for the specified Wilaya.</response>
    [HttpPut("UpdateDelivery{wilayaId:int}", Name = "UpdateDeliveryFee")]
    [ProducesResponseType(typeof(DeliveryFeeDTO), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<DeliveryFeeDTO>> Update(int wilayaId, [FromBody] UpdateDeliveryFeeRequest request, CancellationToken ct)
        => Ok(await deliveryFees.UpdateAsync(wilayaId, request, ct));

    /// <summary>Deletes the delivery fee for a Wilaya.</summary>
    /// <response code="404">No delivery fee exists for the specified Wilaya.</response>
    [HttpDelete("DeleteDeliveryFeeByID{wilayaId:int}", Name = "DeleteDeliveryFeeByID")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int wilayaId, CancellationToken ct)
    {
        await deliveryFees.DeleteAsync(wilayaId, ct);
        return NoContent();
    }
}
