using System.Collections.ObjectModel;

namespace NotificationsApp.Models;

public delegate bool WarningRule(MarksChangedEventArgs e);

public sealed class DeanOfficeNotifier
{
    public const double WarningThreshold = 3.0;

    private readonly HashSet<Student> _subscribedStudents = [];
    private readonly WarningRule _warningRule;

    public DeanOfficeNotifier(
        ObservableCollection<LogEntry>? warnings = null,
        WarningRule? warningRule = null)
    {
        Warnings = warnings ?? [];
        _warningRule = warningRule ?? (e => e.MarksCount > 0 && e.NewAverage < WarningThreshold);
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
        if (!_warningRule(e))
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
