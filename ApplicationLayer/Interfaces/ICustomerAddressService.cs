using ApplicationLayer.DTOs.CustomerAddresses;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Interfaces
{
    public interface ICustomerAddressService
    {
        Task<List<CustomerAddressDto>> GetAllAsync(int customerId, CancellationToken ct);
        Task<CustomerAddressDto> GetByIdAsync(int customerId, int id, CancellationToken ct);
        Task<CustomerAddressDto> CreateAsync(int customerId, SaveCustomerAddressRequest request, CancellationToken ct);
        Task<CustomerAddressDto> UpdateAsync(int customerId, int id, SaveCustomerAddressRequest request, CancellationToken ct);
        Task SetDefaultAsync(int customerId, int id, CancellationToken ct);
        Task DeleteAsync(int customerId, int id, CancellationToken ct);
    }
}
