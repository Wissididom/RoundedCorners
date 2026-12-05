namespace RoundedCorners
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            System.Drawing.Drawing2D.GraphicsPath gp = new();
            int x = 0, y = 0, width = this.Width, height = this.Height, radius = 30;
            gp.AddLine(x + radius, y, x + width - radius, y);
            gp.AddArc(x + width - radius, y, radius, radius, 270, 90);
            gp.AddLine(x + width, y + radius, x + width, y + height - radius);
            gp.AddArc(x + width - radius, y + height - radius, radius, radius, 0, 90);
            gp.AddLine(x + width - radius, y + height, x + radius, y + height);
            gp.AddArc(x, y + height - radius, radius, radius, 90, 90);
            gp.AddLine(x, y + height - radius, x, y + radius);
            gp.AddArc(x, y, radius, radius, 180, 90);
            gp.CloseFigure();
            this.Region = new(gp);
            gp.Dispose();
        }
    }
}
