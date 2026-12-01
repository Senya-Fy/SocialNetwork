using System.ComponentModel.DataAnnotations;

namespace SocialNetwork.DTOs;

public class ResetPasswordDto
{
    [Required(ErrorMessage = "Email обязателен")]
    [EmailAddress(ErrorMessage = "Некорректный формат Email")]
    public string? Email { get; set; }
    
    public string? Token { get; set; }
    
    [Required(ErrorMessage = "Пароль обязателен")]
    public string? NewPassword { get; set; }
}