using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Infra.Data.EF.Repositories.Base;

namespace CallManager.Infra.Data.EF.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(CallManagerDbContext callManagerDbContext) : base(callManagerDbContext)
        {
        }
    }
}