using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using NotificationsApp.Commands;
using NotificationsApp.Models;

namespace NotificationsApp.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly Logger _logger = new();
    private readonly DeanOfficeNotifier _deanNotifier = new();

    private Student _selectedStudent;
    private string _newMarkText = "2";
    private string _replaceMarksText = string.Empty;
    private string _inputError = string.Empty;
    private string _statusText = "Оберіть студента та змініть оцінки, щоб перевірити підписників.";
    private bool _isLoggerSubscribed = true;
    private bool _isDeanOfficeSubscribed = true;

    public MainViewModel()
    {
        Students =
        [
            new Student(1, "Коваленко Олена", [4, 5, 4]),
            new Student(2, "Мельник Андрій", [3, 3, 4]),
            new Student(3, "Бондар Максим", [3, 2, 4]),
            new Student(4, "Савченко Ірина")
        ];

        foreach (Student student in Students)
        {
            _logger.Subscribe(student);
            _deanNotifier.Subscribe(student);
        }

        _selectedStudent = Students[1];
        _replaceMarksText = _selectedStudent.MarksText == "немає" ? string.Empty : _selectedStudent.MarksText;

        AddMarkCommand = new RelayCommand(ExecuteAddMark);
        ReplaceMarksCommand = new RelayCommand(ExecuteReplaceMarks);
        ClearMarksCommand = new RelayCommand(ExecuteClearMarks);
        ClearLogsCommand = new RelayCommand(ExecuteClearLogs);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Student> Students { get; }

    public ObservableCollection<LogEntry> LogEntries => _logger.Entries;

    public ObservableCollection<LogEntry> DeanWarnings => _deanNotifier.Warnings;

    public Student SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            if (SetField(ref _selectedStudent, value))
            {
                _replaceMarksText = value.Marks.Count > 0 ? value.MarksText : string.Empty;
                OnPropertyChanged(nameof(ReplaceMarksText));
                InputError = string.Empty;
            }
        }
    }

    public string NewMarkText
    {
        get => _newMarkText;
        set => SetField(ref _newMarkText, value);
    }

    public string ReplaceMarksText
    {
        get => _replaceMarksText;
        set => SetField(ref _replaceMarksText, value);
    }

    public string InputError
    {
        get => _inputError;
        private set => SetField(ref _inputError, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetField(ref _statusText, value);
    }

    public bool IsLoggerSubscribed
    {
        get => _isLoggerSubscribed;
        set
        {
            if (SetField(ref _isLoggerSubscribed, value))
            {
                ToggleSubscription(
                    value,
                    _logger.Subscribe,
                    _logger.Unsubscribe,
                    "Logger");
            }
        }
    }

    public bool IsDeanOfficeSubscribed
    {
        get => _isDeanOfficeSubscribed;
        set
        {
            if (SetField(ref _isDeanOfficeSubscribed, value))
            {
                ToggleSubscription(
                    value,
                    _deanNotifier.Subscribe,
                    _deanNotifier.Unsubscribe,
                    "DeanOfficeNotifier");
            }
        }
    }

    public ICommand AddMarkCommand { get; }
    public ICommand ReplaceMarksCommand { get; }
    public ICommand ClearMarksCommand { get; }
    public ICommand ClearLogsCommand { get; }

    private void ExecuteAddMark()
    {
        if (!int.TryParse(NewMarkText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int mark) ||
            mark < Student.MinMark ||
            mark > Student.MaxMark)
        {
            InputError = $"Оцінка має бути цілим числом від {Student.MinMark} до {Student.MaxMark}.";
            return;
        }

        SelectedStudent.AddMark(mark);
        ReplaceMarksText = SelectedStudent.MarksText;
        InputError = string.Empty;
        StatusText = $"Студенту {SelectedStudent.Name} додано оцінку {mark} — подію MarksChanged надіслано.";
    }

    private void ExecuteReplaceMarks()
    {
        string[] tokens = ReplaceMarksText.Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries);
        var nextMarks = new List<int>(tokens.Length);

        foreach (string token in tokens)
        {
            if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int mark) ||
                mark < Student.MinMark ||
                mark > Student.MaxMark)
            {
                InputError = $"У списку оцінок допустимі лише цілі числа {Student.MinMark}–{Student.MaxMark}.";
                return;
            }

            nextMarks.Add(mark);
        }

        bool changed = SelectedStudent.ReplaceMarks(nextMarks);
        InputError = string.Empty;
        StatusText = changed
            ? $"Список оцінок для {SelectedStudent.Name} оновлено — подію MarksChanged надіслано."
            : "Список оцінок не змінився — подію MarksChanged не згенеровано.";
    }

    private void ExecuteClearMarks()
    {
        bool cleared = SelectedStudent.ClearMarks();
        ReplaceMarksText = string.Empty;
        InputError = string.Empty;
        StatusText = cleared
            ? $"Оцінки для {SelectedStudent.Name} очищено — подію MarksChanged надіслано."
            : $"У студента {SelectedStudent.Name} вже немає оцінок — подію не згенеровано.";
    }

    private void ExecuteClearLogs()
    {
        LogEntries.Clear();
        DeanWarnings.Clear();
        StatusText = "Журнал подій та попередження деканату очищено.";
    }

    private void ToggleSubscription(
        bool subscribe,
        Action<Student> subscribeAction,
        Action<Student> unsubscribeAction,
        string subscriberName)
    {
        foreach (Student student in Students)
        {
            if (subscribe)
            {
                subscribeAction(student);
            }
            else
            {
                unsubscribeAction(student);
            }
        }

        StatusText = subscribe
            ? $"Підписника {subscriberName} підключено до всіх студентів."
            : $"Підписника {subscriberName} відписано — нові події він не отримуватиме.";
    }

    private bool SetField<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
