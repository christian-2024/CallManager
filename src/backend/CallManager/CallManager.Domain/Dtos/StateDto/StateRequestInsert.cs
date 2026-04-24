namespace CallManager.Domain.Dtos.StateDto;

public record class StateRequestInsert(string Name,
                                       string Uf,
                                       string StateCode);