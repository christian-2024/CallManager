using System.ComponentModel.DataAnnotations;

namespace CallManager.Domain.Dtos.Auth;

public class AuthenticateRequest
{
    [Required]
    public string Login { get; set; }

    [Required]
    public string Password { get; set; }

    public List<string>? Errors { get; set; } = new List<string>();
}