using System.ComponentModel.DataAnnotations;

namespace BirthdayReminder.Api.DTOs.Auth;

public class ResendConfirmationRequest
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;
}
