using CallManager.Domain.Dtos.CityDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Interfaces.Repositories;

public interface ICityRepository : IRepositoryBase<City>
{
    Task<City> GetAllCityByStateId(long StateId);

    Task<PagedListDto<City>> GetAllByFilterAsync(CityRequestListDto requestDto);
}