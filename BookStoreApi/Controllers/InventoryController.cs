using ApplicationLayer.DTOs.Common;
using ApplicationLayer.DTOs.InventoryTransaction;
using ApplicationLayer.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace BookStoreApi.Controllers;

[ApiController]
[Route("api/[Controller]")]
public class InventoryController(IInventoryService inventory) : ControllerBase
{
    [HttpPost("adjustments")]
    public async Task<ActionResult<InventoryTransactionDto>> Adjust(
        AdjustStockRequest request, CancellationToken ct)
    {
        // userId is null until we build login
        var result = await inventory.AdjustAsync(request, null, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }
    [HttpGet("low-stock")]
    public async Task<ActionResult<List<LowStockBookDto>>> GetLowStock(CancellationToken ct)
    => Ok(await inventory.GetLowStockAsync(ct));
    [HttpGet("transactions")]
    public async Task<ActionResult<PagedResult<InventoryTransactionDto>>> GetTransactions(
    [FromQuery] InventoryTransactionQuery query, CancellationToken ct)
    => Ok(await inventory.GetTransactionsAsync(query, ct));
}