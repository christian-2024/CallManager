using AutoMapper;
using CallManager.Domain.Dtos.Auth;
using CallManager.Domain.Dtos.UserDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Domain.Interfaces.Services;
using CallManager.Shared.Jwt;
using FluentValidation;
using FluentValidation.Results;
using Microsoft.Extensions.Options;
using System.Diagnostics;
using System.Linq.Expressions;

namespace CallManager.Service.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IValidator<User> _validator;
    private readonly IMapper _mapper;
    private readonly AppSettings _appSettings;

    public UserService(IUserRepository userRepository, IValidator<User> validator, IMapper mapper, IOptions<AppSettings> appSettings)
    {
        _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(validator));
        _appSettings = appSettings.Value;
    }

    public async Task<User> CreateAsync(User entity)
    {
        if (string.IsNullOrWhiteSpace(entity.UserName))
            throw new ArgumentException("UserName is required."); //Nome de usuário é obrigatória.

        if (string.IsNullOrWhiteSpace(entity.FullName))
            throw new ArgumentException("Name is required."); //Nome é obrigatória.

        if (string.IsNullOrWhiteSpace(entity.Password))
            throw new ArgumentException("Password is required."); //Senha é obrigatório.

        if (string.IsNullOrWhiteSpace(entity.Email))
            throw new ArgumentException("Email is required."); //Email é obrigatório.

        entity.Password = BCrypt.Net.BCrypt.HashPassword(entity.Password); //criptografa a senha

        entity.DateCreated = DateTime.UtcNow;
        entity.Situation = Domain.Enum.Situation.Active;

        var validationResult = await Validate(entity);
        if (validationResult.Any())
            throw new InvalidOperationException(string.Join("; ", validationResult.Select(v => v.ErrorMessage)));

        // chama repositorio para salvar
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

        if (!string.IsNullOrWhiteSpace(entity.Password) && entity.Password != existingUser.Password)
            existingUser.Password = BCrypt.Net.BCrypt.HashPassword(entity.Password); //criptografa a senha

        existingUser.DateModified = DateTime.UtcNow;
        existingUser.UserIdModified = entity.UserIdModified;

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
            errors.Add(new ValidationFailure("User", "Já existe um registro igual a esse."));

        return errors;
    }

    public async Task<AuthenticateResponse> ValidateLoginAsync(AuthenticateRequest authenticateRequest)
    {
        _ = authenticateRequest ?? throw new ArgumentNullException(nameof(authenticateRequest));

        var listaErros = new List<ValidationFailure>();

        if (string.IsNullOrEmpty(authenticateRequest.Email) && string.IsNullOrEmpty(authenticateRequest.Password))
        {
            listaErros.Add(new ValidationFailure("Autenticação", "Por favor, preencher todos os dados para realização do login."));
            throw new ValidationException(listaErros);
        }

        var user = await _userRepository.GetAsync(u =>
            u.Email.ToLower() == authenticateRequest.Email.ToLower() &&
            u.Situation == Situation.Active);

        if (user is null || user.Id == 0)
        {
            listaErros.Add(new ValidationFailure("Autenticação", "Usuário não encontrado!"));
            throw new ValidationException(listaErros);
        }

        //essa parte irá verificar se a senha está correta
        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(authenticateRequest.Password, user.Password);

        if (!isPasswordValid)
        {
            listaErros.Add(new ValidationFailure("Autenticação", "Senha ou Email incorretos!"));
            throw new ValidationException(listaErros);
        }

        if (user.Situation == Situation.Deleted)
        {
            listaErros.Add(new ValidationFailure("Autenticação", "Usuário deletado!"));
            throw new ValidationException(listaErros);
        }

        user.LastDate = DateTime.UtcNow;//atualiza a data do ultimo login
        await _userRepository.UpdateAsync(user);

        //gerador de token JWT
        var token = Common.GenerateJwtToken(user.Id, _appSettings);

        var response = new AuthenticateResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Token = token,
        };

        return response;
    }
}