using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationLayer.DTOs.Books
{
    public class SaveBookRequest
    {
        [Required, StringLength(20)]
        public string Isbn { get; init; } = "";

        [Required, StringLength(250)]
        public string Title { get; init; } = "";

        [StringLength(4000)]
        public string? Description { get; init; }

        [Range(1, int.MaxValue)]
        public int? PublisherId { get; init; }

        [Range(typeof(decimal), "0", "9999999999999999.99")]
        public decimal Price { get; init; }

        [Range(0, int.MaxValue)]
        public int StockQuantity { get; init; }

        [Range(0, int.MaxValue)]
        public int MinimumStockLevel { get; init; }

        [StringLength(500)]
        public string? CoverImage { get; init; }

        [StringLength(50)]
        public string? Language { get; init; }

        [Range(1000, 9999)]
        public short? PublicationYear { get; init; }

        [Required]
        public bool IsActive { get; init; }

        [StringLength(500)]
        public string? ImagePath { get; init; }

        public DateTime CreatedAt { get; init; }
    }
}
