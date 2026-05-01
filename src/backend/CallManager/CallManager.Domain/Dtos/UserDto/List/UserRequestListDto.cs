using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Dtos.UserDto.List;

public class UserRequestListDto : BaseRequestDto
{
    public string UserName { get; set; }
    public string FullName { get; set; }
    public string Email { get; set; }
}