public class Fragment : ICurve
{
    private ICurve _curve;
    private double _tStart;
    private double _tFinish;

    public Fragment(ICurve curve, double tStart, double tFinish)
    {
        if (tStart < 0 || tFinish > 1)
            throw new ArgumentException("Некорректные параметры фрагмента!");

        _curve = curve;
        _tStart = tStart;
        _tFinish = tFinish;
    }

    public void GetPoint(double k, out IPoint p)
    {
        double t = _tStart + k * (_tFinish - _tStart);
        _curve.GetPoint(t, out p);
    }
}
