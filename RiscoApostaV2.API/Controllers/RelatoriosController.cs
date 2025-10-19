using Microsoft.AspNetCore.Mvc;
using RiscoApostaV2.Business.Services;
using RiscoApostaV2.Model.DTOs;

namespace RiscoApostaV2.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Relatório")] 
public class RelatoriosController : ControllerBase
{
    private readonly IRelatoriosService _service;
    public RelatoriosController(IRelatoriosService service) => _service = service;

    [HttpGet("controledeatendimento")]
    public async Task<ActionResult<IReadOnlyList<UserSemAtendimentoDto>>> UsuariosSemAtendimento(
        [FromQuery] int dias = 30,
        CancellationToken ct = default)
    {
        var result = await _service.UsuariosSemAtendimentoAsync(dias, ct);
        return Ok(result);
    }

    [HttpGet("altorisco")]
    public async Task<ActionResult<IReadOnlyList<UserAltoRiscoDto>>> UsuariosAltoRisco(
        [FromQuery] int dias = 30,
        [FromQuery] int minEventos = 2,
        [FromQuery] int maxAtendimentos = 0,
        [FromQuery] int take = 20,
        CancellationToken ct = default)
    {
        var result = await _service.UsuariosAltoRiscoAsync(dias, minEventos, maxAtendimentos, take, ct);
        return Ok(result);
    }
}
