using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Infra.Data.EF.Repositories.Base;

namespace CallManager.Infra.Data.EF.Repositories
{
    public class TicketRepository : BaseRepository<Ticket>, ITicketRepository
    {
        public TicketRepository(CallManagerDbContext callManagerDbContext) : base(callManagerDbContext)
        {
        }
    }
}