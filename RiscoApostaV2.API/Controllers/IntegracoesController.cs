using Microsoft.AspNetCore.Mvc;
using RiscoApostaV2.Business.Services;
using RiscoApostaV2.Model.DTOs;

namespace RiscoApostaV2.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Tags("Feriados")]
public class IntegracoesController : ControllerBase
{
    private readonly IFeriadosService _feriados;

    public IntegracoesController(IFeriadosService feriados)
    {
        _feriados = feriados;
    }

    /// <param name="ano"/param>
    /// <param name="pais"/param>
    [HttpGet("feriados/{ano:int}")]
    [ProducesResponseType(typeof(IReadOnlyList<FeriadoDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Feriados(int ano, [FromQuery] string pais = "BR", CancellationToken ct = default)
    {
        var dados = await _feriados.ObterFeriadosAsync(ano, pais, ct);
        return Ok(dados);
    }
}
