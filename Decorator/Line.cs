public class Line: ACurve
{
    public Line(IPoint a, IPoint b) : base(a, b) { }
    public override void GetPoint(double t, out IPoint p)
    {
        p = new Point((1 - t) * a.X + t * b.X, (1 - t) * a.Y + t * b.Y);

    }
}
