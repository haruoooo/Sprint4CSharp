using AutoMapper;
using RiscoApostaV2.Model.DTOs;
using RiscoApostaV2.Model.Entidades;

namespace RiscoApostaV2.API.Mapping;

public class UserProfile : Profile
{
    public UserProfile()
    {
        CreateMap<AppUser, UserReadDto>();

        CreateMap<UserCreateDto, AppUser>()
            .ForMember(d => d.Id, o => o.Ignore())
            .ForMember(d => d.DataCadastro, o => o.Ignore());

        CreateMap<UserUpdateDto, AppUser>()
            .ForMember(d => d.DataCadastro, o => o.Ignore());
    }
}
