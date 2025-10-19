using AutoMapper;
using RiscoApostaV2.Data.Repositories;
using RiscoApostaV2.Model.DTOs;
using RiscoApostaV2.Model.Entidades;

namespace RiscoApostaV2.Business.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repo;
    private readonly IMapper _mapper;

    public UserService(IUserRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<UserReadDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var entity = await _repo.GetByIdAsync(id, ct);
        return entity is null ? null : _mapper.Map<UserReadDto>(entity);
    }

    public async Task<(IReadOnlyList<UserReadDto> Items, int Total)> GetPagedAsync(
        int page, int pageSize, string? nome, CancellationToken ct = default)
    {
        var (items, total) = await _repo.GetPagedAsync(page, pageSize, nome, ct);
        var dtos = items.Select(_mapper.Map<UserReadDto>).ToList();
        return (dtos, total);
    }

    public async Task<UserReadDto> CreateAsync(UserCreateDto input, CancellationToken ct = default)
    {
        var entity = _mapper.Map<AppUser>(input);
        entity.DataCadastro = DateTime.UtcNow;
        entity = await _repo.AddAsync(entity, ct);
        return _mapper.Map<UserReadDto>(entity);
    }

    public async Task<bool> UpdateAsync(UserUpdateDto input, CancellationToken ct = default)
    {
        var exists = await _repo.ExistsAsync(input.Id, ct);
        if (!exists) return false;

        var entity = _mapper.Map<AppUser>(input);
        await _repo.UpdateAsync(entity, ct);
        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        => await _repo.DeleteAsync(id, ct);
}
