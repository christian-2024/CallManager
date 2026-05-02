using AutoMapper;
using CallManager.Domain.Dtos.CompanyDto;
using CallManager.Domain.Dtos.CompanyDto.List;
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
public class CompanyController : Controller
{
    private readonly ILogger<CompanyController> _logger;
    private readonly ICompanyService _iCompanyService;
    private readonly IMapper _mapper;

    public CompanyController(ILogger<CompanyController> logger, ICompanyService iCompanyService, IMapper mapper)
    {
        _logger = logger;
        _iCompanyService = iCompanyService;
        _mapper = mapper;
    }

    [HttpGet("get-all-company", Name = "get-all-company")]
    [SwaggerOperation(Summary = "Obtém uma lista de empresas de acordo com a paginação informada", Description = "Retorna uma lista completa de empresas.")]
    [SwaggerResponse(200, "A lista de empresas foi retornada com sucesso.")]
    [SwaggerResponse(404, "Nenhum item encontrado.")]
    [ProducesResponseType(typeof(IEnumerable<CompanyResponseListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(CompanyResponseListDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllCompanyAsync([FromQuery] CompanyRequestListDto cityRequestListDto)
    {
        try
        {
            var result = await _iCompanyService.GetAllCompany(cityRequestListDto);

            if (result == null || !result.Any())
            {
                return NotFound(new { Message = "Nenhum item encontrado." });
            }
            return Ok(new PaginationHeaderDto<CompanyResponseListDto>(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages, result));
        }
        catch (Exception ex)
        {
            Log.Error("Erro ao buscar empresas: {Message} - {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return StatusCode(StatusCodes.Status500InternalServerError, new { Errors = "Ocorreu um erro ao processar sua solicitação." });
        }
    }

    [HttpGet("get-company", Name = "get-company")]
    [SwaggerOperation(Summary = "Obtém uma empresa de acordo com o id.")]
    [SwaggerResponse(200, "A empresa foi retornada com sucesso.")]
    [SwaggerResponse(404, "Nenhum item encontrado.")]
    [ProducesResponseType(typeof(CompanyResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(CompanyResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetCompany([FromQuery] long Id)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            var company = await _iCompanyService.GetByIdAsync(Id);
            var result = _mapper.Map<CompanyResponseDto>(company);
            return Ok(result);
        }
        catch (Exception ex)
        {
            Log.Error("Erro: {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return BadRequest(new { Errors = ex.Message });
        }
    }

    [HttpPost("create-company", Name = "create-company")]
    [SwaggerOperation(Summary = "Cria uma empresa.")]
    [ProducesResponseType(typeof(CompanyResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] CompanyRequestInsertDto requestDto)
    {
        try
        {
            var company = _mapper.Map<Company>(requestDto);
            var vcompany = await _iCompanyService.CreateAsync(company);
            return Ok(vcompany);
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

    [HttpPut("update-company", Name = "update-company")]
    [SwaggerOperation(Summary = "Atualiza uma empresa.")]
    [ProducesResponseType(typeof(CompanyResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateCompany([FromQuery] long Id, [FromBody] CompanyRequestUpdateDto requestDto)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            var company = await _iCompanyService.GetByIdAsync(Id);
            if (company is not null && company.Id > 0)
            {
                var vCompanyMap = _mapper.Map(requestDto, company);

                var vcompany = await _iCompanyService.UpdateAsync(vCompanyMap);
                return Ok(vcompany);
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

    [HttpDelete("delete-company", Name = "delete-company")]
    [SwaggerOperation(Summary = "Deleta uma empresa.")]
    [ProducesResponseType(typeof(CompanyResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromQuery] long Id)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            Company company = await _iCompanyService.GetByIdAsync(Id);
            if (company is not null && company.Id > 0)
            {
                company.Situation = Situation.Deleted;
                company.DateDeleted = DateTime.Now;
                company.UserIdDeleted = "1";
                await _iCompanyService.UpdateAsync(company);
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