using CallManager.Domain.Dtos.CompanyDto.List;
using CallManager.Domain.Dtos.Pagination.Helper;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Infra.Data.EF.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace CallManager.Infra.Data.EF.Repositories;

public class CompanyRepository : BaseRepository<Company>, ICompanyRepository
{
    public CompanyRepository(CallManagerDbContext callManagerDbContext) : base(callManagerDbContext)
    {
    }

    public async Task<PagedListDto<Company>> GetAllCompanyFilter(CompanyRequestListDto requestDto)
    {
        _ = requestDto ?? throw new ArgumentNullException(nameof(requestDto));

        IQueryable<Company> query = _callManagerDbContext.Company
            .Include(c => c.City)
            .Include(c => c.City.State)
            .Where(x => x.Situation == Situation.Active);

        if (requestDto is not null)
        {
            if (!string.IsNullOrEmpty(requestDto.CompanyName))
                query = query.Where(c => c.CompanyName.Contains(requestDto.CompanyName));

            if (!string.IsNullOrEmpty(requestDto.Cnpj))
                query = query.Where(c => c.Cnpj == requestDto.Cnpj);

            if (requestDto.CityId > 0)
                query = query.Where(c => c.CityId == requestDto.CityId);

            if (requestDto.Situation.GetHashCode() > 0)
                query = query.Where(c => c.Situation == requestDto.Situation);
        }
        var result = query.AsEnumerable().Select(c => new Company
        {
            Id = c.Id,
            CompanyName = c.CompanyName,
            Cnpj = c.Cnpj,
            PhoneFirst = c.PhoneFirst,
            City = new City
            {
                Id = c.CityId,
                Name = c.City.Name + " / " + c.City.State.Uf
            }
        });

        return await PaginationHelperDto.CreateAsync(query, requestDto.PageNumber, requestDto.PageSize);
    }
}