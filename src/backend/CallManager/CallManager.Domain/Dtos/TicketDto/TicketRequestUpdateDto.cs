namespace CallManager.Domain.Dtos.TicketDto;

public record class TicketRequestUpdateDto(string Enterprise,
                                           string Description,
                                           string Title,
                                           DateTime? DateConclusion);