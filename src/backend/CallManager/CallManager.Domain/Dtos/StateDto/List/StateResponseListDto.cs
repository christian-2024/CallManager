namespace CallManager.Domain.Dtos.StateDto.List;

public class StateResponseListDto
{
    public string Name { get; set; }
    public string Uf { get; set; }

    /// <summary>
    /// Código do IBGE
    /// </summary>
    public string StateCode { get; set; }

    public List<string>? Errors { get; set; } = new List<string>();
}