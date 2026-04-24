namespace CallManager.Domain.Dtos.UserDto;

public record class UserRequestInsert(string UserName,
                                      string Password,
                                      string FullName,
                                      string Email,
                                      DateTime LastDate);