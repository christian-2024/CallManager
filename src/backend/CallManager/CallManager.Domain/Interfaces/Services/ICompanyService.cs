using CallManager.Domain.Entities;
using CallManager.Domain.SeedWork;
using FluentValidation.Results;

namespace CallManager.Domain.Interfaces.Services;

public interface ICompanyService : IServiceBase<Company>
{
    Task<List<ValidationFailure>> Validate(Company entity);
}