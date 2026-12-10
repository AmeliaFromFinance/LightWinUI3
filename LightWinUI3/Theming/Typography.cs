using System;
using System.Collections.Generic;
using System.Drawing;






namespace LightWinUI3
{
    /* The WinUI type ramp, Inherit keeps the font of the control. */
    public enum TextStyle
    {
        Inherit,
        Caption,
        Body,
        BodyStrong,
        BodyLarge,
        Subtitle,
        Title,
        TitleLarge,
        Display,
    }






    public static class Typography
    {
        private static readonly Dictionary<TextStyle, Font> fonts = new Dictionary<TextStyle, Font>();
        private static string textFamily = null;
        private static string strongFamily = null;
        private static string displayFamily = null;
        private static bool isStrongBold = false;


        /*
            * Windows 11 ships Segoe UI Variable, Windows Vista to 10 ship Segoe UI.
            * Under Wine neither is installed, the system dialog font is used instead.
        */
        private static void ResolveFamilies()
        {
            if (textFamily != null)
                return;

            string fallback = SystemFonts.MessageBoxFont.FontFamily.Name;

            textFamily = FindFamily("Segoe UI Variable Text", "Segoe UI", fallback);
            displayFamily = FindFamily("Segoe UI Variable Display Semibold", "Segoe UI Semibold", null);
            strongFamily = FindFamily("Segoe UI Variable Text Semibold", "Segoe UI Semibold", null);

            if (strongFamily == null)
            {
                strongFamily = textFamily;
                isStrongBold = true;
            }

            if (displayFamily == null)
                displayFamily = strongFamily;
        }


        private static string FindFamily(params string[] names)
        {
            foreach (string name in names)
            {
                if (name == null)
                    continue;

                try
                {
                    using (FontFamily family = new FontFamily(name))
                    {
                        if (string.Equals(family.Name, name, StringComparison.OrdinalIgnoreCase))
                            return family.Name;
                    }
                }
                catch (ArgumentException)
                {
                    /* Not installed. */
                }
            }

            return null;
        }






        public static Font Body
        {
            get { return GetFont(TextStyle.Body); }
        }


        public static Font GetFont(TextStyle style)
        {
            if (style == TextStyle.Inherit)
                style = TextStyle.Body;

            Font font;
            if (fonts.TryGetValue(style, out font))
                return font;

            ResolveFamilies();
            font = CreateFont(style);
            fonts[style] = font;
            return font;
        }


        /* WinUI sizes in pixels at 96 DPI converted to points: Caption 12, Body 14, Body large 18, Subtitle 20, Title 28, Title large 40, Display 68. */
        private static Font CreateFont(TextStyle style)
        {
            switch (style)
            {
                case TextStyle.Caption:
                    return new Font(textFamily, 9f, FontStyle.Regular);
                case TextStyle.BodyStrong:
                    return CreateStrongFont(strongFamily, 10.5f);
                case TextStyle.BodyLarge:
                    return new Font(textFamily, 13.5f, FontStyle.Regular);
                case TextStyle.Subtitle:
                    return CreateStrongFont(displayFamily, 15f);
                case TextStyle.Title:
                    return CreateStrongFont(displayFamily, 21f);
                case TextStyle.TitleLarge:
                    return CreateStrongFont(displayFamily, 30f);
                case TextStyle.Display:
                    return CreateStrongFont(displayFamily, 51f);
                default:
                    return new Font(textFamily, 10.5f, FontStyle.Regular);
            }
        }


        private static Font CreateStrongFont(string family, float size)
        {
            return new Font(family, size, isStrongBold ? FontStyle.Bold : FontStyle.Regular);
        }
    }
}
