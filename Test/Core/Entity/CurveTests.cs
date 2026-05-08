using Xunit.Abstractions;
using YuanLiu.Core.Entity;

namespace Test;

public class CurveTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public CurveTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    [Fact]
    public void Test_Curve_Constructor_Empty()
    {
        var curve = new Curve();

        Assert.Empty(curve.X);
        Assert.Empty(curve.Y);
        Assert.Equal(0, curve.Count);
    }

    [Fact]
    public void Test_Curve_Constructor_WithArrays()
    {
        var x = new double[] { 0, 1, 2, 3 };
        var y = new double[] { 0, 1, 4, 9 };

        var curve = new Curve(x, y);

        Assert.Equal(x, curve.X);
        Assert.Equal(y, curve.Y);
        Assert.Equal(4, curve.Count);
    }

    [Fact]
    public void Test_Curve_Constructor_MismatchedLength_ThrowsException()
    {
        var x = new double[] { 0, 1, 2 };
        var y = new double[] { 0, 1 };

        Assert.Throws<ArgumentException>(() => new Curve(x, y));
    }

    [Fact]
    public void Test_Curve_AddPoint()
    {
        var curve = new Curve();

        curve.AddPoint(0, 0);
        curve.AddPoint(1, 2);
        curve.AddPoint(2, 4);

        Assert.Equal(new double[] { 0, 1, 2 }, curve.X);
        Assert.Equal(new double[] { 0, 2, 4 }, curve.Y);
        Assert.Equal(3, curve.Count);
    }

    [Fact]
    public void Test_Curve_Clear()
    {
        var curve = new Curve(new double[] { 0, 1, 2 }, new double[] { 0, 1, 4 });

        curve.Clear();

        Assert.Empty(curve.X);
        Assert.Empty(curve.Y);
        Assert.Equal(0, curve.Count);
    }
}
