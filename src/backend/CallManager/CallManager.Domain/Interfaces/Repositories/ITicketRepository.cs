using CallManager.Domain.Dtos.TicketDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Interfaces.Repositories;

public interface ITicketRepository : IRepositoryBase<Ticket>
{
    Task<PagedListDto<Ticket>> GetAllTicketFilter(TicketRequestListDto requestDto);
}