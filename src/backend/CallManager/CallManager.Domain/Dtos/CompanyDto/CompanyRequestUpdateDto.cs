namespace CallManager.Domain.Dtos.CompanyDto;

public record class CompanyRequestUpdateDto(string CompanyName,
                                             string SocialReason,
                                             string Cnpj,
                                             string Email,
                                             string Address,
                                             string Number,
                                             string Complement,
                                             string Neighborhood,
                                             string ZipCode,
                                             string PhoneFirst,
                                             string PhoneSecond,
                                             long CityId);