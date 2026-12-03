using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace LagrangeApp
{
    /// <summary>Белая карточка со скруглёнными углами.</summary>
    public class CardPanel : Panel
    {
        public CardPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : SystemColors.Control);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = RoundedRect(rect, 18))
            using (var fill = new SolidBrush(Color.White))
            using (var pen = new Pen(Color.FromArgb(228, 231, 242)))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }
            base.OnPaint(e);
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var p = new GraphicsPath();
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    /// <summary>Рисует график полинома, исходной функции, узлов и точки p (без внешних библиотек).</summary>
    public class PlotPanel : Panel
    {
        private double[] _nodeX, _nodeY;
        private double? _px, _pPoly, _pExact;
        private Func<double, double> _poly, _exact;

        private readonly Font _small = new Font("Segoe UI", 8.5f);
        private static readonly CultureInfo Ru = new CultureInfo("ru-RU");

        public PlotPanel()
        {
            DoubleBuffered = true;
            BackColor = Color.White;
        }

        public void SetData(double[] nodeX, double[] nodeY, double px,
                            Func<double, double> poly, Func<double, double> exact)
        {
            _nodeX = nodeX;
            _nodeY = nodeY;
            _px = px;
            _poly = poly;
            _exact = exact;
            _pPoly = poly(px);
            _pExact = exact != null ? exact(px) : (double?)null;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            if (_nodeX == null || _poly == null)
            {
                using (var br = new SolidBrush(Color.FromArgb(160, 166, 190)))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                    g.DrawString("График появится после нажатия «Вычислить»", _small, br, ClientRectangle, sf);
                return;
            }

            var area = new Rectangle(58, 18, Width - 58 - 22, Height - 18 - 42);
            if (area.Width < 60 || area.Height < 60) return;

            double xmin = _nodeX.Min(), xmax = _nodeX.Max();
            if (_px.HasValue) { xmin = Math.Min(xmin, _px.Value); xmax = Math.Max(xmax, _px.Value); }
            double padX = (xmax - xmin) * 0.05;
            if (padX <= 0) padX = 1;
            xmin -= padX; xmax += padX;

            const int N = 300;
            var xs = new double[N + 1];
            var yp = new double[N + 1];
            var yf = new double[N + 1];
            for (int i = 0; i <= N; i++)
            {
                xs[i] = xmin + (xmax - xmin) * i / N;
                yp[i] = _poly(xs[i]);
                yf[i] = _exact != null ? _exact(xs[i]) : double.NaN;
            }

            var all = new List<double>();
            all.AddRange(yp.Where(IsOk));
            all.AddRange(yf.Where(IsOk));
            all.AddRange(_nodeY.Where(IsOk));
            if (all.Count == 0) return;
            double ymin = all.Min(), ymax = all.Max();
            double padY = (ymax - ymin) * 0.12;
            if (padY <= 0) padY = 1;
            ymin -= padY; ymax += padY;

            Func<double, float> mx = x => area.Left + (float)((x - xmin) / (xmax - xmin) * area.Width);
            Func<double, float> my = y => area.Bottom - (float)((y - ymin) / (ymax - ymin) * area.Height);

            // сетка и подписи
            using (var gridPen = new Pen(Color.FromArgb(236, 239, 247)))
            using (var txt = new SolidBrush(Color.FromArgb(130, 138, 165)))
            {
                for (int i = 0; i <= 5; i++)
                {
                    double yv = ymin + (ymax - ymin) * i / 5;
                    float py = my(yv);
                    g.DrawLine(gridPen, area.Left, py, area.Right, py);
                    var s = yv.ToString("0.###", Ru);
                    var sz = g.MeasureString(s, _small);
                    g.DrawString(s, _small, txt, area.Left - sz.Width - 4, py - sz.Height / 2);

                    double xv = xmin + (xmax - xmin) * i / 5;
                    float px = mx(xv);
                    g.DrawLine(gridPen, px, area.Top, px, area.Bottom);
                    var sx = xv.ToString("0.##", Ru);
                    var szx = g.MeasureString(sx, _small);
                    g.DrawString(sx, _small, txt, px - szx.Width / 2, area.Bottom + 6);
                }
            }

            // кривые
            g.SetClip(area);
            if (_exact != null)
                using (var pen = new Pen(Color.FromArgb(72, 187, 170), 2.4f) { DashStyle = DashStyle.Dash })
                    DrawCurve(g, pen, xs, yf, mx, my);
            using (var pen = new Pen(Color.FromArgb(124, 108, 230), 2.8f) { LineJoin = LineJoin.Round })
                DrawCurve(g, pen, xs, yp, mx, my);
            g.ResetClip();

            // вертикаль в точке p
            if (_px.HasValue && _pPoly.HasValue && IsOk(_pPoly.Value))
            {
                float fx = mx(_px.Value);
                using (var pen = new Pen(Color.FromArgb(240, 150, 120), 1.4f) { DashStyle = DashStyle.Dot })
                    g.DrawLine(pen, fx, area.Bottom, fx, my(_pPoly.Value));
                DrawDot(g, fx, my(_pPoly.Value), 6, Color.FromArgb(240, 150, 120));
                if (_pExact.HasValue && IsOk(_pExact.Value))
                    DrawDot(g, fx, my(_pExact.Value), 5, Color.FromArgb(72, 187, 170));
            }

            // узлы
            for (int i = 0; i < _nodeX.Length; i++)
                if (IsOk(_nodeY[i]))
                    DrawDot(g, mx(_nodeX[i]), my(_nodeY[i]), 6, Color.FromArgb(94, 80, 200));

            // рамка осей
            using (var axis = new Pen(Color.FromArgb(205, 210, 228)))
                g.DrawRectangle(axis, area);

            DrawLegend(g, area);
        }

        private void DrawLegend(Graphics g, Rectangle area)
        {
            var items = new List<KeyValuePair<string, Color>>();
            items.Add(new KeyValuePair<string, Color>("P(x) — полином Лагранжа", Color.FromArgb(124, 108, 230)));
            if (_exact != null) items.Add(new KeyValuePair<string, Color>("f(x) — функция", Color.FromArgb(72, 187, 170)));
            items.Add(new KeyValuePair<string, Color>("узлы", Color.FromArgb(94, 80, 200)));
            items.Add(new KeyValuePair<string, Color>("точка p", Color.FromArgb(240, 150, 120)));

            float x = area.Left + 12, y = area.Top + 10;
            using (var txt = new SolidBrush(Color.FromArgb(90, 98, 130)))
            using (var bg = new SolidBrush(Color.FromArgb(235, 255, 255, 255)))
            {
                g.FillRectangle(bg, area.Left + 6, area.Top + 4, 190, items.Count * 20 + 10);
                foreach (var it in items)
                {
                    using (var b = new SolidBrush(it.Value))
                        g.FillEllipse(b, x, y + 4, 9, 9);
                    g.DrawString(it.Key, _small, txt, x + 16, y);
                    y += 20;
                }
            }
        }

        private static void DrawDot(Graphics g, float x, float y, float r, Color c)
        {
            using (var b = new SolidBrush(c))
            using (var p = new Pen(Color.White, 2f))
            {
                g.FillEllipse(b, x - r, y - r, r * 2, r * 2);
                g.DrawEllipse(p, x - r, y - r, r * 2, r * 2);
            }
        }

        private static void DrawCurve(Graphics g, Pen pen, double[] xs, double[] ys,
                                      Func<double, float> mx, Func<double, float> my)
        {
            var seg = new List<PointF>();
            for (int i = 0; i < xs.Length; i++)
            {
                if (IsOk(ys[i]))
                    seg.Add(new PointF(mx(xs[i]), my(ys[i])));
                else
                {
                    if (seg.Count > 1) g.DrawLines(pen, seg.ToArray());
                    seg.Clear();
                }
            }
            if (seg.Count > 1) g.DrawLines(pen, seg.ToArray());
        }

        private static bool IsOk(double v)
        {
            return !double.IsNaN(v) && !double.IsInfinity(v) && Math.Abs(v) < 1e9;
        }
    }
}
