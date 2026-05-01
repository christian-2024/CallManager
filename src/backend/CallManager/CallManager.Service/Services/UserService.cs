using AutoMapper;
using CallManager.Domain.Dtos.TicketDto.List;
using CallManager.Domain.Dtos.UserDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Domain.Interfaces.Services;
using FluentValidation;
using FluentValidation.Results;
using System.Linq.Expressions;

namespace CallManager.Service.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IValidator<User> _validator;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepository, IValidator<User> validator, IMapper mapper)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(validator));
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

        var validationResult = await Validate(entity);
        if (validationResult.Any())
            throw new InvalidOperationException(string.Join("; ", validationResult.Select(v => v.ErrorMessage)));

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

    public async Task<IEnumerable<User>> GetAllAsync(Expression<Func<User, bool>> predicate)
    {
        var result = await _userRepository.GetAllAsync(predicate);
        return result;
    }

    public async Task<PagedListDto<UserResponseListDto>> GetAllByFilterAsync(UserRequestListDto requestDto)
    {
        _ = _userRepository ?? throw new ArgumentNullException(nameof(requestDto));

        var result = await _userRepository.GetAllUserFilter(requestDto);

        IEnumerable<UserResponseListDto> UserDto = _mapper.Map<IEnumerable<User>, IEnumerable<UserResponseListDto>>(result);

        return new PagedListDto<UserResponseListDto>(UserDto, requestDto.PageNumber, requestDto.PageSize, result.TotalCount);
    }

    public async Task<User> GetAsync(Expression<Func<User, bool>> predicate)
    {
        var result = await _userRepository.GetAsync(predicate);
        return result;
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

        var validationResult = await Validate(entity);
        if (validationResult.Any())
            throw new InvalidOperationException(string.Join("; ", validationResult.Select(v => v.ErrorMessage)));

        return await _userRepository.UpdateAsync(existingUser);
    }

    public async Task<List<ValidationFailure>> Validate(User entity)
    {
        _ = entity ?? throw new ArgumentNullException(nameof(entity));

        var errors = new List<ValidationFailure>();
        var validacao = _validator.Validate(entity);

        if (!validacao.IsValid)
            errors.AddRange(validacao.Errors);

        var validation = await GetAsync(c => c.Situation == Situation.Active && c.UserName.ToLower().Equals(entity.UserName.ToLower()));
        if (validation is { } && validation.Id > 0)
            errors.Add(new ValidationFailure("City", "Já existe um registro igual a esse."));

        return errors;
    }
}