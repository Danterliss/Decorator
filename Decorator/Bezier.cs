public class Bezier : ACurve
{
    private IPoint c;
    private IPoint d;
    public Bezier(IPoint a, IPoint b, IPoint c, IPoint d) : base(a, b) 
    { 
        this.c = c;
        this.d = d;
    }
    public override void GetPoint(double t, out IPoint p)
    {
        double x = Math.Pow((1 - t), 3) * a.X + 3 * t * Math.Pow((1 - t), 2) * c.X + 3 * Math.Pow(t, 2) * (1 - t) * d.X + Math.Pow(t, 3) * b.X;
        double y = Math.Pow((1 - t), 3) * a.Y + 3 * t * Math.Pow((1 - t), 2) * c.Y + 3 * Math.Pow(t, 2) * (1 - t) * d.Y + Math.Pow(t, 3) * b.Y;
        p = new Point(x, y);
    }
}
