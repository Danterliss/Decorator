public class MoveTo: ICurve
{
    private ICurve _curve;
    private IPoint _targetPoint;
    private double _offsetX;
    private double _offsetY;

    public MoveTo(ICurve curve, IPoint targetPoint)
    {
        _curve = curve;
        _targetPoint = targetPoint;

        _curve.GetPoint(0, out IPoint startPoint);
        _offsetX = startPoint.X - _targetPoint.X;
        _offsetY = startPoint.Y - _targetPoint.Y;
    }

    public void GetPoint(double t, out IPoint p)
    {
        _curve.GetPoint(t, out IPoint originalPoint);
        p = new Point(originalPoint.X - _offsetX, originalPoint.Y - _offsetY);
    }
}
