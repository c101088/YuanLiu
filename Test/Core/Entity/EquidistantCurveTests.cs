using Xunit.Abstractions;
using YuanLiu.Core.Entity;

namespace Test;

public class EquidistantCurveTests
{
    private readonly ITestOutputHelper _testOutputHelper;

    public EquidistantCurveTests(ITestOutputHelper testOutputHelper)
    {
        _testOutputHelper = testOutputHelper;
    }

    [Fact]
    public void Test_EquidistantCurve_Constructor_Empty()
    {
        var curve = new EquidistantCurve(1);

        Assert.Equal(1, curve.Spacing);
        Assert.Equal(0, curve.StartX);
        Assert.Empty(curve.X);
        Assert.Empty(curve.Y);
    }

    [Fact]
    public void Test_EquidistantCurve_Constructor_WithStartX()
    {
        var curve = new EquidistantCurve(0.5, 10);

        Assert.Equal(0.5, curve.Spacing);
        Assert.Equal(10, curve.StartX);
        Assert.Empty(curve.X);
        Assert.Empty(curve.Y);
    }

    [Fact]
    public void Test_EquidistantCurve_Constructor_WithYArray()
    {
        var y = new double[] { 1, 2, 3, 4, 5 };
        var curve = new EquidistantCurve(2, y, 5);

        Assert.Equal(2, curve.Spacing);
        Assert.Equal(5, curve.StartX);
        Assert.Equal(5, curve.Count);
        Assert.Equal(y, curve.Y);
        Assert.Equal(new double[] { 5, 7, 9, 11, 13 }, curve.X);
    }

    [Fact]
    public void Test_EquidistantCurve_AddPoint()
    {
        var curve = new EquidistantCurve(1, 0);

        curve.AddPoint(1);
        curve.AddPoint(2);
        curve.AddPoint(3);

        Assert.Equal(new double[] { 0, 1, 2 }, curve.X);
        Assert.Equal(new double[] { 1, 2, 3 }, curve.Y);
        Assert.Equal(3, curve.Count);
    }

    [Fact]
    public void Test_EquidistantCurve_AddPoint_WithCustomStartX()
    {
        var curve = new EquidistantCurve(0.5, 10);

        curve.AddPoint(1);
        curve.AddPoint(2);

        Assert.Equal(new double[] { 10, 10.5 }, curve.X);
        Assert.Equal(new double[] { 1, 2 }, curve.Y);
    }

    [Fact]
    public void Test_EquidistantCurve_SetY()
    {
        var curve = new EquidistantCurve(2, 0);
        var y = new double[] { 10, 20, 30, 40 };

        curve.SetY(y);

        Assert.Equal(new double[] { 0, 2, 4, 6 }, curve.X);
        Assert.Equal(y, curve.Y);
        Assert.Equal(4, curve.Count);
    }

    [Fact]
    public void Test_EquidistantCurve_SetY_UpdatesXBasedOnSpacing()
    {
        var curve = new EquidistantCurve(0.5, 100);
        var y = new double[] { 1, 2, 3 };

        curve.SetY(y);

        Assert.Equal(new double[] { 100, 100.5, 101 }, curve.X);
        Assert.Equal(y, curve.Y);
    }

    [Fact]
    public void Test_EquidistantCurve_FromCurve_Empty()
    {
        var curve = new Curve();

        var result = EquidistantCurve.FromCurve(curve);

        Assert.Equal(1, result.Spacing);
        Assert.Empty(result.X);
        Assert.Empty(result.Y);
    }

    [Fact]
    public void Test_EquidistantCurve_FromCurve_SinglePoint()
    {
        var curve = new Curve();
        curve.AddPoint(5, 10);

        var result = EquidistantCurve.FromCurve(curve);

        Assert.Equal(1, result.Spacing);
        Assert.Empty(result.X);
        Assert.Empty(result.Y);
    }

    [Fact]
    public void Test_EquidistantCurve_FromCurve_AutoSpacing()
    {
        var curve = new Curve(new double[] { 0, 3, 6, 9 }, new double[] { 0, 1, 2, 3 });

        var result = EquidistantCurve.FromCurve(curve);

        Assert.Equal(3, result.Spacing);
        Assert.Equal(4, result.Count);
        Assert.Equal(new double[] { 0, 3, 6, 9 }, result.X);
        Assert.Equal(new double[] { 0, 1, 2, 3 }, result.Y);
    }

    [Fact]
    public void Test_EquidistantCurve_FromCurve_UnevenSpacing()
    {
        var curve = new Curve(new double[] { 0, 1, 5, 12 }, new double[] { 0, 1, 2, 3 });

        var result = EquidistantCurve.FromCurve(curve);

        Assert.Equal(4, result.Count);
        Assert.Equal(4, result.Spacing, 3);
        Assert.Equal(0, result.X[0]);
        Assert.Equal(12, result.X[^1]);
        Assert.Equal(new double[] { 0, 1, 2, 3 }, result.Y);
    }

    [Fact]
    public void Test_EquidistantCurve_FromCurve_CustomSpacing()
    {
        var curve = new Curve(new double[] { 0, 1, 2 }, new double[] { 0, 1, 4 });

        var result = EquidistantCurve.FromCurve(curve, 0.5);

        Assert.Equal(0.5, result.Spacing);
        Assert.Equal(new double[] { 0, 0.5, 1 }, result.X);
        Assert.Equal(new double[] { 0, 1, 4 }, result.Y);
    }

    [Fact]
    public void Test_EquidistantCurve_InheritsFromCurve()
    {
        var curve = new EquidistantCurve(1, new double[] { 0, 1, 2 });

        Assert.IsAssignableFrom<Curve>(curve);
        Assert.Equal(3, curve.Count);
        Assert.Equal(3, curve.X.Length);
        Assert.Equal(3, curve.Y.Length);
    }
}
