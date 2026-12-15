# Лабораторна робота №5. Колекції, узагальнення, делегати, lambda та LINQ

## Мета роботи
Створити WPF-застосунок для обліку студентів групи на основі узагальненого репозиторію `Repository<T>`, власних делегатів `StudentComparison` і `StudentFilter`, лямбда-виразів, LINQ, `ObservableCollection<T>`, `ICollectionView` та серіалізації в JSON через `System.Text.Json`.

## Архітектура та використані засоби C#
- `StudentRegistryApp/Models/`:
  - `Student` — модель запису (`Id`, `Name`, `Age`, `Mass`, `Marks`, обчислюваний `AverageMark`);
  - `Repository<T>` — узагальнений репозиторій на основі `List<T>` та `Dictionary<int, T>` із методами `Add`, `Update`, `Remove`, `GetById`, `Find`, `GetAll`;
  - `StudentGroup` — зберігає назву групи та `Repository<Student>`, оголошує делегати `StudentComparison` і `StudentFilter`, містить `Dictionary<string, StudentComparison>` з `StringComparer.OrdinalIgnoreCase` для сортування (`name`, `age`, `mass`, `mark`) без перевантаження `+`/`-`, а також LINQ-методи (`Where`, `OrderBy`, `Select`, `GroupBy`);
  - `StudentJsonStorage` — збереження та завантаження у JSON з перевіркою `HashSet<int>` на дублікати `Id` та явною обробкою відсутнього, порожнього чи пошкодженого файлу.
- `StudentRegistryApp/ViewModels/MainViewModel.cs` — використовує `ObservableCollection<Student>`, `ICollectionView` (`CollectionViewSource.GetDefaultView`) для фільтрації та сортування в одному `DataGrid` і команди `ICommand`.
- `StudentRegistryApp.Tests/` — модульні тести (`xUnit`).

## Контрольні приклади
| Сценарій | Вхідні дані | Очікуваний результат |
|---|---|---|
| Збереження й завантаження JSON | Набір студентів групи `КН-21` | Після `Save` → `Load` кількість та значення полів і оцінок збігаються |
| Сортування з однаковими значеннями та на порожній колекції | `Sort("age")` при двох студентах 19 років; `Sort("mark")` на порожній групі | Рівні значення впорядковуються стабільно за ім'ям; порожня група повертає порожній список без помилки |
| Пошук без збігів | Пошуковий запит `"НеіснуючеПрізвище"` | Повертається порожній результат, програма не аваріює |
| Пошкоджений або відсутній JSON | Шлях до відсутнього / порожнього / битого JSON-файлу | Виводиться зрозуміле повідомлення з причиною помилки, програма продовжує роботу |

## Запуск і тестування
З папки `Lab05_StudentRegistry`:
```powershell
dotnet build Lab05_StudentRegistry.sln
dotnet test Lab05_StudentRegistry.sln
dotnet run --project StudentRegistryApp/StudentRegistryApp.csproj
```
