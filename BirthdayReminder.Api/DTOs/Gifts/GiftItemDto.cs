namespace BirthdayReminder.Api.DTOs.Gifts;

public class GiftItemDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal EstimatedValue { get; set; }
    public string Direction { get; set; } = string.Empty; // "TheyGaveMe" | "IGaveThem"
}
