namespace CallManager.Domain.Dtos.CityDto;

public record class CityRequestUpdateDto(string Name,
                                         string CityCode,
                                         long StateId);