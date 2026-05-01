namespace CallManager.Domain.Dtos.TicketDto;

public record class TicketRequestInsertDto(string Enterprise,
                                           string Description,
                                           string Title,
                                           DateTime? DateConclusion,
                                           int ProjectId);