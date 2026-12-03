using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Lab6
{
    internal static class Gfx
    {
        public static GraphicsPath Round(Rectangle r, int radius)
        {
            int d = Math.Max(2, radius * 2);
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    /// <summary>Белая скруглённая «карточка» с мягкой голубой тенью.</summary>
    public class RoundedPanel : Panel
    {
        [DefaultValue(22)]
        public int Radius { get; set; } = 22;

        public RoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            for (int i = 4; i >= 1; i--)   // мягкая тень
            {
                using (var path = Gfx.Round(new Rectangle(i, i + 1, Width - 6, Height - 6), Radius))
                using (var br = new SolidBrush(Color.FromArgb(12, 59, 130, 246)))
                    g.FillPath(br, path);
            }
            using (var path = Gfx.Round(new Rectangle(0, 0, Width - 6, Height - 6), Radius))
            using (var br = new SolidBrush(Color.White))
            using (var pen = new Pen(Color.FromArgb(219, 234, 254), 1.5f))
            {
                g.FillPath(br, path);
                g.DrawPath(pen, path);
            }
        }
    }

    /// <summary>Скруглённая кнопка с эффектом наведения.</summary>
    public class RoundedButton : Button
    {
        private bool _hover;
        private Color _fill = Color.FromArgb(59, 130, 246);
        private Color _hoverColor = Color.FromArgb(37, 99, 235);

        public int Radius { get; set; } = 14;
        public Color CornerColor { get; set; } = Color.White;

        public Color FillColor { get { return _fill; } set { _fill = value; Invalidate(); } }
        public Color HoverColor { get { return _hoverColor; } set { _hoverColor = value; Invalidate(); } }

        public RoundedButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
            ForeColor = Color.White;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; Invalidate(); base.OnMouseLeave(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(CornerColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = Gfx.Round(new Rectangle(0, 0, Width - 1, Height - 1), Radius))
            using (var br = new SolidBrush(_hover ? _hoverColor : _fill))
                g.FillPath(br, path);
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }
}
