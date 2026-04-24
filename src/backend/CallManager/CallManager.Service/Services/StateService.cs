using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Services;
using System.Linq.Expressions;

namespace CallManager.Service.Services;

public class StateService : IStateService
{
    public StateService()
    {
    }

    public Task<State> CreateAsync(State entity)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<IEnumerable<State>> GetAllAsync(Expression<Func<State, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public Task<State> GetAsync(Expression<Func<State, bool>> predicate)
    {
        throw new NotImplementedException();
    }

    public Task<State> GetByIdAsync(long id)
    {
        throw new NotImplementedException();
    }

    public Task<State> UpdateAsync(State entity)
    {
        throw new NotImplementedException();
    }
}