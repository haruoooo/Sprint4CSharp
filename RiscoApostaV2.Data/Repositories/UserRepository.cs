using Microsoft.EntityFrameworkCore;
using RiscoApostaV2.Data.Context;
using RiscoApostaV2.Model.Entidades;

namespace RiscoApostaV2.Data.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db) => _db = db;

    public async Task<AppUser?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.Users.AsNoTracking().FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<(IReadOnlyList<AppUser> Items, int Total)> GetPagedAsync(
        int page, int pageSize, string? nome, CancellationToken ct = default)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;

        var query = _db.Users.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(nome))
            query = query.Where(a => a.Nome.ToLower().Contains(nome.ToLower()));

        var total = await query.CountAsync(ct);
        var items = await query
            .OrderBy(a => a.Nome)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, total);
    }

    public async Task<AppUser> AddAsync(AppUser entity, CancellationToken ct = default)
    {
        _db.Users.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(AppUser entity, CancellationToken ct = default)
    {
        _db.Users.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await _db.Users.FirstOrDefaultAsync(a => a.Id == id, ct);
        if (existing is null) return false;
        _db.Users.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public async Task<bool> ExistsAsync(int id, CancellationToken ct = default)
        => await _db.Users.AnyAsync(a => a.Id == id, ct);
}
