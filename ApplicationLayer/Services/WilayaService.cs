using ApplicationLayer.DTOs.Wilaya;
using ApplicationLayer.Interfaces;
using DomainLayer.Entities;
using DomainLayer.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ApplicationLayer.Services;

public class WilayaService(IAppDbContext db) : IWilayaService
{
    public async Task<List<WilayaDTO>> GetAllAsync(CancellationToken ct)
    {
        return await db.Wilayas
            .AsNoTracking()
            .OrderBy(wilaya => wilaya.Code)
            .Select(wilaya => new WilayaDTO
            {
                Id = wilaya.Id,
                Code = wilaya.Code,
                NameAr = wilaya.NameAr,
                NameFr = wilaya.NameFr
            })
            .ToListAsync(ct);
    }

    public async Task<WilayaDTO> GetByIdAsync(int id, CancellationToken ct)
    {
        var wilaya = await db.Wilayas
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new WilayaDTO
            {
                Id = item.Id,
                Code = item.Code,
                NameAr = item.NameAr,
                NameFr = item.NameFr
            })
            .FirstOrDefaultAsync(ct);

        return wilaya ?? throw new NotFoundException("Wilaya not found.");
    }

    public async Task<WilayaDTO> CreateAsync(SaveWilayaRequest request, CancellationToken ct)
    {
        var code = request.Code.Trim();
        var alreadyExists = await db.Wilayas
            .AsNoTracking()
            .AnyAsync(wilaya => wilaya.Code == code, ct);

        if (alreadyExists)
            throw new ConflictException("Wilaya is already exist.");

        var wilaya = new Wilaya
        {
            Code = code,
            NameAr = request.NameAr.Trim(),
            NameFr = request.NameFr.Trim()
        };

        db.Wilayas.Add(wilaya);
        await db.SaveChangesAsync(ct);
        return ToDto(wilaya);
    }

    public async Task<WilayaDTO> UpdateAsync(int id, SaveWilayaRequest request, CancellationToken ct)
    {
        var wilaya = await db.Wilayas.FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw new NotFoundException("Wilaya not found.");

        wilaya.Code = request.Code.Trim();
        wilaya.NameAr = request.NameAr.Trim();
        wilaya.NameFr = request.NameFr.Trim();

        await db.SaveChangesAsync(ct);
        return ToDto(wilaya);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var wilaya = await db.Wilayas.FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw new NotFoundException("Wilaya not found.");

        var hasRelatedRecords = await db.Wilayas.AnyAsync(item => item.Id == id &&
            (item.Communes.Any() || item.CustomerAddresses.Any() || item.DeliveryFee != null), ct);
        if (hasRelatedRecords)
            throw new ConflictException("This wilaya has related communes, customer addresses, or a delivery fee and cannot be deleted.");

        db.Wilayas.Remove(wilaya);
        await db.SaveChangesAsync(ct);
    }

    private static WilayaDTO ToDto(Wilaya wilaya)
    {
        return new WilayaDTO
        {
            Id = wilaya.Id,
            Code = wilaya.Code,
            NameAr = wilaya.NameAr,
            NameFr = wilaya.NameFr
        };
    }
}
