using CallManager.Domain.Enum;

namespace CallManager.Domain.Dtos.TicketDto
{
    public class TicketResponseDto
    {
        public long Id { get; set; }
        public string Enterprise { get; set; } = string.Empty;

        /// <summary>
        /// Descriçao
        /// </summary>
        public string? Description { get; set; }

        public string Title { get; set; }

        /// <summary>
        /// Data de conclusão
        /// </summary>
        public DateTime? DateConclusion { get; set; }

        public Status Status { get; set; }
    }
}