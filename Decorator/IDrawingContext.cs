public interface IDrawingContext
{
    void DrawSegment(IPoint start, IPoint end);
    void DrawStartPoint(IPoint point);
    void DrawEndPoint(IPoint point);
}
