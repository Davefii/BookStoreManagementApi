using ApplicationLayer.DTOs.Books;
using ApplicationLayer.DTOs.Common;
using ApplicationLayer.Interfaces;
using DomainLayer.Entities;
using DomainLayer.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ApplicationLayer.Services
{
    public class BookService(IAppDbContext db) : IBookService
    {
        private static readonly Expression<Func<Book, BookDto>> ToDtoExpression = b => new BookDto
        {
            Id = b.Id,
            Isbn = b.Isbn,
            Title = b.Title,
            Description = b.Description,
            Price = b.Price,
            StockQuantity = b.StockQuantity,
            MinimumStockLevel = b.MinimumStockLevel,
            Language = b.Language,
            PublicationYear = b.PublicationYear,
            IsActive = b.IsActive,
            ImagePath = b.ImagePath,
            CreatedAt = b.CreatedAt,
            Publisher = b.Publisher == null
            ? null
            : new LookupDto { Id = b.Publisher.Id, Name = b.Publisher.Name },
            Authors = b.Authors
            .Select(a => new LookupDto { Id = a.Id, Name = a.FirstName + " " + a.LastName })
            .ToList(),
            Categories = b.Categories
            .Select(c => new LookupDto { Id = c.Id, Name = c.Name })
            .ToList()
        };
        // ---------- READ ----------

        public async Task<PagedResult<BookDto>> GetAllAsync(BookQuery q, CancellationToken ct)
        {
            var query = db.Books.AsNoTracking().Where(b => b.IsActive);

            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var search = q.Search.Trim();
                query = query.Where(b => b.Title.Contains(search) || (b.Isbn != null && b.Isbn.Contains(search)));
            }

            if (q.CategoryId.HasValue)
                query = query.Where(b => b.Categories.Any(c => c.Id == q.CategoryId.Value));

            if (q.AuthorId.HasValue)
                query = query.Where(b => b.Authors.Any(a => a.Id == q.AuthorId.Value));

            if (q.PublisherId.HasValue)
                query = query.Where(b => b.PublisherId == q.PublisherId.Value);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(b => b.Title).ThenBy(b => b.Id)
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .Select(ToDtoExpression)
                .ToListAsync(ct);

            return new PagedResult<BookDto>
            {
                Items = items,
                Page = q.Page,
                PageSize = q.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<BookDto> GetByIdAsync(int id, CancellationToken ct)
        {
            var book = await db.Books
                .AsNoTracking()
                .Where(b => b.Id == id && b.IsActive)
                .Select(ToDtoExpression)
                .FirstOrDefaultAsync(ct);

            return book ?? throw new NotFoundException("Book not found.");
        }

        // ---------- WRITE ----------

        public async Task<BookDto> CreateAsync(SaveBookRequest request, CancellationToken ct)
        {
            var isbn = request.Isbn.Trim();
            await EnsureIsbnIsUniqueAsync(isbn, 0, ct);
            var (authors, categories) = await LoadRelationsAsync(request, ct);

            var book = new Book
            {
                Isbn = isbn,
                Title = request.Title.Trim(),
                Description = request.Description?.Trim(),
                PublisherId = request.PublisherId,
                Price = request.Price,
                StockQuantity = 0,
                MinimumStockLevel = request.MinimumStockLevel,
                Language = request.Language?.Trim(),
                PublicationYear = (short?)request.PublicationYear,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow
            };

            foreach (var author in authors) book.Authors.Add(author);
            foreach (var category in categories) book.Categories.Add(category);

            db.Books.Add(book);
            await db.SaveChangesAsync(ct);

            return await ReadDtoAsync(book.Id, ct);
        }

        public async Task<BookDto> UpdateAsync(int id, SaveBookRequest request, CancellationToken ct)
        {
            var book = await db.Books
                .Include(b => b.Authors)
                .Include(b => b.Categories)
                .FirstOrDefaultAsync(b => b.Id == id, ct)
                ?? throw new NotFoundException("Book not found.");

            var isbn = request.Isbn.Trim();
            await EnsureIsbnIsUniqueAsync(isbn, id, ct);
            var (authors, categories) = await LoadRelationsAsync(request, ct);

            book.Isbn = isbn;
            book.Title = request.Title.Trim();
            book.Description = request.Description?.Trim();
            book.PublisherId = request.PublisherId;
            book.Price = request.Price;
            book.MinimumStockLevel = request.MinimumStockLevel;
            book.Language = request.Language?.Trim();
            book.PublicationYear = (short?)request.PublicationYear;
            book.IsActive = request.IsActive;

            book.Authors.Clear();
            foreach (var author in authors) book.Authors.Add(author);

            book.Categories.Clear();
            foreach (var category in categories) book.Categories.Add(category);

            await db.SaveChangesAsync(ct);

            return await ReadDtoAsync(book.Id, ct);
        }

        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var book = await db.Books.FirstOrDefaultAsync(b => b.Id == id, ct)
                ?? throw new NotFoundException("Book not found.");

            book.IsActive = false;
            await db.SaveChangesAsync(ct);
        }

        // ---------- HELPERS ----------

        private async Task EnsureIsbnIsUniqueAsync(string isbn, int excludeBookId, CancellationToken ct)
        {
            var exists = await db.Books.AnyAsync(b => b.Isbn == isbn && b.Id != excludeBookId, ct);
            if (exists)
                throw new ConflictException("A book with this ISBN already exists.");
        }

        private async Task<(List<Author> Authors, List<Category> Categories)> LoadRelationsAsync(
            SaveBookRequest request, CancellationToken ct)
        {
            if (!await db.Publishers.AnyAsync(p => p.Id == request.PublisherId, ct))
                throw new NotFoundException("Publisher not found.");

            var authorIds = request.AuthorIds.Distinct().ToList();
            var authors = await db.Authors.Where(a => authorIds.Contains(a.Id)).ToListAsync(ct);
            if (authors.Count != authorIds.Count)
                throw new NotFoundException("One or more authors were not found.");

            var categoryIds = request.CategoryIds.Distinct().ToList();
            var categories = await db.Categories.Where(c => categoryIds.Contains(c.Id)).ToListAsync(ct);
            if (categories.Count != categoryIds.Count)
                throw new NotFoundException("One or more categories were not found.");

            return (authors, categories);
        }

        private Task<BookDto> ReadDtoAsync(int id, CancellationToken ct) =>
            db.Books.AsNoTracking()
                .Where(b => b.Id == id)
                .Select(ToDtoExpression)
                .FirstAsync(ct);
    }
}
}
