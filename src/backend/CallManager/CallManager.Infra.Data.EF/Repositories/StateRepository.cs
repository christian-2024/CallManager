using CallManager.Domain.Dtos.Pagination.Helper;
using CallManager.Domain.Dtos.StateDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Infra.Data.EF.Repositories.Base;
using CallManager.Shared.Helpers;

namespace CallManager.Infra.Data.EF.Repositories;

public class StateRepository : BaseRepository<State>, IStateRepository
{
    public StateRepository(CallManagerDbContext callManagerDbContext) : base(callManagerDbContext)
    {
    }

    public async Task<PagedListDto<State>> GetAllStateByFilterAsync(StateRequestListDto requestListDto)
    {
        _ = requestListDto ?? throw new ArgumentNullException(nameof(requestListDto));

        IQueryable<State> query = _callManagerDbContext.State
          .Where(c => c.Situation == requestListDto.Situation);
        //verifica se não é nula
        if (!string.IsNullOrEmpty(requestListDto.Uf))
            query = query.Where(c => c.Uf == requestListDto.Uf);

        if (requestListDto.StateCode.HasValue())
            query = query.Where(c => c.StateCode == requestListDto.StateCode);

        return await PaginationHelperDto.CreateAsync(query, requestListDto!.PageNumber, requestListDto!.PageSize);
    }
}