using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SkladUchet.Ui
{
    /// <summary>
    /// Простая столбчатая диаграмма (две серии) без внешних библиотек.
    /// Используется на главном экране для показа прихода и расхода по месяцам.
    /// </summary>
    public class BarChart : Control
    {
        public class Item
        {
            public string Label = "";
            public double First;
            public double Second;
        }

        private readonly List<Item> _items = new List<Item>();
        private string _firstName = "Приход";
        private string _secondName = "Расход";
        private string _emptyText = "Нет данных за выбранный период";

        public Color FirstColor { get; set; } = Color.FromArgb(74, 124, 96);
        public Color SecondColor { get; set; } = Color.FromArgb(160, 68, 68);

        public BarChart()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            BackColor = Color.White;
            Height = 210;
        }

        public void SetData(IEnumerable<Item> items, string firstName, string secondName)
        {
            _items.Clear();
            if (items != null) _items.AddRange(items);
            _firstName = firstName ?? "";
            _secondName = secondName ?? "";
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(BackColor);

            var plot = new RectangleF(46, 12, Math.Max(40, Width - 66), Math.Max(40, Height - 44));

            if (_items.Count == 0)
            {
                using (var brush = new SolidBrush(Color.FromArgb(138, 116, 118)))
                    g.DrawString(_emptyText, Font, brush, new PointF(10, Height / 2 - 10));
                return;
            }

            double max = 0;
            foreach (var it in _items)
            {
                max = Math.Max(max, it.First);
                max = Math.Max(max, it.Second);
            }
            if (max <= 0) max = 1;

            // Линии сетки и подписи оси Y
            using (var pen = new Pen(Color.FromArgb(235, 226, 226)))
            using (var brush = new SolidBrush(Color.FromArgb(138, 116, 118)))
            using (var small = new Font("Segoe UI", 7.5F))
            {
                for (int i = 0; i <= 4; i++)
                {
                    float y = plot.Bottom - (float)(plot.Height * i / 4.0);
                    g.DrawLine(pen, plot.Left, y, plot.Right, y);
                    double value = max * i / 4.0;
                    g.DrawString(Format(value), small, brush, new PointF(2, y - 8));
                }
            }

            float slot = (float)plot.Width / _items.Count;
            float barWidth = Math.Max(3f, (slot - 10f) / 2f);

            for (int i = 0; i < _items.Count; i++)
            {
                var it = _items[i];
                float x0 = plot.Left + i * slot + (slot - barWidth * 2 - 4) / 2f;

                float h1 = (float)(it.First / max * plot.Height);
                float h2 = (float)(it.Second / max * plot.Height);

                DrawBar(g, new RectangleF(x0, plot.Bottom - h1, barWidth, h1), FirstColor);
                DrawBar(g, new RectangleF(x0 + barWidth + 4, plot.Bottom - h2, barWidth, h2), SecondColor);

                using (var brush = new SolidBrush(Color.FromArgb(90, 74, 76)))
                using (var small = new Font("Segoe UI", 7.5F))
                    g.DrawString(it.Label, small, brush, new PointF(x0, plot.Bottom + 4));
            }

            DrawLegend(g);
        }

        private void DrawBar(Graphics g, RectangleF rect, Color color)
        {
            if (rect.Height <= 0) return;
            using (var brush = new LinearGradientBrush(rect, Color.FromArgb(Math.Min(255, color.R + 30), Math.Min(255, color.G + 30), Math.Min(255, color.B + 30)), color, LinearGradientMode.Vertical))
                g.FillRectangle(brush, rect);
        }

        private void DrawLegend(Graphics g)
        {
            using (var small = new Font("Segoe UI", 8F))
            using (var brush = new SolidBrush(Color.FromArgb(90, 74, 76)))
            {
                int x = Width - 150;
                using (var first = new SolidBrush(FirstColor))
                    g.FillRectangle(first, x, 8, 9, 9);
                g.DrawString(_firstName, small, brush, x + 13, 5);
                x += 15 + (int)g.MeasureString(_firstName, small).Width;
                using (var second = new SolidBrush(SecondColor))
                    g.FillRectangle(second, x, 8, 9, 9);
                g.DrawString(_secondName, small, brush, x + 13, 5);
            }
        }

        private static string Format(double value)
        {
            if (value >= 1000) return (value / 1000).ToString("0.#") + "k";
            return value.ToString("0");
        }
    }
}
