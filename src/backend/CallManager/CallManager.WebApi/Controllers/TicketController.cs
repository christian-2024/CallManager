using AutoMapper;
using CallManager.Domain.Dtos.CompanyDto;
using CallManager.Domain.Dtos.Pagination;
using CallManager.Domain.Dtos.TicketDto;
using CallManager.Domain.Dtos.TicketDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Services;
using CallManager.Service.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Serilog;
using Swashbuckle.AspNetCore.Annotations;

namespace CallManager.WebApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TicketController : Controller
{
    private readonly ILogger<TicketController> _logger;
    private readonly ITicketService _iTicketService;
    private readonly IMapper _mapper;

    public TicketController(ILogger<TicketController> logger, ITicketService iTicketService, IMapper mapper)
    {
        _logger = logger;
        _iTicketService = iTicketService;
        _mapper = mapper;
    }

    [HttpGet("get-all-ticket", Name = "get-all-ticket")]
    [SwaggerOperation(Summary = "Obtém uma lista de bilhetes(chamados) de acordo com a paginação informada", Description = "Retorna uma lista completa de bilhetes(Chamados).")]
    [SwaggerResponse(200, "A lista de bilhetes(chamados) foi retornada com sucesso.")]
    [SwaggerResponse(404, "Nenhum item encontrado.")]
    [ProducesResponseType(typeof(IEnumerable<TicketResponseListDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(TicketResponseListDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetAllTicketAsync([FromQuery] TicketRequestListDto cityRequestListDto)
    {
        try
        {
            var result = await _iTicketService.GetAllTicket(cityRequestListDto);

            if (result == null || !result.Any())
            {
                return NotFound(new { Message = "Nenhum item encontrado." });
            }
            return Ok(new PaginationHeaderDto<TicketResponseListDto>(result.CurrentPage, result.PageSize, result.TotalCount, result.TotalPages, result));
        }
        catch (Exception ex)
        {
            Log.Error("Erro ao buscar bilhetes(chamados): {Message} - {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return StatusCode(StatusCodes.Status500InternalServerError, new { Errors = "Ocorreu um erro ao processar sua solicitação." });
        }
    }

    [HttpGet("get-ticket", Name = "get-ticket")]
    [SwaggerOperation(Summary = "Obtém uma bilhetes(chamados) de acordo com o id.")]
    [SwaggerResponse(200, "A bilhetes(chamados) foi retornada com sucesso.")]
    [SwaggerResponse(404, "Nenhum item encontrado.")]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> GetTicket([FromQuery] long Id)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            var ticket = await _iTicketService.GetByIdAsync(Id);
            var result = _mapper.Map<TicketResponseDto>(ticket);
            return Ok(result);
        }
        catch (Exception ex)
        {
            Log.Error("Erro: {StackTrace} - {InnerException}", ex.StackTrace, ex.InnerException);
            return BadRequest(new { Errors = ex.Message });
        }
    }

    [HttpPost("create-ticket", Name = "create-ticket")]
    [SwaggerOperation(Summary = "Cria uma bilhetes(chamados).")]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Create([FromBody] TicketRequestInsertDto requestDto)
    {
        try
        {
            var ticket = _mapper.Map<Ticket>(requestDto);
            var vticket = await _iTicketService.CreateAsync(ticket);
            return Ok(vticket);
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

    [HttpPut("update-ticket", Name = "update-ticket")]
    [SwaggerOperation(Summary = "Atualiza uma bilhetes(chamados).")]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdatTicket([FromQuery] long Id, [FromBody] TicketRequestUpdateDto requestDto)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            var ticket = await _iTicketService.GetByIdAsync(Id);
            if (ticket is not null && ticket.Id > 0)
            {
                var vTicketMap = _mapper.Map(requestDto, ticket);

                var vticket = await _iTicketService.UpdateAsync(vTicketMap);
                return Ok(vticket);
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

    [HttpDelete("delete-ticket", Name = "delete-ticket")]
    [SwaggerOperation(Summary = "Deleta uma bilhetes(chamados).")]
    [ProducesResponseType(typeof(TicketResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> Delete([FromQuery] long Id)
    {
        try
        {
            if (Id == 0)
                return BadRequest("Registro não localizado.");

            Ticket ticket = await _iTicketService.GetByIdAsync(Id);
            if (ticket is not null && ticket.Id > 0)
            {
                ticket.Situation = Situation.Deleted;
                ticket.DateDeleted = DateTime.Now;
                ticket.UserIdDeleted = "1";
                await _iTicketService.UpdateAsync(ticket);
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