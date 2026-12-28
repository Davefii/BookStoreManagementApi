using ApplicationLayer.DTOs.Common;
using ApplicationLayer.DTOs.InventoryTransaction;
using ApplicationLayer.Interfaces;
using DomainLayer.Entities;
using DomainLayer.Enums;
using DomainLayer.Exceptions;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Services
{
    public class InventoryService(IAppDbContext db) : IInventoryService
    {
        public async Task<InventoryTransactionDto> AdjustAsync(AdjustStockRequest request, int? userID, CancellationToken ct)
        {
            if (!Enum.TryParse<InventoryTransactionType.TransactionType>(request.TransactionType, true, out var type)
            || !Enum.IsDefined(type))
                throw new ConflictException("Unknown transaction type.");
            if (type == InventoryTransactionType.TransactionType.Adjustment)
            {
                if (request.Quantity == 0)
                    throw new ConflictException("Quantity cannot be zero.");
            }
            else if (request.Quantity <= 0)
            {
                throw new ConflictException("Quantity must be greater than zero.");
            }
            // 3. Some types must explain why
            if (type is InventoryTransactionType.TransactionType.Adjustment 
                or InventoryTransactionType.TransactionType.Damaged 
                or InventoryTransactionType.TransactionType.Lost
                && string.IsNullOrWhiteSpace(request.Reason))
                throw new ConflictException("A reason is required for this transaction type.");
            // 4. Load the book WITH tracking, because we will change it
            var book = await db.Books.FirstOrDefaultAsync(b => b.Id == request.BookId, ct)
                ?? throw new NotFoundException("Book not found.");
            // 5. Work out the change: plus or minus
            var change = type switch
            {
                InventoryTransactionType.TransactionType.StockReceived
                    or InventoryTransactionType.TransactionType.InitialStock
                    or InventoryTransactionType.TransactionType.Return
                    or InventoryTransactionType.TransactionType.Adjustment => request.Quantity,

                InventoryTransactionType.TransactionType.Lost
                    or InventoryTransactionType.TransactionType.Damaged
                    or InventoryTransactionType.TransactionType.Sale => -request.Quantity,
                _ => throw new ConflictException("Unknown transaction type.")
            };
            var previous = book.StockQuantity;
            var updated = previous + change;

            if (updated < 0)
                throw new ConflictException("Not enough stock for this operation.");

            // 6. Two changes, one save
            book.StockQuantity = updated;
            var row = new InventoryTransaction
            {
                BookId = book.Id,
                UserId = userID,
                TransactionType = type.ToString(),
                Quantity = Math.Abs(change),
                PreviousQuantity = previous,
                NewQuantity = updated,
                Reason = request.Reason?.Trim(),
                CreatedAt = DateTime.UtcNow
            };
            db.InventoryTransactions.Add(row);

            await db.SaveChangesAsync(ct);

            return new InventoryTransactionDto
            {
                Id = row.Id,
                BookId = book.Id,
                BookTitle = book.Title,
                TransactionType = row.TransactionType,
                Quantity = row.Quantity,
                PreviousQuantity = row.PreviousQuantity,
                NewQuantity = row.NewQuantity,
                Reason = row.Reason,
                CreatedAt = row.CreatedAt
            };

        }

        public async Task<List<LowStockBookDto>> GetLowStockAsync(CancellationToken ct)
        {
            return await db.Books
                .AsNoTracking()
                .Where(b => b.IsActive && b.StockQuantity <= b.MinimumStockLevel)
                .OrderBy(b => b.StockQuantity)
                .ThenBy(b => b.Title)
                .Select(b => new LowStockBookDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Isbn = b.Isbn,
                    StockQuantity = b.StockQuantity,
                    MinimumStockLevel = b.MinimumStockLevel
                })
                .ToListAsync(ct);
        }
        public async Task<PagedResult<InventoryTransactionDto>> GetTransactionsAsync(InventoryTransactionQuery q, CancellationToken ct)
        {
            var query = db.InventoryTransactions.AsNoTracking();
            if (q.BookId.HasValue)
                query = query.Where(t => t.BookId == q.BookId);
            
            var totalCount = await query.CountAsync(ct);
            var items = await query
                .OrderByDescending(t => t.CreatedAt).ThenByDescending(I => I.Id)
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .Select(t => new InventoryTransactionDto
                {
                    Id = t.Id,
                    BookId = t.BookId,
                    BookTitle = t.Book.Title,
                    TransactionType = t.TransactionType,
                    Quantity = t.Quantity,
                    PreviousQuantity = t.PreviousQuantity,
                    NewQuantity = t.NewQuantity,
                    Reason = t.Reason,
                    CreatedAt = t.CreatedAt
                }).ToListAsync(ct);
            return new PagedResult<InventoryTransactionDto>
            {
                Items = items,
                Page = q.Page,
                PageSize = q.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
