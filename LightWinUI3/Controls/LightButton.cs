using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;






namespace LightWinUI3
{
    public enum ButtonStyle
    {
        Standard,
        Accent,
        Subtle,
    }






    [DefaultEvent("Click")]
    [ToolboxBitmap(typeof(Button))]
    public class LightButton : LightControl, IButtonControl
    {
        private ButtonStyle style = ButtonStyle.Standard;
        private Image image = null;
        private bool isDefault = false;
        private readonly ButtonColors colors = new ButtonColors();


        [Category("Appearance")]
        [Description("Standard for most buttons, Accent for the main action of a window, Subtle for buttons without a background.")]
        [DefaultValue(ButtonStyle.Standard)]
        public ButtonStyle Style
        {
            get { return this.style; }
            set
            {
                this.style = value;
                this.Invalidate();
            }
        }


        [Category("Appearance")]
        [Description("An icon shown before the text, 16x16 pixels at 100% scale.")]
        [DefaultValue(null)]
        public Image Image
        {
            get { return this.image; }
            set
            {
                this.image = value;
                this.Invalidate();
            }
        }


        [Category("Appearance")]
        [Description("Colors that replace the theme's in single states, every color left empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ButtonColors Colors
        {
            get { return this.colors; }
        }


        [Category("Behavior")]
        [Description("The result the button gives its dialog when clicked.")]
        [DefaultValue(DialogResult.None)]
        public DialogResult DialogResult { get; set; } = DialogResult.None;






        public LightButton()
        {
            SetStyle(ControlStyles.StandardClick | ControlStyles.Selectable, true);
            SetStyle(ControlStyles.StandardDoubleClick, false);
            this.Size = new Size(120, 32);
            this.colors.Changed += Colors_Changed;
        }


        protected override Size DefaultSize
        {
            get { return new Size(120, 32); }
        }


        public void NotifyDefault(bool value)
        {
            this.isDefault = value;
            this.Invalidate();
        }


        public void PerformClick()
        {
            if (this.CanSelect)
                this.OnClick(EventArgs.Empty);
        }


        protected override void OnClick(EventArgs e)
        {
            Form form = this.FindForm();
            if (form != null && this.DialogResult != DialogResult.None)
                form.DialogResult = this.DialogResult;

            base.OnClick(e);
        }


        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            if (e.KeyCode == Keys.Space)
                this.SetPressed(true);
        }


        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);

            if (e.KeyCode == Keys.Space && this.CurrentState == VisualState.Pressed)
            {
                this.SetPressed(false);
                this.PerformClick();
            }
        }


        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Enter && this.Focused)
            {
                this.PerformClick();
                return true;
            }

            return base.ProcessDialogKey(keyData);
        }


        protected override bool ProcessMnemonic(char charCode)
        {
            if (this.CanSelect && IsMnemonic(charCode, this.Text))
            {
                this.PerformClick();
                return true;
            }

            return base.ProcessMnemonic(charCode);
        }


        public override Size GetPreferredSize(Size proposedSize)
        {
            Size text = Rendering.MeasureText(this.Text, this.Font);
            int width = text.Width + this.DipInt(24);

            if (this.image != null)
                width += this.DipInt(this.Text.Length > 0 ? 24 : 16);

            return new Size(Math.Max(width, this.DipInt(32)), this.DipInt(32));
        }






        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            Palette palette = this.Palette;
            VisualState state = this.CurrentState;
            bool isEnabled = this.Enabled;
            RectangleF bounds = new RectangleF(0f, 0f, this.Width, this.Height);
            float radius = this.Dip(Rendering.ControlCornerRadius);

            Color fill;
            Color borderTop;
            Color borderBottom;
            Color text;
            GetColors(palette, this.style, state, isEnabled, out fill, out borderTop, out borderBottom, out text);
            ApplyColors(this.colors.Fill, this.colors.Border, this.colors.Text, this.GetColorState(false), ref fill, ref borderTop, ref borderBottom, ref text);

            Rendering.FillRoundedRectangle(graphics, fill, bounds, radius);
            Rendering.DrawElevationBorder(graphics, bounds, radius, borderTop, borderBottom, this.ScaleFactor);

            if (this.isDefault && this.style == ButtonStyle.Standard && isEnabled)
                Rendering.DrawRoundedRectangle(graphics, Rendering.Compose(palette.AccentDefault, this.SurfaceColor), bounds, radius, Math.Max(1f, this.ScaleFactor));

            Color background = Rendering.Compose(fill, this.SurfaceColor);
            Size textSize = Rendering.MeasureText(this.Text, this.Font);
            int imageSize = this.DipInt(16);
            int gap = this.Text.Length > 0 ? this.DipInt(8) : 0;
            int contentWidth = textSize.Width + (this.image != null ? imageSize + gap : 0);
            int x = (this.Width - contentWidth) / 2;

            if (this.image != null)
            {
                Rectangle imageRect = new Rectangle(x, (this.Height - imageSize) / 2, imageSize, imageSize);
                if (isEnabled)
                    graphics.DrawImage(this.image, imageRect);
                else
                    ControlPaint.DrawImageDisabled(graphics, this.image, imageRect.X, imageRect.Y, background);

                x += imageSize + gap;
            }

            Rectangle textRect = new Rectangle(x, 0, this.Width - x, this.Height);
            Rendering.DrawText(graphics, this.Text, this.Font, textRect, text, background, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

            if (this.IsFocusVisible)
                Rendering.DrawFocusVisual(graphics, bounds, radius, this.ScaleFactor);
        }


        /* Puts the optional colors over the theme's, a border color replaces both edges of the raised border. */
        internal static void ApplyColors(StateColors fillColors, StateColors borderColors, StateColors textColors, ColorState colorState, ref Color fill, ref Color borderTop, ref Color borderBottom, ref Color text)
        {
            fill = fillColors.Resolve(colorState, fill);
            text = textColors.Resolve(colorState, text);

            Color border = borderColors.GetColor(colorState);
            if (border.IsEmpty)
                return;

            borderTop = border;
            borderBottom = border;
        }


        internal static void GetColors(Palette palette, ButtonStyle style, VisualState state, bool isEnabled, out Color fill, out Color borderTop, out Color borderBottom, out Color text)
        {
            switch (style)
            {
                case ButtonStyle.Accent:
                    fill = isEnabled == false ? palette.AccentDisabled : state == VisualState.Pressed ? palette.AccentTertiary : state == VisualState.PointerOver ? palette.AccentSecondary : palette.AccentDefault;
                    text = isEnabled == false ? palette.TextOnAccentDisabled : state == VisualState.Pressed ? palette.TextOnAccentSecondary : palette.TextOnAccentPrimary;
                    borderTop = isEnabled ? palette.ControlStrokeOnAccentDefault : Color.Transparent;
                    borderBottom = isEnabled == false ? Color.Transparent : state == VisualState.Pressed ? palette.ControlStrokeOnAccentDefault : palette.ControlStrokeOnAccentSecondary;
                    break;

                case ButtonStyle.Subtle:
                    fill = isEnabled == false ? Color.Transparent : state == VisualState.Pressed ? palette.SubtleFillTertiary : state == VisualState.PointerOver ? palette.SubtleFillSecondary : Color.Transparent;
                    text = isEnabled == false ? palette.TextDisabled : state == VisualState.Pressed ? palette.TextSecondary : palette.TextPrimary;
                    borderTop = Color.Transparent;
                    borderBottom = Color.Transparent;
                    break;

                default:
                    fill = isEnabled == false ? palette.ControlFillDisabled : state == VisualState.Pressed ? palette.ControlFillTertiary : state == VisualState.PointerOver ? palette.ControlFillSecondary : palette.ControlFillDefault;
                    text = isEnabled == false ? palette.TextDisabled : state == VisualState.Pressed ? palette.TextSecondary : palette.TextPrimary;
                    borderTop = palette.ControlStrokeDefault;
                    borderBottom = isEnabled == false || state == VisualState.Pressed ? palette.ControlStrokeDefault : palette.ControlStrokeSecondary;
                    break;
            }
        }
    }






    [DefaultEvent("Click")]
    [ToolboxBitmap(typeof(LinkLabel))]
    public class LightHyperlinkButton : LightControl
    {
        private readonly HyperlinkButtonColors colors = new HyperlinkButtonColors();


        [Category("Behavior")]
        [Description("A web address or file opened when the link is clicked, leave empty to only raise Click.")]
        [DefaultValue("")]
        public string NavigateUri { get; set; } = "";


        [Category("Appearance")]
        [Description("Colors that replace the theme's in single states, every color left empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public HyperlinkButtonColors Colors
        {
            get { return this.colors; }
        }


        public LightHyperlinkButton()
        {
            SetStyle(ControlStyles.StandardClick | ControlStyles.Selectable, true);
            this.Cursor = Cursors.Hand;
            this.colors.Changed += Colors_Changed;
        }


        protected override Size DefaultSize
        {
            get { return new Size(120, 32); }
        }


        public override Size GetPreferredSize(Size proposedSize)
        {
            Size text = Rendering.MeasureText(this.Text, this.Font);
            return new Size(text.Width + this.DipInt(24), this.DipInt(32));
        }


        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            if (string.IsNullOrEmpty(this.NavigateUri))
                return;

            try
            {
                ProcessStartInfo startInfo = new ProcessStartInfo(this.NavigateUri);
                startInfo.UseShellExecute = true;
                using (Process process = Process.Start(startInfo))
                {
                }
            }
            catch (Exception)
            {
                /* No program is associated with the address, nothing to open. */
            }
        }


        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
                this.OnClick(EventArgs.Empty);
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            Palette palette = this.Palette;
            VisualState state = this.CurrentState;
            RectangleF bounds = new RectangleF(0f, 0f, this.Width, this.Height);
            float radius = this.Dip(Rendering.ControlCornerRadius);

            Color fill = this.Enabled == false ? Color.Transparent : state == VisualState.Pressed ? palette.SubtleFillTertiary : state == VisualState.PointerOver ? palette.SubtleFillSecondary : Color.Transparent;
            Color text = this.Enabled == false ? palette.TextDisabled : state == VisualState.Pressed ? palette.AccentTextTertiary : state == VisualState.PointerOver ? palette.AccentTextSecondary : palette.AccentTextPrimary;

            ColorState colorState = this.GetColorState(false);
            fill = this.colors.Fill.Resolve(colorState, fill);
            text = this.colors.Text.Resolve(colorState, text);

            Rendering.FillRoundedRectangle(graphics, fill, bounds, radius);
            Rendering.DrawText(graphics, this.Text, this.Font, Rectangle.Round(bounds), text, Rendering.Compose(fill, this.SurfaceColor), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

            if (this.IsFocusVisible)
                Rendering.DrawFocusVisual(graphics, bounds, radius, this.ScaleFactor);
        }
    }
}
