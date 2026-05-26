using BirthdayReminder.Api.DTOs.Gifts;

namespace BirthdayReminder.Api.DTOs.Friends;

public class FriendDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime BirthDate { get; set; }

    /// <summary>Computed: days until the next birthday from today.</summary>
    public int DaysUntilBirthday { get; set; }

    public List<GiftItemDto> Gifts { get; set; } = new();

    /// <summary>Sum of all gifts they gave you.</summary>
    public decimal TotalTheyGaveMe { get; set; }

    /// <summary>Sum of all gifts you gave them.</summary>
    public decimal TotalIGaveThem { get; set; }
}
