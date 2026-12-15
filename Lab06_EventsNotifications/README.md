# Лабораторна робота №6. Події та система сповіщень

## Мета роботи
Реалізувати модель `publisher–subscriber` на основі CLR-подій та власного делегата `MarksChangedHandler`, відокремивши факт зміни оцінок студента від реакцій незалежних підписників (`DeanOfficeNotifier` із правилом `WarningRule` та `Logger`) із відображенням журналу в WPF через прив'язку даних.

## Архітектура та поділ відповідальності
- `NotificationsApp/Models/`:
  - `MarksChangedEventArgs` (`: EventArgs`) — передає `StudentId`, `StudentName`, `PreviousAverage`, `NewAverage`, `MarksCount`, `ActionDescription`, `OccurredAt`;
  - `Student` (видавець) — оголошує делегат `MarksChangedHandler`, подію `public event MarksChangedHandler? MarksChanged` і метод `OnMarksChanged(...)`. Подія генерується **лише після фактичної зміни оцінок** (`AddMark`, `UpdateMark`, `ReplaceMarks`, `ClearMarks`). Клас `Student` нічого не знає про деканат чи журналювання;
  - `DeanOfficeNotifier` (підписник 1) — використовує делегат правила `WarningRule` (за замовчуванням `MarksCount > 0 && NewAverage < 3.0`) і формує текстове попередження без реальної відправки листів;
  - `Logger` (підписник 2) — додає записи `LogEntry` до `ObservableCollection<LogEntry>`.
- `NotificationsApp/ViewModels/MainViewModel.cs` — надає дані для таблиці студентів, журналу `DataGrid` та списку сповіщень `ListView`, а також незалежне керування підписками (`Subscribe` / `Unsubscribe`).
- `NotificationsApp.Tests/` — модульні тести (`xUnit`).

## Контрольні приклади
| Сценарій | Дія | Очікуваний результат |
|---|---|---|
| Фактична зміна оцінок | Додавання оцінки `2` до `[3, 3, 4]` | Генерується `MarksChanged`; `Logger` фіксує зміну, `DeanOfficeNotifier` перевіряє поріг `< 3` |
| Зміна без фактичного ефекту | Повторний запис тих самих оцінок або `ClearMarks` без оцінок | Методи повертають `false`, подія `MarksChanged` не виникає |
| Студент без оцінок | Очищення всіх оцінок (`MarksCount = 0`) | `Logger` записує очищення, `DeanOfficeNotifier` не формує попередження |
| Незалежність та відписка | Відписка `DeanOfficeNotifier`, далі нове зниження бала | `Logger` продовжує отримувати події, відписаний `DeanOfficeNotifier` більше не спрацьовує |

## Запуск і тестування
З папки `Lab06_EventsNotifications`:
```powershell
dotnet build Lab06_EventsNotifications.sln
dotnet test Lab06_EventsNotifications.sln
dotnet run --project NotificationsApp/NotificationsApp.csproj
```
