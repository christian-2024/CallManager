using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Domain.Interfaces.Services;

namespace CallManager.Service.Services
{
    public class TaskProjectService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskProjectService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task<TaskManager> CreateAsync(TaskManager entity)
        {
            if (string.IsNullOrWhiteSpace(entity.Enterprise))
                throw new ArgumentException("Enterprise is required."); //Empresa é obrigatória.

            if (string.IsNullOrWhiteSpace(entity.Description))
                throw new ArgumentException("Description is required."); //Descrição é obrigatório.

            entity.DateCreated = DateTime.UtcNow;
            entity.Status = Domain.Enum.Status.Pending;
            entity.Situation = Domain.Enum.Situation.Active;

            await ValidateAsync(entity);

            // chama repositorio oara salvar
            return await _taskRepository.AddAsync(entity);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var task = await _taskRepository.GetByIdAsync(id);

            if (task == null) return false;

            task.Situation = Situation.Deleted;
            task.DateModified = DateTime.UtcNow;

            await _taskRepository.UpdateAsync(task);
            return true;
        }

        public async Task<IEnumerable<TaskManager>> GetAllActiveAsync()
        {
            //Só retorna as tarefaz ativas.
            return await _taskRepository.GetAllAsync(t => t.Situation == Situation.Active);
        }

        public async Task<TaskManager> GetByIdAsync(long id)
        {
            return await _taskRepository.GetByIdAsync(id);
        }

        public async Task<TaskManager> UpdateAsync(TaskManager entity)
        {
            var existingTask = await _taskRepository.GetByIdAsync(entity.Id);

            if (existingTask == null)
                throw new KeyNotFoundException("Task not found."); //Tarefa não encontrada.

            if (existingTask.Status == Status.Completed)
                throw new InvalidOperationException("Cannot update a completed task."); //Não é possível atualizar uma tarefa concluída.

            existingTask.Description = entity.Description;
            existingTask.DateModified = DateTime.UtcNow;
            existingTask.UserIdModified = entity.UserIdModified;

            await ValidateAsync(existingTask);

            return await _taskRepository.UpdateAsync(existingTask);
        }

        public async Task<bool> ValidateAsync(TaskManager entity)
        {
            var existingTask = await _taskRepository.GetByIdAsync(t =>
                t.Enterprise == entity.Enterprise &&
                t.Description == entity.Description &&
                t.Id != entity.Id);

            if (existingTask.Any())
                throw new InvalidOperationException("A task with the same enterprise and description already exists."); //Já existe uma tarefa com a mesma empresa e descrição.

            if (entity.DateConclusion.HasValue && entity.DateConclusion.Value < DateTime.UtcNow)
                throw new InvalidOperationException("Date of conclusion cannot be in the past."); //A data de conclusão não pode ser no passado.

            return true;
        }
    }
}