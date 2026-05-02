using AutoMapper;
using CallManager.Domain.Dtos.Pagination;
using CallManager.Domain.Dtos.UserDto;
using CallManager.Domain.Dtos.UserDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Swashbuckle.AspNetCore.Annotations;

namespace CallManager.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : Controller
{
    private readonly ILogger<UserController> _logger;
    private readonly IUserService _iUserService;
    private readonly IMapper _mapper;

    public UserController(ILogger<UserController> logger, IUserService iUserService, IMapper mapper)
    {
        _logger = logger;
        _iUserService = iUserService;
        _mapper = mapper;
    }

    [HttpGet("get-all-users", Name = "get-all-users")]
    [SwaggerOperation(Summary = "Obtém uma lista de usuários de acordo com a paginação informada", Description = "Retorna uma lista completa de usuários.")]
    [SwaggerResponse(200, "A lista de usuários foi retornada com sucesso.")]
    [SwaggerResponse(404, "Nenhum item encontrado.")]
    [ProducesResponseType(typeof(IEnumerable<UserResponseListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(UserResponseListDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllUsersAsync([FromQuery] UserRequestListDto userRequestListDto)
    {
        try
        {
            var result = await _iUserService.GetAllByFilterAsync(userRequestListDto);

            if (result == null || !result.Any())
            {
                return NotFound(new { Message = "Nenhum item encontrado." });
            }
            return Ok(new PaginationHeaderDto<UserResponseListDto>(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages, result));
        }
        catch (Exception ex)
        {
            Log.Error("Erro ao buscar usuários: {Message} - {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return StatusCode(StatusCodes.Status500InternalServerError, new { Errors = "Ocorreu um erro ao processar sua solicitação." });
        }
    }

    [HttpGet("get-user", Name = "get-user")]
    [SwaggerOperation(Summary = "Obtém um usuário de acordo com o id.")]
    [SwaggerResponse(200, "O usuário foi retornado com sucesso.")]
    [SwaggerResponse(404, "Nenhum item encontrado.")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetUser([FromQuery] long Id)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            var user = await _iUserService.GetByIdAsync(Id);
            var result = _mapper.Map<UserResponseDto>(user);
            return Ok(result);
        }
        catch (Exception ex)
        {
            Log.Error("Erro: {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return BadRequest(new { Errors = ex.Message });
        }
    }

    [HttpPost("create-user", Name = "create-user")]
    [SwaggerOperation(Summary = "Cria um usuário.")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] UserRequestInsertDto requestDto)
    {
        try
        {
            var user = _mapper.Map<User>(requestDto);
            var vuser = await _iUserService.CreateAsync(user);
            return Ok(vuser);
        }
        catch (ValidationException e)
        {
            var vErros = e.Errors.Select(x => x.ErrorMessage).ToList();
            if (vErros is not null && vErros.Any())
                return BadRequest(new
                {
                    Errors = vErros
                });
        }
        catch (Exception ex)
        {
            Log.Error("Erro: {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return BadRequest(new { Errors = ex.Message });
        }
        return Ok();
    }

    [HttpPut("update-user", Name = "update-user")]
    [SwaggerOperation(Summary = "Atualiza um usuário.")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateUser([FromQuery] long Id, [FromBody] UserRequestUpdateDto requestDto)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            var user = await _iUserService.GetByIdAsync(Id);
            if (user is not null && user.Id > 0)
            {
                var vUserMap = _mapper.Map(requestDto, user);

                var vuser = await _iUserService.UpdateAsync(vUserMap);
                return Ok(vuser);
            }
        }
        catch (ValidationException e)
        {
            var vErros = e.Errors.Select(x => x.ErrorMessage).ToList();
            if (vErros is not null && vErros.Any())
                return BadRequest(new
                {
                    Errors = vErros
                });
        }
        catch (Exception ex)
        {
            Log.Error("Erro: {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return BadRequest(new { Errors = ex.Message });
        }
        return Ok();
    }

    [HttpDelete("delete-user", Name = "delete-user")]
    [SwaggerOperation(Summary = "Deleta um usuário.")]
    [ProducesResponseType(typeof(UserResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromQuery] long Id)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            User user = await _iUserService.GetByIdAsync(Id);
            if (user is not null && user.Id > 0)
            {
                user.Situation = Situation.Deleted;
                user.DateDeleted = DateTime.Now;
                user.UserIdDeleted = "1";
                await _iUserService.UpdateAsync(user);
            }
        }
        catch (Exception ex)
        {
            Log.Error("Erro: {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return BadRequest(new { Errors = ex.Message });
        }
        return Ok();
    }
}