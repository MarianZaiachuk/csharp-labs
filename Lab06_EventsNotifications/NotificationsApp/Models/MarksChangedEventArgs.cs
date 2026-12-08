namespace NotificationsApp.Models;

public sealed class MarksChangedEventArgs : EventArgs
{
    public MarksChangedEventArgs(
        int studentId,
        string studentName,
        double previousAverage,
        double newAverage,
        int marksCount,
        string actionDescription,
        DateTime occurredAt)
    {
        StudentId = studentId;
        StudentName = studentName;
        PreviousAverage = previousAverage;
        NewAverage = newAverage;
        MarksCount = marksCount;
        ActionDescription = actionDescription;
        OccurredAt = occurredAt;
    }

    public int StudentId { get; }
    public string StudentName { get; }
    public double PreviousAverage { get; }
    public double NewAverage { get; }
    public int MarksCount { get; }
    public string ActionDescription { get; }
    public DateTime OccurredAt { get; }
}
