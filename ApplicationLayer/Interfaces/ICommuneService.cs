using ApplicationLayer.DTOs.Commune;

namespace ApplicationLayer.Interfaces;

public interface ICommuneService
{
    Task<List<CommuneDTO>> GetAllAsync(CancellationToken ct);
    Task<CommuneDTO> GetByIdAsync(int id, CancellationToken ct);
    Task<CommuneDTO> CreateAsync(SaveCommuneRequest request, CancellationToken ct);
    Task<CommuneDTO> UpdateAsync(int id, SaveCommuneRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
