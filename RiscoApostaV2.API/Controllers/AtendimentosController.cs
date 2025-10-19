using Microsoft.AspNetCore.Mvc;
using RiscoApostaV2.Business.Services;
using RiscoApostaV2.Model.DTOs;

namespace RiscoApostaV2.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AtendimentosController : ControllerBase
{
    private readonly IAtendimentoConsultaService _service;
    private readonly IFeriadosService _feriados; // <- novo

    public AtendimentosController(IAtendimentoConsultaService service, IFeriadosService feriados)
    {
        _service = service;
        _feriados = feriados;
    }

    [HttpGet]
    public async Task<ActionResult<object>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? appUserId = null,
        [FromQuery] DateTime? de = null,
        [FromQuery] DateTime? ate = null,
        [FromQuery] string? profissional = null,
        CancellationToken ct = default)
    {
        var (items, total) = await _service.GetPagedAsync(page, pageSize, appUserId, de, ate, profissional, ct);
        return Ok(new { page, pageSize, total, items });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AtendimentoConsultaReadDto>> Get(int id, CancellationToken ct)
    {
        var dto = await _service.GetByIdAsync(id, ct);
        if (dto is null) return NotFound();
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<AtendimentoConsultaReadDto>> Post([FromBody] AtendimentoConsultaCreateDto input, CancellationToken ct)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var erroCalendario = await ValidarCalendarioAsync(input.DataHora, ct);
        if (erroCalendario is not null)
            return BadRequest(new { message = erroCalendario });

        var created = await _service.CreateAsync(input, ct);
        if (created is null) return BadRequest(new { message = "AppUserId inválido." });
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Put(int id, [FromBody] AtendimentoConsultaUpdateDto input, CancellationToken ct)
    {
        if (id != input.Id) return BadRequest(new { message = "Id do caminho difere do payload." });
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        var erroCalendario = await ValidarCalendarioAsync(input.DataHora, ct);
        if (erroCalendario is not null)
            return BadRequest(new { message = erroCalendario });

        var ok = await _service.UpdateAsync(input, ct);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ok = await _service.DeleteAsync(id, ct);
        return ok ? NoContent() : NotFound();
    }


    private async Task<string?> ValidarCalendarioAsync(DateTime dataHora, CancellationToken ct)
    {
        var data = dataHora.Date;
        if (data.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            return "Agendamento indisponível em finais de semana.";

        var feriados = await _feriados.ObterFeriadosAsync(data.Year, "BR", ct);
        var ehFeriado = feriados.Any(f => f.Date.Date == data);
        if (ehFeriado) return "Agendamento indisponível em feriado nacional (BR).";

        return null;
    }
}
