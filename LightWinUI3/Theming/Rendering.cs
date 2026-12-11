using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* Implemented by containers that paint their own background, children compose their translucent colors over it. */
    public interface ILightSurface
    {
        Color SurfaceColor { get; }
    }


    public enum ChevronDirection
    {
        Up,
        Down,
        Left,
        Right,
    }






    public static class Rendering
    {
        public const float ControlCornerRadius = 4f;
        public const float OverlayCornerRadius = 8f;






        /* Alpha blends a translucent color over a solid background. */
        public static Color Compose(Color top, Color bottom)
        {
            if (top.A == 255)
                return top;

            float alpha = top.A / 255f;
            return Color.FromArgb
            (
                255,
                (int)Math.Round(top.R * alpha + bottom.R * (1f - alpha)),
                (int)Math.Round(top.G * alpha + bottom.G * (1f - alpha)),
                (int)Math.Round(top.B * alpha + bottom.B * (1f - alpha))
            );
        }


        public static Color BlendColors(Color from, Color to, float amount)
        {
            amount = Math.Max(0f, Math.Min(1f, amount));
            return Color.FromArgb
            (
                (int)Math.Round(from.A + (to.A - from.A) * amount),
                (int)Math.Round(from.R + (to.R - from.R) * amount),
                (int)Math.Round(from.G + (to.G - from.G) * amount),
                (int)Math.Round(from.B + (to.B - from.B) * amount)
            );
        }


        /* The solid color a control is painted over: the nearest surface, opaque back color or the window background. */
        public static Color GetSurfaceColor(Control control)
        {
            Control current = control;
            while (current != null)
            {
                ILightSurface surface = current as ILightSurface;
                if (surface != null)
                    return surface.SurfaceColor;

                if (current.BackColor.A == 255)
                    return current.BackColor;

                current = current.Parent;
            }

            return Theme.Palette.SolidBackgroundBase;
        }






        public static void Prepare(Graphics graphics)
        {
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        }


        public static GraphicsPath CreateRoundedRectangle(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float diameter = Math.Min(radius * 2f, Math.Min(rect.Width, rect.Height));

            if (diameter <= 0.5f)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, diameter, diameter, 180f, 90f);
            path.AddArc(rect.Right - diameter, rect.Y, diameter, diameter, 270f, 90f);
            path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - diameter, diameter, diameter, 90f, 90f);
            path.CloseFigure();
            return path;
        }


        public static void FillRoundedRectangle(Graphics graphics, Color color, RectangleF rect, float radius)
        {
            if (color.A == 0 || rect.Width <= 0f || rect.Height <= 0f)
                return;

            using (GraphicsPath path = CreateRoundedRectangle(rect, radius))
            using (SolidBrush brush = new SolidBrush(color))
            {
                graphics.FillPath(brush, path);
            }
        }


        /* The stroke is centered on the edge of the shape, so the rectangle is inset by half its width. */
        public static void DrawRoundedRectangle(Graphics graphics, Color color, RectangleF rect, float radius, float width)
        {
            if (color.A == 0 || width <= 0f)
                return;

            RectangleF inner = RectangleF.Inflate(rect, -width / 2f, -width / 2f);
            using (GraphicsPath path = CreateRoundedRectangle(inner, Math.Max(0f, radius - width / 2f)))
            using (Pen pen = new Pen(color, width))
            {
                graphics.DrawPath(pen, path);
            }
        }


        /*
            * WinUI controls get a border that is slightly darker at the bottom, which makes them look raised.
            * The second color only takes over on the last few pixels.
        */
        public static void DrawElevationBorder(Graphics graphics, RectangleF rect, float radius, Color top, Color bottom, float scale)
        {
            if (top.A == 0 && bottom.A == 0)
                return;

            float width = Math.Max(1f, (float)Math.Floor(scale));
            RectangleF inner = RectangleF.Inflate(rect, -width / 2f, -width / 2f);
            if (inner.Height <= 1f)
                return;

            using (GraphicsPath path = CreateRoundedRectangle(inner, Math.Max(0f, radius - width / 2f)))
            using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(rect.X, rect.Y - 1f, rect.Width, rect.Height + 2f), top, bottom, LinearGradientMode.Vertical))
            using (Pen pen = new Pen(brush, width))
            {
                float edge = Math.Max(0f, Math.Min(1f, 1f - 3f * scale / rect.Height));
                System.Drawing.Drawing2D.Blend blend = new System.Drawing.Drawing2D.Blend();
                blend.Positions = new float[] { 0f, edge, 1f };
                blend.Factors = new float[] { 0f, 0f, 1f };
                brush.Blend = blend;

                graphics.DrawPath(pen, path);
            }
        }


        /* Draws the bottom edge of a rounded rectangle only, used for the line under text boxes. */
        public static void DrawBottomEdge(Graphics graphics, Color color, RectangleF rect, float radius, float thickness)
        {
            if (color.A == 0)
                return;

            GraphicsState state = graphics.Save();
            graphics.SetClip(new RectangleF(rect.X, rect.Bottom - thickness, rect.Width, thickness));
            DrawRoundedRectangle(graphics, color, rect, radius, thickness);
            graphics.Restore(state);
        }


        /* Two rings drawn just inside the bounds, white over black in the dark theme and the other way around in the light one. */
        public static void DrawFocusVisual(Graphics graphics, RectangleF rect, float radius, float scale)
        {
            Palette palette = Theme.Palette;
            float outer = 2f * scale;
            float inner = 1f * scale;

            DrawRoundedRectangle(graphics, palette.FocusStrokeOuter, rect, radius + 2f * scale, outer);
            DrawRoundedRectangle(graphics, palette.FocusStrokeInner, RectangleF.Inflate(rect, -outer, -outer), radius, inner);
        }






        public static void DrawChevron(Graphics graphics, PointF center, float size, ChevronDirection direction, Color color, float width)
        {
            float half = size / 2f;
            float quarter = size / 4f;
            PointF[] points;

            switch (direction)
            {
                case ChevronDirection.Up:
                    points = new PointF[] { new PointF(center.X - half, center.Y + quarter), new PointF(center.X, center.Y - quarter), new PointF(center.X + half, center.Y + quarter) };
                    break;
                case ChevronDirection.Left:
                    points = new PointF[] { new PointF(center.X + quarter, center.Y - half), new PointF(center.X - quarter, center.Y), new PointF(center.X + quarter, center.Y + half) };
                    break;
                case ChevronDirection.Right:
                    points = new PointF[] { new PointF(center.X - quarter, center.Y - half), new PointF(center.X + quarter, center.Y), new PointF(center.X - quarter, center.Y + half) };
                    break;
                default:
                    points = new PointF[] { new PointF(center.X - half, center.Y - quarter), new PointF(center.X, center.Y + quarter), new PointF(center.X + half, center.Y - quarter) };
                    break;
            }

            using (Pen pen = new Pen(color, width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                graphics.DrawLines(pen, points);
            }
        }


        /* A check mark sized to a box of the given size, as drawn inside check boxes. */
        public static void DrawCheckMark(Graphics graphics, RectangleF box, Color color, float width)
        {
            PointF[] points = new PointF[]
            {
                new PointF(box.X + box.Width * 0.27f, box.Y + box.Height * 0.52f),
                new PointF(box.X + box.Width * 0.43f, box.Y + box.Height * 0.68f),
                new PointF(box.X + box.Width * 0.74f, box.Y + box.Height * 0.36f),
            };

            using (Pen pen = new Pen(color, width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                graphics.DrawLines(pen, points);
            }
        }


        public static void DrawCross(Graphics graphics, PointF center, float size, Color color, float width)
        {
            float half = size / 2f;
            using (Pen pen = new Pen(color, width))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                graphics.DrawLine(pen, center.X - half, center.Y - half, center.X + half, center.Y + half);
                graphics.DrawLine(pen, center.X - half, center.Y + half, center.X + half, center.Y - half);
            }
        }


        public static void FillCircle(Graphics graphics, Color color, PointF center, float radius)
        {
            if (color.A == 0 || radius <= 0f)
                return;

            using (SolidBrush brush = new SolidBrush(color))
            {
                graphics.FillEllipse(brush, center.X - radius, center.Y - radius, radius * 2f, radius * 2f);
            }
        }


        public static void DrawCircle(Graphics graphics, Color color, PointF center, float radius, float width)
        {
            if (color.A == 0 || radius <= 0f)
                return;

            float inner = radius - width / 2f;
            using (Pen pen = new Pen(color, width))
            {
                graphics.DrawEllipse(pen, center.X - inner, center.Y - inner, inner * 2f, inner * 2f);
            }
        }






        /*
            * GDI can't draw translucent text, so its color is composed over the background first.
            * GDI is used rather than GDI+ because it renders text exactly like the rest of Windows.
        */
        /* SystemColors.ControlText is the ForeColor WinForms controls start with, as a ForeColor it means the theme's color. */
        internal static bool IsDefaultTextColor(Color color)
        {
            return color.IsKnownColor && color.ToKnownColor() == KnownColor.ControlText;
        }


        /* Passed to DrawText to draw an ampersand as the underlined access key, by default it's drawn as it is. */
        internal const TextFormatFlags Mnemonic = (TextFormatFlags)0x40000000;


        public static void DrawText(Graphics graphics, string text, Font font, Rectangle bounds, Color color, Color background, TextFormatFlags flags)
        {
            if (string.IsNullOrEmpty(text))
                return;

            if ((flags & Mnemonic) == 0)
                flags |= TextFormatFlags.NoPrefix;

            TextRenderer.DrawText(graphics, text, font, bounds, Compose(color, background), (flags & ~Mnemonic) | TextFormatFlags.PreserveGraphicsClipping);
        }


        public static Size MeasureText(string text, Font font)
        {
            if (string.IsNullOrEmpty(text))
                return new Size(0, TextRenderer.MeasureText("A", font, Size.Empty, TextFormatFlags.NoPadding).Height);

            return TextRenderer.MeasureText(text, font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
        }
    }
}
