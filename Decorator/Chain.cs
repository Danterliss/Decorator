public class Chain : ICurve
{
    private ICurve _firstCurve;
    private ICurve _secondCurve;
    public Chain(ICurve firstCurve, ICurve secondCurve)
    {
        _firstCurve = firstCurve;
        _secondCurve = secondCurve;
        Check();
    }
    public void GetPoint(double t, out IPoint p)
    {
        if (t <= 0.5)
        {
            double tConverted = t * 2;
            _firstCurve.GetPoint(tConverted, out p);
        }
        else
        {
            double tConverted = (t - 0.5) * 2;
            _secondCurve.GetPoint(tConverted, out p);
        }
    }

    private void Check()
    {
        _firstCurve.GetPoint(1, out IPoint p1);
        _secondCurve.GetPoint(0, out IPoint p2);
        if (p1.X != p2.X || p1.Y != p2.Y)
            _secondCurve = new MoveTo(_secondCurve, p1);
    }
}
