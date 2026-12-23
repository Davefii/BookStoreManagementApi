using ApplicationLayer.DTOs.Publisher;
using ApplicationLayer.Interfaces;
using DomainLayer.Entities;
using DomainLayer.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ApplicationLayer.Services;

public class PublisherService(IAppDbContext db) : IPublisherService
{
    public async Task<List<PublisherDTO>> GetAllAsync(CancellationToken ct)
    {
        return await db.Publishers
            .AsNoTracking()
            .OrderBy(publisher => publisher.Name)
            .Select(publisher => new PublisherDTO
            {
                Id = publisher.Id,
                Name = publisher.Name,
                Description = publisher.Description
            })
            .ToListAsync(ct);
    }

    public async Task<PublisherDTO> GetByIdAsync(int id, CancellationToken ct)
    {
        var publisher = await db.Publishers
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new PublisherDTO
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description
            })
            .FirstOrDefaultAsync(ct);

        return publisher ?? throw new NotFoundException("Publisher not found.");
    }

    public async Task<PublisherDTO> CreateAsync(SavePublisherRequest request, CancellationToken ct)
    {
        var publisher = new Publisher
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim()
        };

        db.Publishers.Add(publisher);
        await db.SaveChangesAsync(ct);

        return ToDto(publisher);
    }

    public async Task<PublisherDTO> UpdateAsync(int id, SavePublisherRequest request, CancellationToken ct)
    {
        var publisher = await db.Publishers.FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw new NotFoundException("Publisher not found.");

        publisher.Name = request.Name.Trim();
        publisher.Description = request.Description?.Trim();

        await db.SaveChangesAsync(ct);
        return ToDto(publisher);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var publisher = await db.Publishers.FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw new NotFoundException("Publisher not found.");

        var hasBooks = await db.Publishers.AnyAsync(item => item.Id == id && item.Books.Any(), ct);
        if (hasBooks)
            throw new ConflictException("This publisher has books and cannot be deleted.");

        db.Publishers.Remove(publisher);
        await db.SaveChangesAsync(ct);
    }

    private static PublisherDTO ToDto(Publisher publisher)
    {
        return new PublisherDTO
        {
            Id = publisher.Id,
            Name = publisher.Name,
            Description = publisher.Description
        };
    }
}
