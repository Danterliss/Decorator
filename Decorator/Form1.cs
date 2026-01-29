using System;

namespace Decorator
{
    public partial class S : Form
    {
        private List<IDrawable> curves = new List<IDrawable>();
        private IDrawingContext contextGreen;
        private IDrawingContext contextBlack;
        private bool shouldDraw = false;
        private Random random = new Random();

        public S()
        {           
            InitializeComponent();
            VisualizationScheme1.Paint += VisualizationScheme1_Paint;
            VisualizationScheme2.Paint += VisualizationScheme2_Paint;

            contextGreen = new DrawingGreen(VisualizationScheme1);
            contextBlack = new DrawingBlack(VisualizationScheme2);

            SavePanel1.Enabled = false;
            SavePanel2.Enabled = false;

            var initCommand = new InitializeApplicationCommand(() => InitializeCurves());
            initCommand.Execute();
        }

        private void InitializeCurves()
        {
            curves.Clear();
            IPoint Start = new Point(80, 50);
            IPoint StartB = new Point(80, 80);
            IPoint End = new Point(500, 200);
            IPoint bezier1 = new Point(150, 250);
            IPoint bezier2 = new Point(250, 150);

            ICurve line = new Line(Start, End);
            ICurve bezier = new Bezier(StartB, bezier1, bezier2, End);

            Visual visualLine = new Visual(line);
            Visual visualBezier = new Visual(bezier);

            curves.Add(visualLine);
            curves.Add(visualBezier);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //для большой картинки
            /*VisualizationScheme1.Dock = DockStyle.Left;
            VisualizationScheme1.Width = 1000;
            VisualizationScheme2.Dock = DockStyle.Fill;

            this.Controls.Add(VisualizationScheme2);
            this.Controls.Add(VisualizationScheme1);*/

            /*IPoint newPoint = new Point(180, 20);
            ICurve offsetBezier = new MoveTo(bezier, newPoint);
            Visual visualOffsetBezier = new Visual(offsetBezier);
            curves.Add(visualOffsetBezier);*/

            //IPoint newStart = new Point(80, 120);

            /*ICurve fragmentBezier = new Fragment(bezier, 0.5, 0.9);
            ICurve movedBezier = new MoveTo(fragmentBezier, newStart);
            Visual visualMovedBezier = new Visual(movedBezier);
            curves.Add(visualMovedBezier);*/

            /*ICurve fragmentLine = new Fragment(line, 0.4, 0.8);         
            ICurve movedLine = new MoveTo(fragmentLine, newStart);           
            Visual visualMovedLine = new Visual(movedLine);
            curves.Add(visualMovedLine);*/

            /*ICurve chainCurveFor2 = new Chain(movedBezier, bezier);
            ICurve chainCurveFor3 = new Chain(chainCurveFor2, line);
            Visual visualChain = new Visual(chainCurveFor3);
            curves.Add(visualChain);*/
        }

        private void VisualizationScheme1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);

            if (shouldDraw)
            {
                foreach (var curve in curves)
                {
                    curve.Draw(contextGreen);
                }
            }
        }

        private void VisualizationScheme2_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.White);

            if (shouldDraw)
            {
                foreach (var curve in curves)
                {
                    curve.Draw(contextBlack);
                }
            }
        }

        private void CurveGeneration_Click(object sender, EventArgs e)
        {
            shouldDraw = true;
            VisualizationScheme1.Invalidate();
            VisualizationScheme2.Invalidate();

            SavePanel1.Enabled = true;
            SavePanel2.Enabled = true;
        }

        private void SavePanel1_Click(object sender, EventArgs e)
        {
            SaveToTxt("green", "panel1_svg.txt");
        }

        private void SavePanel2_Click(object sender, EventArgs e)
        {
            SaveToTxt("black", "panel2_svg.txt");
        }

        private void SaveToTxt(string style, string filename)
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "Text files|.txt";
                dialog.FileName = filename;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    SaveSVG.SaveCurvesToTxt(curves, style, dialog.FileName);
                }
            }
        }

        private void Change_Click(object sender, EventArgs e)
        {
            double offsetX = random.Next(-20, 200);
            double offsetY = random.Next(-20, 200);
            IPoint offset = new Point(offsetX, offsetY);

            var moveCommand = new MoveCurveCommand(curves, offset);
            moveCommand.Execute();

            VisualizationScheme1.Invalidate();
            VisualizationScheme2.Invalidate();
        }

        private void Undo_Click(object sender, EventArgs e)
        {
            CM.Instance().Undo();
            VisualizationScheme1.Invalidate();
            VisualizationScheme2.Invalidate();
        }
    }
}
