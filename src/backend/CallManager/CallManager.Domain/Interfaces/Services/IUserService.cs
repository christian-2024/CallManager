using CallManager.Domain.Entities;
using CallManager.Domain.SeedWork;
using FluentValidation.Results;

namespace CallManager.Domain.Interfaces.Services;

public interface IUserService : IServiceBase<User>
{
    Task<List<ValidationFailure>> Validate(User entity);
}