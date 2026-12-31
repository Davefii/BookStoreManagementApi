using ApplicationLayer.DTOs.CustomerAddresses;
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
    public class CustomerAddressService(IAppDbContext db) : ICustomerAddressService
    {
        private static readonly Expression<Func<CustomerAddress, CustomerAddressDto>> ToDtoExpression = a => new CustomerAddressDto
        {
            Id = a.Id,
            CustomerId = a.CustomerId,
            WilayaId = a.WilayaId,
            WilayaNameAr = a.Wilaya.NameAr,
            WilayaNameFr = a.Wilaya.NameFr,
            CommuneId = a.CommuneId,
            CommuneNameAr = a.Commune.NameAr,
            CommuneNameFr = a.Commune.NameFr,
            Label = a.Label,
            AddressLine = a.AddressLine,
            IsDefault = a.IsDefault,
            CreatedAt = a.CreatedAt
        };

        // ---------- READ ----------

        public async Task<List<CustomerAddressDto>> GetAllAsync(int customerId, CancellationToken ct)
        {
            await EnsureCustomerExistsAsync(customerId, ct);

            return await db.CustomerAddresses.AsNoTracking()
                .Where(a => a.CustomerId == customerId)
                .OrderByDescending(a => a.IsDefault)
                .ThenByDescending(a => a.CreatedAt)
                .ThenBy(a => a.Id)
                .Select(ToDtoExpression)
                .ToListAsync(ct);
        }

        public async Task<CustomerAddressDto> GetByIdAsync(int customerId, int id, CancellationToken ct)
        {
            var address = await db.CustomerAddresses.AsNoTracking()
                .Where(a => a.Id == id && a.CustomerId == customerId)
                .Select(ToDtoExpression)
                .FirstOrDefaultAsync(ct);

            return address ?? throw new NotFoundException("Address not found.");
        }

        // ---------- WRITE ----------

        public async Task<CustomerAddressDto> CreateAsync(
            int customerId, SaveCustomerAddressRequest request, CancellationToken ct)
        {
            await EnsureCustomerExistsAsync(customerId, ct);
            await ValidateLocationAsync(request.WilayaId, request.CommuneId, ct);

            var hasAddresses = await db.CustomerAddresses.AnyAsync(a => a.CustomerId == customerId, ct);
            var makeDefault = request.IsDefault || !hasAddresses;   // the first address is always the default

            if (makeDefault)
                await ClearDefaultAsync(customerId, 0, ct);

            var address = new CustomerAddress
            {
                CustomerId = customerId,
                WilayaId = request.WilayaId,
                CommuneId = request.CommuneId,
                Label = request.Label?.Trim(),
                AddressLine = request.AddressLine.Trim(),
                IsDefault = makeDefault,
                CreatedAt = DateTime.UtcNow
            };

            db.CustomerAddresses.Add(address);
            await db.SaveChangesAsync(ct);

            return await GetByIdAsync(customerId, address.Id, ct);
        }

        public async Task<CustomerAddressDto> UpdateAsync(
            int customerId, int id, SaveCustomerAddressRequest request, CancellationToken ct)
        {
            var address = await FindOwnedAsync(customerId, id, ct);
            await ValidateLocationAsync(request.WilayaId, request.CommuneId, ct);

            address.WilayaId = request.WilayaId;
            address.CommuneId = request.CommuneId;
            address.Label = request.Label?.Trim();
            address.AddressLine = request.AddressLine.Trim();

            // Can become the default here, but cannot stop being the default here.
            if (request.IsDefault && !address.IsDefault)
            {
                await ClearDefaultAsync(customerId, id, ct);
                address.IsDefault = true;
            }

            await db.SaveChangesAsync(ct);

            return await GetByIdAsync(customerId, id, ct);
        }

        public async Task SetDefaultAsync(int customerId, int id, CancellationToken ct)
        {
            var address = await FindOwnedAsync(customerId, id, ct);
            if (address.IsDefault)
                return;

            await ClearDefaultAsync(customerId, id, ct);
            address.IsDefault = true;

            await db.SaveChangesAsync(ct);
        }

        public async Task DeleteAsync(int customerId, int id, CancellationToken ct)
        {
            var address = await FindOwnedAsync(customerId, id, ct);

            if (await db.Orders.AnyAsync(o => o.CustomerAddressId == id, ct))
                throw new ConflictException("This address is used by an order and cannot be deleted.");

            var wasDefault = address.IsDefault;
            db.CustomerAddresses.Remove(address);

            if (wasDefault)
            {
                var next = await db.CustomerAddresses
                    .Where(a => a.CustomerId == customerId && a.Id != id)
                    .OrderByDescending(a => a.CreatedAt)
                    .FirstOrDefaultAsync(ct);

                if (next is not null)
                    next.IsDefault = true;
            }

            await db.SaveChangesAsync(ct);
        }

        // ---------- HELPERS ----------

        private async Task EnsureCustomerExistsAsync(int customerId, CancellationToken ct)
        {
            if (!await db.Customers.AnyAsync(c => c.Id == customerId, ct))
                throw new NotFoundException("Customer not found.");
        }

        // Finds an address ONLY if it belongs to this customer.
        private async Task<CustomerAddress> FindOwnedAsync(int customerId, int id, CancellationToken ct) =>
            await db.CustomerAddresses.FirstOrDefaultAsync(a => a.Id == id && a.CustomerId == customerId, ct)
                ?? throw new NotFoundException("Address not found.");

        private async Task ValidateLocationAsync(int wilayaId, int communeId, CancellationToken ct)
        {
            var commune = await db.Communes.AsNoTracking()
                .Where(c => c.Id == communeId)
                .Select(c => new { c.WilayaId })
                .FirstOrDefaultAsync(ct)
                ?? throw new NotFoundException("Commune not found.");

            if (commune.WilayaId != wilayaId)
                throw new BadRequestException("The commune does not belong to the selected wilaya.");
        }

        private async Task ClearDefaultAsync(int customerId, int exceptId, CancellationToken ct)
        {
            var others = await db.CustomerAddresses
                .Where(a => a.CustomerId == customerId && a.IsDefault && a.Id != exceptId)
                .ToListAsync(ct);

            foreach (var other in others)
                other.IsDefault = false;
        }
    }
}
