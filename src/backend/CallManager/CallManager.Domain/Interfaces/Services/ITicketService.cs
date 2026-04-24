using CallManager.Domain.Entities;
using CallManager.Domain.SeedWork;
using FluentValidation.Results;

namespace CallManager.Domain.Interfaces.Services
{
    public interface ITicketService : IServiceBase<Ticket>
    {
        Task<List<ValidationFailure>> Validate(Ticket entity);
    }
}