namespace CallManager.Domain.Dtos.TicketDto;

public record class TicketRequestInsertDto(string Enterprise,
                                           string Description,
                                           DateTime? DateConclusion,
                                           int ProjectId);