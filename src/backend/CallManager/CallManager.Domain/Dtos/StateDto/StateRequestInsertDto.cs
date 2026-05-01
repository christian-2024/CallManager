namespace CallManager.Domain.Dtos.StateDto;

public record class StateRequestInsertDto(string Name,
                                       string Uf,
                                       string StateCode);