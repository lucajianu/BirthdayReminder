using BirthdayReminder.Api.Data;
using BirthdayReminder.Api.Helpers;
using BirthdayReminder.Api.Models;
using BirthdayReminder.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace BirthdayReminder.Api.Jobs;

public class BirthdayCheckJob
{
    private readonly AppDbContext _db;
    private readonly EmailService _emailService;
    private readonly IConfiguration _config;
    private readonly ILogger<BirthdayCheckJob> _logger;

    public BirthdayCheckJob(
        AppDbContext db,
        EmailService emailService,
        IConfiguration config,
        ILogger<BirthdayCheckJob> logger)
    {
        _db = db;
        _emailService = emailService;
        _config = config;
        _logger = logger;
    }

    /// <summary>
    /// Runs daily. For every user, checks whether any of their friends have a birthday
    /// within the next N days and sends a single reminder per calendar year.
    /// </summary>
    public async Task RunAsync()
    {
        var daysAhead = _config.GetValue<int>("Notification:DaysAhead", 7);
        var currentYear = DateTime.Today.Year;
        _logger.LogInformation("Running birthday check (daysAhead={DaysAhead}, year={Year})", daysAhead, currentYear);

        // Load all users together with their friends and gift histories
        var users = await _db.Users
            .Include(u => u.Friends)
                .ThenInclude(f => f.Gifts)
            .ToListAsync();

        foreach (var user in users)
        {
            if (string.IsNullOrEmpty(user.Email)) continue;

            foreach (var friend in user.Friends)
            {
                var daysUntil = BirthdayHelper.DaysUntilNextBirthday(friend.BirthDate);

                // Outside the notification window — skip
                if (daysUntil > daysAhead) continue;

                // Already sent a reminder this calendar year — skip
                if (friend.ReminderSentYear == currentYear) continue;

                await _emailService.SendBirthdayReminderAsync(
                    user.Email,
                    friend.Name,
                    friend.BirthDate,
                    friend.Gifts,
                    daysUntil
                );

                // Stamp the year so we don't send again until next year
                friend.ReminderSentYear = currentYear;
            }
        }

        // Persist all ReminderSentYear stamps in one shot
        await _db.SaveChangesAsync();
    }
}
