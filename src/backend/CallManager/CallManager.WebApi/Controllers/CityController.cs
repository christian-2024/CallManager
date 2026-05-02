using AutoMapper;
using CallManager.Domain.Dtos.CityDto;
using CallManager.Domain.Dtos.CityDto.List;
using CallManager.Domain.Dtos.Pagination;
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
public class CityController : Controller
{
    private readonly ICityService _iCityService;
    private readonly IMapper _mapper;

    public CityController(ICityService iCityService, IMapper mapper)
    {
        _iCityService = iCityService;
        _mapper = mapper;
    }

    [HttpGet("get-all-cities", Name = "get-all-cities")]
    [SwaggerOperation(Summary = "Obtém uma lista de cidades de acordo com a paginação informada", Description = "Retorna uma lista completa de cidades.")]
    [SwaggerResponse(200, "A lista de cidades foi retornada com sucesso.")]
    [SwaggerResponse(404, "Nenhum item encontrado.")]
    [ProducesResponseType(typeof(IEnumerable<CityResponseListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(CityResponseListDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllCities([FromQuery] CityRequestListDto cityRequestListDto)
    {
        try
        {
            var result = await _iCityService.GetAllByFilterAsync(cityRequestListDto);

            if (result == null || !result.Any())
            {
                return NotFound(new { Message = "Nenhum item encontrado." });
            }
            return Ok(new PaginationHeaderDto<CityResponseListDto>(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages, result));
        }
        catch (Exception ex)
        {
            Log.Error("Erro ao buscar cidades: {Message} - {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return StatusCode(StatusCodes.Status500InternalServerError, new { Errors = "Ocorreu um erro ao processar sua solicitação." });
        }
    }

    [HttpGet("get-cities", Name = "get-cities")]
    [SwaggerOperation(Summary = "Obtém uma cidade de acordo com o id.")]
    [SwaggerResponse(200, "A cidade foi retornada com sucesso.")]
    [SwaggerResponse(404, "Nenhum item encontrado.")]
    [ProducesResponseType(typeof(CityResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(CityResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCity([FromQuery] long Id)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            var city = await _iCityService.GetByIdAsync(Id);
            var result = _mapper.Map<CityResponseDto>(city);
            return Ok(result);
        }
        catch (Exception ex)
        {
            Log.Error("Erro: {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return BadRequest(new { Errors = ex.Message });
        }
    }

    [HttpPost("create-cities", Name = "create-cities")]
    [SwaggerOperation(Summary = "Cria uma cidade.")]
    [ProducesResponseType(typeof(CityResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] CityRequestInsertDto requestDto)
    {
        try
        {
            var city = _mapper.Map<City>(requestDto);
            var vcity = await _iCityService.CreateAsync(city);
            return Ok(vcity);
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

    [HttpPut("update-cities", Name = "update-cities")]
    [SwaggerOperation(Summary = "Atualiza uma cidade.")]
    [ProducesResponseType(typeof(CityResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdatCity([FromQuery] long Id, [FromBody] CityRequestUpdateDto requestDto)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            var city = await _iCityService.GetByIdAsync(Id);
            if (city is not null && city.Id > 0)
            {
                var vCityMap = _mapper.Map(requestDto, city);

                var vcity = await _iCityService.UpdateAsync(vCityMap);
                return Ok(vcity);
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

    [HttpDelete("delete-cities", Name = "delete-cities")]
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

            City city = await _iCityService.GetByIdAsync(Id);
            if (city is not null && city.Id > 0)
            {
                city.Situation = Situation.Deleted;
                city.DateDeleted = DateTime.Now;
                city.UserIdDeleted = "1";
                await _iCityService.UpdateAsync(city);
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