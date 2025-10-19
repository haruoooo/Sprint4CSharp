using System.ComponentModel.DataAnnotations;

namespace RiscoApostaV2.Model.DTOs;

public class UserUpdateDto
{
    [Required]
    public int Id { get; set; }

    [Required, MaxLength(120)]
    public string Nome { get; set; } = default!;

    [EmailAddress, MaxLength(200)]
    public string? Email { get; set; }
}
