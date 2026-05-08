namespace YuanLiu.Core.Entity;

public class EquidistantCurve : Curve
{
    public double Spacing { get; set; }
    public double StartX { get; set; }

    public EquidistantCurve(double spacing, double startX = 0)
    {
        Spacing = spacing;
        StartX = startX;
        X = [];
        Y = [];
    }

    public EquidistantCurve(double spacing, double[] y, double startX = 0)
    {
        Spacing = spacing;
        StartX = startX;
        X = new double[y.Length];
        for (int i = 0; i < y.Length; i++)
        {
            X[i] = startX + i * spacing;
        }
        Y = y;
    }

    public new void AddPoint(double y)
    {
        double x = Count == 0 ? StartX : X[^1] + Spacing;
        X = [..X, x];
        Y = [..Y, y];
    }

    public void SetY(double[] y)
    {
        X = new double[y.Length];
        for (int i = 0; i < y.Length; i++)
        {
            X[i] = StartX + i * Spacing;
        }
        Y = y;
    }
    
    
    public static EquidistantCurve FromCurve(Curve curve, double? spacing = null)
    {
        if (curve.Count < 2)
        {
            return new EquidistantCurve(spacing ?? 1);
        }

        double actualSpacing = spacing ?? (curve.X[^1] - curve.X[0]) / (curve.Count - 1);
        return new EquidistantCurve(actualSpacing, curve.Y, curve.X[0]);
    }
}
