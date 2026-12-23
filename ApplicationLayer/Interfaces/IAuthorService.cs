using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Authors;
using ApplicationLayer.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Interfaces
{
    public interface IAuthorService
    {
        Task<List<AuthorDto>> GetAllAsync(CancellationToken ct);
        Task<AuthorDto> GetByIdAsync(int id, CancellationToken ct);
        Task<AuthorDto> CreateAsync(SaveAuthorRequest request, CancellationToken ct);
        Task<AuthorDto> UpdateAsync(int id, SaveAuthorRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
