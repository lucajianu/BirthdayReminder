namespace BirthdayReminder.Api.Models;

public class Friend
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    // Foreign key — each friend belongs to a user
    public string UserId { get; set; } = string.Empty;
    public AppUser? User { get; set; }

    public ICollection<GiftItem> Gifts { get; set; } = new List<GiftItem>();

    /// <summary>
    /// The year a birthday reminder was last sent for this friend.
    /// Null means no reminder has been sent yet.
    /// Automatically "resets" each calendar year.
    /// </summary>
    public int? ReminderSentYear { get; set; }
}
