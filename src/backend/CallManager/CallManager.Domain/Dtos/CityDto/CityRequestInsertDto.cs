namespace CallManager.Domain.Dtos.CityDto;

public record class CityRequestInsert(string Name,
                                      string CityCode,
                                      long StateId);