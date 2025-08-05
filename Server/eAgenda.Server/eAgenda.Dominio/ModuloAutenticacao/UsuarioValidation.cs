using FluentValidation;

namespace eAgenda.Dominio.ModuloAutenticacao;

public class UsuarioValidation : AbstractValidator<Usuario>
{
    public UsuarioValidation()
    {
        RuleFor(x => x.Nome)
            .NotEmpty()
            .NotNull()
            .WithMessage("O usuário deve conter um nome.");
    }
}