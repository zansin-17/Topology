namespace Homology
{
    public partial class Form1 : Form
    {
        static Complex com1 = new SimplicialComplex(SimplicialComplex.Klein_bottle);
        static Complex com2 = new CellComplex(CellComplex.Klein_bottle);

        Font panelFont = new Font(FontFamily.GenericMonospace, 32, FontStyle.Bold, GraphicsUnit.Pixel);
        Brush fontBrush = new SolidBrush(Color.Black);

        StringFormat panelFormat = new StringFormat()
        {
            Alignment = StringAlignment.Near,
            LineAlignment = StringAlignment.Near
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.DrawString(com1.ToString() + "\n\n--------------------\n\n" + com2.ToString(), panelFont, fontBrush, 10, 10, panelFormat);
        }
    }

}