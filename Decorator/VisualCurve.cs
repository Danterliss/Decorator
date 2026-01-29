public abstract class VisualCurve : ICurve, IDrawable
{
    private ICurve _curve;
    public VisualCurve(ICurve curve) => this._curve = curve;
    private int _details;

    public void Draw(IDrawingContext drawingContext)
    {
        GetPoint(0, out IPoint point);
        if (_curve is MoveTo) 
            _details = 15;
        else if (_curve is Chain)
            _details = 80;
        else
            _details = 40;
        for (int i = 1; i <= _details; i++)
        {
            double t = (double)i / _details;
            GetPoint(t, out IPoint p);
            drawingContext.DrawSegment(point, p);
            point = p;
        }

        GetPoint(0, out IPoint PointStart);
        drawingContext.DrawStartPoint(PointStart);
        GetPoint(1, out IPoint PointEnd);
        drawingContext.DrawEndPoint(PointEnd);
    }

    public void GetPoint(double t, out IPoint p) => _curve.GetPoint(t, out p);
}
