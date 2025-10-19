using AutoMapper;
using RiscoApostaV2.Model.DTOs;
using RiscoApostaV2.Model.Entidades;

namespace RiscoApostaV2.API.Mapping;

public class AtendimentoConsultaProfile : Profile
{
    public AtendimentoConsultaProfile()
    {
        CreateMap<AtendimentoConsulta, AtendimentoConsultaReadDto>();
        CreateMap<AtendimentoConsultaCreateDto, AtendimentoConsulta>()
            .ForMember(d => d.Id, o => o.Ignore());
        CreateMap<AtendimentoConsultaUpdateDto, AtendimentoConsulta>();
    }
}
