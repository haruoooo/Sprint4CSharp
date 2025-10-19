using RiscoApostaV2.Model.Entidades;

namespace RiscoApostaV2.Data.Repositories;

public interface IUserRepository
{
    Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<(IReadOnlyList<AppUser> Items, int Total)> GetPagedAsync(
        int page, int pageSize, string? nome, CancellationToken ct = default);
    Task<AppUser> AddAsync(AppUser entity, CancellationToken ct = default);
    Task UpdateAsync(AppUser entity, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
}
