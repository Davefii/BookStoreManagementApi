using ApplicationLayer.DTOs.Common;
using ApplicationLayer.DTOs.Customers;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Interfaces
{
    public interface ICustomerService
    {
        Task<PagedResult<CustomerDto>> GetAllAsync(CustomerQuery query, CancellationToken ct);
        Task<CustomerDto> GetByIdAsync(int id, CancellationToken ct);
        Task<CustomerDto> UpdateAsync(int id, UpdateCustomerRequest request, CancellationToken ct);
    }
}
