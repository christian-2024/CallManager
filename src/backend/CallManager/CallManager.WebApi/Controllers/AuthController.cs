using CallManager.Domain.Dtos.Auth;
using CallManager.Domain.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;
using FluentValidation;
using Serilog;

namespace CallManager.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : Controller
{
    private readonly ILogger<AuthController> _logger;
    private readonly IUserService _userService;

    public AuthController(ILogger<AuthController> logger, IUserService userService)
    {
        _logger = logger;
        _userService = userService;
    }

    [HttpPost("login", Name = "login")]
    [SwaggerOperation(Summary = "Autentica o usuário e retorna um token.")]
    [SwaggerResponse(200, "O usuário foi autenticado com sucesso.")]
    [SwaggerResponse(400, "Requisição inválida.")]
    [SwaggerResponse(401, "Usuário não autorizado.")]
    [ProducesResponseType(typeof(AuthenticateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Login([FromBody] AuthenticateRequest authenticateRequest)
    {
        try
        {
            var response = await _userService.ValidateLoginAsync(authenticateRequest);
            return Ok(response);
        }
        catch (ValidationException e)
        {
            var errors = e.Errors.Select(err => err.ErrorMessage).ToList();
            return BadRequest(new { Errors = errors });
        }
        catch (UnauthorizedAccessException e)
        {
            Log.Warning("Tantativa de login falhou para o email {Email}: {Message}", e.Message);
            return Unauthorized(new { Errors = new[] { e.Message } });
        }
        catch (Exception e)
        {
            Log.Error("Erro no login: {Message} - {StackTrace}", e.Message, e.StackTrace);
            return StatusCode(StatusCodes.Status500InternalServerError,
                new { Errors = new[] { "Ocorreu um erro ao processar sua solicitação." } });
        }
    }

    [HttpPost("refresh-token", Name = "refresh-token")]
    [SwaggerOperation(Summary = "Renova o token JWT do usuário.")]
    [ProducesResponseType(typeof(AuthenticateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RefreshToken([FromBody] AuthenticateResponse request)
    {
        // Implementar futuramente se necessário ou mecanismo de refresh token
        return Ok();
    }
}