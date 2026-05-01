using AutoMapper;
using CallManager.Domain.Dtos.StateDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Domain.Interfaces.Services;
using System.Linq.Expressions;

namespace CallManager.Service.Services;

public class StateService : IStateService
{
    private readonly IStateRepository _stateRepository;
    private readonly IMapper _mapper;

    public StateService(IStateRepository StateRepository, IMapper mapper)
    {
        _stateRepository = StateRepository;
        _mapper = mapper;
    }

    public async Task<State> CreateAsync(State entity)
    {
        _ = entity ?? throw new ArgumentNullException(nameof(entity));

        var result = await _stateRepository.AddAsync(entity);

        return result;
    }

    public async Task<bool> DeleteAsync(long id)
    {
        var task = await _stateRepository.GetByIdAsync(id);

        if (task == null) return false;

        task.Situation = Situation.Deleted;
        task.DateModified = DateTime.UtcNow;

        await _stateRepository.UpdateAsync(task);
        return true;
    }

    public async Task<IEnumerable<State>> GetAllAsync(Expression<Func<State, bool>> predicate)
    {
        _ = predicate ?? throw new ArgumentNullException(nameof(predicate));

        var result = await _stateRepository.GetAllAsync(predicate);
        return result;
    }

    public async Task<PagedListDto<StateResponseListDto>> GetAllStateByFilterAsync(StateRequestListDto requestListDto)
    {
        _ = _stateRepository ?? throw new ArgumentNullException(nameof(requestListDto));

        var result = await _stateRepository.GetAllStateByFilterAsync(requestListDto);

        IEnumerable<StateResponseListDto> StateDto = _mapper.Map<IEnumerable<State>, IEnumerable<StateResponseListDto>>(result);

        return new PagedListDto<StateResponseListDto>(StateDto, requestListDto.PageNumber, requestListDto.PageSize, result.TotalCount);
    }

    public async Task<State> GetAsync(Expression<Func<State, bool>> predicate)
    {
        var result = await _stateRepository.GetAsync(predicate);
        return result;
    }

    public async Task<State> GetByIdAsync(long id)
    {
        var result = await _stateRepository.GetByIdAsync(id);
        return result;
    }

    public async Task<State> UpdateAsync(State entity)
    {
        _ = entity ?? throw new ArgumentNullException(nameof(entity));
        var result = await _stateRepository.UpdateAsync(entity);
        return result;
    }
}