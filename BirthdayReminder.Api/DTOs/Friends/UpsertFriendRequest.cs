using System.ComponentModel.DataAnnotations;

namespace BirthdayReminder.Api.DTOs.Friends;

public class UpsertFriendRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public DateTime BirthDate { get; set; }

}
