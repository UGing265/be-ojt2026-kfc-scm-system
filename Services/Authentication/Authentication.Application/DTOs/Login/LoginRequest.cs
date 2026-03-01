using System.ComponentModel.DataAnnotations;

namespace Authentication.Application.DTOs.Login;

public class LoginRequest
{
    [Required]
    public string EmailOrUsername { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}
