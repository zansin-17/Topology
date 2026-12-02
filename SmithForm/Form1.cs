using System.Numerics;

namespace SmithForm
{
    public partial class Form1 : Form
    {
        /*IntMatrix A = new IntMatrix(new int[,] {
            {1, 2, 3},
            {2, 3, 6},
            {3, 6, 12},
            {6, 9, 15}
        });*/

        IntMatrix A = new IntMatrix(new int[,] {
            {2, 1, 2},
            {5, 0, 4},
            {0, 2, 0},
            {0, 0, 8}
        });

        /*IntMatrix A = new IntMatrix(new int[,] {
            {9, 0, 0},
            {0, 7, 0},
            {0, 0, 3}
        });*/

        IntMatrix B, S, T, Si, Ti;

        private static FontFamily font1 = FontFamily.GenericMonospace;
        Font panelFont = new Font(font1, 40, FontStyle.Bold, GraphicsUnit.Pixel);
        Brush fontBrush = new SolidBrush(Color.Black);

        StringFormat panelFormat = new StringFormat()
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Near
        };

        public Form1()
        {
            B = A.Clone();
            (S, T, Si, Ti) = B.SmithForm();
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.DrawString("A =\n" + A.ToString(), panelFont, fontBrush, 10, 10, panelFormat);
            g.DrawString("S =\n" + S.ToString(), panelFont, fontBrush, 510, 10, panelFormat);
            g.DrawString("B =\n" + B.ToString(), panelFont, fontBrush, 1010, 10, panelFormat);
            g.DrawString("T =\n" + T.ToString(), panelFont, fontBrush, 1510, 10, panelFormat);
            g.DrawString("S * B * T =\n" + (S * B * T).ToString(), panelFont, fontBrush, 10, 500, panelFormat);
            g.DrawString("Si * A * Ti =\n" + (Si * A * Ti).ToString(), panelFont, fontBrush, 510, 500, panelFormat);
        }
    }
}