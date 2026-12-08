using System.Collections.ObjectModel;

namespace NotificationsApp.Models;

public sealed class Logger
{
    private readonly HashSet<Student> _subscribedStudents = [];

    public Logger(ObservableCollection<LogEntry>? entries = null)
    {
        Entries = entries ?? [];
    }

    public ObservableCollection<LogEntry> Entries { get; }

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
        string newAvgLabel = e.MarksCount > 0 ? $"{e.NewAverage:0.00}" : "немає оцінок";
        string text = $"{e.ActionDescription} (було {e.PreviousAverage:0.00} → стало {newAvgLabel})";

        Entries.Insert(0, new LogEntry(
            e.OccurredAt,
            "Журнал",
            e.StudentId,
            e.StudentName,
            text));
    }
}
