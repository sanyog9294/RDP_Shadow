using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace RDPShadow.Controls
{
    /// <summary>
    /// Utility to render a crisp, modern black-and-white / monochrome computer monitor icon.
    /// Used across DataGridViews, Tab Strips, and UI headers.
    /// </summary>
    public static class ComputerIconHelper
    {
        private static Bitmap _cachedGridIcon;
        private static readonly object _lock = new object();

        /// <summary>
        /// Draws a crisp vector computer monitor with screen, stand, and base.
        /// </summary>
        public static void DrawComputerIcon(Graphics g, Rectangle bounds, Color fgColor)
        {
            if (g == null || bounds.Width <= 0 || bounds.Height <= 0) return;

            var oldSmoothing = g.SmoothingMode;
            var oldPixelOffset = g.PixelOffsetMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            try
            {
                // Fit 16x16 coordinate space into target bounds
                int size = Math.Min(bounds.Width, bounds.Height);
                float scale = size / 16f;

                float x0 = bounds.X + (bounds.Width - size) / 2f;
                float y0 = bounds.Y + (bounds.Height - size) / 2f;

                using (Pen pen = new Pen(fgColor, Math.Max(1.1f, 1.25f * scale)))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;

                    // 1. Monitor Bezel (13 x 9.5 centered)
                    float monX = x0 + 1.5f * scale;
                    float monY = y0 + 1.5f * scale;
                    float monW = 13.0f * scale;
                    float monH = 9.0f * scale;
                    float radius = 1.2f * scale;

                    using (GraphicsPath path = new GraphicsPath())
                    {
                        path.AddArc(monX, monY, radius * 2, radius * 2, 180, 90);
                        path.AddLine(monX + radius, monY, monX + monW - radius, monY);
                        path.AddArc(monX + monW - radius * 2, monY, radius * 2, radius * 2, 270, 90);
                        path.AddLine(monX + monW, monY + radius, monX + monW, monY + monH - radius);
                        path.AddArc(monX + monW - radius * 2, monY + monH - radius * 2, radius * 2, radius * 2, 0, 90);
                        path.AddLine(monX + monW - radius, monY + monH, monX + radius, monY + monH);
                        path.AddArc(monX, monY + monH - radius * 2, radius * 2, radius * 2, 90, 90);
                        path.CloseFigure();

                        g.DrawPath(pen, path);
                    }

                    // 2. Stand Neck
                    float neckX = x0 + 8.0f * scale;
                    float neckY1 = monY + monH;
                    float neckY2 = y0 + 13.2f * scale;
                    g.DrawLine(pen, neckX, neckY1, neckX, neckY2);

                    // 3. Stand Base Plate
                    float baseX1 = x0 + 4.5f * scale;
                    float baseX2 = x0 + 11.5f * scale;
                    float baseY = neckY2;
                    g.DrawLine(pen, baseX1, baseY, baseX2, baseY);
                }
            }
            finally
            {
                g.SmoothingMode = oldSmoothing;
                g.PixelOffsetMode = oldPixelOffset;
            }
        }

        /// <summary>
        /// Draws a crisp, modern vector home icon (roof, eaves, walls, doorway) perfectly aligned with text.
        /// </summary>
        public static void DrawHomeIcon(Graphics g, Rectangle bounds, Color fgColor)
        {
            if (g == null || bounds.Width <= 0 || bounds.Height <= 0) return;

            var oldSmoothing = g.SmoothingMode;
            var oldPixelOffset = g.PixelOffsetMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            try
            {
                int size = Math.Min(bounds.Width, bounds.Height);
                float scale = size / 16f;

                float x0 = bounds.X + (bounds.Width - size) / 2f;
                float y0 = bounds.Y + (bounds.Height - size) / 2f;

                using (Pen pen = new Pen(fgColor, Math.Max(1.1f, 1.25f * scale)))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    pen.LineJoin = LineJoin.Round;

                    // 1. Roof: Triangle peak at (8, 2.5), eaves at (2.0, 7.8) and (14.0, 7.8)
                    PointF peak = new PointF(x0 + 8.0f * scale, y0 + 2.5f * scale);
                    PointF eaveLeft = new PointF(x0 + 2.0f * scale, y0 + 7.8f * scale);
                    PointF eaveRight = new PointF(x0 + 14.0f * scale, y0 + 7.8f * scale);

                    g.DrawLine(pen, eaveLeft, peak);
                    g.DrawLine(pen, peak, eaveRight);

                    // 2. House walls: from (3.8, 7.5) down to (3.8, 13.8), baseline to (12.2, 13.8), up to (12.2, 7.5)
                    float wallL = x0 + 3.8f * scale;
                    float wallR = x0 + 12.2f * scale;
                    float wallTop = y0 + 7.5f * scale;
                    float wallBottom = y0 + 13.8f * scale;

                    g.DrawLine(pen, wallL, wallTop, wallL, wallBottom);
                    g.DrawLine(pen, wallL, wallBottom, wallR, wallBottom);
                    g.DrawLine(pen, wallR, wallBottom, wallR, wallTop);

                    // 3. Centered Doorway: from (6.5, 13.8) up to (6.5, 9.8), across to (9.5, 9.8), down to (9.5, 13.8)
                    float doorL = x0 + 6.5f * scale;
                    float doorR = x0 + 9.5f * scale;
                    float doorTop = y0 + 9.8f * scale;
                    g.DrawLine(pen, doorL, wallBottom, doorL, doorTop);
                    g.DrawLine(pen, doorL, doorTop, doorR, doorTop);
                    g.DrawLine(pen, doorR, doorTop, doorR, wallBottom);
                }
            }
            finally
            {
                g.SmoothingMode = oldSmoothing;
                g.PixelOffsetMode = oldPixelOffset;
            }
        }

        /// <summary>
        /// Creates a 32-bit ARGB Bitmap of the computer monitor icon.
        /// </summary>
        public static Bitmap CreateComputerBitmap(int size, Color fgColor)
        {
            Bitmap bmp = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                DrawComputerIcon(g, new Rectangle(0, 0, size, size), fgColor);
            }
            return bmp;
        }

        public static Bitmap GetGridIcon()
        {
            if (_cachedGridIcon == null)
            {
                lock (_lock)
                {
                    if (_cachedGridIcon == null)
                    {
                        _cachedGridIcon = CreateComputerBitmap(16, Color.FromArgb(220, 224, 230));
                    }
                }
            }
            return _cachedGridIcon;
        }
    }
}
