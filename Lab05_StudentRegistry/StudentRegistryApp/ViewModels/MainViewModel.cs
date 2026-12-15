using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Data;
using System.Windows.Input;
using StudentRegistryApp.Commands;
using StudentRegistryApp.Models;

namespace StudentRegistryApp.ViewModels;

public sealed class MainViewModel : INotifyPropertyChanged
{
    private readonly StudentGroup _group = new("КН-21");

    private Student? _selectedStudent;
    private string _idText = "6";
    private string _nameText = string.Empty;
    private string _ageText = "19";
    private string _massText = "68.5";
    private string _marksText = "5, 4, 5";
    private string _formError = string.Empty;

    private string _searchText = string.Empty;
    private string _minAverageText = string.Empty;
    private string _filterError = string.Empty;
    private string _sortCommandText = "mark";
    private string _filePathText = Path.Combine(AppContext.BaseDirectory, "students.json");
    private string _groupStatsText = string.Empty;
    private string _statusText = string.Empty;

    public MainViewModel()
    {
        Students = [];
        StudentsView = CollectionViewSource.GetDefaultView(Students);
        StudentsView.Filter = FilterStudent;

        AddCommand = new RelayCommand(ExecuteAdd);
        UpdateCommand = new RelayCommand(ExecuteUpdate);
        RemoveCommand = new RelayCommand(ExecuteRemove);
        SortCommand = new RelayCommand(ExecuteSort);
        ClearFiltersCommand = new RelayCommand(ExecuteClearFilters);
        SaveJsonCommand = new RelayCommand(ExecuteSaveJson);
        LoadJsonCommand = new RelayCommand(ExecuteLoadJson);
        LoadSampleCommand = new RelayCommand(ExecuteLoadSample);

        LoadSampleData();
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public ObservableCollection<Student> Students { get; }

    public ICollectionView StudentsView { get; }

    public string GroupName
    {
        get => _group.Name;
        set
        {
            if (!string.Equals(_group.Name, value, StringComparison.Ordinal))
            {
                _group.Name = value;
                OnPropertyChanged();
            }
        }
    }

    public Student? SelectedStudent
    {
        get => _selectedStudent;
        set
        {
            if (SetField(ref _selectedStudent, value) && value is not null)
            {
                IdText = value.Id.ToString(CultureInfo.InvariantCulture);
                NameText = value.Name;
                AgeText = value.Age.ToString(CultureInfo.InvariantCulture);
                MassText = value.Mass.ToString("0.0", CultureInfo.InvariantCulture);
                MarksText = value.MarksText;
                FormError = string.Empty;
            }
        }
    }

    public string IdText
    {
        get => _idText;
        set => SetField(ref _idText, value);
    }

    public string NameText
    {
        get => _nameText;
        set => SetField(ref _nameText, value);
    }

    public string AgeText
    {
        get => _ageText;
        set => SetField(ref _ageText, value);
    }

    public string MassText
    {
        get => _massText;
        set => SetField(ref _massText, value);
    }

    public string MarksText
    {
        get => _marksText;
        set => SetField(ref _marksText, value);
    }

    public string FormError
    {
        get => _formError;
        private set => SetField(ref _formError, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetField(ref _searchText, value))
            {
                StudentsView.Refresh();
            }
        }
    }

    public string MinAverageText
    {
        get => _minAverageText;
        set
        {
            if (SetField(ref _minAverageText, value))
            {
                ValidateFilter();
                StudentsView.Refresh();
            }
        }
    }

    public string FilterError
    {
        get => _filterError;
        private set => SetField(ref _filterError, value);
    }

    public string SortCommandText
    {
        get => _sortCommandText;
        set => SetField(ref _sortCommandText, value);
    }

    public string FilePathText
    {
        get => _filePathText;
        set => SetField(ref _filePathText, value);
    }

    public string GroupStatsText
    {
        get => _groupStatsText;
        private set => SetField(ref _groupStatsText, value);
    }

    public string StatusText
    {
        get => _statusText;
        private set => SetField(ref _statusText, value);
    }

    public ICommand AddCommand { get; }
    public ICommand UpdateCommand { get; }
    public ICommand RemoveCommand { get; }
    public ICommand SortCommand { get; }
    public ICommand ClearFiltersCommand { get; }
    public ICommand SaveJsonCommand { get; }
    public ICommand LoadJsonCommand { get; }
    public ICommand LoadSampleCommand { get; }

    private void ExecuteAdd()
    {
        if (!TryBuildStudentFromForm(out Student? student, out string error) || student is null)
        {
            FormError = error;
            return;
        }

        try
        {
            _group.Add(student);
            Students.Add(student);
            FormError = string.Empty;
            RefreshSummary($"Додано студента: {student.Name} (Id = {student.Id}).");
        }
        catch (InvalidOperationException ex)
        {
            FormError = ex.Message;
        }
    }

    private void ExecuteUpdate()
    {
        if (!TryBuildStudentFromForm(out Student? student, out string error) || student is null)
        {
            FormError = error;
            return;
        }

        if (!_group.Update(student))
        {
            FormError = $"Студента з Id = {student.Id} не знайдено для оновлення.";
            return;
        }

        for (int i = 0; i < Students.Count; i++)
        {
            if (Students[i].Id == student.Id)
            {
                Students[i] = student;
                SelectedStudent = student;
                break;
            }
        }

        FormError = string.Empty;
        RefreshSummary($"Оновлено дані студента: {student.Name} (Id = {student.Id}).");
    }

    private void ExecuteRemove()
    {
        int idToRemove;
        if (SelectedStudent is not null)
        {
            idToRemove = SelectedStudent.Id;
        }
        else if (!int.TryParse(IdText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out idToRemove) || idToRemove <= 0)
        {
            FormError = "Оберіть студента в таблиці або вкажіть коректний Id для видалення.";
            return;
        }

        if (!_group.Remove(idToRemove))
        {
            FormError = $"Студента з Id = {idToRemove} не знайдено.";
            return;
        }

        for (int i = 0; i < Students.Count; i++)
        {
            if (Students[i].Id == idToRemove)
            {
                Students.RemoveAt(i);
                break;
            }
        }

        SelectedStudent = null;
        FormError = string.Empty;
        RefreshSummary($"Вилучено студента з Id = {idToRemove}.");
    }

    private void ExecuteSort(object? parameter)
    {
        string key = (parameter as string) ?? SortCommandText;
        try
        {
            StudentComparison comparison = _group.GetComparison(key);
            if (StudentsView is ListCollectionView listView)
            {
                listView.CustomSort = Comparer<Student>.Create((a, b) => comparison(a, b));
            }

            SortCommandText = key.Trim().ToLowerInvariant();
            StatusText = $"Відсортовано за командою '{SortCommandText}'.";
        }
        catch (ArgumentException ex)
        {
            StatusText = ex.Message;
        }
    }

    private void ExecuteClearFilters()
    {
        SearchText = string.Empty;
        MinAverageText = string.Empty;
        FilterError = string.Empty;
        if (StudentsView is ListCollectionView listView)
        {
            listView.CustomSort = null;
        }

        StudentsView.Refresh();
        StatusText = "Фільтри та сортування скинуто.";
    }

    private void ExecuteSaveJson()
    {
        try
        {
            StudentJsonStorage.Save(FilePathText.Trim(), GroupName, _group.GetAll());
            StatusText = $"Збережено {_group.GetAll().Count} записів у файл: {FilePathText.Trim()}";
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException)
        {
            StatusText = $"Помилка збереження JSON: {ex.Message}";
        }
    }

    private void ExecuteLoadJson()
    {
        try
        {
            (string groupName, List<Student> loaded) = StudentJsonStorage.Load(FilePathText.Trim());
            GroupName = groupName;
            ReplaceAllStudents(loaded);
            StatusText = $"Завантажено {loaded.Count} записів із файлу: {FilePathText.Trim()}";
        }
        catch (Exception ex) when (
            ex is FileNotFoundException
            or IOException
            or UnauthorizedAccessException
            or JsonException
            or InvalidDataException
            or ArgumentException)
        {
            StatusText = $"Помилка читання JSON: {ex.Message}";
        }
    }

    private void ExecuteLoadSample() => LoadSampleData();

    private void LoadSampleData()
    {
        GroupName = "КН-21";
        var sample = new List<Student>
        {
            new() { Id = 1, Name = "Коваленко Олена", Age = 19, Mass = 56.4, Marks = [5, 5, 4, 5] },
            new() { Id = 2, Name = "Мельник Андрій", Age = 20, Mass = 74.0, Marks = [4, 4, 5, 4] },
            new() { Id = 3, Name = "Савченко Ірина", Age = 19, Mass = 53.2, Marks = [5, 5, 5, 5] },
            new() { Id = 4, Name = "Бондар Максим", Age = 21, Mass = 81.5, Marks = [3, 4, 4, 3] },
            new() { Id = 5, Name = "Ткачук Назар", Age = 20, Mass = 70.8, Marks = [4, 5, 4, 4] }
        };

        ReplaceAllStudents(sample);
        FormError = string.Empty;
        StatusText = "Завантажено демонстраційний список групи.";
    }

    private void ReplaceAllStudents(IEnumerable<Student> items)
    {
        _group.Repository.Clear();
        Students.Clear();

        foreach (Student s in items)
        {
            _group.Add(s);
            Students.Add(s);
        }

        RefreshSummary(StatusText);
    }

    private void RefreshSummary(string status)
    {
        GroupStatsText = _group.BuildAgeGroupSummary();
        StudentsView.Refresh();
        StatusText = status;
    }

    private bool FilterStudent(object obj)
    {
        if (obj is not Student student)
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(SearchText) &&
            !student.Name.Contains(SearchText.Trim(), StringComparison.CurrentCultureIgnoreCase))
        {
            return false;
        }

        if (!string.IsNullOrWhiteSpace(MinAverageText) &&
            TryParseDouble(MinAverageText, out double minAvg))
        {
            return student.AverageMark >= minAvg;
        }

        return true;
    }

    private void ValidateFilter()
    {
        if (string.IsNullOrWhiteSpace(MinAverageText))
        {
            FilterError = string.Empty;
            return;
        }

        FilterError = TryParseDouble(MinAverageText, out double value) && value >= 0 && value <= 100
            ? string.Empty
            : "Мін. бал має бути числом (0–100).";
    }

    private bool TryBuildStudentFromForm(out Student? student, out string error)
    {
        student = null;

        if (!int.TryParse(IdText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) || id <= 0)
        {
            error = "Id має бути додатним цілим числом.";
            return false;
        }

        string name = NameText.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            error = "Вкажіть ім'я та прізвище студента.";
            return false;
        }

        if (!int.TryParse(AgeText.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int age) || age < 15 || age > 100)
        {
            error = "Вік має бути цілим числом від 15 до 100.";
            return false;
        }

        if (!TryParseDouble(MassText, out double mass) || mass < 30 || mass > 250)
        {
            error = "Маса має бути числом від 30 до 250 кг.";
            return false;
        }

        var marks = new List<int>();
        string[] rawMarks = MarksText.Split([',', ';', ' '], StringSplitOptions.RemoveEmptyEntries);
        if (rawMarks.Length == 0)
        {
            error = "Введіть хоча б одну оцінку через кому.";
            return false;
        }

        foreach (string token in rawMarks)
        {
            if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out int mark) || mark < 0 || mark > 100)
            {
                error = "Кожна оцінка має бути цілим числом від 0 до 100.";
                return false;
            }

            marks.Add(mark);
        }

        student = new Student
        {
            Id = id,
            Name = name,
            Age = age,
            Mass = Math.Round(mass, 1),
            Marks = marks
        };
        error = string.Empty;
        return true;
    }

    private static bool TryParseDouble(string? text, out double result)
    {
        result = 0.0;
        if (string.IsNullOrWhiteSpace(text))
        {
            return false;
        }

        string normalized = text.Trim().Replace(',', '.');
        return double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out result)
               && double.IsFinite(result);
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
