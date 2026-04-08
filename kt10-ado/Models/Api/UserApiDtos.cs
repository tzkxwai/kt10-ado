using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using kt10_ado.Validation;

namespace kt10_ado.Models.Api;

public sealed class UserResponseDto
{
    public int Id { get; init; }
    public string Username { get; init; } = "";
    public string Email { get; init; } = "";
}

public sealed class UserCreateDto
{
    [Required(ErrorMessage = "Введите имя пользователя.")]
    [StringLength(128, MinimumLength = 3, ErrorMessage = "Имя пользователя — не менее 3 символов.")]
    [UsernameLetters]
    [JsonPropertyName("username")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Введите электронную почту.")]
    [EmailContainsAtDot]
    [JsonPropertyName("email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль.")]
    [PasswordStrength]
    [JsonPropertyName("password")]
    public string Password { get; set; } = "";
}

public sealed class UserUpdateDto
{
    [Required(ErrorMessage = "Введите имя пользователя.")]
    [StringLength(128, MinimumLength = 3, ErrorMessage = "Имя пользователя — не менее 3 символов.")]
    [UsernameLetters]
    [JsonPropertyName("username")]
    public string Username { get; set; } = "";

    [Required(ErrorMessage = "Введите электронную почту.")]
    [EmailContainsAtDot]
    [JsonPropertyName("email")]
    public string Email { get; set; } = "";

    [Required(ErrorMessage = "Введите пароль.")]
    [PasswordStrength]
    [JsonPropertyName("password")]
    public string Password { get; set; } = "";
}
