public class MoveCurveCommand : ACommand
{
    private List<IDrawable> _curves;
    private IPoint _point;
    public MoveCurveCommand(List<IDrawable> curves, IPoint point)
    {
        _curves = curves;
        _point = point;
    }

    protected override void doExecute()
    {
        for(int i = 0; i < _curves.Count; i++)
        {
            _curves[i] = new Visual(new MoveTo((ICurve)_curves[i], _point));
        }
    }
}
