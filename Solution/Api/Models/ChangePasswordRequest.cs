using System.ComponentModel.DataAnnotations;

namespace Api.Models;

public class ChangePasswordRequest
{
    public string? Username { get; set; }

    [Required]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string NewPassword { get; set; } = string.Empty;
}
