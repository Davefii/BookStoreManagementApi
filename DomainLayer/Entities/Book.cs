using System;
using System.Collections.Generic;

namespace DomainLayer.Entities;

public partial class Book
{
    public int Id { get; set; }

    public string? Isbn { get; set; }

    public string Title { get; set; } = null!;

    public string? Description { get; set; }

    public int? PublisherId { get; set; }

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public int MinimumStockLevel { get; set; }

    public string? CoverImage { get; set; }

    public string? Language { get; set; }

    public short? PublicationYear { get; set; }

    public bool IsActive { get; set; }

    public string? ImagePath { get; set; }

    public DateTime CreatedAt { get; set; }

    public byte[] RowVersion { get; set; } = null!;

    public virtual ICollection<InventoryTransaction> InventoryTransactions { get; set; } = new List<InventoryTransaction>();

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual Publisher? Publisher { get; set; }

    public virtual ICollection<Author> Authors { get; set; } = new List<Author>();

    public virtual ICollection<Category> Categories { get; set; } = new List<Category>();
}
