using CallManager.Domain.Entities;
using FluentValidation;

namespace CallManager.CrossCutting.DependencyInjection.Validation;

public class UserValidation : AbstractValidator<User>
{
    public UserValidation()
    {
        RuleFor(x => x.FullName)
            .NotEmpty().WithMessage("Name is required."); //Nome é obrigatória.
        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required."); //Senha é obrigatório.
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.") //Email é obrigatório.
            .EmailAddress().WithMessage("Invalid email format."); //Formato de email inválido.
    }
}