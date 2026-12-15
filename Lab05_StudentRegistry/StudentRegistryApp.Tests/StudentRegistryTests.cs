using System.IO;
using System.Text.Json;
using StudentRegistryApp.Models;

namespace StudentRegistryApp.Tests;

public class StudentRegistryTests
{
    private static StudentGroup CreateSampleGroup()
    {
        var group = new StudentGroup("КН-21");
        group.Add(new Student { Id = 1, Name = "Коваленко Олена", Age = 19, Mass = 56.4, Marks = [5, 5, 4] });
        group.Add(new Student { Id = 2, Name = "Мельник Андрій", Age = 20, Mass = 74.0, Marks = [4, 4, 4] });
        group.Add(new Student { Id = 3, Name = "Бондар Максим", Age = 19, Mass = 74.0, Marks = [3, 4, 5] });
        return group;
    }

    [Fact]
    public void Repository_AddUpdateRemoveAndDuplicateCheck_WorksCorrectly()
    {
        var group = CreateSampleGroup();
        Assert.Equal(3, group.GetAll().Count);

        Assert.Throws<InvalidOperationException>(() =>
            group.Add(new Student { Id = 1, Name = "Дублікат", Age = 18, Mass = 60, Marks = [5] }));

        var updated = new Student { Id = 2, Name = "Мельник Андрій", Age = 21, Mass = 75.5, Marks = [5, 5] };
        Assert.True(group.Update(updated));
        Assert.Equal(21, group.Repository.GetById(2)?.Age);

        Assert.True(group.Remove(2));
        Assert.Null(group.Repository.GetById(2));
        Assert.False(group.Remove(999));
    }

    [Theory]
    [InlineData("age")]
    [InlineData("AGE")]
    [InlineData("Mass")]
    [InlineData("MARK")]
    [InlineData("Name")]
    public void Sort_IsCaseInsensitiveAndHandlesEqualValues(string command)
    {
        var group = CreateSampleGroup();
        IReadOnlyList<Student> sorted = group.Sort(command);

        Assert.Equal(3, sorted.Count);
        if (command.Equals("age", StringComparison.OrdinalIgnoreCase))
        {
            Assert.Equal(19, sorted[0].Age);
            Assert.Equal(19, sorted[1].Age);
            Assert.Equal(20, sorted[2].Age);
            Assert.Equal("Бондар Максим", sorted[0].Name);
            Assert.Equal("Коваленко Олена", sorted[1].Name);
        }
    }

    [Fact]
    public void CustomDelegates_StudentComparisonAndStudentFilter_WorkCorrectly()
    {
        var group = CreateSampleGroup();

        StudentComparison compareByName = group.GetComparison("name");
        var list = new List<Student>(group.GetAll());
        list.Sort((a, b) => compareByName(a, b));
        Assert.Equal("Бондар Максим", list[0].Name);

        StudentFilter age19Filter = student => student.Age == 19;
        IReadOnlyList<Student> filtered = group.Filter(age19Filter);
        Assert.Equal(2, filtered.Count);
    }

    [Fact]
    public void Sort_OnEmptyCollection_ReturnsEmptyWithoutError()
    {
        var emptyGroup = new StudentGroup("КН-00");
        IReadOnlyList<Student> sorted = emptyGroup.Sort("mark");

        Assert.Empty(sorted);
    }

    [Fact]
    public void FindByName_WhenNoMatches_ReturnsEmptyCollection()
    {
        var group = CreateSampleGroup();
        IReadOnlyList<Student> found = group.FindByName("НеіснуючеПрізвище");

        Assert.Empty(found);
    }

    [Fact]
    public void FilterByMinAverage_AndGroupSummary_UseLinqCorrectly()
    {
        var group = CreateSampleGroup();
        IReadOnlyList<Student> top = group.FilterByMinAverage(4.5);

        Assert.Single(top);
        Assert.Equal(1, top[0].Id);

        string summary = group.BuildAgeGroupSummary();
        Assert.Contains("Усього: 3", summary);
        Assert.Contains("19 р.: 2", summary);
        Assert.Contains("20 р.: 1", summary);
    }

    [Fact]
    public void JsonStorage_RoundTrip_PreservesDataset()
    {
        var group = CreateSampleGroup();
        string tempPath = Path.Combine(Path.GetTempPath(), $"students_test_{Guid.NewGuid():N}.json");

        try
        {
            StudentJsonStorage.Save(tempPath, group.Name, group.GetAll());
            (string loadedGroup, List<Student> loadedStudents) = StudentJsonStorage.Load(tempPath);

            Assert.Equal(group.Name, loadedGroup);
            Assert.Equal(group.GetAll().Count, loadedStudents.Count);
            Assert.Equal("Коваленко Олена", loadedStudents[0].Name);
            Assert.Equal([5, 5, 4], loadedStudents[0].Marks);
        }
        finally
        {
            if (File.Exists(tempPath))
            {
                File.Delete(tempPath);
            }
        }
    }

    [Fact]
    public void JsonStorage_MissingEmptyOrCorruptedFile_ThrowsExplicitException()
    {
        string missingPath = Path.Combine(Path.GetTempPath(), $"missing_{Guid.NewGuid():N}.json");
        Assert.Throws<FileNotFoundException>(() => StudentJsonStorage.Load(missingPath));

        string emptyPath = Path.Combine(Path.GetTempPath(), $"empty_{Guid.NewGuid():N}.json");
        string badPath = Path.Combine(Path.GetTempPath(), $"bad_{Guid.NewGuid():N}.json");

        try
        {
            File.WriteAllText(emptyPath, "   ");
            File.WriteAllText(badPath, "{ invalid json");

            Assert.Throws<InvalidDataException>(() => StudentJsonStorage.Load(emptyPath));
            Assert.Throws<JsonException>(() => StudentJsonStorage.Load(badPath));
        }
        finally
        {
            if (File.Exists(emptyPath)) File.Delete(emptyPath);
            if (File.Exists(badPath)) File.Delete(badPath);
        }
    }
}
