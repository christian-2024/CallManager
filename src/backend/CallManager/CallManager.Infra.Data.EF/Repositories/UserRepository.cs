using CallManager.Domain.Dtos.Pagination.Helper;
using CallManager.Domain.Dtos.UserDto.List;
using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using CallManager.Domain.Interfaces.Pagination;
using CallManager.Domain.Interfaces.Repositories;
using CallManager.Infra.Data.EF.Repositories.Base;
using CallManager.Shared.Helpers;
using Microsoft.EntityFrameworkCore;

namespace CallManager.Infra.Data.EF.Repositories;

public class UserRepository : BaseRepository<User>, IUserRepository
{
    public UserRepository(CallManagerDbContext callManagerDbContext) : base(callManagerDbContext)
    {
    }

    public async Task<PagedListDto<User>> GetAllUserFilter(UserRequestListDto requestDto)
    {
        _ = requestDto ?? throw new ArgumentNullException(nameof(requestDto));

        IQueryable<User> query = _callManagerDbContext.User;

        if (requestDto.Situation.HasValue())
            query = query.Where(x => x.Situation == requestDto.Situation);

        if (!string.IsNullOrEmpty(requestDto.UserName))
            query = query.Where(x => x.UserName.Contains(requestDto.UserName));

        if (!string.IsNullOrEmpty(requestDto.FullName))
            query = query.Where(x => x.FullName.Contains(requestDto.FullName));

        if (!string.IsNullOrEmpty(requestDto.Email))
            query = query.Where(x => x.Email.Contains(requestDto.Email));

        return await PaginationHelperDto.CreateAsync(query, requestDto!.PageNumber, requestDto!.PageSize);
    }

    public async Task<User> ValidateLoginAsync(User user)
    {
        _ = user ?? throw new ArgumentNullException(nameof(user));

        var validUser = await _callManagerDbContext.User.Where(c =>
                                                                  c.Email == user.Email
                                                                  && c.Password == user.Password
                                                                  && c.Situation.Equals(Situation.Active)
                                                                  && c.Password == user.Password
                                                                  && c.Situation.Equals(Situation.Active)).FirstOrDefaultAsync();

        if (validUser is { } && validUser.Id > 0)
            return validUser;
        return new();
    }
}