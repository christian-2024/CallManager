namespace CallManager.Domain.Dtos.TicketDto;

public record class TicketRequestUpdateDto(string Enterprise,
                                           string Description,
                                           DateTime? DateConclusion);