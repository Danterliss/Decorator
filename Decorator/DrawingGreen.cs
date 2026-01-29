using System.Drawing;

public class DrawingGreen : IDrawingContext
{
    private Panel panel;
    public DrawingGreen(Panel panel) => this.panel = panel;
    public void DrawEndPoint(IPoint point)
    {
        using (Graphics g = panel.CreateGraphics())
        {
            DrawTriangle(g, point, 4, Color.Green, true);
        }
    }

    public void DrawSegment(IPoint start, IPoint end)
    {
        using (Graphics g = panel.CreateGraphics())
            g.DrawLine(new Pen(Color.Green, 2), (float)start.X, (float)start.Y, (float)end.X, (float)end.Y);
    }

    public void DrawStartPoint(IPoint point)
    {
        using (Graphics g = panel.CreateGraphics())
        {
            int size = 7;
            float halfSize = size / 2;
            g.FillEllipse(Brushes.Green, (float)point.X - halfSize, (float)point.Y - halfSize, size, size);
        }
    }

    private void DrawTriangle(Graphics g, IPoint point, int size, Color color, bool up)
    {
        using (var brush = new SolidBrush(color))
        {
            float x = (float)point.X;
            float y = (float)point.Y;
            float h = size;

            PointF[] triangle = up
                ? new PointF[] { new PointF(x, y - h), new PointF(x - h, y + h), new PointF(x + h, y + h) }
                : new PointF[] { new PointF(x, y + h), new PointF(x - h, y - h), new PointF(x + h, y - h) };

            g.FillPolygon(brush, triangle);
        }
    }
}

