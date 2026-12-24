using ApplicationLayer.DTOs.Books;
using ApplicationLayer.DTOs.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Interfaces
{
    public interface IBookService
    {
        Task<PagedResult<BookDto>> GetAllAsync(BookQuery query, CancellationToken ct);
        Task<BookDto> GetByIdAsync(int id, CancellationToken ct);
        Task<BookDto> CreateAsync(SaveBookRequest request, CancellationToken ct);
        Task<BookDto> UpdateAsync(int id, SaveBookRequest request, CancellationToken ct);
        Task DeleteAsync(int id, CancellationToken ct);
    }
}
