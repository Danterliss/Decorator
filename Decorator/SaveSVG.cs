using System.Text;

public class SaveSVG
{
    public static void SaveCurvesToTxt(List<IDrawable> curves, string style, string filePath)
    {
        var svgContext = new TxtSvgContext(style, filePath);

        svgContext.Head();

        foreach (var curve in curves)
        {
            curve.Draw(svgContext);
        }

        svgContext.Tail();
    }
}

public class TxtSvgContext : IDrawingContext
{
    private readonly string style;
    private StringBuilder txtBuilder;
    private string filePath;

    public TxtSvgContext(string style, string filePath)
    {
        txtBuilder = new StringBuilder();
        this.style = style;
        this.filePath = filePath;
    }

    public void Head()
    {
        txtBuilder.AppendLine(@"<?xml version=""1.0"" encoding=""utf-8""?>");
        txtBuilder.AppendLine(@"<!DOCTYPE svg PUBLIC ""-//W3C//DTD SVG 1.1//EN"" ""http://www.w3.org/Graphics/SVG/1.1/DTD/svg11.dtd"">");
        txtBuilder.AppendLine($@"<svg version=""1.1"" xmlns=""http://www.w3.org/2000/svg"" width=""600"" height=""400"">");

        txtBuilder.AppendLine(@"  <rect width=""100%"" height=""100%"" style=""fill:white;"" />");
        txtBuilder.AppendLine(@"  <g>");
    }

    public void DrawSegment(IPoint start, IPoint end)
    {
        string strokeStyle = style == "green" ? "green" : "black";
        string dashStyle = style == "black" ? "stroke-dasharray:5,5;" : "";

        txtBuilder.AppendLine($@"    <line x1=""{start.X}"" y1=""{start.Y}"" x2=""{end.X}"" y2=""{end.Y}"" stroke-width=""2"" style=""stroke:{strokeStyle};{dashStyle}"" />");
    }

    public void DrawStartPoint(IPoint point)
    {
        if (style == "green")
        {
            txtBuilder.AppendLine($@"    <circle cx=""{point.X}"" cy=""{point.Y}"" r=""4"" style=""fill:green;"" />");
        }
        else
        {
            txtBuilder.AppendLine($@"    <rect x=""{point.X - 3.5}"" y=""{point.Y - 3.5}"" width=""7"" height=""7"" style=""fill:black;"" />");
        }
    }

    public void DrawEndPoint(IPoint point)
    {
        if (style == "green")
        {
            float size = 6;
            string points = $"{point.X},{point.Y - size} {point.X - size},{point.Y + size} {point.X + size},{point.Y + size}";
            txtBuilder.AppendLine($@"    <polygon points=""{points}"" style=""fill:green;"" />");
        }
        else
        {
            txtBuilder.AppendLine($@"    <rect x=""{point.X - 3.5}"" y=""{point.Y - 3.5}"" width=""7"" height=""7"" style=""fill:black;"" />");
        }
    }

    public void Tail()
    {
        txtBuilder.AppendLine(@"  </g>");
        txtBuilder.AppendLine(@"</svg>");

        File.WriteAllText(filePath, txtBuilder.ToString(), Encoding.UTF8);
    }

}