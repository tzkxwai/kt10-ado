using System.ComponentModel.DataAnnotations;
using kt10_ado.Validation;

namespace kt10_ado.Models;

public sealed class RegisterViewModel
{
    [Required(ErrorMessage = "Введите имя пользователя.")]
    [StringLength(128, MinimumLength = 3, ErrorMessage = "Имя пользователя — не менее 3 символов.")]
    [UsernameLetters]
    [Display(Name = "Имя пользователя")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Введите электронную почту.")]
    [EmailContainsAtDot]
    [Display(Name = "Электронная почта")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль.")]
    [PasswordStrength]
    [DataType(DataType.Password)]
    [Display(Name = "Пароль")]
    public string Password { get; set; } = "";

    [Required(ErrorMessage = "Подтвердите пароль.")]
    [DataType(DataType.Password)]
    [Display(Name = "Подтверждение пароля")]
    [Compare(nameof(Password), ErrorMessage = "Пароль и подтверждение не совпадают.")]
    public string ConfirmPassword { get; set; } = "";

    public bool RegistrationSucceeded { get; set; }
}
