namespace CallManager.Domain.Dtos.StateDto;

public record class StateRequestUpdateDto(string Name,
                                          string Uf,
                                          string StateCode);