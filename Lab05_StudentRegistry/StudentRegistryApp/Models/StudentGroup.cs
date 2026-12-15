namespace StudentRegistryApp.Models;

public delegate int StudentComparison(Student first, Student second);
public delegate bool StudentFilter(Student student);

public sealed class StudentGroup
{
    private readonly Dictionary<string, StudentComparison> _sorters;

    public StudentGroup(string name = "КН-21")
    {
        Name = string.IsNullOrWhiteSpace(name) ? "КН-21" : name.Trim();
        Repository = new Repository<Student>(s => s.Id);

        _sorters = new Dictionary<string, StudentComparison>(StringComparer.OrdinalIgnoreCase)
        {
            ["name"] = CompareByName,
            ["age"] = (a, b) =>
            {
                int cmp = a.Age.CompareTo(b.Age);
                return cmp != 0 ? cmp : CompareByName(a, b);
            },
            ["mass"] = (a, b) =>
            {
                int cmp = a.Mass.CompareTo(b.Mass);
                return cmp != 0 ? cmp : CompareByName(a, b);
            },
            ["mark"] = (a, b) =>
            {
                int cmp = b.AverageMark.CompareTo(a.AverageMark);
                return cmp != 0 ? cmp : CompareByName(a, b);
            }
        };
    }

    public string Name { get; set; }

    public Repository<Student> Repository { get; }

    public IReadOnlyCollection<string> SortKeys => _sorters.Keys;

    public void Add(Student student) => Repository.Add(student);

    public bool Update(Student student) => Repository.Update(student);

    public bool Remove(int studentId) => Repository.Remove(studentId);

    public IReadOnlyList<Student> GetAll() => Repository.GetAll();

    public StudentComparison GetComparison(string sortKey)
    {
        if (string.IsNullOrWhiteSpace(sortKey) ||
            !_sorters.TryGetValue(sortKey.Trim(), out StudentComparison? comparison))
        {
            throw new ArgumentException($"Невідома команда сортування: '{sortKey}'. Доступні: name, age, mass, mark.");
        }

        return comparison;
    }

    public IReadOnlyList<Student> Sort(string sortKey, bool descending = false)
    {
        StudentComparison comparison = GetComparison(sortKey);
        var copy = new List<Student>(Repository.GetAll());

        copy.Sort((a, b) =>
        {
            int result = comparison(a, b);
            return descending ? -result : result;
        });

        return copy;
    }

    public IReadOnlyList<Student> FindByName(string? query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Repository.GetAll();
        }

        string needle = query.Trim();
        return Repository.GetAll()
            .Where(s => s.Name.Contains(needle, StringComparison.CurrentCultureIgnoreCase))
            .OrderBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();
    }

    public IReadOnlyList<Student> Filter(StudentFilter filter)
    {
        ArgumentNullException.ThrowIfNull(filter);
        return Repository.GetAll().Where(s => filter(s)).ToList();
    }

    public IReadOnlyList<Student> FilterByMinAverage(double minAverage) =>
        Repository.GetAll()
            .Where(s => s.AverageMark >= minAverage)
            .OrderByDescending(s => s.AverageMark)
            .ThenBy(s => s.Name, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

    public string BuildAgeGroupSummary()
    {
        IReadOnlyList<Student> all = Repository.GetAll();
        if (all.Count == 0)
        {
            return "Група порожня.";
        }

        double overallAvg = all.Select(s => s.AverageMark).Average();
        IEnumerable<string> ageGroups = all
            .GroupBy(s => s.Age)
            .OrderBy(g => g.Key)
            .Select(g => $"{g.Key} р.: {g.Count()}");

        return $"Усього: {all.Count} | Сер. бал групи: {overallAvg:0.00} | За віком: {string.Join(", ", ageGroups)}";
    }

    private static int CompareByName(Student a, Student b)
    {
        int cmp = string.Compare(a.Name, b.Name, StringComparison.CurrentCultureIgnoreCase);
        return cmp != 0 ? cmp : a.Id.CompareTo(b.Id);
    }
}
