using ApplicationLayer.DTOs.Common;
using ApplicationLayer.DTOs.Customers;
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
    public class CustomerService(IAppDbContext db) : ICustomerService
    {
        private static readonly Expression<Func<Customer, CustomerDto>> ToDtoExpression = c => new CustomerDto
        {
            Id = c.Id,
            UserId = c.UserId,
            FullName = c.FullName,
            Phone = c.Phone,
            Email = c.Email,
            IsActive = c.User.IsActive,
            OrdersCount = c.Orders.Count,
            CreatedAt = c.CreatedAt
        };

        public async Task<PagedResult<CustomerDto>> GetAllAsync(CustomerQuery q, CancellationToken ct)
        {
            var query = db.Customers.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var search = q.Search.Trim();
                query = query.Where(c => c.FullName.Contains(search)
                    || c.Phone.Contains(search)
                    || (c.Email != null && c.Email.Contains(search)));
            }

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(c => c.FullName).ThenBy(c => c.Id)
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .Select(ToDtoExpression)
                .ToListAsync(ct);

            return new PagedResult<CustomerDto>
            {
                Items = items,
                Page = q.Page,
                PageSize = q.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<CustomerDto> GetByIdAsync(int id, CancellationToken ct)
        {
            var customer = await db.Customers.AsNoTracking()
                .Where(c => c.Id == id)
                .Select(ToDtoExpression)
                .FirstOrDefaultAsync(ct);

            return customer ?? throw new NotFoundException("Customer not found.");
        }

        public async Task<CustomerDto> UpdateAsync(int id, UpdateCustomerRequest request, CancellationToken ct)
        {
            var customer = await db.Customers.FirstOrDefaultAsync(c => c.Id == id, ct)
                ?? throw new NotFoundException("Customer not found.");

            customer.FullName = request.FullName.Trim();
            customer.Phone = request.Phone.Trim();

            await db.SaveChangesAsync(ct);

            return await GetByIdAsync(id, ct);
        }
    }
}
