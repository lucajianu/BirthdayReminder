namespace BirthdayReminder.Api.Models;

public class GiftItem
{
    public int Id { get; set; }

    /// <summary>e.g. "Vinyl record", "Cash", "Book"</summary>
    public string Name { get; set; } = string.Empty;

    public decimal EstimatedValue { get; set; }

    public GiftDirection Direction { get; set; }

    // Foreign key
    public int FriendId { get; set; }
    public Friend? Friend { get; set; }
}
