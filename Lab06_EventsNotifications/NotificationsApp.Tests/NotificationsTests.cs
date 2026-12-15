using NotificationsApp.Models;

namespace NotificationsApp.Tests;

public class NotificationsTests
{
    [Fact]
    public void MarksChanged_IsRaisedWithCorrectArgs_WhenMarkAdded()
    {
        var student = new Student(1, "Коваленко Олена", [4, 4]);
        MarksChangedEventArgs? captured = null;
        student.MarksChanged += (_, args) => captured = args;

        bool added = student.AddMark(2);

        Assert.True(added);
        Assert.NotNull(captured);
        Assert.Equal(1, captured.StudentId);
        Assert.Equal("Коваленко Олена", captured.StudentName);
        Assert.Equal(4.0, captured.PreviousAverage, 6);
        Assert.Equal(10.0 / 3.0, captured.NewAverage, 6);
        Assert.Equal(3, captured.MarksCount);
    }

    [Fact]
    public void MarksChanged_IsNotRaised_WhenMarksDoNotChange()
    {
        var withMarks = new Student(1, "Мельник Андрій", [4, 5]);
        var emptyStudent = new Student(2, "Савченко Ірина");
        int eventCount = 0;

        withMarks.MarksChanged += (_, _) => eventCount++;
        emptyStudent.MarksChanged += (_, _) => eventCount++;

        Assert.False(withMarks.UpdateMark(0, 4));
        Assert.False(withMarks.ReplaceMarks([4, 5]));
        Assert.False(emptyStudent.ClearMarks());
        Assert.Equal(0, eventCount);
    }

    [Fact]
    public void DeanOfficeNotifier_DoesNotWarn_WhenStudentHasNoMarks()
    {
        var student = new Student(4, "Савченко Ірина", [2]);
        var deanNotifier = new DeanOfficeNotifier();
        deanNotifier.Subscribe(student);

        Assert.True(student.ClearMarks());
        Assert.Empty(deanNotifier.Warnings);

        var freshStudent = new Student(5, "Новак Тарас");
        deanNotifier.Subscribe(freshStudent);
        Assert.False(freshStudent.ReplaceMarks([]));
        Assert.Empty(deanNotifier.Warnings);
    }

    [Fact]
    public void DeanOfficeNotifier_WarnsOnlyWhenAverageIsBelowThree()
    {
        var student = new Student(2, "Мельник Андрій", [3, 3]);
        var deanNotifier = new DeanOfficeNotifier();
        deanNotifier.Subscribe(student);

        student.AddMark(3);
        Assert.Empty(deanNotifier.Warnings);

        student.AddMark(2);
        Assert.Single(deanNotifier.Warnings);
        Assert.Contains("Мельник Андрій", deanNotifier.Warnings[0].Message);
    }

    [Fact]
    public void Subscribers_ReactIndependently_AndUnsubscribingOneDoesNotAffectOther()
    {
        var student = new Student(3, "Бондар Максим", [3]);
        var logger = new Logger();
        var deanNotifier = new DeanOfficeNotifier();

        logger.Subscribe(student);
        deanNotifier.Subscribe(student);

        student.AddMark(2);
        Assert.Single(logger.Entries);
        Assert.Single(deanNotifier.Warnings);

        deanNotifier.Unsubscribe(student);
        student.AddMark(2);

        Assert.Equal(2, logger.Entries.Count);
        Assert.Single(deanNotifier.Warnings);

        logger.Unsubscribe(student);
        student.AddMark(2);

        Assert.Equal(2, logger.Entries.Count);
        Assert.Single(deanNotifier.Warnings);
    }

    [Fact]
    public void DuplicateSubscribe_DoesNotProduceDuplicateEntries()
    {
        var student = new Student(1, "Коваленко Олена", [4]);
        var logger = new Logger();
        var deanNotifier = new DeanOfficeNotifier();

        logger.Subscribe(student);
        logger.Subscribe(student);
        deanNotifier.Subscribe(student);
        deanNotifier.Subscribe(student);

        student.AddMark(1);

        Assert.Single(logger.Entries);
        Assert.Single(deanNotifier.Warnings);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    public void AddMark_RejectsInvalidValuesWithoutRaisingEvent(int invalidMark)
    {
        var student = new Student(1, "Коваленко Олена", [4]);
        int eventCount = 0;
        student.MarksChanged += (_, _) => eventCount++;

        Assert.Throws<ArgumentOutOfRangeException>(() => student.AddMark(invalidMark));
        Assert.Equal(0, eventCount);
        Assert.Single(student.Marks);
    }

    [Fact]
    public void CustomDelegates_MarksChangedHandlerAndWarningRule_WorkCorrectly()
    {
        var student = new Student(7, "Сидоренко Павло", [4]);
        int calls = 0;
        MarksChangedHandler directHandler = (_, e) =>
        {
            if (e.StudentId == 7) calls++;
        };

        WarningRule strictRule = e => e.MarksCount > 0 && e.NewAverage < 4.0;
        var strictDean = new DeanOfficeNotifier(warningRule: strictRule);

        student.MarksChanged += directHandler;
        strictDean.Subscribe(student);

        student.AddMark(3);

        Assert.Equal(1, calls);
        Assert.Single(strictDean.Warnings);

        student.MarksChanged -= directHandler;
        student.AddMark(2);
        Assert.Equal(1, calls);
        Assert.Equal(2, strictDean.Warnings.Count);
    }
}
