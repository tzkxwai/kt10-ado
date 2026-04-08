using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace kt10_ado.Validation;

public sealed class PasswordStrengthAttribute : ValidationAttribute
{
    private static readonly Regex HasLetter = new(@"\p{L}", RegexOptions.Compiled);
    private static readonly Regex HasDigit = new(@"\d", RegexOptions.Compiled);

    public PasswordStrengthAttribute()
        : base("Пароль должен быть не короче 8 символов и содержать буквы и цифры.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is not string s || s.Length == 0)
            return true;

        if (s.Length < 8)
            return false;

        return HasLetter.IsMatch(s) && HasDigit.IsMatch(s);
    }
}
