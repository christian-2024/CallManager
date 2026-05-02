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
        if (string.IsNullOrWhiteSpace(entity.FullName))
            throw new ArgumentException("Name is required."); //Nome é obrigatória.

        if (string.IsNullOrWhiteSpace(entity.Password))
            throw new ArgumentException("Password is required."); //Senha é obrigatório.

        if (string.IsNullOrWhiteSpace(entity.Email))
            throw new ArgumentException("Email is required."); //Email é obrigatório.

        entity.DateCreated = DateTime.UtcNow;
        entity.Situation = Domain.Enum.Situation.Active;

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

        return await _userRepository.UpdateAsync(existingUser);
    }

    public async Task<AuthenticateResponse> ValidateLoginAsync(AuthenticateRequest authenticateRequest)
    {
        _ = authenticateRequest ?? throw new ArgumentNullException(nameof(authenticateRequest));

        var listaErros = new List<ValidationFailure>();

        if (string.IsNullOrEmpty(authenticateRequest.Login) && string.IsNullOrEmpty(authenticateRequest.Password))
        {
            listaErros.Add(new ValidationFailure("Autenticação", "Por favor, preencher todos os dados para realização do login."));
            throw new ValidationException(listaErros);
        }

        if (!long.TryParse(authenticateRequest.Login, out _))
        {
            listaErros.Add(new ValidationFailure("Autenticação", "Entrada inválida: deve conter apenas números."));
            throw new ValidationException(listaErros);
        }

        var vUserMap = _mapper.Map<User>(authenticateRequest);
        var loginWithoutSpaces = authenticateRequest.Login;

        vUserMap.Password = authenticateRequest.Password;

        var userValidat = await _userRepository.ValidateLoginAsync(vUserMap);

        if (userValidat is null || userValidat.Id == 0)
            listaErros.Add(new ValidationFailure("Autenticação", "Nome de usuário ou senha incorretos!"));

        if (userValidat != null && userValidat.Situation == Situation.Deleted)
            listaErros.Add(new ValidationFailure("Autenticação", "Usuário deletado!"));

        var token = Common.GenerateJwtToken(userValidat!.Id, _appSettings);

        var response = new AuthenticateResponse
        {
            Id = userValidat.Id,
            FullName = userValidat.FullName,
            Token = token,
        };

        return response;
    }
}