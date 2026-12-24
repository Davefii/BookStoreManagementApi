using ApplicationLayer.DTOs.Common;
using DomainLayer.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.DTOs.Books
{
    public class BookDto
    {
        public int Id { get; init; }
        public string? Isbn { get; init; }
        public string Title { get; init; } = "";
        public string? Description { get; init; }
        public decimal Price { get; init; }
        public int StockQuantity { get; init; }
        public int MinimumStockLevel { get; init; }
        public string? Language { get; init; }
        public short? PublicationYear { get; init; }
        public bool IsActive { get; init; }
        public string? ImagePath { get; init; }
        public DateTime CreatedAt { get; init; }

        public LookupDto? Publisher { get; init; }
        public List<LookupDto> Authors { get; init; } = [];
        public List<LookupDto> Categories { get; init; } = [];


    }
}
