using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Domain.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CallManager.Service.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> CreateAsync(User entity)
        {
            if (string.IsNullOrWhiteSpace(entity.FullName))
                throw new ArgumentException("Name is required."); //Nome é obrigatória.

            if (string.IsNullOrWhiteSpace(entity.Password))
                throw new ArgumentException("Password is required."); //Senha é obrigatório.

            if (string.IsNullOrWhiteSpace(entity.Email))
                throw new ArgumentException("Email is required."); //Email é obrigatório.

            entity.DateCreated = DateTime.UtcNow;
            entity.Situation = Domain.Enum.Situation.Active;

            await ValidateAsync(entity);

            // chama repositorio oara salvar
            return await _userRepository.AddAsync(entity);
        }

        public async Task<bool> DeleteAsync(long id)
        {
            var task = await _userRepository.GetByIdAsync(id);

            if (task == null) return false;

            task.Situation = Situation.Deleted;
            task.DateModified = DateTime.UtcNow;

            await _userRepository.UpdateAsync(task);
            return true;
        }

        public async Task<IEnumerable<User>> GetAllActiveAsync()
        {
            //Só retorna as tarefaz ativas.
            return await _userRepository.GetAllAsync(t => t.Situation == Situation.Active);
        }

        public async Task<User> GetByIdAsync(long id)
        {
            return await _userRepository.GetByIdAsync(id);
        }

        public async Task<User> UpdateAsync(User entity)
        {
            var existingUser = await _userRepository.GetByIdAsync(entity.Id);

            if (existingUser == null)
                throw new KeyNotFoundException("User not found."); //Usuario não encontrada.

            if (existingUser.Situation == Situation.Deleted)
                throw new InvalidOperationException("Cannot update a deleted user."); //Não é possível localizar um usuario deletado

            existingUser.UserName = entity.UserName;
            existingUser.FullName = entity.FullName;
            existingUser.Email = entity.Email;
            existingUser.Password = entity.Password;
            existingUser.DateModified = DateTime.UtcNow;
            existingUser.UserIdModified = entity.UserIdModified;

            await ValidateAsync(existingUser);

            return await _userRepository.UpdateAsync(existingUser);
        }

        public async Task<bool> ValidateAsync(User entity)
        {
            var existingUser = await _userRepository.GetAllAsync(t =>
                t.Email == entity.Email &&
                t.Id != entity.Id);

            if (existingUser.Any())
                throw new InvalidOperationException("A user with the same email already exists."); //Já existe um usuario com esse mesmo email

            var existingUserName = await _userRepository.GetAllAsync(t =>
                t.UserName == entity.UserName &&
                t.Id != entity.Id);

            if (existingUser.Any())
                throw new InvalidOperationException("A user with the same usernam already exists."); //Já existe um usuario com esse mesmo nome de usuario

            return true;
        }
    }
}