using CallManager.Domain.Dtos.Auth;
using CallManager.Domain.Dtos.UserDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Interfaces.Services;

public interface IUserService : IServiceBase<User>
{
    Task<AuthenticateResponse> ValidateLoginAsync(AuthenticateRequest authenticateRequest);

    Task<PagedListDto<UserResponseListDto>> GetAllByFilterAsync(UserRequestListDto requestDto);
}