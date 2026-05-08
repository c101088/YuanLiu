namespace YuanLiu.Core.Entity;

public class Curve
{
    public double[] X { get; set; }
    public double[] Y { get; set; }

    public Curve()
    {
        X = [];
        Y = [];
    }

    public Curve(double[] x, double[] y)
    {
        if (x.Length != y.Length)
        {
            throw new ArgumentException("X 和 Y 数组的长度必须相同");
        }
        X = x;
        Y = y;
    }

    public int Count => X.Length;

    public void AddPoint(double x, double y)
    {
        X = [..X, x];
        Y = [..Y, y];
    }

    public void Clear()
    {
        X = [];
        Y = [];
    }


}