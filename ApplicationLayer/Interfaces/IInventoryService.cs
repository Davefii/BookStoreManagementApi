using ApplicationLayer.DTOs.Common;
using ApplicationLayer.DTOs.InventoryTransaction;
using DomainLayer.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Interfaces
{
    public interface IInventoryService
    {
        Task<InventoryTransactionDto> AdjustAsync(AdjustStockRequest request, int? userId, CancellationToken ct);
        Task<List<LowStockBookDto>> GetLowStockAsync(CancellationToken ct);
        Task<PagedResult<InventoryTransactionDto>> GetTransactionsAsync(InventoryTransactionQuery query, CancellationToken ct);
    }
}
