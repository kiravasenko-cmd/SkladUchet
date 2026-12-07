using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SkladUchet.Forms
{
    public class RoundedButton : Button
    {
        public int BorderRadius { get; set; } = 10;
        public Color BorderColor { get; set; } = Color.FromArgb(214, 190, 190);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle rect = new Rectangle(0, 0, Width, Height);
            GraphicsPath path = GetPath(rect, BorderRadius);
            this.Region = new Region(path);
            using (Pen pen = new Pen(BorderColor, 1))
                g.DrawPath(pen, path);
        }

        private GraphicsPath GetPath(Rectangle rect, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            float r2 = radius * 2f;
            path.AddArc(rect.X, rect.Y, r2, r2, 180, 90);
            path.AddArc(rect.Width - r2, rect.Y, r2, r2, 270, 90);
            path.AddArc(rect.Width - r2, rect.Height - r2, r2, r2, 0, 90);
            path.AddArc(rect.X, rect.Height - r2, r2, r2, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}