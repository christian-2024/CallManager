using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Infra.Data.EF.Repositories.Base;

namespace CallManager.Infra.Data.EF.Repositories;

public class StateRepository : BaseRepository<State>, IStateRepository
{
    public StateRepository(CallManagerDbContext callManagerDbContext) : base(callManagerDbContext)
    {
    }
}