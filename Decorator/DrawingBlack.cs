using System.Drawing;

public class DrawingBlack : IDrawingContext
{
    private Panel panel;
    public DrawingBlack(Panel panel) => this.panel = panel;
    public void DrawEndPoint(IPoint point)
    {
        using (Graphics g = panel.CreateGraphics())
        {
            int size = 7;
            float halfSize = size / 2;
            g.FillRectangle(Brushes.Black, (float)point.X - halfSize, (float)point.Y - halfSize, size, size);
        }
    }

    public void DrawSegment(IPoint start, IPoint end)
    {
        using (Graphics g = panel.CreateGraphics())
        using (var dashedPen = new Pen(Color.Black, 2))
        {
            dashedPen.DashStyle = System.Drawing.Drawing2D.DashStyle.Dash;
            g.DrawLine(dashedPen, (float)start.X, (float)start.Y, (float)end.X, (float)end.Y);
        }
    }

    public void DrawStartPoint(IPoint point)
    {
        using (Graphics g = panel.CreateGraphics())
        {
            int size = 7;
            float halfSize = size / 2;
            g.FillRectangle(Brushes.Black, (float)point.X - halfSize, (float)point.Y - halfSize, size, size);
        }
    }
}
