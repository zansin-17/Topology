namespace PersistentHomology
{
    public partial class Form1 : Form
    {
        private PointCloud cloud = new PointCloud();
        private int selectedPoint = -1;
        private int movingPoint = -1;
        private double selectRadius = 10;
        private int selectedBar = -1;
        private int includeTriangles = 2; // 0: no; 1: Vietoris-Rips filtration; 2: Cech filtration

        const int barcodeY = 1000;
        const double circleRadius = 8;
        Pen circlePen = new Pen(Color.Red);
        Pen pen = new Pen(Color.Black, 3);
        private static FontFamily font = FontFamily.GenericMonospace;
        Font panelFont = new Font(font, 26, FontStyle.Bold, GraphicsUnit.Pixel);
        Brush fontBrush = new SolidBrush(Color.Black);

        StringFormat panelFormat = new StringFormat()
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Near
        };

        public Form1()
        {
            InitializeComponent();
            KeyPreview = true; // receive keyboard events before passing them to the controls
            circlePen.DashPattern = new float[] { 5, 5 };
            circlePen.Width = 2;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            double radius = (hScrollBar1.Value * 0.5) / (hScrollBar1.Maximum - hScrollBar1.LargeChange + 1) * Width;

            foreach (Simplex s in cloud.filtration)
            {
                if (s.Dimension == 2 && s.radius <= radius)
                {
                    Point2D p1 = cloud.GetVertex(s, 0);
                    Point2D p2 = cloud.GetVertex(s, 1);
                    Point2D p3 = cloud.GetVertex(s, 2);
                    PointF[] points = { p1.ToPointF(), p2.ToPointF(), p3.ToPointF() };
                    g.FillPolygon(Brushes.Beige, points);
                }
            }

            foreach (Simplex s in cloud.filtration)
            {
                if (s.Dimension == 0)
                {
                    Point2D p = cloud.GetVertex(s, 0);
                    g.DrawEllipse(circlePen, (float)(p.x - radius), (float)(p.y - radius), (float)(radius * 2), (float)(radius * 2));
                }
            }

            foreach (Simplex s in cloud.filtration)
            {
                if (s.Dimension == 1 && s.radius <= radius)
                {
                    Point2D p1 = cloud.GetVertex(s, 0);
                    Point2D p2 = cloud.GetVertex(s, 1);
                    g.DrawLine(pen, (float)p1.x, (float)p1.y, (float)p2.x, (float)p2.y);
                }
            }

            foreach (Simplex s in cloud.filtration)
            {
                if (s.Dimension == 0)
                {
                    Point2D p = cloud.GetVertex(s, 0);
                    g.FillEllipse(Brushes.Blue, (float)(p.x - circleRadius), (float)(p.y - circleRadius), (float)(circleRadius * 2), (float)(circleRadius * 2));
                }
            }

            String barcodeString = "Barcodes";
            if (includeTriangles == 1) barcodeString += " (Vietoris-Rips)";
            else if (includeTriangles == 2) barcodeString += " (Cech)";
            barcodeString += ":";

            g.DrawString(barcodeString, panelFont, fontBrush, 10, barcodeY - 35, panelFormat);

            int count = 0;
            int selectedPositive = -1;
            int selectedNegative = -1;
            for (int i = 0; i < cloud.persistencePairs.Count; i++)
            {
                var p = cloud.persistencePairs[i];
                if (p.dimension == 1)
                {
                    double left = 10 + p.start * 2;
                    double width = (p.end - p.start) * 2;
                    if (selectedBar == count)
                    {
                        g.FillRectangle(Brushes.DeepSkyBlue, (float)left, barcodeY + 15 * count, (float)width, 10);
                        selectedPositive = p.positive;
                        selectedNegative = p.negative;
                    }
                    else
                        g.FillRectangle(Brushes.BlueViolet, (float)left, barcodeY + 15 * count, (float)width, 10);
                    count++;
                }
            }

            g.DrawLine(circlePen, (int)(10 + radius * 2), barcodeY, (int)(10 + radius * 2), Bottom);

            if (selectedNegative != -1)
            {
                Simplex s = cloud.filtration[selectedNegative];
                Point2D p1 = cloud.GetVertex(s, 0);
                Point2D p2 = cloud.GetVertex(s, 1);
                Point2D p3 = cloud.GetVertex(s, 2);
                PointF[] points = { p1.ToPointF(), p2.ToPointF(), p3.ToPointF() };
                g.FillPolygon(Brushes.Plum, points);
            }

            if (selectedPositive != -1)
            {
                Simplex s = cloud.filtration[selectedPositive];
                Point2D p1 = cloud.GetVertex(s, 0);
                Point2D p2 = cloud.GetVertex(s, 1);
                pen.Color = Color.LimeGreen;
                pen.Width = 10;
                g.DrawLine(pen, (float)p1.x, (float)p1.y, (float)p2.x, (float)p2.y);
                pen.Color = Color.Black;
                pen.Width = 3;
            }
        }

        private int GetSelectedPoint(int x, int y)
        {
            selectedPoint = -1;
            double sqRadius = selectRadius * selectRadius;
            double minSqDist = sqRadius + 1;
            Point2D mouse = new Point2D(x, y);
            for (int i = 0; i < cloud.points.Count; i++)
            {
                Point2D p = cloud.points[i];
                double sqDist = mouse.SqDist(p);
                if (sqDist <= sqRadius && sqDist < minSqDist)
                {
                    minSqDist = sqDist;
                    selectedPoint = i;
                }
            }
            return selectedPoint;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    cloud = new PointCloud();
                    selectedPoint = movingPoint = selectedBar = -1;
                    cloud.ComputePersistentHomology(includeTriangles);
                    Invalidate();
                    break;
                case Keys.Tab:
                    includeTriangles = 3 - includeTriangles;
                    cloud.ComputePersistentHomology(includeTriangles);
                    Invalidate();
                    break;
            }
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                movingPoint = selectedPoint;
                if (selectedPoint == -1)
                {
                    movingPoint = cloud.points.Count;
                    cloud.Add(e.X, e.Y);
                    cloud.ComputePersistentHomology(includeTriangles);
                    Invalidate();
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (selectedPoint != -1 && movingPoint == -1)
                {
                    cloud.Remove(selectedPoint);
                    cloud.ComputePersistentHomology(includeTriangles);
                    Invalidate();
                }
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                movingPoint = -1;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (movingPoint != -1)
                {
                    cloud.Modify(movingPoint, e.X, e.Y);
                    cloud.ComputePersistentHomology(includeTriangles);
                    Invalidate();
                }
            }
            else movingPoint = -1;
            GetSelectedPoint(e.X, e.Y);
            int newSelectedBar = (e.Y - barcodeY + 15) / 15 - 1; // avoids rounding toward 0 in integer division
            if (newSelectedBar < 0 || newSelectedBar >= cloud.persistencePairs.Count)
                newSelectedBar = -1;
            if (newSelectedBar != selectedBar)
            {
                selectedBar = newSelectedBar;
                Invalidate();
            }
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            int newValue = hScrollBar1.Value;
            if (e.Delta > 0) newValue += hScrollBar1.LargeChange;
            if (e.Delta < 0) newValue -= hScrollBar1.LargeChange;
            newValue = Math.Max(hScrollBar1.Minimum, Math.Min(newValue, hScrollBar1.Maximum - hScrollBar1.LargeChange + 1));
            hScrollBar1.Value = newValue;
        }

        private void hScrollBar1_ValueChanged(object sender, EventArgs e)
        {
            Invalidate();
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            Invalidate();
        }
    }
}