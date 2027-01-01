using ApplicationLayer.DTOs.DeliveryFee;
using ApplicationLayer.Interfaces;
using DomainLayer.Entities;
using DomainLayer.Exceptions;
using Microsoft.EntityFrameworkCore;

namespace ApplicationLayer.Services;

public class DeliveryFeeService(IAppDbContext db) : IDeliveryFeeService
{
    public async Task<List<DeliveryFeeDTO>> GetAllAsync(CancellationToken ct)
    {
        return await db.DeliveryFees
            .AsNoTracking()
            .OrderBy(deliveryFee => deliveryFee.WilayaId)
            .Select(deliveryFee => new DeliveryFeeDTO
            {
                WilayaId = deliveryFee.WilayaId,
                Fee = deliveryFee.Fee,
                IsActive = deliveryFee.IsActive
            })
            .ToListAsync(ct);
    }

    public async Task<DeliveryFeeDTO> GetByWilayaIdAsync(int wilayaId, CancellationToken ct)
    {
        var deliveryFee = await db.DeliveryFees
            .AsNoTracking()
            .Where(item => item.WilayaId == wilayaId)
            .Select(item => new DeliveryFeeDTO
            {
                WilayaId = item.WilayaId,
                Fee = item.Fee,
                IsActive = item.IsActive
            })
            .FirstOrDefaultAsync(ct);

        return deliveryFee ?? throw new NotFoundException("Delivery fee not found for this Wilaya.");
    }

    public async Task<DeliveryFeeDTO> CreateAsync(CreateDeliveryFeeRequest request, CancellationToken ct)
    {
        var wilayaExists = await db.Wilayas
            .AsNoTracking()
            .AnyAsync(wilaya => wilaya.Id == request.WilayaId, ct);
        if (!wilayaExists)
            throw new NotFoundException("Wilaya not found.");

        var feeExists = await db.DeliveryFees
            .AsNoTracking()
            .AnyAsync(deliveryFee => deliveryFee.WilayaId == request.WilayaId, ct);
        if (feeExists)
            throw new ConflictException("A delivery fee already exists for this Wilaya.");

        var deliveryFee = new DeliveryFee
        {
            WilayaId = request.WilayaId,
            Fee = request.Fee,
            IsActive = request.IsActive
        };

        db.DeliveryFees.Add(deliveryFee);
        await db.SaveChangesAsync(ct);
        return ToDto(deliveryFee);
    }

    public async Task<DeliveryFeeDTO> UpdateAsync(int wilayaId, UpdateDeliveryFeeRequest request, CancellationToken ct)
    {
        var deliveryFee = await db.DeliveryFees
            .FirstOrDefaultAsync(item => item.WilayaId == wilayaId, ct)
            ?? throw new NotFoundException("Delivery fee not found for this Wilaya.");

        deliveryFee.Fee = request.Fee;
        deliveryFee.IsActive = request.IsActive;

        await db.SaveChangesAsync(ct);
        return ToDto(deliveryFee);
    }

    public async Task DeleteAsync(int wilayaId, CancellationToken ct)
    {
        var deliveryFee = await db.DeliveryFees
            .FirstOrDefaultAsync(item => item.WilayaId == wilayaId, ct)
            ?? throw new NotFoundException("Delivery fee not found for this Wilaya.");

        db.DeliveryFees.Remove(deliveryFee);
        await db.SaveChangesAsync(ct);
    }

    private static DeliveryFeeDTO ToDto(DeliveryFee deliveryFee)
    {
        return new DeliveryFeeDTO
        {
            WilayaId = deliveryFee.WilayaId,
            Fee = deliveryFee.Fee,
            IsActive = deliveryFee.IsActive
        };
    }
}
