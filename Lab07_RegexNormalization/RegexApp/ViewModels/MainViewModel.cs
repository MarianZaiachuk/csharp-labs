using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using RegexApp.Commands;
using RegexApp.Models;

namespace RegexApp.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private const string DefaultSampleText =
        "Contract signed 12-Jan\r\n" +
        "Deadline: January 5\r\n" +
        "Meeting moved to 05.Feb\r\n" +
        "Invoice dated 15-@eptember and @eptember 5\r\n" +
        "Budget review: 0ctober 12\r\n" +
        "Invalid leap/month day: 31-Feb\r\n" +
        "Audit on May, 9 and report 16_July\r\n" +
        "Glued typo token: Julyfiyfuy16\r\n" +
        "Zero day test: 0-May\r\n" +
        "Unknown month: 14-Abcd\r\n" +
        "Plain note without any calendar date";

    private readonly TextDateNormalizer _normalizer = new();
    private string _inputText = DefaultSampleText;
    private string _normalizedText = string.Empty;
    private string _summaryText = string.Empty;

    public MainViewModel()
    {
        Records = new ObservableCollection<NormalizedRecord>();
        NormalizeCommand = new RelayCommand(_ => Normalize());
        LoadSampleCommand = new RelayCommand(_ => LoadSample());
        ClearCommand = new RelayCommand(_ => Clear());

        Normalize();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<NormalizedRecord> Records { get; }

    public ICommand NormalizeCommand { get; }
    public ICommand LoadSampleCommand { get; }
    public ICommand ClearCommand { get; }

    public string InputText
    {
        get => _inputText;
        set
        {
            if (_inputText != value)
            {
                _inputText = value;
                OnPropertyChanged();
            }
        }
    }

    public string NormalizedText
    {
        get => _normalizedText;
        private set
        {
            if (_normalizedText != value)
            {
                _normalizedText = value;
                OnPropertyChanged();
            }
        }
    }

    public string SummaryText
    {
        get => _summaryText;
        private set
        {
            if (_summaryText != value)
            {
                _summaryText = value;
                OnPropertyChanged();
            }
        }
    }

    private void Normalize()
    {
        Records.Clear();
        IReadOnlyList<NormalizedRecord> processed = _normalizer.ProcessText(InputText);

        int normalizedCount = 0;
        foreach (NormalizedRecord record in processed)
        {
            Records.Add(record);
            if (record.IsNormalized)
            {
                normalizedCount++;
            }
        }

        NormalizedText = string.Join(Environment.NewLine, processed.Select(r => r.NormalizedLine));
        SummaryText = $"Усього рядків: {processed.Count} | Нормалізовано: {normalizedCount} | Без змін / помилки: {processed.Count - normalizedCount}";
    }

    private void LoadSample()
    {
        InputText = DefaultSampleText;
        Normalize();
    }

    private void Clear()
    {
        InputText = string.Empty;
        Records.Clear();
        NormalizedText = string.Empty;
        SummaryText = "Усього рядків: 0 | Нормалізовано: 0 | Без змін / помилки: 0";
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
