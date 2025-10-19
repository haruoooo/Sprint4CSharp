using RiscoApostaV2.Model.DTOs;

namespace RiscoApostaV2.Business.Services;

public interface IAtendimentoConsultaService
{
    Task<AtendimentoConsultaReadDto?> GetByIdAsync(int id, CancellationToken ct = default);

    Task<(IReadOnlyList<AtendimentoConsultaReadDto> Items, int Total)> GetPagedAsync(
        int page, int pageSize, int? appUserId, DateTime? de, DateTime? ate, string? profissional, CancellationToken ct = default);

    Task<AtendimentoConsultaReadDto?> CreateAsync(AtendimentoConsultaCreateDto input, CancellationToken ct = default);
    Task<bool> UpdateAsync(AtendimentoConsultaUpdateDto input, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
