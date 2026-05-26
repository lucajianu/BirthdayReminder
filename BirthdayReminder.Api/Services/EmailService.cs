using BirthdayReminder.Api.Models;
using SendGrid;
using SendGrid.Helpers.Mail;

namespace BirthdayReminder.Api.Services;

public class EmailService
{
    private readonly IConfiguration _config;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration config, ILogger<EmailService> logger)
    {
        _config = config;
        _logger = logger;
    }

    // ── Email Confirmation ─────────────────────────────────────────────────────

    public async Task SendEmailConfirmationAsync(string toEmail, string confirmationUrl)
    {
        var sgConfig = _config.GetSection("SendGrid");
        var apiKey = sgConfig["ApiKey"];

        if (string.IsNullOrEmpty(apiKey) || apiKey.StartsWith("REPLACE"))
        {
            _logger.LogWarning("SendGrid not configured. Confirm via: {Url}", confirmationUrl);
            return;
        }

        var client = new SendGridClient(apiKey);
        var from = new EmailAddress(sgConfig["FromEmail"], sgConfig["FromName"]);
        var to = new EmailAddress(toEmail);
        var subject = "Confirm your Birthday Reminder account";

        var htmlContent = $"""
            <html>
            <body style="font-family:Arial,sans-serif;max-width:600px;margin:0 auto;padding:20px;">
              <h2 style="color:#3498db;">🎂 Welcome to Birthday Reminder!</h2>
              <p>Thanks for signing up. Click the button below to confirm your email address.</p>
              <a href="{confirmationUrl}"
                 style="display:inline-block;background:#3498db;color:white;padding:12px 28px;
                        text-decoration:none;border-radius:4px;font-size:16px;margin:16px 0;">
                Confirm Email
              </a>
              <p style="color:#888;font-size:12px;margin-top:24px;">
                If you didn't create an account you can safely ignore this email.
              </p>
            </body>
            </html>
            """;

        var msg = MailHelper.CreateSingleEmail(from, to, subject,
            $"Confirm your account: {confirmationUrl}", htmlContent);

        var response = await client.SendEmailAsync(msg);
        if ((int)response.StatusCode >= 400)
            _logger.LogError("SendGrid error {Status} sending confirmation to {Email}", response.StatusCode, toEmail);
        else
            _logger.LogInformation("Confirmation email sent to {Email}", toEmail);
    }

    // ── Birthday Reminder ──────────────────────────────────────────────────────

    public async Task SendBirthdayReminderAsync(
        string toEmail,
        string friendName,
        DateTime birthDate,
        IEnumerable<GiftItem> gifts,
        int daysUntil)
    {
        var sgConfig = _config.GetSection("SendGrid");
        var apiKey = sgConfig["ApiKey"];

        if (string.IsNullOrEmpty(apiKey) || apiKey.StartsWith("REPLACE"))
        {
            _logger.LogWarning("SendGrid not configured — skipping birthday reminder for {Friend}", friendName);
            return;
        }

        var giftList = gifts.ToList();
        var theyGaveMe = giftList.Where(g => g.Direction == GiftDirection.TheyGaveMe).ToList();
        var iGaveThem  = giftList.Where(g => g.Direction == GiftDirection.IGaveThem).ToList();
        var totalTheyGaveMe = theyGaveMe.Sum(g => g.EstimatedValue);
        var totalIGaveThem  = iGaveThem.Sum(g => g.EstimatedValue);

        var client = new SendGridClient(apiKey);
        var from = new EmailAddress(sgConfig["FromEmail"], sgConfig["FromName"]);
        var to   = new EmailAddress(toEmail);

        var subject = daysUntil == 0
            ? $"🎂 Today is {friendName}'s Birthday!"
            : $"🎂 {friendName}'s Birthday is in {daysUntil} day{(daysUntil == 1 ? "" : "s")}!";

        var birthdayStr = birthDate.ToString("MMMM d");
        var age = DateTime.Today.Year - birthDate.Year;
        var daysText = daysUntil == 0
            ? "<strong>today</strong>"
            : $"in <strong>{daysUntil} day{(daysUntil == 1 ? "" : "s")}</strong>";

        // Build gift rows HTML
        static string GiftRows(List<GiftItem> items) =>
            items.Count == 0
                ? "<tr><td colspan='2' style='padding:8px 10px;color:#aaa;font-style:italic;border:1px solid #dee2e6;'>None recorded</td></tr>"
                : string.Concat(items.Select(g =>
                    $"<tr><td style='padding:8px 10px;border:1px solid #dee2e6;'>{g.Name}</td>" +
                    $"<td style='padding:8px 10px;border:1px solid #dee2e6;font-weight:bold;'>${g.EstimatedValue:F2}</td></tr>"));

        // Build plain-text gift lists
        static string GiftLines(List<GiftItem> items) =>
            items.Count == 0 ? "  (none recorded)\n"
                : string.Concat(items.Select(g => $"  • {g.Name} — ${g.EstimatedValue:F2}\n"));

        var htmlContent = $"""
            <html>
            <body style="font-family:Arial,sans-serif;max-width:600px;margin:0 auto;padding:20px;">
              <h2 style="color:#e74c3c;">🎂 Birthday Reminder</h2>
              <p style="font-size:18px;">
                <strong>{friendName}</strong>'s birthday is {daysText}
                ({birthdayStr} — turning {age}).
              </p>
              <hr style="border:1px solid #eee;" />

              <!-- They gave you -->
              <h3 style="color:#2c3e50;margin-bottom:6px;">💰 They gave you
                <span style="font-size:14px;color:#7f8c8d;">(total: ${totalTheyGaveMe:F2})</span>
              </h3>
              <table style="width:100%;border-collapse:collapse;margin-bottom:20px;">
                <tr style="background:#f8f9fa;">
                  <th style="padding:8px 10px;border:1px solid #dee2e6;text-align:left;">Gift</th>
                  <th style="padding:8px 10px;border:1px solid #dee2e6;text-align:left;">Value</th>
                </tr>
                {GiftRows(theyGaveMe)}
              </table>

              <!-- You gave them -->
              <h3 style="color:#2c3e50;margin-bottom:6px;">🎁 You gave them
                <span style="font-size:14px;color:#7f8c8d;">(total: ${totalIGaveThem:F2})</span>
              </h3>
              <table style="width:100%;border-collapse:collapse;margin-bottom:20px;">
                <tr style="background:#f8f9fa;">
                  <th style="padding:8px 10px;border:1px solid #dee2e6;text-align:left;">Gift</th>
                  <th style="padding:8px 10px;border:1px solid #dee2e6;text-align:left;">Value</th>
                </tr>
                {GiftRows(iGaveThem)}
              </table>

              <p style="color:#7f8c8d;font-size:12px;margin-top:30px;">Sent by Birthday Reminder App.</p>
            </body>
            </html>
            """;

        var plainText =
            $"{friendName}'s birthday is {(daysUntil == 0 ? "today" : $"in {daysUntil} days")} ({birthdayStr}, turning {age}).\n\n" +
            $"💰 They gave you (${totalTheyGaveMe:F2} total):\n{GiftLines(theyGaveMe)}\n" +
            $"🎁 You gave them (${totalIGaveThem:F2} total):\n{GiftLines(iGaveThem)}";

        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainText, htmlContent);
        var response = await client.SendEmailAsync(msg);

        if ((int)response.StatusCode >= 400)
            _logger.LogError("SendGrid error {Status} for {Friend}", response.StatusCode, friendName);
        else
            _logger.LogInformation("Birthday reminder sent to {Email} for {Friend} ({Days} days)", toEmail, friendName, daysUntil);
    }
}
