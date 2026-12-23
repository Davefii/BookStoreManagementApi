using ApplicationLayer.DTOs.Commune;
using ApplicationLayer.Interfaces;
using DomainLayer.Entities;
using DomainLayer.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ApplicationLayer.Services;

public class CommuneService(IAppDbContext db) : ICommuneService
{
    public async Task<List<CommuneDTO>> GetAllAsync(CancellationToken ct)
    {
        return await db.Communes
            .AsNoTracking()
            .OrderBy(commune => commune.NameFr)
            .Select(commune => new CommuneDTO
            {
                Id = commune.Id,
                WilayaId = commune.WilayaId,
                NameAr = commune.NameAr,
                NameFr = commune.NameFr
            })
            .ToListAsync(ct);
    }

    public async Task<CommuneDTO> GetByIdAsync(int id, CancellationToken ct)
    {
        var commune = await db.Communes
            .AsNoTracking()
            .Where(item => item.Id == id)
            .Select(item => new CommuneDTO
            {
                Id = item.Id,
                WilayaId = item.WilayaId,
                NameAr = item.NameAr,
                NameFr = item.NameFr
            })
            .FirstOrDefaultAsync(ct);

        return commune ?? throw new NotFoundException("Commune not found.");
    }

    public async Task<CommuneDTO> CreateAsync(SaveCommuneRequest request, CancellationToken ct)
    {
        await EnsureWilayaExistsAsync(request.WilayaId, ct);

        var commune = new Commune
        {
            WilayaId = request.WilayaId,
            NameAr = request.NameAr.Trim(),
            NameFr = request.NameFr.Trim()
        };

        db.Communes.Add(commune);
        await db.SaveChangesAsync(ct);
        return ToDto(commune);
    }

    public async Task<CommuneDTO> UpdateAsync(int id, SaveCommuneRequest request, CancellationToken ct)
    {
        var commune = await db.Communes.FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw new NotFoundException("Commune not found.");

        await EnsureWilayaExistsAsync(request.WilayaId, ct);

        commune.WilayaId = request.WilayaId;
        commune.NameAr = request.NameAr.Trim();
        commune.NameFr = request.NameFr.Trim();

        await db.SaveChangesAsync(ct);
        return ToDto(commune);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var commune = await db.Communes.FirstOrDefaultAsync(item => item.Id == id, ct)
            ?? throw new NotFoundException("Commune not found.");

        var hasCustomerAddresses = await db.Communes.AnyAsync(item =>
            item.Id == id && item.CustomerAddresses.Any(), ct);
        if (hasCustomerAddresses)
            throw new ConflictException("This commune has customer addresses and cannot be deleted.");

        db.Communes.Remove(commune);
        await db.SaveChangesAsync(ct);
    }

    private async Task EnsureWilayaExistsAsync(int wilayaId, CancellationToken ct)
    {
        var exists = await db.Wilayas.AsNoTracking().AnyAsync(wilaya => wilaya.Id == wilayaId, ct);
        if (!exists)
            throw new NotFoundException("Wilaya not found.");
    }

    private static CommuneDTO ToDto(Commune commune)
    {
        return new CommuneDTO
        {
            Id = commune.Id,
            WilayaId = commune.WilayaId,
            NameAr = commune.NameAr,
            NameFr = commune.NameFr
        };
    }
}
