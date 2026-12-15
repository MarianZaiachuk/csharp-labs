using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace NotificationsApp.Models;

public delegate void MarksChangedHandler(object? sender, MarksChangedEventArgs e);

public class Student : INotifyPropertyChanged
{
    public const int MinMark = 1;
    public const int MaxMark = 5;

    private readonly List<int> _marks;

    public Student(int id, string name, IEnumerable<int>? initialMarks = null)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Id студента має бути додатним.");
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Ім'я студента не може бути порожнім.", nameof(name));
        }

        Id = id;
        Name = name.Trim();
        _marks = [];

        if (initialMarks is not null)
        {
            foreach (int mark in initialMarks)
            {
                ValidateMark(mark);
                _marks.Add(mark);
            }
        }
    }

    public event MarksChangedHandler? MarksChanged;

    public event PropertyChangedEventHandler? PropertyChanged;

    public int Id { get; }

    public string Name { get; }

    public IReadOnlyList<int> Marks => _marks.AsReadOnly();

    public double AverageMark => _marks.Count > 0 ? _marks.Average() : 0.0;

    public string MarksText => _marks.Count > 0 ? string.Join(", ", _marks) : "немає";

    public string AverageMarkText => _marks.Count > 0
        ? AverageMark.ToString("0.00", CultureInfo.InvariantCulture)
        : "—";

    public bool AddMark(int mark)
    {
        ValidateMark(mark);

        double previousAverage = AverageMark;
        _marks.Add(mark);
        NotifyMarksUpdated();

        OnMarksChanged(new MarksChangedEventArgs(
            Id,
            Name,
            previousAverage,
            AverageMark,
            _marks.Count,
            $"додано оцінку {mark}",
            DateTime.Now));

        return true;
    }

    public bool UpdateMark(int index, int newMark)
    {
        if (index < 0 || index >= _marks.Count)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Індекс оцінки поза межами списку.");
        }

        ValidateMark(newMark);

        if (_marks[index] == newMark)
        {
            return false;
        }

        double previousAverage = AverageMark;
        int oldMark = _marks[index];
        _marks[index] = newMark;
        NotifyMarksUpdated();

        OnMarksChanged(new MarksChangedEventArgs(
            Id,
            Name,
            previousAverage,
            AverageMark,
            _marks.Count,
            $"змінено оцінку [{index}]: {oldMark} → {newMark}",
            DateTime.Now));

        return true;
    }

    public bool ReplaceMarks(IEnumerable<int> newMarks)
    {
        ArgumentNullException.ThrowIfNull(newMarks);

        var next = new List<int>();
        foreach (int mark in newMarks)
        {
            ValidateMark(mark);
            next.Add(mark);
        }

        if (_marks.SequenceEqual(next))
        {
            return false;
        }

        double previousAverage = AverageMark;
        _marks.Clear();
        _marks.AddRange(next);
        NotifyMarksUpdated();

        OnMarksChanged(new MarksChangedEventArgs(
            Id,
            Name,
            previousAverage,
            AverageMark,
            _marks.Count,
            "оновлено список оцінок",
            DateTime.Now));

        return true;
    }

    public bool ClearMarks()
    {
        if (_marks.Count == 0)
        {
            return false;
        }

        double previousAverage = AverageMark;
        _marks.Clear();
        NotifyMarksUpdated();

        OnMarksChanged(new MarksChangedEventArgs(
            Id,
            Name,
            previousAverage,
            0.0,
            0,
            "очищено всі оцінки",
            DateTime.Now));

        return true;
    }

    protected virtual void OnMarksChanged(MarksChangedEventArgs eventArgs) =>
        MarksChanged?.Invoke(this, eventArgs);

    private static void ValidateMark(int mark)
    {
        if (mark < MinMark || mark > MaxMark)
        {
            throw new ArgumentOutOfRangeException(
                nameof(mark),
                $"Оцінка має бути в межах від {MinMark} до {MaxMark}.");
        }
    }

    private void NotifyMarksUpdated()
    {
        OnPropertyChanged(nameof(Marks));
        OnPropertyChanged(nameof(AverageMark));
        OnPropertyChanged(nameof(MarksText));
        OnPropertyChanged(nameof(AverageMarkText));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
