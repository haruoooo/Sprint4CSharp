using AutoMapper;
using RiscoApostaV2.Data.Repositories;
using RiscoApostaV2.Model.DTOs;
using RiscoApostaV2.Model.Entidades;

namespace RiscoApostaV2.Business.Services;

public class AtendimentoConsultaService : IAtendimentoConsultaService
{
    private readonly IAtendimentoConsultaRepository _repo;
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;

    public AtendimentoConsultaService(IAtendimentoConsultaRepository repo, IUserRepository users, IMapper mapper)
    {
        _repo = repo;
        _users = users;
        _mapper = mapper;
    }

    public async Task<AtendimentoConsultaReadDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        return entity is null ? null : _mapper.Map<AtendimentoConsultaReadDto>(entity);
    }

    public async Task<(IReadOnlyList<AtendimentoConsultaReadDto> Items, int Total)> GetPagedAsync(
        int page, int pageSize, int? appUserId, DateTime? de, DateTime? ate, string? profissional, CancellationToken ct = default)
    {
        var (items, total) = await _repo.GetPagedAsync(page, pageSize, appUserId, de, ate, profissional, ct);
        var dtos = items.Select(_mapper.Map<AtendimentoConsultaReadDto>).ToList();
        return (dtos, total);
    }

    public async Task<AtendimentoConsultaReadDto?> CreateAsync(AtendimentoConsultaCreateDto input, CancellationToken ct = default)
    {
        var user = await _users.GetByIdAsync(input.AppUserId, ct);
        if (user is null) return null;

        var entity = _mapper.Map<AtendimentoConsulta>(input);
        entity = await _repo.AddAsync(entity, ct);
        return _mapper.Map<AtendimentoConsultaReadDto>(entity);
    }

    public async Task<bool> UpdateAsync(AtendimentoConsultaUpdateDto input, CancellationToken ct = default)
    {
        var exists = await _repo.ExistsAsync(input.Id, ct);
        if (!exists) return false;

        var user = await _users.GetByIdAsync(input.AppUserId, ct);
        if (user is null) return false;

        var entity = _mapper.Map<AtendimentoConsulta>(input);
        await _repo.UpdateAsync(entity, ct);
        return true;
    }

    public Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        => _repo.DeleteAsync(id, ct);
}
