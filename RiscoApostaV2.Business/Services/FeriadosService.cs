using System.Net.Http.Json;
using RiscoApostaV2.Model.DTOs;

namespace RiscoApostaV2.Business.Services;

public class FeriadosService : IFeriadosService
{
    private readonly HttpClient _http;
    public FeriadosService(HttpClient http) => _http = http;

    public async Task<IReadOnlyList<FeriadoDto>> ObterFeriadosAsync(int ano, string pais = "BR", CancellationToken ct = default)
    {
        if (ano <= 0) throw new ArgumentOutOfRangeException(nameof(ano));
        if (string.IsNullOrWhiteSpace(pais)) pais = "BR";

        var url = $"api/v3/PublicHolidays/{ano}/{pais}";
        var lista = await _http.GetFromJsonAsync<List<FeriadoDto>>(url, cancellationToken: ct);
        return (lista ?? new List<FeriadoDto>())
               .OrderBy(f => f.Date)
               .ToList();
    }
}
