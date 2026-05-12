using System.ComponentModel.DataAnnotations;

namespace CallManager.Domain.Dtos.Auth;

public class AuthenticateRequest
{
    [Required]
    [EmailAddress(ErrorMessage = "Email inválido.")]
    public string Email { get; set; }

    [Required]
    [MinLength(6, ErrorMessage = "A senha deve conter no mínimo 6 caracteres.")]
    public string Password { get; set; }

}