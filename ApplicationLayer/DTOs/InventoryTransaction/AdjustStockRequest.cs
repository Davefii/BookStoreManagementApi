using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTOs.InventoryTransaction;

public class AdjustStockRequest
{
    [Range(1, int.MaxValue)]
    public int BookId { get; init; }

    [Required, StringLength(30)]
    public string TransactionType { get; init; } = "";

    [Range(1, int.MaxValue)]
    public int Quantity { get; init; }

    [StringLength(500)]
    public string? Reason { get; init; }
}
