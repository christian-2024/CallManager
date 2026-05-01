using CallManager.Domain.Dtos.TicketDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.SeedWork;
using FluentValidation.Results;

namespace CallManager.Domain.Interfaces.Services
{
    public interface ITicketService : IServiceBase<Ticket>
    {
        Task<List<ValidationFailure>> Validate(Ticket entity);

        Task<PagedListDto<TicketResponseListDto>> GetAllTicket(TicketRequestListDto requestListDto);
    }
}