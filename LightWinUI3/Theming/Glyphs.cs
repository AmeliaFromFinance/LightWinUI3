using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* Glyphs shared by several controls, e.g. the check box drawn inside lists and menus. */
    public static class Glyphs
    {
        public static void DrawCheckBox(Graphics graphics, RectangleF box, CheckState state, VisualState visualState, bool isEnabled, Color surface, float scale)
        {
            Palette palette = Theme.Palette;
            float radius = Rendering.ControlCornerRadius * scale;

            if (state == CheckState.Unchecked)
            {
                Color fill = isEnabled == false ? palette.ControlAltFillDisabled : visualState == VisualState.Pressed ? palette.ControlAltFillQuarternary : visualState == VisualState.PointerOver ? palette.ControlAltFillTertiary : palette.ControlAltFillSecondary;
                Color border = isEnabled == false || visualState == VisualState.Pressed ? palette.ControlStrongStrokeDisabled : palette.ControlStrongStrokeDefault;

                Rendering.FillRoundedRectangle(graphics, fill, box, radius);
                Rendering.DrawRoundedRectangle(graphics, border, box, radius, Math.Max(1f, scale));
                return;
            }

            Color accent = isEnabled == false ? palette.AccentDisabled : visualState == VisualState.Pressed ? palette.AccentTertiary : visualState == VisualState.PointerOver ? palette.AccentSecondary : palette.AccentDefault;
            Color glyph = isEnabled == false ? palette.TextOnAccentDisabled : visualState == VisualState.Pressed ? palette.TextOnAccentSecondary : palette.TextOnAccentPrimary;
            Color composedAccent = Rendering.Compose(accent, surface);

            Rendering.FillRoundedRectangle(graphics, accent, box, radius);

            if (state == CheckState.Checked)
            {
                Rendering.DrawCheckMark(graphics, box, Rendering.Compose(glyph, composedAccent), 1.5f * scale);
                return;
            }

            using (Pen pen = new Pen(Rendering.Compose(glyph, composedAccent), 1.5f * scale))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                float y = box.Y + box.Height / 2f;
                graphics.DrawLine(pen, box.X + box.Width * 0.3f, y, box.Right - box.Width * 0.3f, y);
            }
        }


        /* The small pill WinUI draws on the left of selected list, tree and navigation items. */
        public static void DrawSelectionIndicator(Graphics graphics, RectangleF item, bool isEnabled, float scale)
        {
            Palette palette = Theme.Palette;
            float height = Math.Min(16f * scale, item.Height - 4f * scale);
            RectangleF pill = new RectangleF(item.X, item.Y + (item.Height - height) / 2f, 3f * scale, height);

            Rendering.FillRoundedRectangle(graphics, isEnabled ? palette.AccentDefault : palette.AccentDisabled, pill, 1.5f * scale);
        }


        /* An item background with the optional item colors over it, null colors keep the theme's. */
        public static Color GetItemFill(bool isSelected, bool isHot, bool isPressed, bool isEnabled, ItemStateColors colors)
        {
            Color fill = GetItemFill(isSelected, isHot, isPressed, isEnabled);
            return colors == null ? fill : colors.Resolve(ColorStates.ForItem(isEnabled, isSelected, isPressed, isHot), fill);
        }


        /* An item text color with the optional item colors over it, null colors keep the theme's. */
        public static Color GetItemText(Color themeColor, bool isSelected, bool isHot, bool isPressed, bool isEnabled, ItemStateColors colors)
        {
            return colors == null ? themeColor : colors.Resolve(ColorStates.ForItem(isEnabled, isSelected, isPressed, isHot), themeColor);
        }


        public static void DrawSelectionIndicator(Graphics graphics, RectangleF item, bool isEnabled, float scale, SurfaceStateColors colors)
        {
            if (colors == null || colors.IsEmpty)
            {
                DrawSelectionIndicator(graphics, item, isEnabled, scale);
                return;
            }

            Palette palette = Theme.Palette;
            float height = Math.Min(16f * scale, item.Height - 4f * scale);
            RectangleF pill = new RectangleF(item.X, item.Y + (item.Height - height) / 2f, 3f * scale, height);
            Color color = colors.Resolve(ColorStates.ForSurface(isEnabled), isEnabled ? palette.AccentDefault : palette.AccentDisabled);

            Rendering.FillRoundedRectangle(graphics, color, pill, 1.5f * scale);
        }


        /* Item backgrounds of lists, trees and menus. */
        public static Color GetItemFill(bool isSelected, bool isHot, bool isPressed, bool isEnabled)
        {
            Palette palette = Theme.Palette;

            if (isEnabled == false)
                return isSelected ? palette.SubtleFillSecondary : Color.Transparent;

            if (isSelected)
                return isHot && isPressed == false ? palette.SubtleFillTertiary : palette.SubtleFillSecondary;

            if (isPressed)
                return palette.SubtleFillTertiary;

            return isHot ? palette.SubtleFillSecondary : Color.Transparent;
        }
    }
}
