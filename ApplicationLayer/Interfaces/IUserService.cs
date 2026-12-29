using ApplicationLayer.DTOs.Common;
using ApplicationLayer.DTOs.Users;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationLayer.Interfaces
{
    public interface IUserService
    {
        Task<PagedResult<UserDto>> GetAllAsync(UserQuery query, CancellationToken ct);
        Task<UserDto> GetByIdAsync(int id, CancellationToken ct);
        Task<UserDto> CreateAsync(CreateUserRequest request, CancellationToken ct);
        Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, CancellationToken ct);
        Task ResetPasswordAsync(int id, ResetPasswordRequest request, CancellationToken ct);
        Task DeactivateAsync(int id, CancellationToken ct);
    }
}
