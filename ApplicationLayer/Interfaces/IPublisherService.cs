using ApplicationLayer.DTOs.Publisher;

namespace ApplicationLayer.Interfaces;

public interface IPublisherService
{
    Task<List<PublisherDTO>> GetAllAsync(CancellationToken ct);
    Task<PublisherDTO> GetByIdAsync(int id, CancellationToken ct);
    Task<PublisherDTO> CreateAsync(SavePublisherRequest request, CancellationToken ct);
    Task<PublisherDTO> UpdateAsync(int id, SavePublisherRequest request, CancellationToken ct);
    Task DeleteAsync(int id, CancellationToken ct);
}
