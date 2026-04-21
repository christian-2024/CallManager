using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Infra.Data.EF.Repositories.Base;

namespace CallManager.Infra.Data.EF.Repositories
{
    public class CompanyRepository : BaseRepository<Company>, ICompanyRepository
    {
        public CompanyRepository(CallManagerDbContext callManagerDbContext) : base(callManagerDbContext)
        {
        }
    }
}