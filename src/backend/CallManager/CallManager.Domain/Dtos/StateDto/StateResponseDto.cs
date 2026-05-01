namespace CallManager.Domain.Dtos.StateDto;

public class StateResponseDto
{
    public string Name { get; set; }
    public string Uf { get; set; }

    /// <summary>
    /// Código do IBGE
    /// </summary>
    public string StateCode { get; set; }
}