using Microsoft.EntityFrameworkCore;
using RiscoApostaV2.Data.Context;
using RiscoApostaV2.Model.Entidades;

namespace RiscoApostaV2.Data.Repositories;

public class AtendimentoConsultaRepository : IAtendimentoConsultaRepository
{
    private readonly AppDbContext _db;
    public AtendimentoConsultaRepository(AppDbContext db) => _db = db;

    public async Task<AtendimentoConsulta?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.AtendimentosConsulta.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, ct);

    public async Task<(IReadOnlyList<AtendimentoConsulta> Items, int Total)> GetPagedAsync(
        int page, int pageSize, int? appUserId, DateTime? de, DateTime? ate, string? profissional, CancellationToken ct = default)
    {
        if (page <= 0) page = 1;
        if (pageSize <= 0) pageSize = 10;

        var q = _db.AtendimentosConsulta.AsNoTracking().AsQueryable();

        if (appUserId.HasValue) q = q.Where(s => s.AppUserId == appUserId.Value);
        if (de.HasValue) q = q.Where(s => s.DataHora >= de.Value);
        if (ate.HasValue) q = q.Where(s => s.DataHora <= ate.Value);
        if (!string.IsNullOrWhiteSpace(profissional))
            q = q.Where(s => s.Profissional.ToLower().Contains(profissional.ToLower()));

        var total = await q.CountAsync(ct);
        var items = await q.OrderByDescending(s => s.DataHora)
                           .ThenBy(s => s.Id)
                           .Skip((page - 1) * pageSize)
                           .Take(pageSize)
                           .ToListAsync(ct);

        return (items, total);
    }

    public async Task<AtendimentoConsulta> AddAsync(AtendimentoConsulta entity, CancellationToken ct = default)
    {
        _db.AtendimentosConsulta.Add(entity);
        await _db.SaveChangesAsync(ct);
        return entity;
    }

    public async Task UpdateAsync(AtendimentoConsulta entity, CancellationToken ct = default)
    {
        _db.AtendimentosConsulta.Update(entity);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var existing = await _db.AtendimentosConsulta.FirstOrDefaultAsync(s => s.Id == id, ct);
        if (existing is null) return false;
        _db.AtendimentosConsulta.Remove(existing);
        await _db.SaveChangesAsync(ct);
        return true;
    }

    public Task<bool> ExistsAsync(int id, CancellationToken ct = default)
        => _db.AtendimentosConsulta.AnyAsync(s => s.Id == id, ct);
}
