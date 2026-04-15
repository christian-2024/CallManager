using CallManager.Domain.Enum;
using CallManager.Domain.Entities.Base;

namespace CallManager.Domain.Entities
{
    public class TaskProject : EntityBase
    {
        public string Titulo { get; set; } = string.Empty;
        public string? Descricao { get; set; }
        public DateTime? DataConclusao { get; set; }
        public Status Status { get; set; } = Status.Pendente;
    }
}