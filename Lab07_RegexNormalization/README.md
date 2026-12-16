# Лабораторна робота 7 — Нормалізація дат у тексті через Regex (WPF)

Застосунок шукає дати в багаторядковому тексті у форматах `day-month` та `month-day` з роздільниками пробіл, `.`, `,`, `-`, `_` і нормалізує коректні дати до єдиного формату `dd-MMM`.

## Що реалізовано

- **`MonthNormalizer`** — словник англійських повних і скорочених назв місяців (`Jan`–`Dec`, зокрема `Sept`/`September`) без прив'язки до регістру, а також контрольоване виправлення 1-символьних одруків чи пошкоджень у повних назвах місяців (`@eptember` → `Sep`, `0ctober` → `Oct`, `Septmber` → `Sep`) з відхиленням неоднозначних, надмірно пошкоджених або склеєних токенів.
- **`DatePatternMatcher`** — регулярний вираз з іменованими групами `(?<day>...)` і `(?<month>...)`, параметрами `RegexOptions.IgnoreCase | RegexOptions.CultureInvariant`, межами токенів `(?<![a-z0-9@#$%&*])...(?![a-z0-9@#$%&*])` та підтримкою `MatchEvaluator`.
- **`DateValidator`** — перевірка календарної коректності через `DateOnly.TryParseExact(..., "dd-MMM", CultureInfo.InvariantCulture, ...)`, завдяки чому відхиляються дати на зразок `31-Feb` або `0-May`.
- **`TextDateNormalizer`** — обробка тексту по рядках зі збереженням нерозпізнаних або некоректних рядків без змін і виведенням статусу.
- **WPF MVVM UI** — `DataGrid` з результатами, панель введення/виведення та статистика.

## Запуск і тестування

```powershell
dotnet build Lab07_RegexNormalization.sln
dotnet test Lab07_RegexNormalization.sln
dotnet run --project RegexApp/RegexApp.csproj
```
