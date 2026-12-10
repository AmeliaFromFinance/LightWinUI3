using System;
using System.Drawing;






namespace LightWinUI3
{
    /*
        * Colors follow the WinUI 3 theme resources of the same names.
        * Many of them are translucent, Rendering.Compose() turns them into the solid color they produce over a background.
    */
    public sealed class Palette
    {
        public bool IsDark { get; private set; }


        public Color TextPrimary { get; private set; }
        public Color TextSecondary { get; private set; }
        public Color TextTertiary { get; private set; }
        public Color TextDisabled { get; private set; }

        public Color TextOnAccentPrimary { get; private set; }
        public Color TextOnAccentSecondary { get; private set; }
        public Color TextOnAccentDisabled { get; private set; }

        public Color AccentTextPrimary { get; private set; }
        public Color AccentTextSecondary { get; private set; }
        public Color AccentTextTertiary { get; private set; }


        public Color AccentDefault { get; private set; }
        public Color AccentSecondary { get; private set; }
        public Color AccentTertiary { get; private set; }
        public Color AccentDisabled { get; private set; }


        public Color ControlFillDefault { get; private set; }
        public Color ControlFillSecondary { get; private set; }
        public Color ControlFillTertiary { get; private set; }
        public Color ControlFillDisabled { get; private set; }
        public Color ControlFillInputActive { get; private set; }

        public Color ControlStrokeDefault { get; private set; }
        public Color ControlStrokeSecondary { get; private set; }
        public Color ControlStrokeOnAccentDefault { get; private set; }
        public Color ControlStrokeOnAccentSecondary { get; private set; }

        public Color ControlStrongStrokeDefault { get; private set; }
        public Color ControlStrongStrokeDisabled { get; private set; }
        public Color ControlStrongFillDefault { get; private set; }
        public Color ControlStrongFillDisabled { get; private set; }

        public Color ControlAltFillSecondary { get; private set; }
        public Color ControlAltFillTertiary { get; private set; }
        public Color ControlAltFillQuarternary { get; private set; }
        public Color ControlAltFillDisabled { get; private set; }

        public Color ControlSolidFill { get; private set; }


        public Color SubtleFillSecondary { get; private set; }
        public Color SubtleFillTertiary { get; private set; }


        public Color SolidBackgroundBase { get; private set; }
        public Color SolidBackgroundSecondary { get; private set; }
        public Color SolidBackgroundTertiary { get; private set; }
        public Color LayerFill { get; private set; }
        public Color CardBackground { get; private set; }
        public Color CardBackgroundSecondary { get; private set; }
        public Color CardStroke { get; private set; }
        public Color DividerStroke { get; private set; }

        public Color FlyoutBackground { get; private set; }
        public Color FlyoutStroke { get; private set; }

        public Color FocusStrokeOuter { get; private set; }
        public Color FocusStrokeInner { get; private set; }


        public Color Critical { get; private set; }
        public Color CriticalBackground { get; private set; }
        public Color Success { get; private set; }
        public Color SuccessBackground { get; private set; }
        public Color Caution { get; private set; }
        public Color CautionBackground { get; private set; }
        public Color AttentionBackground { get; private set; }






        private Palette()
        {
        }


        private static Color Argb(uint value)
        {
            return Color.FromArgb(unchecked((int)value));
        }


        private static Color WithAlpha(Color color, int alpha)
        {
            return Color.FromArgb(alpha, color.R, color.G, color.B);
        }


        private static Color Mix(Color color, Color target, float amount)
        {
            return Color.FromArgb
            (
                255,
                (int)Math.Round(color.R + (target.R - color.R) * amount),
                (int)Math.Round(color.G + (target.G - color.G) * amount),
                (int)Math.Round(color.B + (target.B - color.B) * amount)
            );
        }


        /* A custom accent replaces the default one, hover and pressed shades are the same color with less opacity, as in WinUI. */
        private void ApplyAccent(Color accent, bool isCustom)
        {
            this.AccentDefault = accent;
            this.AccentSecondary = WithAlpha(accent, 0xE6);
            this.AccentTertiary = WithAlpha(accent, 0xCC);

            if (isCustom == false)
                return;

            double luminance = (0.2126 * accent.R + 0.7152 * accent.G + 0.0722 * accent.B) / 255.0;
            bool isAccentLight = luminance > 0.5;

            this.TextOnAccentPrimary = isAccentLight ? Color.Black : Color.White;
            this.TextOnAccentSecondary = isAccentLight ? Argb(0x80000000) : Argb(0xB3FFFFFF);

            this.AccentTextPrimary = this.IsDark ? Mix(accent, Color.White, 0.45f) : Mix(accent, Color.Black, 0.30f);
            this.AccentTextSecondary = WithAlpha(this.AccentTextPrimary, 0xCC);
            this.AccentTextTertiary = WithAlpha(this.AccentTextPrimary, 0x99);
        }






        public static Palette CreateDark(Color? accent)
        {
            Palette palette = new Palette();
            palette.IsDark = true;

            palette.TextPrimary = Argb(0xFFFFFFFF);
            palette.TextSecondary = Argb(0xC5FFFFFF);
            palette.TextTertiary = Argb(0x87FFFFFF);
            palette.TextDisabled = Argb(0x5DFFFFFF);

            palette.TextOnAccentPrimary = Argb(0xFF000000);
            palette.TextOnAccentSecondary = Argb(0x80000000);
            palette.TextOnAccentDisabled = Argb(0x87FFFFFF);

            palette.AccentTextPrimary = Argb(0xFF99EBFF);
            palette.AccentTextSecondary = Argb(0xCC99EBFF);
            palette.AccentTextTertiary = Argb(0x9960CDFF);

            palette.AccentDisabled = Argb(0x28FFFFFF);

            palette.ControlFillDefault = Argb(0x0FFFFFFF);
            palette.ControlFillSecondary = Argb(0x15FFFFFF);
            palette.ControlFillTertiary = Argb(0x08FFFFFF);
            palette.ControlFillDisabled = Argb(0x0BFFFFFF);
            palette.ControlFillInputActive = Argb(0xB31E1E1E);

            palette.ControlStrokeDefault = Argb(0x12FFFFFF);
            palette.ControlStrokeSecondary = Argb(0x18FFFFFF);
            palette.ControlStrokeOnAccentDefault = Argb(0x14FFFFFF);
            palette.ControlStrokeOnAccentSecondary = Argb(0x23000000);

            palette.ControlStrongStrokeDefault = Argb(0x8BFFFFFF);
            palette.ControlStrongStrokeDisabled = Argb(0x28FFFFFF);
            palette.ControlStrongFillDefault = Argb(0x8BFFFFFF);
            palette.ControlStrongFillDisabled = Argb(0x3FFFFFFF);

            palette.ControlAltFillSecondary = Argb(0x19000000);
            palette.ControlAltFillTertiary = Argb(0x0BFFFFFF);
            palette.ControlAltFillQuarternary = Argb(0x12FFFFFF);
            palette.ControlAltFillDisabled = Argb(0x00FFFFFF);

            palette.ControlSolidFill = Argb(0xFF454545);

            palette.SubtleFillSecondary = Argb(0x0FFFFFFF);
            palette.SubtleFillTertiary = Argb(0x0AFFFFFF);

            palette.SolidBackgroundBase = Argb(0xFF202020);
            palette.SolidBackgroundSecondary = Argb(0xFF1C1C1C);
            palette.SolidBackgroundTertiary = Argb(0xFF282828);
            palette.LayerFill = Argb(0x4C3A3A3A);
            palette.CardBackground = Argb(0x0DFFFFFF);
            palette.CardBackgroundSecondary = Argb(0x08FFFFFF);
            palette.CardStroke = Argb(0x19000000);
            palette.DividerStroke = Argb(0x15FFFFFF);

            palette.FlyoutBackground = Argb(0xFF2C2C2C);
            palette.FlyoutStroke = Argb(0xFF1A1A1A);

            palette.FocusStrokeOuter = Argb(0xFFFFFFFF);
            palette.FocusStrokeInner = Argb(0xB3000000);

            palette.Critical = Argb(0xFFFF99A4);
            palette.CriticalBackground = Argb(0xFF442726);
            palette.Success = Argb(0xFF6CCB5F);
            palette.SuccessBackground = Argb(0xFF393D1B);
            palette.Caution = Argb(0xFFFCE100);
            palette.CautionBackground = Argb(0xFF433519);
            palette.AttentionBackground = Argb(0x08FFFFFF);

            palette.ApplyAccent(accent ?? Argb(0xFF60CDFF), accent.HasValue);
            return palette;
        }


        /* The dark theme on pure black, for OLED screens: backgrounds turn black and the edges of layered surfaces get a little brighter to stay visible. */
        public static Palette CreateBlack(Color? accent)
        {
            Palette palette = CreateDark(accent);

            palette.ControlFillInputActive = Argb(0xFF000000);
            palette.ControlSolidFill = Argb(0xFF2E2E2E);

            palette.SolidBackgroundBase = Argb(0xFF000000);
            palette.SolidBackgroundSecondary = Argb(0xFF000000);
            palette.SolidBackgroundTertiary = Argb(0xFF0F0F0F);
            palette.LayerFill = Argb(0x4C1C1C1C);
            palette.CardBackground = Argb(0x0AFFFFFF);
            palette.CardBackgroundSecondary = Argb(0x05FFFFFF);
            palette.CardStroke = Argb(0x17FFFFFF);
            palette.DividerStroke = Argb(0x17FFFFFF);

            palette.FlyoutBackground = Argb(0xFF121212);
            palette.FlyoutStroke = Argb(0xFF2A2A2A);

            palette.CriticalBackground = Argb(0xFF2E1615);
            palette.SuccessBackground = Argb(0xFF1D2410);
            palette.CautionBackground = Argb(0xFF2B210E);

            return palette;
        }


        public static Palette CreateLight(Color? accent)
        {
            Palette palette = new Palette();
            palette.IsDark = false;

            palette.TextPrimary = Argb(0xE4000000);
            palette.TextSecondary = Argb(0x9E000000);
            palette.TextTertiary = Argb(0x72000000);
            palette.TextDisabled = Argb(0x5C000000);

            palette.TextOnAccentPrimary = Argb(0xFFFFFFFF);
            palette.TextOnAccentSecondary = Argb(0xB3FFFFFF);
            palette.TextOnAccentDisabled = Argb(0xFFFFFFFF);

            palette.AccentTextPrimary = Argb(0xFF003E92);
            palette.AccentTextSecondary = Argb(0xFF001A68);
            palette.AccentTextTertiary = Argb(0xFF005FB8);

            palette.AccentDisabled = Argb(0x37000000);

            palette.ControlFillDefault = Argb(0xB3FFFFFF);
            palette.ControlFillSecondary = Argb(0x80F9F9F9);
            palette.ControlFillTertiary = Argb(0x4DF9F9F9);
            palette.ControlFillDisabled = Argb(0x4DF9F9F9);
            palette.ControlFillInputActive = Argb(0xFFFFFFFF);

            palette.ControlStrokeDefault = Argb(0x0F000000);
            palette.ControlStrokeSecondary = Argb(0x29000000);
            palette.ControlStrokeOnAccentDefault = Argb(0x14FFFFFF);
            palette.ControlStrokeOnAccentSecondary = Argb(0x66000000);

            palette.ControlStrongStrokeDefault = Argb(0x72000000);
            palette.ControlStrongStrokeDisabled = Argb(0x37000000);
            palette.ControlStrongFillDefault = Argb(0x72000000);
            palette.ControlStrongFillDisabled = Argb(0x51000000);

            palette.ControlAltFillSecondary = Argb(0x06000000);
            palette.ControlAltFillTertiary = Argb(0x0F000000);
            palette.ControlAltFillQuarternary = Argb(0x18000000);
            palette.ControlAltFillDisabled = Argb(0x00FFFFFF);

            palette.ControlSolidFill = Argb(0xFFFFFFFF);

            palette.SubtleFillSecondary = Argb(0x09000000);
            palette.SubtleFillTertiary = Argb(0x06000000);

            palette.SolidBackgroundBase = Argb(0xFFF3F3F3);
            palette.SolidBackgroundSecondary = Argb(0xFFEEEEEE);
            palette.SolidBackgroundTertiary = Argb(0xFFF9F9F9);
            palette.LayerFill = Argb(0x80FFFFFF);
            palette.CardBackground = Argb(0xB3FFFFFF);
            palette.CardBackgroundSecondary = Argb(0x80F6F6F6);
            palette.CardStroke = Argb(0x0F000000);
            palette.DividerStroke = Argb(0x0F000000);

            palette.FlyoutBackground = Argb(0xFFF9F9F9);
            palette.FlyoutStroke = Argb(0xFFE5E5E5);

            palette.FocusStrokeOuter = Argb(0xE4000000);
            palette.FocusStrokeInner = Argb(0xB3FFFFFF);

            palette.Critical = Argb(0xFFC42B1C);
            palette.CriticalBackground = Argb(0xFFFDE7E9);
            palette.Success = Argb(0xFF0F7B0F);
            palette.SuccessBackground = Argb(0xFFDFF6DD);
            palette.Caution = Argb(0xFF9D5D00);
            palette.CautionBackground = Argb(0xFFFFF4CE);
            palette.AttentionBackground = Argb(0x80F6F6F6);

            palette.ApplyAccent(accent ?? Argb(0xFF005FB8), accent.HasValue);
            return palette;
        }
    }
}
