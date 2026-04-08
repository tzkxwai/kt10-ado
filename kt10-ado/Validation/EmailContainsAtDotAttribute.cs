using System.ComponentModel.DataAnnotations;

namespace kt10_ado.Validation;

public sealed class EmailContainsAtDotAttribute : ValidationAttribute
{
    public EmailContainsAtDotAttribute()
        : base("Электронная почта должна содержать символы «@» и «.».")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is not string s || s.Length == 0)
            return true;

        return s.Contains('@', StringComparison.Ordinal) && s.Contains('.', StringComparison.Ordinal);
    }
}
