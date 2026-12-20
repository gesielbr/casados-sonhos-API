using System.ComponentModel.DataAnnotations;

namespace CasaDosSonhos.Api.Validation;

public sealed class InternationalPhoneAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        var erro = new ValidationResult(
            ErrorMessage ?? "Informe um telefone válido.");

        if (value is not string phone || string.IsNullOrWhiteSpace(phone))
        {
            return erro;
        }

        var trimmed = phone.Trim();

        if (trimmed.Count(c => c == '+') > 1 ||
            (trimmed.Contains('+') && !trimmed.StartsWith('+')))
        {
            return erro;
        }

        if (trimmed.Any(c =>
                !char.IsDigit(c) &&
                c != '+' &&
                c != ' ' &&
                c != '(' &&
                c != ')' &&
                c != '-' &&
                c != '.'))
        {
            return erro;
        }

        var digits = trimmed.Count(char.IsDigit);

        return digits is >= 7 and <= 15
            ? ValidationResult.Success
            : erro;
    }
}