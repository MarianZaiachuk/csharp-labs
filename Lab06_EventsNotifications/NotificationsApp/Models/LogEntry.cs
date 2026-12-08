using System.Globalization;

namespace NotificationsApp.Models;

public sealed record LogEntry(
    DateTime Timestamp,
    string Source,
    int StudentId,
    string StudentName,
    string Message)
{
    public string TimeText => Timestamp.ToString("HH:mm:ss", CultureInfo.InvariantCulture);
}
