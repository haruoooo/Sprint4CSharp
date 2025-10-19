using RiscoApostaV2.Model.DTOs;

namespace RiscoApostaV2.Business.Services;

public interface IUserService
{
    Task<UserReadDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<(IReadOnlyList<UserReadDto> Items, int Total)> GetPagedAsync(
        int page, int pageSize, string? nome, CancellationToken ct = default);
    Task<UserReadDto> CreateAsync(UserCreateDto input, CancellationToken ct = default);
    Task<bool> UpdateAsync(UserUpdateDto input, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
