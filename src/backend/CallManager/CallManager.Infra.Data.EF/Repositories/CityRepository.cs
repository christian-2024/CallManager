using CallManager.Domain.Dtos.CityDto.List;
using CallManager.Domain.Dtos.Pagination.Helper;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Infra.Data.EF.Repositories.Base;
using Microsoft.EntityFrameworkCore;

namespace CallManager.Infra.Data.EF.Repositories;

public class CityRepository : BaseRepository<City>, ICityRepository
{
    public CityRepository(CallManagerDbContext callManagerDbContext) : base(callManagerDbContext)
    {
    }

    public async Task<PagedListDto<City>> GetAllByFilterAsync(CityRequestListDto requestDto)
    {
        _ = requestDto ?? throw new ArgumentNullException(nameof(requestDto));

        IQueryable<City> query = _callManagerDbContext.City
            .Include(c => c.State)
            .Where(c => c.Situation == requestDto.Situation);

        if (requestDto.StateId > 0)
            query = query.Where(c => c.StateId == requestDto.StateId);

        if (!string.IsNullOrEmpty(requestDto.Name))
            query = query.Where(c => c.Name.ToLower().Trim() == requestDto.Name.ToLower().Trim());

        query = query.OrderBy(c => c.Name);

        return await PaginationHelperDto.CreateAsync(query, requestDto!.PageNumber, requestDto!.PageSize);
    }

    public async Task<City> GetAllCityByStateId(long StateId)
    {
        var result = await _callManagerDbContext.City
           .Include(c => c.State)
           .Where(c => c.Situation == Situation.Active && c.Id == StateId)
           .FirstOrDefaultAsync();
        return result;
    }
}