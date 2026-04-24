namespace CallManager.Domain.Dtos.UserDto;

public record class UserRequestUpdateDto(string UserName,
                                         string Password,
                                         string FullName,
                                         string Email,
                                         DateTime LastDate);