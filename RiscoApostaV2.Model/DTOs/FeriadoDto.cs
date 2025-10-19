using System.Text.Json.Serialization;

namespace RiscoApostaV2.Model.DTOs;

public class FeriadoDto
{
    [JsonPropertyName("date")] public DateTime Date { get; set; }
    [JsonPropertyName("localName")] public string LocalName { get; set; } = default!;
    [JsonPropertyName("name")] public string Name { get; set; } = default!;
    [JsonPropertyName("countryCode")] public string CountryCode { get; set; } = default!;
    [JsonPropertyName("fixed")] public bool Fixed { get; set; }
    [JsonPropertyName("global")] public bool Global { get; set; }
    [JsonPropertyName("types")] public List<string>? Types { get; set; }
}
