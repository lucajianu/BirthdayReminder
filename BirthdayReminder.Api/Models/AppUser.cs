using Microsoft.AspNetCore.Identity;

namespace BirthdayReminder.Api.Models;

public class AppUser : IdentityUser
{
    public ICollection<Friend> Friends { get; set; } = new List<Friend>();
}
