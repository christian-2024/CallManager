namespace CallManager.Domain.Dtos.CityDto;

public record class CityRequestInsertDto(string Name,
                                         string CityCode,
                                         long StateId);