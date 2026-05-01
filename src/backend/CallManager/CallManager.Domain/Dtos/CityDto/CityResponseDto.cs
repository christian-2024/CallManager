namespace CallManager.Domain.Dtos.CityDto;

public class CityResponseDto
{
    public string Name { get; set; }

    /// <summary>
    /// Código do IBGE
    /// </summary>
    public string CityCode { get; set; } = string.Empty;

    //Relacionamento
    public long StateId { get; set; }
}