using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows.Threading;
using LedDisplayApp.Commands;
using LedDisplayApp.Models;

namespace LedDisplayApp.ViewModels;

public sealed class PixelCellViewModel : INotifyPropertyChanged
{
    private bool _isOn;

    public PixelCellViewModel(int x, int y, bool isOn)
    {
        X = x;
        Y = y;
        _isOn = isOn;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public int X { get; }
    public int Y { get; }

    public bool IsOn
    {
        get => _isOn;
        set
        {
            if (_isOn != value)
            {
                _isOn = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsOn)));
            }
        }
    }
}

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly BitmapFont8x10 _font = new();
    private readonly DispatcherTimer _timer;
    private Glyph8x10 _editingGlyph;

    private string _displayText = "HELLO C#";
    private char _selectedChar = 'A';
    private string _hexText = string.Empty;
    private string _editorStatus = "Натисніть піксель або відредагуйте HEX.";
    private int _speedMs = 110;
    private bool _isRunning;
    private int _frameVersion;

    public MainViewModel()
    {
        Engine = new LedMarqueeEngine(_font);
        AvailableCharacters = _font.SupportedCharacters;
        EditorPixels = new ObservableCollection<PixelCellViewModel>();

        _editingGlyph = _font.GetGlyph(_selectedChar);
        InitializeEditorGrid();

        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(_speedMs)
        };
        _timer.Tick += (_, _) => StepFrame();

        StartCommand = new RelayCommand(_ => Start(), _ => !IsRunning);
        StopCommand = new RelayCommand(_ => Stop(), _ => IsRunning);
        StepCommand = new RelayCommand(_ => StepFrame());
        ResetScrollCommand = new RelayCommand(_ =>
        {
            Engine.ResetScroll();
            FrameVersion++;
        });
        ApplyTextCommand = new RelayCommand(_ =>
        {
            Engine.SetText(DisplayText);
            FrameVersion++;
        });
        TogglePixelCommand = new RelayCommand(param =>
        {
            if (param is PixelCellViewModel cell)
            {
                ToggleEditorPixel(cell);
            }
        });
        ApplyHexCommand = new RelayCommand(_ => ApplyHexToGlyph());
        ClearGlyphCommand = new RelayCommand(_ => ClearGlyph());
        InvertGlyphCommand = new RelayCommand(_ => InvertGlyph());
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public LedMarqueeEngine Engine { get; }
    public IReadOnlyList<char> AvailableCharacters { get; }
    public ObservableCollection<PixelCellViewModel> EditorPixels { get; }

    public ICommand StartCommand { get; }
    public ICommand StopCommand { get; }
    public ICommand StepCommand { get; }
    public ICommand ResetScrollCommand { get; }
    public ICommand ApplyTextCommand { get; }
    public ICommand TogglePixelCommand { get; }
    public ICommand ApplyHexCommand { get; }
    public ICommand ClearGlyphCommand { get; }
    public ICommand InvertGlyphCommand { get; }

    public string DisplayText
    {
        get => _displayText;
        set
        {
            if (_displayText != value)
            {
                _displayText = value;
                OnPropertyChanged();
                Engine.SetText(_displayText);
                FrameVersion++;
            }
        }
    }

    public char SelectedChar
    {
        get => _selectedChar;
        set
        {
            if (_selectedChar != value)
            {
                _selectedChar = value;
                OnPropertyChanged();
                LoadGlyphForSelectedChar();
            }
        }
    }

    public string HexText
    {
        get => _hexText;
        set
        {
            if (_hexText != value)
            {
                _hexText = value;
                OnPropertyChanged();
            }
        }
    }

    public string EditorStatus
    {
        get => _editorStatus;
        private set
        {
            if (_editorStatus != value)
            {
                _editorStatus = value;
                OnPropertyChanged();
            }
        }
    }

    public int SpeedMs
    {
        get => _speedMs;
        set
        {
            int clamped = Math.Clamp(value, 30, 350);
            if (_speedMs != clamped)
            {
                _speedMs = clamped;
                _timer.Interval = TimeSpan.FromMilliseconds(_speedMs);
                OnPropertyChanged();
            }
        }
    }

    public bool IsRunning
    {
        get => _isRunning;
        private set
        {
            if (_isRunning != value)
            {
                _isRunning = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }
    }

    public int FrameVersion
    {
        get => _frameVersion;
        private set
        {
            if (_frameVersion != value)
            {
                _frameVersion = value;
                OnPropertyChanged();
            }
        }
    }

    private void InitializeEditorGrid()
    {
        EditorPixels.Clear();
        for (int y = 0; y < Glyph8x10.Height; y++)
        {
            for (int x = 0; x < Glyph8x10.Width; x++)
            {
                EditorPixels.Add(new PixelCellViewModel(x, y, _editingGlyph.GetPixel(x, y)));
            }
        }

        HexText = _editingGlyph.ToHexString();
    }

    private void LoadGlyphForSelectedChar()
    {
        _editingGlyph = _font.GetGlyph(SelectedChar);
        SyncGridFromGlyph();
        EditorStatus = $"Завантажено символ '{SelectedChar}'.";
    }

    private void ToggleEditorPixel(PixelCellViewModel cell)
    {
        _editingGlyph.TogglePixel(cell.X, cell.Y);
        cell.IsOn = _editingGlyph.GetPixel(cell.X, cell.Y);
        CommitEditedGlyph($"Змінено піксель ({cell.X}, {cell.Y}) для '{SelectedChar}'.");
    }

    private void ApplyHexToGlyph()
    {
        if (!Glyph8x10.TryParseHex(HexText, out Glyph8x10? parsed, out string error) || parsed == null)
        {
            EditorStatus = error;
            return;
        }

        _editingGlyph = parsed;
        SyncGridFromGlyph();
        CommitEditedGlyph($"HEX успішно застосовано до '{SelectedChar}'.");
    }

    private void ClearGlyph()
    {
        _editingGlyph.Clear();
        SyncGridFromGlyph();
        CommitEditedGlyph($"Матрицю символу '{SelectedChar}' очищено.");
    }

    private void InvertGlyph()
    {
        _editingGlyph.Invert();
        SyncGridFromGlyph();
        CommitEditedGlyph($"Біти символу '{SelectedChar}' інвертовано (~).");
    }

    private void SyncGridFromGlyph()
    {
        foreach (PixelCellViewModel cell in EditorPixels)
        {
            cell.IsOn = _editingGlyph.GetPixel(cell.X, cell.Y);
        }

        HexText = _editingGlyph.ToHexString();
    }

    private void CommitEditedGlyph(string statusMessage)
    {
        HexText = _editingGlyph.ToHexString();
        _font.SetGlyph(SelectedChar, _editingGlyph);
        Engine.RefreshFontGlyphs();
        FrameVersion++;
        EditorStatus = statusMessage;
    }

    private void Start()
    {
        _timer.Start();
        IsRunning = true;
    }

    private void Stop()
    {
        _timer.Stop();
        IsRunning = false;
    }

    private void StepFrame()
    {
        Engine.StepLeft();
        FrameVersion++;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
