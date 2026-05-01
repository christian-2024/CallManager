using CallManager.Domain.Dtos.StateDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Interfaces.Services;

public interface IStateService : IServiceBase<State>
{
    Task<PagedListDto<StateResponseListDto>> GetAllStateByFilterAsync(StateRequestListDto requestListDto);
}