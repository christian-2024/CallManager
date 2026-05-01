using CallManager.Domain.SeedWork;

namespace CallManager.Domain.Dtos.StateDto.List;

public class StateRequestListDto : BaseRequestDto
{
    public string Name { get; set; }
    public string Uf { get; set; }

    /// <summary>
    /// Código do IBGE
    /// </summary>
    public string StateCode { get; set; }
}