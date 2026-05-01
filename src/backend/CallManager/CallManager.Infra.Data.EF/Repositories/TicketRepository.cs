using CallManager.Domain.Dtos.Pagination.Helper;
using CallManager.Domain.Dtos.TicketDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Infra.Data.EF.Repositories.Base;

namespace CallManager.Infra.Data.EF.Repositories;

public class TicketRepository : BaseRepository<Ticket>, ITicketRepository
{
    public TicketRepository(CallManagerDbContext callManagerDbContext) : base(callManagerDbContext)
    {
    }

    public async Task<PagedListDto<Ticket>> GetAllTicketFilter(TicketRequestListDto requestDto)
    {
        _ = requestDto ?? throw new ArgumentNullException(nameof(requestDto));

        IQueryable<Ticket> query = _callManagerDbContext.Ticket
            .Where(x => x.Situation == Situation.Active);

        if (requestDto.Status > 0)
        {
            query = query.Where(c => c.Status == requestDto.Status);
        }

        if (!string.IsNullOrWhiteSpace(requestDto.Title))
        {
            query = query.Where(c => c.Title.Contains(requestDto.Title));
        }

        return await PaginationHelperDto.CreateAsync(query, requestDto!.PageNumber, requestDto!.PageSize);
    }
}