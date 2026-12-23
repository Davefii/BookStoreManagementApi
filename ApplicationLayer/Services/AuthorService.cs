using ApplicationLayer.DTOs.Authors;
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
    public class AuthorService(IAppDbContext db) : IAuthorService
    {
        private static readonly Expression<Func<Author, AuthorDto>> ToDtoExpression = a => new AuthorDto
        {
            Id = a.Id,
            FirstName = a.FirstName,
            LastName = a.LastName,
            Biography = a.Biography,
            ImagePath = a.ImagePath
        };

        private static readonly Func<Author, AuthorDto> ToDto = ToDtoExpression.Compile();
        public async Task<List<AuthorDto>> GetAllAsync(CancellationToken ct)
        {
            return await db.Authors.AsNoTracking().OrderBy(x => x.LastName).ThenBy(x => x.FirstName)
                .Select(x => new AuthorDto
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Biography = x.Biography,
                ImagePath = x.ImagePath
            }).ToListAsync(ct);
        }
        public async Task<AuthorDto> GetByIdAsync(int id, CancellationToken ct)
        {
            var author = await db.Authors
                .AsNoTracking()
                .Where(a => a.Id == id)
                .Select(a => new AuthorDto
                {
                    Id = a.Id,
                    FirstName = a.FirstName,
                    LastName = a.LastName,
                    Biography = a.Biography,
                    ImagePath = a.ImagePath
                })
                .FirstOrDefaultAsync(ct);

            return author ?? throw new NotFoundException("Author not found.");
        }

        public async Task<AuthorDto> CreateAsync(SaveAuthorRequest request, CancellationToken ct)
        {
            var author = new Author
            {
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Biography = request.Biography?.Trim()
            };

            db.Authors.Add(author);
            await db.SaveChangesAsync(ct);

            return ToDto(author);
        }

        public async Task<AuthorDto> UpdateAsync(int id, SaveAuthorRequest request, CancellationToken ct)
        {
            var author = await db.Authors.FirstOrDefaultAsync(a => a.Id == id, ct)
                ?? throw new NotFoundException("Author not found.");
            author.FirstName = request.FirstName.Trim();
            author.LastName = request.LastName.Trim();
            author.Biography = request.Biography?.Trim();
            await db.SaveChangesAsync(ct);
            return ToDto(author);
        }


        public async Task DeleteAsync(int id, CancellationToken ct)
        {
            var author = await db.Authors.FirstOrDefaultAsync(a => a.Id == id, ct)
                ?? throw new NotFoundException("Author not found.");

            var hasBooks = await db.Authors.AnyAsync(a => a.Id == id && a.Books.Any(), ct);
            if (hasBooks)
                throw new ConflictException("This author has books and cannot be deleted.");

            db.Authors.Remove(author);
            await db.SaveChangesAsync(ct);
        }
    }
}
