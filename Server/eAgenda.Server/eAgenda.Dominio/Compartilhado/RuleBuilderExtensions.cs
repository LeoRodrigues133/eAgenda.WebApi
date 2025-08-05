using FluentValidation;
using Microsoft.Extensions.Options;

namespace eAgenda.Dominio.Compartilhado;

public static class RuleBuilderExtensions
{
    public static IRuleBuilder<T, string> ValidarTelefone<T>(this IRuleBuilder<T, string> rule)
    {
        var option = rule
            .Matches(@"(\(?\d{2}\)?\s)?(\d{4,5}\-\d{4})")
            .WithMessage("Formato de telefone inválido. Use (XX)XXXXX-XXXX");

        return option;
    }

    public static IRuleBuilder<T, string> ValidarUrl<T>(this IRuleBuilder<T, string> rule)
    {
        var option = rule
            .Matches(@"[(http(s) ?):\/\/(www\.)?a-zA-Z0-9@:%._\+~#=]{2,256}\.[a-z]{2,6}\b([-a-zA-Z0-9@:%_\+.~#?&//=]*)");

        return option;
    }

}