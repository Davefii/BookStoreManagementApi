using ApplicationLayer.DTOs.Category;
using ApplicationLayer.Interfaces;
using DomainLayer.Entities;
using DomainLayer.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ApplicationLayer.Services
{
    public class CategoryService(IAppDbContext db) : ICategoryService
    {
        public async Task<List<CategoryDTO>> GetAllAsync(CancellationToken ct)
        {
            return await db.Categories
                .AsNoTracking()
                .OrderBy(category => category.Name)
                .Select(category => new CategoryDTO
                {
                    Id = category.Id,
                    ParentCategoryId = category.ParentCategoryId,
                    Name = category.Name,
                    Description = category.Description,
                    IsActive = category.IsActive
                })
                .ToListAsync(ct);
        }

        public async Task<CategoryDTO> GetByIdAsync(int id, CancellationToken ct)
        {
            var category = await db.Categories
                .AsNoTracking()
                .Where(category => category.Id == id)
                .Select(category => new CategoryDTO
                {
                    Id = category.Id,
                    ParentCategoryId = category.ParentCategoryId,
                    Name = category.Name,
                    Description = category.Description,
                    IsActive = category.IsActive
                })
                .FirstOrDefaultAsync(ct);

            return category ?? throw new NotFoundException("Category not found.");
        }

        public async Task<CategoryDTO> CreateAsync(SaveCategoryRequest request, CancellationToken ct)
        {
            await ValidateParentAsync(request.ParentCategoryId, ct);
            var category = new Category
            {
                ParentCategoryId = request.ParentCategoryId,
                Name = request.Name.Trim(),
                Description = request.Description?.Trim(),
                IsActive = request.IsActive
            };

            db.Categories.Add(category);
            await db.SaveChangesAsync(ct);

            return ToDto(category);
        }

        public async Task<CategoryDTO> UpdateAsync(int id, SaveCategoryRequest request, CancellationToken ct)
        {
            var category = await db.Categories.FirstOrDefaultAsync(item => item.Id == id, ct)
                ?? throw new NotFoundException("Category not found.");

            await ValidateParentAsync(request.ParentCategoryId, ct, id);

            category.ParentCategoryId = request.ParentCategoryId;
            category.Name = request.Name.Trim();
            category.Description = request.Description?.Trim();
            category.IsActive = request.IsActive;

            await db.SaveChangesAsync(ct);
            return ToDto(category);
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var category = await db.Categories.FirstOrDefaultAsync(item => item.Id == id, ct)
                ?? throw new NotFoundException("Category not found.");

            var hasRelatedRecords = await db.Categories.AnyAsync(item => item.Id == id &&
                (item.Books.Any() || item.InverseParentCategory.Any()), ct);
            if (hasRelatedRecords)
                throw new ConflictException("This category has related categories or books and cannot be deleted.");

            db.Categories.Remove(category);
            await db.SaveChangesAsync(ct);
        }

        private async Task ValidateParentAsync(int? parentCategoryId, CancellationToken ct, int? categoryId = null)
        {
            if (!parentCategoryId.HasValue)
                return;

            if (categoryId.HasValue && parentCategoryId.Value == categoryId.Value)
                throw new ConflictException("A category cannot be its own parent.");

            var parentExists = await db.Categories
                .AsNoTracking()
                .AnyAsync(category => category.Id == parentCategoryId.Value, ct);
            if (!parentExists)
                throw new NotFoundException("Parent category not found.");

            if (!categoryId.HasValue)
                return;

            var categoryLinks = await db.Categories
                .AsNoTracking()
                .Select(category => new { category.Id, category.ParentCategoryId })
                .ToListAsync(ct);

            var nextParentId = parentCategoryId;
            while (nextParentId.HasValue)
            {
                if (nextParentId.Value == categoryId.Value)
                    throw new ConflictException("A category cannot be assigned to one of its child categories.");

                nextParentId = categoryLinks
                    .FirstOrDefault(category => category.Id == nextParentId.Value)?.ParentCategoryId;
            }
        }

        private static CategoryDTO ToDto(Category category)
        {
            return new CategoryDTO
            {
                Id = category.Id,
                ParentCategoryId = category.ParentCategoryId,
                Name = category.Name,
                Description = category.Description,
                IsActive = category.IsActive
            };
        }
    }
}
