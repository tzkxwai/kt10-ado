using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace kt10_ado.Validation;

public sealed class UsernameLettersAttribute : ValidationAttribute
{
    private static readonly Regex LettersOnly = new(@"^[\p{L}]+$", RegexOptions.Compiled | RegexOptions.CultureInvariant);

    public UsernameLettersAttribute()
        : base("Имя пользователя может содержать только буквы.")
    {
    }

    public override bool IsValid(object? value)
    {
        if (value is not string s || s.Length == 0)
            return true;

        return LettersOnly.IsMatch(s);
    }
}
