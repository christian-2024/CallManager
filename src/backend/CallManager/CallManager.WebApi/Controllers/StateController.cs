using AutoMapper;
using CallManager.Domain.Dtos.CityDto;
using CallManager.Domain.Dtos.Pagination;
using CallManager.Domain.Dtos.StateDto;
using CallManager.Domain.Dtos.StateDto.List;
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
public class StateController : Controller
{
    private readonly IStateService _iStateService;
    private readonly IMapper _mapper;
    private readonly ILogger<StateController> _logger;

    public StateController(ILogger<StateController> logger, IStateService iStateService, IMapper mapper)
    {
        _iStateService = iStateService;
        _mapper = mapper;
        _logger = logger;
    }

    [HttpGet("get-all-state", Name = "get-all-state")]
    [SwaggerOperation(Summary = "Obtém uma lista de estados de acordo com a paginação informada", Description = "Retorna uma lista completa de estados.")]
    [SwaggerResponse(200, "A lista de estados foi retornada com sucesso.")]
    [SwaggerResponse(404, "Nenhum item encontrado.")]
    [ProducesResponseType(typeof(IEnumerable<StateResponseListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(StateResponseListDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllCities([FromQuery] StateRequestListDto cityRequestListDto)
    {
        try
        {
            var result = await _iStateService.GetAllStateByFilterAsync(cityRequestListDto);

            if (result == null || !result.Any())
            {
                return NotFound(new { Message = "Nenhum item encontrado." });
            }
            return Ok(new PaginationHeaderDto<StateResponseListDto>(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages, result));
        }
        catch (Exception ex)
        {
            Log.Error("Erro ao buscar cidades: {Message} - {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return StatusCode(StatusCodes.Status500InternalServerError, new { Errors = "Ocorreu um erro ao processar sua solicitação." });
        }
    }

    [HttpGet("get-state", Name = "get-state")]
    [SwaggerOperation(Summary = "Obtém um estado de acordo com o id.")]
    [SwaggerResponse(200, "O estado foi retornada com sucesso.")]
    [SwaggerResponse(404, "Nenhum item encontrado.")]
    [ProducesResponseType(typeof(StateResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(StateResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCity([FromQuery] long Id)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            var state = await _iStateService.GetByIdAsync(Id);
            var result = _mapper.Map<CityResponseDto>(state);
            return Ok(result);
        }
        catch (Exception ex)
        {
            Log.Error("Erro: {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return BadRequest(new { Errors = ex.Message });
        }
    }

    [HttpPost("create-state", Name = "create-state")]
    [SwaggerOperation(Summary = "Cria um estado.")]
    [ProducesResponseType(typeof(StateResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] StateRequestInsertDto requestDto)
    {
        try
        {
            var state = _mapper.Map<State>(requestDto);
            var vstate = await _iStateService.CreateAsync(state);
            return Ok(vstate);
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

    [HttpPut("update-state", Name = "update-state")]
    [SwaggerOperation(Summary = "Atualiza um estado.")]
    [ProducesResponseType(typeof(StateResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdatCity([FromQuery] long Id, [FromBody] CityRequestUpdateDto requestDto)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            var state = await _iStateService.GetByIdAsync(Id);
            if (state is not null && state.Id > 0)
            {
                var vStateMap = _mapper.Map(requestDto, state);

                var vstate = await _iStateService.UpdateAsync(vStateMap);
                return Ok(vstate);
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

    [HttpDelete("delete-state", Name = "delete-state")]
    [SwaggerOperation(Summary = "Deleta uma cidade.")]
    [ProducesResponseType(typeof(CityResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromQuery] long Id)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            State state = await _iStateService.GetByIdAsync(Id);
            if (state is not null && state.Id > 0)
            {
                state.Situation = Situation.Deleted;
                state.DateDeleted = DateTime.Now;
                state.UserIdDeleted = "1";
                await _iStateService.UpdateAsync(state);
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