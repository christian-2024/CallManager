using AutoMapper;
using CallManager.Domain.Dtos.TicketDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Domain.Interfaces.Services;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace CallManager.Service.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IMapper _mapper;

        public TicketService(ITicketRepository ticketRepository, IMapper mapper)
        {
            _ticketRepository = ticketRepository;
            _mapper = mapper;
        }

        public async Task<Ticket> CreateAsync(Ticket entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Enterprise))
                throw new ArgumentException("Enterprise is required."); //Empresa é obrigatória.

            if (string.IsNullOrWhiteSpace(entity.Description))
                throw new ArgumentException("Description is required."); //Descrição é obrigatório.

            entity.DateCreated = DateTime.UtcNow;
            entity.Status = Domain.Enum.Status.Open;
            entity.Situation = Domain.Enum.Situation.Active;

            var validationResult = await Validate(entity);
            if (validationResult.Any())
                throw new InvalidOperationException(string.Join("; ", validationResult.Select(v => v.ErrorMessage)));

            // chama repositorio oara salvar
            return await _ticketRepository.AddAsync(entity);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var task = await _ticketRepository.GetByIdAsync(id);

            if (task == null) return false;

            task.Situation = Situation.Deleted;
            task.DateModified = DateTime.UtcNow;

            await _ticketRepository.UpdateAsync(task);
            return true;
        }

        public async Task<IEnumerable<Ticket>> GetAllAsync(Expression<Func<Ticket, bool>> predicate)
        {
            var result = await _ticketRepository.GetAllAsync(predicate);
            return result;
        }

        public async Task<PagedListDto<TicketResponseListDto>> GetAllTicket(TicketRequestListDto requestListDto)
        {
            _ = _ticketRepository ?? throw new ArgumentNullException(nameof(requestListDto));

            var result = await _ticketRepository.GetAllTicketFilter(requestListDto);

            IEnumerable<TicketResponseListDto> TicketDto = _mapper.Map<IEnumerable<Ticket>, IEnumerable<TicketResponseListDto>>(result);

            return new PagedListDto<TicketResponseListDto>(TicketDto, requestListDto.PageNumber, requestListDto.PageSize, result.TotalCount);
        }

        public async Task<Ticket> GetAsync(Expression<Func<Ticket, bool>> predicate)
        {
            var result = await _ticketRepository.GetAsync(predicate);
            return result;
        }

        public async Task<Ticket> GetByIdAsync(long id)
        {
            return await _ticketRepository.GetByIdAsync(id);
        }

        public async Task<Ticket> UpdateAsync(Ticket entity)
        {
            var existingTask = await _ticketRepository.GetByIdAsync(entity.Id);

            if (existingTask == null)
                throw new KeyNotFoundException("Task not found."); //Tarefa não encontrada.

            if (existingTask.Status == Status.CompletedBySupervisor)
                throw new InvalidOperationException("Cannot update a completed task and supervisor."); //Não é possível atualizar uma tarefa concluída pelo Supervisor.

            existingTask.Description = entity.Description;
            existingTask.DateModified = DateTime.UtcNow;
            existingTask.UserIdModified = entity.UserIdModified;

            var validationResult = await Validate(existingTask);
            if (validationResult.Any())
                throw new InvalidOperationException(string.Join("; ", validationResult.Select(v => v.ErrorMessage)));

            return await _ticketRepository.UpdateAsync(existingTask);
        }

        public async Task<List<ValidationFailure>> Validate(Ticket entity)
        {
            var validationFailures = new List<ValidationFailure>();

            var existingTask = await _ticketRepository.GetAllAsync(t =>
                t.Enterprise == entity.Enterprise &&
                t.Description == entity.Description &&
                t.Id != entity.Id);

            if (existingTask.Any())
                validationFailures.Add(new ValidationFailure(nameof(entity.Enterprise), "A task with the same enterprise and description already exists.")); //Já existe uma tarefa com a mesma empresa e descrição.

            if (entity.DateConclusion.HasValue && entity.DateConclusion.Value < DateTime.UtcNow)
                validationFailures.Add(new ValidationFailure(nameof(entity.DateConclusion), "Date of conclusion cannot be in the past.")); //A data de conclusão não pode ser no passado.

            return validationFailures;
        }
    }
}