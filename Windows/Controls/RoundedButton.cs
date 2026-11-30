using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;

namespace RDPShadow.Controls
{
    public class RoundedButton : Button
    {
        public int BorderRadius { get; set; } = 8;
        public Color BorderColor { get; set; } = Color.Transparent;
        public int BorderSize { get; set; } = 0;

        private bool _isHovered = false;
        private bool _isPressed = false;

        public RoundedButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.FromArgb(26, 115, 232);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Cursor = Cursors.Hand;
        }

        public override void NotifyDefault(bool value)
        {
            // Suppress default Windows button highlight ring
            base.NotifyDefault(false);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                _isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            _isPressed = false;
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            // Do NOT call base.OnPaint to prevent Windows from drawing standard white focus borders,
            // default button accent rectangles, or jagged OS edges!
            Graphics g = pevent.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Rectangle client = ClientRectangle;
            if (client.Width <= 0 || client.Height <= 0) return;

            // 1. Fill background with parent container color to avoid white/jagged corner pixels
            Color parentBg = Parent != null ? Parent.BackColor : BackColor;
            if (Parent is Panel pnl && pnl.Name == "panelOmnibox")
            {
                parentBg = Color.FromArgb(31, 31, 31);
            }

            using (SolidBrush bgBrush = new SolidBrush(parentBg))
            {
                g.FillRectangle(bgBrush, client);
            }

            // 2. Compute state-based button color
            Color fillCol = BackColor;
            if (!Enabled)
            {
                fillCol = Color.FromArgb(70, 72, 75);
            }
            else if (_isPressed)
            {
                fillCol = ControlPaint.Dark(BackColor, 0.15f);
            }
            else if (_isHovered)
            {
                fillCol = ControlPaint.Light(BackColor, 0.15f);
            }

            // 3. Draw smooth rounded rectangle
            Rectangle fillRect = new Rectangle(0, 0, client.Width - 1, client.Height - 1);
            int maxRadius = Math.Min(fillRect.Width, fillRect.Height) / 2;
            int radius = Math.Min(BorderRadius, maxRadius);

            if (radius > 1)
            {
                using (GraphicsPath path = GetFigurePath(fillRect, radius))
                {
                    using (SolidBrush fillBrush = new SolidBrush(fillCol))
                    {
                        g.FillPath(fillBrush, path);
                    }

                    if (BorderSize > 0 && BorderColor != Color.Transparent)
                    {
                        using (Pen penBorder = new Pen(BorderColor, BorderSize))
                        {
                            g.DrawPath(penBorder, path);
                        }
                    }
                }
            }
            else
            {
                using (SolidBrush fillBrush = new SolidBrush(fillCol))
                {
                    g.FillRectangle(fillBrush, fillRect);
                }

                if (BorderSize > 0 && BorderColor != Color.Transparent)
                {
                    using (Pen penBorder = new Pen(BorderColor, BorderSize))
                    {
                        g.DrawRectangle(penBorder, fillRect);
                    }
                }
            }

            // 4. Draw Image or Icon if set
            Rectangle textRect = client;
            if (Image != null)
            {
                int imgY = (client.Height - Image.Height) / 2;
                int imgX = 8;
                g.DrawImage(Image, imgX, imgY, Image.Width, Image.Height);
                textRect = new Rectangle(imgX + Image.Width + 4, 0, client.Width - (imgX + Image.Width + 8), client.Height);
            }

            // 5. Draw Button Text cleanly with ClearType, centered, zero focus rings
            if (!string.IsNullOrEmpty(Text))
            {
                Color textCol = Enabled ? ForeColor : Color.FromArgb(160, 160, 160);
                TextFormatFlags flags = TextFormatFlags.HorizontalCenter |
                                        TextFormatFlags.VerticalCenter |
                                        TextFormatFlags.NoPrefix |
                                        TextFormatFlags.SingleLine;

                if (Image != null)
                {
                    flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix;
                }

                TextRenderer.DrawText(g, Text, Font, textRect, textCol, flags);
            }
        }

        private static GraphicsPath GetFigurePath(Rectangle rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2f;
            if (d > rect.Height) d = rect.Height;
            if (d > rect.Width) d = rect.Width;

            path.StartFigure();
            path.AddArc(rect.X, rect.Y, d, d, 180, 90);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270, 90);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0, 90);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
