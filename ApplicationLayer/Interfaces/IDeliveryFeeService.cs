using ApplicationLayer.DTOs.DeliveryFee;

namespace ApplicationLayer.Interfaces;

public interface IDeliveryFeeService
{
    Task<List<DeliveryFeeDTO>> GetAllAsync(CancellationToken ct);
    Task<DeliveryFeeDTO> GetByWilayaIdAsync(int wilayaId, CancellationToken ct);
    Task<DeliveryFeeDTO> CreateAsync(CreateDeliveryFeeRequest request, CancellationToken ct);
    Task<DeliveryFeeDTO> UpdateAsync(int wilayaId, UpdateDeliveryFeeRequest request, CancellationToken ct);
    Task DeleteAsync(int wilayaId, CancellationToken ct);
}
