using System;
using System.Collections.Generic;

namespace DomainLayer.Entities;

public partial class InventoryTransaction
{
    public int Id { get; set; }

    public int BookId { get; set; }

    public int? UserId { get; set; }

    public string TransactionType { get; set; } = null!;

    public int Quantity { get; set; }

    public int PreviousQuantity { get; set; }

    public int NewQuantity { get; set; }

    public string? Reason { get; set; }

    public DateTime CreatedAt { get; set; }

    public int? OrderId { get; set; }

    public virtual Book Book { get; set; } = null!;

    public virtual Order? Order { get; set; }

    public virtual User? User { get; set; }
}
