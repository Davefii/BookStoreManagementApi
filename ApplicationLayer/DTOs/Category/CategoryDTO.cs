using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.DTOs.Category
{
    public class CategoryDTO
    {
        public int Id { get; set; }

        public int? ParentCategoryId { get; init; }

        public string Name { get; init; } = "";

        public string? Description { get; init; }

        public bool IsActive { get; init; }
    }
}
