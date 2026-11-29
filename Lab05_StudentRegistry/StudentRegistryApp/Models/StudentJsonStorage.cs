using System.IO;
using System.Text.Json;

namespace StudentRegistryApp.Models;

public static class StudentJsonStorage
{
    private static readonly JsonSerializerOptions SerializerOptions = new()
    {
        WriteIndented = true
    };

    private sealed record StudentGroupDto(string GroupName, List<Student> Students);

    public static void Save(string filePath, string groupName, IReadOnlyList<Student> students)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Шлях до JSON-файлу не може бути порожнім.", nameof(filePath));
        }

        ArgumentNullException.ThrowIfNull(students);

        string? directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var payload = new StudentGroupDto(groupName, students.ToList());
        string json = JsonSerializer.Serialize(payload, SerializerOptions);
        File.WriteAllText(filePath, json);
    }

    public static (string GroupName, List<Student> Students) Load(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            throw new ArgumentException("Шлях до JSON-файлу не може бути порожнім.", nameof(filePath));
        }

        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Файл не знайдено: {filePath}", filePath);
        }

        string json = File.ReadAllText(filePath);
        if (string.IsNullOrWhiteSpace(json))
        {
            throw new InvalidDataException("JSON-файл порожній.");
        }

        StudentGroupDto? dto = JsonSerializer.Deserialize<StudentGroupDto>(json, SerializerOptions)
            ?? throw new InvalidDataException("JSON-файл не містить коректних даних групи.");

        if (dto.Students is null)
        {
            throw new InvalidDataException("У JSON-файлі відсутній список студентів.");
        }

        var seenIds = new HashSet<int>();
        foreach (Student student in dto.Students)
        {
            if (student is null || student.Id <= 0 || string.IsNullOrWhiteSpace(student.Name))
            {
                throw new InvalidDataException("JSON містить некоректний запис студента.");
            }

            if (!seenIds.Add(student.Id))
            {
                throw new InvalidDataException($"У JSON-файлі знайдено дублікат Id = {student.Id}.");
            }

            student.Marks ??= [];
        }

        string groupName = string.IsNullOrWhiteSpace(dto.GroupName) ? "КН-21" : dto.GroupName.Trim();
        return (groupName, dto.Students);
    }
}
