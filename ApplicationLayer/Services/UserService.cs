using ApplicationLayer.DTOs.Common;
using ApplicationLayer.DTOs.Users;
using ApplicationLayer.Interfaces;
using DomainLayer.Constants;
using DomainLayer.Entities;
using DomainLayer.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace ApplicationLayer.Services
{
    public class UserService(IAppDbContext db, IPasswordService passwords) : IUserService
    {
        private static readonly Expression<Func<User, UserDto>> ToDtoExpression = u => new UserDto
        {
            Id = u.Id,
            Email = u.Email,
            IsActive = u.IsActive,
            CreatedAt = u.CreatedAt,
            Roles = u.Roles.Select(r => r.Name).ToList(),
            CustomerId = u.Customer == null ? (int?)null : u.Customer.Id
        };

        // ---------- READ ----------

        public async Task<PagedResult<UserDto>> GetAllAsync(UserQuery q, CancellationToken ct)
        {
            var query = db.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(q.Search))
            {
                var search = q.Search.Trim();
                query = query.Where(u => u.Email.Contains(search)
                    || (u.Customer != null && u.Customer.FullName.Contains(search)));
            }

            if (!string.IsNullOrWhiteSpace(q.Role))
            {
                var role = q.Role.Trim();
                query = query.Where(u => u.Roles.Any(r => r.Name == role));
            }

            if (q.IsActive.HasValue)
                query = query.Where(u => u.IsActive == q.IsActive.Value);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .OrderBy(u => u.Email).ThenBy(u => u.Id)
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .Select(ToDtoExpression)
                .ToListAsync(ct);

            return new PagedResult<UserDto>
            {
                Items = items,
                Page = q.Page,
                PageSize = q.PageSize,
                TotalCount = totalCount
            };
        }

        public async Task<UserDto> GetByIdAsync(int id, CancellationToken ct)
        {
            var user = await db.Users.AsNoTracking()
                .Where(u => u.Id == id)
                .Select(ToDtoExpression)
                .FirstOrDefaultAsync(ct);

            return user ?? throw new NotFoundException("User not found.");
        }

        // ---------- WRITE ----------

        public async Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct)
        {
            var email = NormalizeEmail(request.Email);
            await EnsureEmailIsUniqueAsync(email, 0, ct);
            var roles = await LoadRolesAsync(request.Roles, ct);

            var isCustomer = roles.Any(r => r.Name == RoleNames.Customer);
            if (isCustomer && (string.IsNullOrWhiteSpace(request.FullName) || string.IsNullOrWhiteSpace(request.Phone)))
                throw new BadRequestException("FullName and Phone are required for a Customer user.");

            var now = DateTime.UtcNow;
            var user = new User
            {
                Email = email,
                PasswordHash = passwords.Hash(request.Password),
                IsActive = true,
                CreatedAt = now
            };

            foreach (var role in roles) user.Roles.Add(role);

            if (isCustomer)
            {
                user.Customer = new Customer
                {
                    FullName = request.FullName!.Trim(),
                    Phone = request.Phone!.Trim(),
                    Email = email,
                    CreatedAt = now
                };
            }

            db.Users.Add(user);
            await db.SaveChangesAsync(ct);   // user, roles and customer: one transaction

            return await ReadDtoAsync(user.Id, ct);
        }

        public async Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct)
        {
            var user = await db.Users
                .Include(u => u.Roles)
                .Include(u => u.Customer)
                .FirstOrDefaultAsync(u => u.Id == id, ct)
                ?? throw new NotFoundException("User not found.");

            var email = NormalizeEmail(request.Email);
            await EnsureEmailIsUniqueAsync(email, id, ct);
            var roles = await LoadRolesAsync(request.Roles, ct);

            var hadCustomerRole = user.Roles.Any(r => r.Name == RoleNames.Customer);
            var willHaveCustomerRole = roles.Any(r => r.Name == RoleNames.Customer);
            if (hadCustomerRole != willHaveCustomerRole)
                throw new ConflictException("The Customer role cannot be added or removed here.");

            user.Email = email;
            user.IsActive = request.IsActive;

            if (user.Customer is not null)
                user.Customer.Email = email;   // keep the two email columns equal

            user.Roles.Clear();
            foreach (var role in roles) user.Roles.Add(role);

            await db.SaveChangesAsync(ct);

            return await ReadDtoAsync(id, ct);
        }

        public async Task ResetPasswordAsync(int id, ResetPasswordRequest request, CancellationToken ct)
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id, ct)
                ?? throw new NotFoundException("User not found.");

            user.PasswordHash = passwords.Hash(request.NewPassword);
            await db.SaveChangesAsync(ct);
        }

        public async Task DeactivateAsync(int id, CancellationToken ct)
        {
            var user = await db.Users.FirstOrDefaultAsync(u => u.Id == id, ct)
                ?? throw new NotFoundException("User not found.");

            user.IsActive = false;
            await db.SaveChangesAsync(ct);
        }

        // ---------- HELPERS ----------

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        private async Task EnsureEmailIsUniqueAsync(string email, int excludeUserId, CancellationToken ct)
        {
            var exists = await db.Users.AnyAsync(u => u.Email == email && u.Id != excludeUserId, ct);
            if (exists)
                throw new ConflictException("This email is already registered.");
        }

        private async Task<List<Role>> LoadRolesAsync(List<string> requested, CancellationToken ct)
        {
            var names = requested
                .Select(n => n.Trim())
                .Where(n => n.Length > 0)
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            var roles = await db.Roles.Where(r => names.Contains(r.Name)).ToListAsync(ct);
            if (roles.Count != names.Count)
                throw new NotFoundException("One or more roles were not found.");

            return roles;
        }

        private Task<UserDto> ReadDtoAsync(int id, CancellationToken ct) =>
            db.Users.AsNoTracking()
                .Where(u => u.Id == id)
                .Select(ToDtoExpression)
                .FirstAsync(ct);
    }
}
