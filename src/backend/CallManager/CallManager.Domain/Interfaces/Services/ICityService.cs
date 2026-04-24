using CallManager.Domain.Dtos.CityDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.SeedWork;
using FluentValidation.Results;

namespace CallManager.Domain.Interfaces.Services;

public interface ICityService : IServiceBase<City>
{
    Task<City> GetAllCityByStateId(long StateId);

    Task<PagedListDto<CityResponseListDto>> GetAllByFilterAsync(CityRequestListDto requestDto);

    Task<List<ValidationFailure>> Validate(City entity);
}