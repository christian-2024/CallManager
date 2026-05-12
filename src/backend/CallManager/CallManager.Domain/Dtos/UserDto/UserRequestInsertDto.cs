namespace CallManager.Domain.Dtos.UserDto;

public record class UserRequestInsertDto(string UserName,
                                         string Password,
                                         string FullName,
                                         string Email,
                                         DateTime LastDate);