using CallManager.Domain.Dtos.UserDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Interfaces.Repositories;

public interface IUserRepository : IRepositoryBase<User>
{
    Task<PagedListDto<User>> GetAllUserFilter(UserRequestListDto requestDto);

    Task<User> ValidateLoginAsync(User user);
}