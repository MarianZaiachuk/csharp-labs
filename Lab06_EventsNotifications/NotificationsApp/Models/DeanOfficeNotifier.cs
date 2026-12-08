using System.Collections.ObjectModel;

namespace NotificationsApp.Models;

public sealed class DeanOfficeNotifier
{
    public const double WarningThreshold = 3.0;

    private readonly HashSet<Student> _subscribedStudents = [];

    public DeanOfficeNotifier(ObservableCollection<LogEntry>? warnings = null)
    {
        Warnings = warnings ?? [];
    }

    public ObservableCollection<LogEntry> Warnings { get; }

    public bool IsSubscribed(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);
        return _subscribedStudents.Contains(student);
    }

    public void Subscribe(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);
        if (_subscribedStudents.Add(student))
        {
            student.MarksChanged += HandleMarksChanged;
        }
    }

    public void Unsubscribe(Student student)
    {
        ArgumentNullException.ThrowIfNull(student);
        if (_subscribedStudents.Remove(student))
        {
            student.MarksChanged -= HandleMarksChanged;
        }
    }

    private void HandleMarksChanged(object? sender, MarksChangedEventArgs e)
    {
        if (e.MarksCount == 0 || e.NewAverage >= WarningThreshold)
        {
            return;
        }

        string text =
            $"Попередження деканату: у студента {e.StudentName} (Id={e.StudentId}) " +
            $"середній бал знизився до {e.NewAverage:0.00} (< {WarningThreshold:0.0}).";

        Warnings.Insert(0, new LogEntry(
            e.OccurredAt,
            "Деканат",
            e.StudentId,
            e.StudentName,
            text));
    }
}
