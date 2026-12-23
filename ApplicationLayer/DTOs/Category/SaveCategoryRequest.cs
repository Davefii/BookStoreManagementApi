using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace ApplicationLayer.DTOs.Category
{
    public class SaveCategoryRequest
    {
        public int? ParentCategoryId { get; init; }

        [Required, StringLength(50)]
        public string Name { get; init; } = "";

        [Required, StringLength(100)]
        public string? Description { get; init; }

        [Required]
        public bool IsActive { get; init; }
    }
}
