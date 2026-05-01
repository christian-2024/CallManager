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
        IQueryable<City> query = _callManagerDbContext.City
            .Include(c => c.State)
            .Where(c => c.Situation == Situation.Active)
            .OrderByDescending(c => c.Id)
            .Select(c => new City
            {
                Id = c.Id,
                Name = c.Name,
                State = c.State
            });

        if (requestDto.StateId > 0)
        {
            query = query.Where(c => c.StateId == requestDto.StateId);
        }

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