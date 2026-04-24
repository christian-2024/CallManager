using AutoMapper;
using CallManager.Domain.Dtos.CityDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Domain.Interfaces.Services;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace CallManager.Service.Services;

public class CityService : ICityService
{
    private readonly ICityRepository _cityRepository;
    private readonly IValidator<City> _validator;
    private readonly IMapper _mapper;

    public CityService(ICityRepository cityRepository, IMapper mapper, IValidator<City> validator)
    {
        _cityRepository = cityRepository ?? throw new ArgumentNullException(nameof(cityRepository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
    }

    public async Task<City> CreateAsync(City entity)
    {
        _ = entity ?? throw new ArgumentNullException(nameof(entity));

        var result = await _cityRepository.AddAsync(entity);

        return result;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var task = await _cityRepository.GetByIdAsync(id);

        if (task == null) return false;

        task.Situation = Situation.Deleted;
        task.DateModified = DateTime.UtcNow;

        await _cityRepository.UpdateAsync(task);
        return true;
    }

    public async Task<IEnumerable<City>> GetAllAsync(Expression<Func<City, bool>> predicate)
    {
        _ = predicate ?? throw new ArgumentNullException(nameof(predicate));

        var result = await _cityRepository.GetAllAsync(predicate);
        return result;
    }

    public async Task<PagedListDto<CityResponseListDto>> GetAllByFilterAsync(CityRequestListDto cityRequestListDto)
    {
        _ = cityRequestListDto ?? throw new ArgumentNullException(nameof(cityRequestListDto));

        var result = await _cityRepository.GetAllByFilterAsync(cityRequestListDto);

        IEnumerable<CityResponseListDto> CityDto = _mapper.Map<IEnumerable<City>, IEnumerable<CityResponseListDto>>(result);

        return new PagedListDto<CityResponseListDto>(CityDto, cityRequestListDto.PageNumber, cityRequestListDto.PageSize, result.TotalCount);
    }

    public async Task<City> GetAllCityByStateId(long stateId)
    {
        var result = await _cityRepository.GetAllCityByStateId(stateId);
        return result;
    }

    public async Task<City> GetAsync(Expression<Func<City, bool>> predicate)
    {
        var result = await _cityRepository.GetAsync(predicate);
        return result;
    }

    public async Task<City> GetByIdAsync(long id)
    {
        var result = await _cityRepository.GetByIdAsync(id);
        return result;
    }

    public async Task<City> UpdateAsync(City entity)
    {
        _ = entity ?? throw new ArgumentNullException(nameof(entity));
        var result = await _cityRepository.UpdateAsync(entity);
        return result;
    }

    public async Task<List<ValidationFailure>> Validate(City entity)
    {
        _ = entity ?? throw new ArgumentNullException(nameof(entity));

        var errors = new List<ValidationFailure>();
        var validacao = _validator.Validate(entity);

        if (!validacao.IsValid)
            errors.AddRange(validacao.Errors);

        var validation = await GetAsync(c => c.Situation == Situation.Active && c.Name.ToLower().Equals(entity.Name.ToLower()));
        if (validation is { } && validation.Id > 0)
            errors.Add(new ValidationFailure("City", "Já existe um registro igual a esse."));

        return errors;
    }
}