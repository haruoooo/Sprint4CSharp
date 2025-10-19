using System.ComponentModel.DataAnnotations;

namespace RiscoApostaV2.Model.DTOs;

public class UserCreateDto
{
    [Required, MaxLength(120)]
    public string Nome { get; set; } = default!;

    [EmailAddress, MaxLength(200)]
    public string? Email { get; set; }
}
