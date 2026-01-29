public abstract class ACurve : ICurve
{
    protected IPoint a;
    protected IPoint b;

    public ACurve(IPoint a, IPoint b)
    {
        this.a = a;
        this.b = b;
    }

    public abstract void GetPoint(double t, out IPoint p);
}