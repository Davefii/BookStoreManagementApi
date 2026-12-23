using ApplicationLayer.DTOs.Category;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Interfaces
{
    public interface ICategoryService
    {
        Task<List<CategoryDTO>> GetAllAsync(CancellationToken ct);
        Task<CategoryDTO> GetByIdAsync(int id, CancellationToken ct);
        Task<CategoryDTO> CreateAsync(SaveCategoryRequest request, CancellationToken ct);
        Task<CategoryDTO> UpdateAsync(int id, SaveCategoryRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
