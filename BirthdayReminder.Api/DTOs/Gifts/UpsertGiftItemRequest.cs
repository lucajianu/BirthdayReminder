using System.ComponentModel.DataAnnotations;

namespace BirthdayReminder.Api.DTOs.Gifts;

public class UpsertGiftItemRequest
{
    [Required]
    [MaxLength(300)]
    public string Name { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal EstimatedValue { get; set; }

    [Required]
    public string Direction { get; set; } = string.Empty; // "TheyGaveMe" | "IGaveThem"
}
