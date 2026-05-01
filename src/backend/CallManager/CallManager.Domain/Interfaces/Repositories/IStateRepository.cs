using CallManager.Domain.Dtos.StateDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Interfaces.Repositories;

public interface IStateRepository : IRepositoryBase<State>
{
    Task<PagedListDto<State>> GetAllStateByFilterAsync(StateRequestListDto requestListDto);
}