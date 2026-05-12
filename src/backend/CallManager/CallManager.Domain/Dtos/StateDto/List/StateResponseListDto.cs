namespace CallManager.Domain.Dtos.StateDto.List;

public class StateResponseListDto
{
    public long Id { get; set; }
    public string Name { get; set; }
    public string Uf { get; set; }

    /// <summary>
    /// Código do IBGE
    /// </summary>
    public string StateCode { get; set; }

}