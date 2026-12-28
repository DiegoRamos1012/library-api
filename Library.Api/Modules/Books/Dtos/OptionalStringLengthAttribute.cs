using System.ComponentModel.DataAnnotations;
using Library.Api.Common.Utils;

namespace Library.Api.Modules.Books.Dtos;

/// <summary>
/// Valida o tamanho do texto contido em um <see cref="Optional{T}"/>.
/// </summary>
/// <remarks>
/// O <see cref="StringLengthAttribute"/> padrão recebe o wrapper Optional, não seu valor interno.
/// Este atributo ignora propriedades omitidas e aplica o limite somente quando o campo foi enviado.
/// </remarks>
[AttributeUsage(AttributeTargets.Property)]
public sealed class OptionalStringLengthAttribute(int maximumLength) : ValidationAttribute
{
    private readonly StringLengthAttribute _stringLength = new(maximumLength) { MinimumLength = 1 };

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        return value is not Optional<string?> { IsSpecified: true } optional ? ValidationResult.Success : _stringLength.GetValidationResult(optional.Value, validationContext);
    }
}

