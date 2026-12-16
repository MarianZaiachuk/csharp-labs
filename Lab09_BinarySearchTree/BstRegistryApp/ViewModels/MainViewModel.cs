using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using BstRegistryApp.Commands;
using BstRegistryApp.Models;

namespace BstRegistryApp.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly BinarySearchTree _tree = new();
    private string _singleValueText = string.Empty;
    private string _batchInputText = "50, 30, 70, 20, 40, 60, 80";
    private string _statusMessage = "Готово. Завантажено демонстраційне дерево або введіть значення.";
    private int _count;
    private int _height;
    private string _minText = "немає даних";
    private string _maxText = "немає даних";
    private TreeDiagramLayout _diagramLayout = TreeLayoutBuilder.Build(null);

    public MainViewModel()
    {
        PreorderItems = new ObservableCollection<int>();
        InorderItems = new ObservableCollection<int>();
        PostorderItems = new ObservableCollection<int>();

        AddSingleCommand = new RelayCommand(_ => AddSingle());
        AddBatchCommand = new RelayCommand(_ => AddBatch());
        SearchCommand = new RelayCommand(_ => SearchSingle());
        DeleteCommand = new RelayCommand(_ => DeleteSingle());
        LoadDemoCommand = new RelayCommand(_ => LoadDemo());
        ClearCommand = new RelayCommand(_ => ClearTree());

        LoadDemo();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<int> PreorderItems { get; }
    public ObservableCollection<int> InorderItems { get; }
    public ObservableCollection<int> PostorderItems { get; }

    public ICommand AddSingleCommand { get; }
    public ICommand AddBatchCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand LoadDemoCommand { get; }
    public ICommand ClearCommand { get; }

    public string SingleValueText
    {
        get => _singleValueText;
        set
        {
            if (_singleValueText != value)
            {
                _singleValueText = value;
                OnPropertyChanged();
            }
        }
    }

    public string BatchInputText
    {
        get => _batchInputText;
        set
        {
            if (_batchInputText != value)
            {
                _batchInputText = value;
                OnPropertyChanged();
            }
        }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set
        {
            if (_statusMessage != value)
            {
                _statusMessage = value;
                OnPropertyChanged();
            }
        }
    }

    public int Count
    {
        get => _count;
        private set
        {
            if (_count != value)
            {
                _count = value;
                OnPropertyChanged();
            }
        }
    }

    public int Height
    {
        get => _height;
        private set
        {
            if (_height != value)
            {
                _height = value;
                OnPropertyChanged();
            }
        }
    }

    public string MinText
    {
        get => _minText;
        private set
        {
            if (_minText != value)
            {
                _minText = value;
                OnPropertyChanged();
            }
        }
    }

    public string MaxText
    {
        get => _maxText;
        private set
        {
            if (_maxText != value)
            {
                _maxText = value;
                OnPropertyChanged();
            }
        }
    }

    public TreeDiagramLayout DiagramLayout
    {
        get => _diagramLayout;
        private set
        {
            _diagramLayout = value;
            OnPropertyChanged();
        }
    }

    private void AddSingle()
    {
        if (!TryParseInventoryId(SingleValueText, out int value, out string error))
        {
            StatusMessage = error;
            return;
        }

        if (_tree.Add(value))
        {
            SingleValueText = string.Empty;
            RefreshView(new HashSet<int> { value });
            StatusMessage = $"Додано інвентарний номер {value}.";
        }
        else
        {
            StatusMessage = $"Дублікат {value} не додано: інвентарні номери мають бути унікальними.";
        }
    }

    private void AddBatch()
    {
        if (string.IsNullOrWhiteSpace(BatchInputText))
        {
            StatusMessage = "Введіть список інвентарних номерів через кому або пробіл.";
            return;
        }

        string[] tokens = BatchInputText.Split(
            new[] { ',', ';', ' ', '\t', '\r', '\n' },
            StringSplitOptions.RemoveEmptyEntries);

        var parsed = new List<int>(tokens.Length);
        foreach (string token in tokens)
        {
            if (!TryParseInventoryId(token, out int id, out string error))
            {
                StatusMessage = $"Помилка у списку (\"{token}\"): {error}";
                return;
            }

            parsed.Add(id);
        }

        int added = 0;
        int duplicates = 0;
        foreach (int id in parsed)
        {
            if (_tree.Add(id))
            {
                added++;
            }
            else
            {
                duplicates++;
            }
        }

        RefreshView();
        StatusMessage = $"Додано елементів: {added}, пропущено дублікатів: {duplicates}.";
    }

    private void SearchSingle()
    {
        if (!TryParseInventoryId(SingleValueText, out int value, out string error))
        {
            StatusMessage = error;
            return;
        }

        bool found = _tree.Contains(value, out IReadOnlyList<int> path);
        RefreshView(new HashSet<int>(path));

        if (path.Count == 0)
        {
            StatusMessage = "Дерево порожнє — пошук неможливий.";
            return;
        }

        string pathText = string.Join(" -> ", path);
        StatusMessage = found
            ? $"Знайдено {value}. Шлях пошуку: {pathText}"
            : $"Номер {value} не знайдено. Перевірені вузли: {pathText}";
    }

    private void DeleteSingle()
    {
        if (!TryParseInventoryId(SingleValueText, out int value, out string error))
        {
            StatusMessage = error;
            return;
        }

        if (_tree.Delete(value))
        {
            SingleValueText = string.Empty;
            RefreshView();
            StatusMessage = $"Вузол {value} видалено з дерева.";
        }
        else
        {
            StatusMessage = $"Вузол {value} відсутній у дереві.";
        }
    }

    private void LoadDemo()
    {
        _tree.Clear();
        int[] demo = { 50, 30, 70, 20, 40, 60, 80 };
        foreach (int id in demo)
        {
            _tree.Add(id);
        }

        RefreshView();
        StatusMessage = "Завантажено демонстраційний набір: 50, 30, 70, 20, 40, 60, 80.";
    }

    private void ClearTree()
    {
        _tree.Clear();
        RefreshView();
        StatusMessage = "Дерево очищено.";
    }

    private void RefreshView(IReadOnlySet<int>? highlighted = null)
    {
        Count = _tree.Count;
        Height = _tree.Height();
        MinText = _tree.TryGetMin(out int min) ? min.ToString(CultureInfo.InvariantCulture) : "немає даних";
        MaxText = _tree.TryGetMax(out int max) ? max.ToString(CultureInfo.InvariantCulture) : "немає даних";

        ReplaceItems(PreorderItems, _tree.Preorder());
        ReplaceItems(InorderItems, _tree.Inorder());
        ReplaceItems(PostorderItems, _tree.Postorder());

        DiagramLayout = TreeLayoutBuilder.Build(_tree.Root, highlighted);
    }

    private static void ReplaceItems(ObservableCollection<int> target, IReadOnlyList<int> source)
    {
        target.Clear();
        foreach (int item in source)
        {
            target.Add(item);
        }
    }

    private static bool TryParseInventoryId(string? text, out int id, out string error)
    {
        if (!int.TryParse(text?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out id))
        {
            error = "Введіть коректне ціле число.";
            return false;
        }

        if (!BinarySearchTree.IsValidInventoryId(id))
        {
            error = $"Інвентарний номер має бути від {BinarySearchTree.MinAllowedId} до {BinarySearchTree.MaxAllowedId}.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
