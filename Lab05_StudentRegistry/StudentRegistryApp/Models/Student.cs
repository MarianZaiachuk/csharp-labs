using System.Globalization;
using System.Text.Json.Serialization;

namespace StudentRegistryApp.Models;

public sealed class Student
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public int Age { get; set; }

    public double Mass { get; set; }

    public List<int> Marks { get; set; } = [];

    [JsonIgnore]
    public double AverageMark => Marks.Count > 0 ? Marks.Average() : 0.0;

    [JsonIgnore]
    public string AverageMarkText => AverageMark.ToString("0.00", CultureInfo.InvariantCulture);

    [JsonIgnore]
    public string MassText => Mass.ToString("0.0", CultureInfo.InvariantCulture);

    [JsonIgnore]
    public string MarksText => string.Join(", ", Marks);
}
