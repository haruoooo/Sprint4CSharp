using RiscoApostaV2.Model.Entidades;

namespace RiscoApostaV2.Data.Repositories;

public interface IAtendimentoConsultaRepository
{
    Task<AtendimentoConsulta?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<(IReadOnlyList<AtendimentoConsulta> Items, int Total)> GetPagedAsync(
        int page, int pageSize, int? appUserId, DateTime? de, DateTime? ate, string? profissional, CancellationToken ct = default);

    Task<AtendimentoConsulta> AddAsync(AtendimentoConsulta entity, CancellationToken ct = default);
    Task UpdateAsync(AtendimentoConsulta entity, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<bool> ExistsAsync(int id, CancellationToken ct = default);
}
