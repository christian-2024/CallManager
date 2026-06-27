using CallManager.Domain.Entities;
using CallManager.Domain.Enum;
using FluentValidation;

namespace CallManager.CrossCutting.DependencyInjection.Validation;

public class CompanyValidation : AbstractValidator<Company>
{
    public CompanyValidation()
    {
        RuleFor(x => x.CompanyName)
            .NotEmpty().WithMessage("Nome da empresa é obrigatório")
            .MaximumLength(100).WithMessage("Nome da empresa deve ter no máximo 100 caracteres");

        // Regras para Pessoa Jurídica
        When(c => c.ClientType == ClientType.LegalPerson, () =>
        {
            RuleFor(c => c.Cnpj).NotEmpty().WithMessage("O CNPJ é obrigatório para Pessoa Jurídica.");
        });

        // Regras para Pessoa Física
        When(c => c.ClientType == ClientType.PhysicalPerson, () =>
        {
            RuleFor(c => c.Cpf).NotEmpty().WithMessage("O CPF é obrigatório para Pessoa Física.");
        });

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