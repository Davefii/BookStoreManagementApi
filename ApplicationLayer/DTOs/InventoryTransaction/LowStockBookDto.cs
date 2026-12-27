using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.DTOs.InventoryTransaction
{
    public class LowStockBookDto
    {
        public int Id { get; init; }
        public string Title { get; init; } = "";
        public string? Isbn { get; init; }
        public int StockQuantity { get; init; }
        public int MinimumStockLevel { get; init; }
    }
}
