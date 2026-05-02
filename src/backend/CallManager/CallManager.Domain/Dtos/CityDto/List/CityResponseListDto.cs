using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Dtos.CityDto.List;

public class CityResponseListDto : EntityBase
{
    public string Name { get; set; }

    /// <summary>
    /// Código do IBGE
    /// </summary>
    public string CityCode { get; set; } = string.Empty;

    public StateOfCitiesDto State { get; set; }
    public List<string>? Errors { get; set; } = new List<string>();
}