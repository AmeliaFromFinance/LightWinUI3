using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* The rounded bubble of a LightToolTip. It ignores the mouse, so clicks go to whatever is under it. */
    [ToolboxItem(false)]
    public class LightToolTipPopup : LightPopupWindow
    {
        public string TipText { get; set; } = "";


        /* A bold line above the text, like ToolTip.ToolTipTitle. */
        public string TipTitle { get; set; } = "";


        /* Drawn before the title, without a title there's no icon, like in WinForms. */
        public ToolTipIcon TipIcon { get; set; } = ToolTipIcon.None;


        /* The optional colors of the tip, those of the LightToolTip that shows it. Null keeps the theme's. */
        public ToolTipColors Colors { get; set; } = null;


        protected override Color BackgroundColor
        {
            get
            {
                Color theme = base.BackgroundColor;
                return this.Colors == null ? theme : Rendering.Compose(this.Colors.Fill.Resolve(ColorState.Default, theme), theme);
            }
        }


        protected override Color BorderColor
        {
            get { return this.Colors == null ? base.BorderColor : this.Colors.Border.Resolve(ColorState.Default, base.BorderColor); }
        }


        protected override bool IsLightDismiss
        {
            get { return false; }
        }


        protected override bool IsHitTestVisible
        {
            get { return false; }
        }


        protected override int ShadowMargin
        {
            get { return this.DipInt(8f); }
        }


        protected override float CornerRadius
        {
            get { return this.Dip(Rendering.ControlCornerRadius); }
        }


        private Size TextSize
        {
            get { return TextRenderer.MeasureText(this.TipText, Typography.Body, new Size(this.DipInt(320f), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix); }
        }


        private bool HasTitle
        {
            get { return string.IsNullOrEmpty(this.TipTitle) == false; }
        }


        private bool HasIcon
        {
            get { return this.HasTitle && this.TipIcon != ToolTipIcon.None; }
        }


        private Size TitleSize
        {
            get { return TextRenderer.MeasureText(this.TipTitle, Typography.GetFont(TextStyle.BodyStrong), new Size(this.DipInt(320f), int.MaxValue), TextFormatFlags.SingleLine | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix); }
        }


        /* Height of the title row: the title, or the 16 pixel icon when that's taller. */
        private int TitleRowHeight
        {
            get { return this.HasIcon ? Math.Max(this.TitleSize.Height, this.DipInt(16f)) : this.TitleSize.Height; }
        }


        private int TitleLeft
        {
            get { return this.DipInt(9f) + (this.HasIcon ? this.DipInt(24f) : 0); }
        }


        protected override Size MeasureContent()
        {
            Size text = this.TextSize;
            if (this.HasTitle == false)
                return new Size(text.Width + this.DipInt(18f), text.Height + this.DipInt(14f));

            int titleWidth = this.TitleLeft - this.DipInt(9f) + this.TitleSize.Width;
            return new Size(Math.Max(titleWidth, text.Width) + this.DipInt(18f), this.TitleRowHeight + this.DipInt(4f) + text.Height + this.DipInt(14f));
        }


        /* The size the tip opens with, for the Popup event of LightToolTip. */
        internal Size TipSize
        {
            get { return this.MeasureContent(); }
        }


        protected override void PaintContent(Graphics graphics, Rectangle bounds)
        {
            Color text = this.Colors == null ? Theme.Palette.TextPrimary : this.Colors.Text.Resolve(ColorState.Default, Theme.Palette.TextPrimary);
            int top = this.DipInt(6f);

            if (this.HasTitle)
            {
                int rowHeight = this.TitleRowHeight;
                if (this.HasIcon)
                    this.PaintIcon(graphics, new PointF(this.DipInt(9f) + this.Dip(8f), top + rowHeight / 2f));

                Rectangle titleRect = new Rectangle(this.TitleLeft, top, bounds.Width - this.TitleLeft - this.DipInt(9f), rowHeight);
                Rendering.DrawText(graphics, this.TipTitle, Typography.GetFont(TextStyle.BodyStrong), titleRect, text, this.BackgroundColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
                top += rowHeight + this.DipInt(4f);
            }

            Rectangle textRect = new Rectangle(this.DipInt(9f), top, bounds.Width - this.DipInt(18f), bounds.Height - top - this.DipInt(6f));
            Rendering.DrawText(graphics, this.TipText, Typography.Body, textRect, text, this.BackgroundColor, TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        }


        /* The info, warning and error icons of LightInfoBar, at their size of 16 pixels. */
        private void PaintIcon(Graphics graphics, PointF center)
        {
            Palette palette = Theme.Palette;
            Color circle;
            InfoBarSeverity severity;

            switch (this.TipIcon)
            {
                case ToolTipIcon.Warning:
                    circle = palette.Caution;
                    severity = InfoBarSeverity.Warning;
                    break;
                case ToolTipIcon.Error:
                    circle = palette.Critical;
                    severity = InfoBarSeverity.Error;
                    break;
                default:
                    circle = palette.AccentDefault;
                    severity = InfoBarSeverity.Informational;
                    break;
            }

            circle = Rendering.Compose(circle, this.BackgroundColor);
            System.Drawing.Drawing2D.SmoothingMode smoothing = graphics.SmoothingMode;
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Rendering.FillCircle(graphics, circle, center, this.Dip(8f));
            LightInfoBar.PaintSeverityGlyph(graphics, center, Rendering.Compose(palette.TextOnAccentPrimary, circle), severity, this.ScaleFactor);
            graphics.SmoothingMode = smoothing;
        }
    }






    /*
        * Tool tips with rounded corners and a shadow on every Windows version, drawn by LightWinUI3.
        * Adds a "ToolTip on ..." property to every control in the designer, like the standard ToolTip component.
        * LightSystemToolTip is the variant based on the native tool tip window.
    */
    [ToolboxBitmap(typeof(ToolTip))]
    [ProvideProperty("ToolTip", typeof(Control))]
    public partial class LightToolTip : Component, IExtenderProvider
    {
        private readonly Dictionary<Control, string> texts = new Dictionary<Control, string>();
        private readonly Timer showTimer = new Timer();
        private readonly Timer hideTimer = new Timer();
        private LightToolTipPopup popup = null;
        private Control pendingControl = null;
        private readonly ToolTipColors colors = new ToolTipColors();


        [Category("Behavior")]
        [Description("Milliseconds the pointer rests on a control before the tip appears.")]
        [DefaultValue(500)]
        public int InitialDelay { get; set; } = 500;


        [Category("Behavior")]
        [Description("Milliseconds the tip stays visible.")]
        [DefaultValue(5000)]
        public int AutoPopDelay { get; set; } = 5000;


        private bool isActive = true;


        [Category("Behavior")]
        [Description("Whether tips appear, turning it off hides the one shown.")]
        [DefaultValue(true)]
        public bool Active
        {
            get { return this.isActive; }
            set
            {
                this.isActive = value;
                if (value == false)
                    this.Hide();
            }
        }


        [Category("Appearance")]
        [Description("Colors that replace the theme's in single states, every color left empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ToolTipColors Colors
        {
            get { return this.colors; }
        }


        public LightToolTip()
        {
            this.showTimer.Tick += ShowTimer_Tick;
            this.hideTimer.Tick += HideTimer_Tick;
        }


        public LightToolTip(IContainer container) : this()
        {
            container.Add(this);
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Control control in this.texts.Keys.ToArray())
                    this.SetToolTip(control, null);

                this.showTimer.Dispose();
                this.hideTimer.Dispose();

                if (this.popup != null)
                    this.popup.Dispose();
            }

            base.Dispose(disposing);
        }






        public bool CanExtend(object extendee)
        {
            return extendee is Control && (extendee is Form) == false;
        }


        [DefaultValue("")]
        [Localizable(true)]
        [Category("Misc")]
        [Description("Text shown when the pointer rests on the control.")]
        public string GetToolTip(Control control)
        {
            string text;
            return this.texts.TryGetValue(control, out text) ? text : "";
        }


        public void SetToolTip(Control control, string text)
        {
            bool isAttached = this.texts.ContainsKey(control);

            if (string.IsNullOrEmpty(text))
            {
                if (isAttached == false)
                    return;

                this.texts.Remove(control);
                control.MouseEnter -= Control_MouseEnter;
                control.MouseLeave -= Control_MouseLeave;
                control.MouseDown -= Control_MouseDown;
                return;
            }

            this.texts[control] = text;
            if (isAttached)
                return;

            control.MouseEnter += Control_MouseEnter;
            control.MouseLeave += Control_MouseLeave;
            control.MouseDown += Control_MouseDown;
        }


        public void Hide()
        {
            this.showTimer.Stop();
            this.hideTimer.Stop();
            this.pendingControl = null;

            if (this.popup != null && this.popup.Visible)
            {
                this.lastHideTicks = Environment.TickCount;
                this.popup.Dismiss();
            }
        }






        private void Control_MouseEnter(object sender, EventArgs e)
        {
            if (this.Active == false)
                return;

            this.pendingControl = (Control)sender;
            this.showTimer.Interval = Math.Max(1, this.IsReshowing ? this.ReshowDelay : this.InitialDelay);
            this.showTimer.Start();
        }


        private void Control_MouseLeave(object sender, EventArgs e)
        {
            Control control = (Control)sender;

            /* Moving onto a child (e.g. the edit box inside a LightTextBox) isn't leaving. */
            if (control.IsHandleCreated && control.RectangleToScreen(control.ClientRectangle).Contains(Cursor.Position))
                return;

            this.Hide();
        }


        private void Control_MouseDown(object sender, MouseEventArgs e)
        {
            this.Hide();
        }


        private void ShowTimer_Tick(object sender, EventArgs e)
        {
            this.showTimer.Stop();

            Control control = this.pendingControl;
            if (control == null || control.IsDisposed || control.Visible == false)
                return;

            /* Without ShowAlways, tips only appear while the program is the active one, like in WinForms. */
            if (this.ShowAlways == false && Form.ActiveForm == null)
                return;

            /* Below the pointer, like the native tool tip. */
            Point cursor = Cursor.Position;
            this.ShowPopup(control, this.GetToolTip(control), new Point(cursor.X, cursor.Y + (int)Math.Round(20 * control.DeviceDpi / 96f)), this.AutoPopDelay);
        }


        /* Shows a tip at a point on the screen, a duration of 0 keeps it until Hide. */
        private void ShowPopup(Control control, string text, Point location, int duration)
        {
            if (this.popup == null)
                this.popup = new LightToolTipPopup();

            this.popup.Colors = this.colors;
            this.popup.TipText = this.StripAmpersands ? RemoveAmpersands(text) : text;
            this.popup.TipTitle = this.ToolTipTitle;
            this.popup.TipIcon = this.ToolTipIcon;

            if (this.OnPopup(control) == false)
                return;

            this.popup.ShowAt(control, location);

            this.hideTimer.Stop();
            if (duration > 0)
            {
                this.hideTimer.Interval = duration;
                this.hideTimer.Start();
            }
        }


        private void HideTimer_Tick(object sender, EventArgs e)
        {
            this.Hide();
        }


        /* The tip as it would appear on screen, for previews. */
        public static Bitmap RenderPreview(Control owner, string text)
        {
            return RenderPreview(owner, text, null);
        }


        public static Bitmap RenderPreview(Control owner, string text, ToolTipColors colors)
        {
            using (LightToolTipPopup preview = new LightToolTipPopup())
            {
                preview.TipText = text;
                preview.Colors = colors;
                return preview.RenderPreview(owner);
            }
        }
    }
}
