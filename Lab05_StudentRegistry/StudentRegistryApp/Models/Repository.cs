namespace StudentRegistryApp.Models;

public class Repository<T> where T : class
{
    private readonly Func<T, int> _idSelector;
    private readonly List<T> _items = [];
    private readonly Dictionary<int, T> _byId = [];

    public Repository(Func<T, int> idSelector)
    {
        _idSelector = idSelector ?? throw new ArgumentNullException(nameof(idSelector));
    }

    public int Count => _items.Count;

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);

        int id = _idSelector(item);
        if (_byId.ContainsKey(id))
        {
            throw new InvalidOperationException($"Запис з Id = {id} вже існує в репозиторії.");
        }

        _items.Add(item);
        _byId[id] = item;
    }

    public bool Update(T item)
    {
        ArgumentNullException.ThrowIfNull(item);

        int id = _idSelector(item);
        if (!_byId.ContainsKey(id))
        {
            return false;
        }

        int index = _items.FindIndex(existing => _idSelector(existing) == id);
        if (index < 0)
        {
            return false;
        }

        _items[index] = item;
        _byId[id] = item;
        return true;
    }

    public bool Remove(int id)
    {
        if (!_byId.Remove(id))
        {
            return false;
        }

        int index = _items.FindIndex(existing => _idSelector(existing) == id);
        if (index >= 0)
        {
            _items.RemoveAt(index);
        }

        return true;
    }

    public T? GetById(int id) => _byId.GetValueOrDefault(id);

    public IReadOnlyList<T> Find(Predicate<T> match)
    {
        ArgumentNullException.ThrowIfNull(match);
        return _items.FindAll(match);
    }

    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();

    public void Clear()
    {
        _items.Clear();
        _byId.Clear();
    }
}
