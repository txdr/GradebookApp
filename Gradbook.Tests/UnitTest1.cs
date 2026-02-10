namespace Gradbook.Tests;

using GradebookApp;

public class UnitTest1
{
    [Fact]
    public void AddGrade_AddsValidGrade()
    {
        Gradebook book = new Gradebook();

        book.AddGrade(90);

        Assert.Equal(1, book.GetCount());
    }

    [Fact]
    public void GetAverage_ReturnsCorrectValue()
    {
        Gradebook book = new Gradebook();
        book.AddGrade(new List<double> { 80, 90, 100 });

        var avg = book.GetAverage();

        Assert.Equal(90, avg, 2);
    }

    [Fact]
    public void GetHighestAndLowest_WorkCorrectly()
    {
        Gradebook book = new Gradebook();
        book.AddGrade(new List<double> { 70, 85, 95 });

        Assert.Equal(95, book.GetHigest());
        Assert.Equal(70, book.GetLowest());
    }

    [Fact]
    public void AddGrade_InvalidGrade_Throws()
    {
        Gradebook book = new Gradebook();

        Assert.Throws<ArgumentOutOfRangeException>(() => book.AddGrade(150));
    }

}
