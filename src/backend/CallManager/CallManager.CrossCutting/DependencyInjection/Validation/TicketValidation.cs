using CallManager.Domain.Entities;
using FluentValidation;

namespace CallManager.CrossCutting.DependencyInjection.Validation;

public class TicketValidation : AbstractValidator<Ticket>
{
    public TicketValidation()
    {
        RuleFor(x => x.Enterprise)
            .NotEmpty().WithMessage("Empresa é obrigatória")
            .MaximumLength(100).WithMessage("Empresa deve ter no máximo 100 caracteres");
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("O título do ticket é obrigatório.")
            .MaximumLength(100).WithMessage("O título do ticket deve ter no máximo 100 caracteres.");
        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("A descrição do ticket é obrigatória.")
            .MaximumLength(500).WithMessage("A descrição do ticket deve ter no máximo 500 caracteres.");
    }
}