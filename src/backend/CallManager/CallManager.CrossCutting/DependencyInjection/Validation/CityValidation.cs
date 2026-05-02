using CallManager.Domain.Entities;
using FluentValidation;

namespace CallManager.CrossCutting.DependencyInjection.Validation;

public class CityValidation : AbstractValidator<City>
{
    public CityValidation()
    {
        RuleFor(x => x.Name)
           .NotEmpty().WithMessage("O nome da cidade é obrigatório.")
           .MaximumLength(100).WithMessage("O campo cidade aceita no máximo 100 caracteres.")
           .MinimumLength(3).WithMessage("O campo cidade aceita no mínimo 3 caracteres.");
    }
}