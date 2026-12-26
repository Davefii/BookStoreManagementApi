namespace ApplicationLayer.DTOs.InventoryTransaction;

public class InventoryTransactionDto
{
    public int Id { get; init; }
    public int BookId { get; init; }
    public int? UserId { get; init; }
    public string TransactionType { get; init; } = "";
    public int Quantity { get; init; }
    public int PreviousQuantity { get; init; }
    public int NewQuantity { get; init; }
    public string? Reason { get; init; }
    public DateTime CreatedAt { get; init; }
    public string BookTitle { get; init; } = "";
}
