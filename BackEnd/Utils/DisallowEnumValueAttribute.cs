using System.ComponentModel.DataAnnotations;

namespace RecallApi.Utils;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field)]
public sealed class DisallowEnumValueAttribute(object disallowed) : ValidationAttribute
{
    private readonly object _disallowed = disallowed;

    protected override ValidationResult? IsValid(object? value, ValidationContext context)
    {
        if (value is null) return ValidationResult.Success;

        return Equals(value, _disallowed)
            ? new ValidationResult(ErrorMessage ?? $"{context.DisplayName} is not allowed.",
                [context.MemberName!])
            : ValidationResult.Success;
    }
}
