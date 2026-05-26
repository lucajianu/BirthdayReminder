namespace BirthdayReminder.Api.Helpers;

public static class BirthdayHelper
{
    /// <summary>
    /// Returns the number of days from today until the next occurrence of the given birthday.
    /// Returns 0 if today IS the birthday.
    /// </summary>
    public static int DaysUntilNextBirthday(DateTime birthDate)
    {
        var today = DateTime.Today;
        var nextBirthday = new DateTime(today.Year, birthDate.Month, birthDate.Day);
        if (nextBirthday < today)
            nextBirthday = nextBirthday.AddYears(1);
        return (nextBirthday - today).Days;
    }
}
