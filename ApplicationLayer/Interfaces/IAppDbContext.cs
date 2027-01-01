using DomainLayer.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Interfaces
{
    public interface IAppDbContext
    {
        DbSet<Book> Books { get; }
        DbSet<Author> Authors { get; }
        DbSet<Category> Categories { get; }
        DbSet<Publisher> Publishers { get; }
        DbSet<DeliveryFee> DeliveryFees { get; }
        DbSet<InventoryTransaction> InventoryTransactions { get; }
        DbSet<Wilaya> Wilayas { get; }
        DbSet<Commune> Communes { get; }
        DbSet<Customer> Customers { get; }
        DbSet<CustomerAddress> CustomerAddresses { get; }
        DbSet<Order> Orders { get; }
        DbSet<OrderItem> OrderItems { get; }
        DbSet<OrderStatusHistory> OrderStatusHistories { get; }
        DbSet<User> Users { get; }
        DbSet<Role> Roles { get; }
        DbSet<RefreshToken> RefreshTokens { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
