using CallManager.Domain.Entities;
using FluentValidation;

namespace CallManager.CrossCutting.DependencyInjection.Validation;

public class CompanyValidation : AbstractValidator<Company>
{
    public CompanyValidation()
    {
        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("Nome da empresa é obrigatório")
            .MaximumLength(100).WithMessage("Nome da empresa deve ter no máximo 100 caracteres");

        RuleFor(x => x.Cnpj)
            .NotEmpty().WithMessage("CNPJ é obrigatório")
            .MaximumLength(18).WithMessage("CNPJ deve ter no máximo 18 caracteres");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Endereço é obrigatório")
            .MaximumLength(50).WithMessage("Endereço deve ter no máximo 50 caracteres");

        RuleFor(x => x.PhoneFirst)
            .NotEmpty().WithMessage("Telefone principal é obrigatório")
            .MaximumLength(15).WithMessage("Telefone deve ter no máximo 15 caracteres");

        RuleFor(x => x.Email)
            .EmailAddress().WithMessage("E-mail inválido")
            .When(x => !string.IsNullOrEmpty(x.Email));
    }
}