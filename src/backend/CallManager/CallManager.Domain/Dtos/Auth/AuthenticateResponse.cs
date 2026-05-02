using CallManager.Domain.Enum;

namespace CallManager.Domain.Dtos.Auth;

public class AuthenticateResponse
{
    public long Id { get; set; }
    public string FullName { get; set; }
    public string Login { get; set; }
    public string Token { get; set; }
    public Perfil? Perfil { get; set; } //Perfil do usuário, pode ser Admin, User, etc.
}