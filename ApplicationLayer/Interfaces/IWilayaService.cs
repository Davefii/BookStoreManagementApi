using ApplicationLayer.DTOs.Wilaya;

namespace ApplicationLayer.Interfaces;

public interface IWilayaService
{
    Task<List<WilayaDTO>> GetAllAsync(CancellationToken ct);
    Task<WilayaDTO> GetByIdAsync(int id, CancellationToken ct);
    Task<WilayaDTO> CreateAsync(SaveWilayaRequest request, CancellationToken ct);
    Task<WilayaDTO> UpdateAsync(int id, SaveWilayaRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
