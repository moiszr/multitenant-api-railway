using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public class ForgotPasswordRequest
{
    [Required]
    public string UsernameOrEmail { get; set; } = string.Empty;
}
