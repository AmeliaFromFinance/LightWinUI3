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
    public partial class LightButton : LightControl, IButtonControl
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


        protected override StateColors TextStateColors
        {
            get { return this.colors.Text; }
        }


        [Category("Behavior")]
        [Description("The result the button gives its dialog when clicked.")]
        [DefaultValue(DialogResult.None)]
        public DialogResult DialogResult { get; set; } = DialogResult.None;






        public LightButton()
        {
            SetStyle(ControlStyles.StandardClick | ControlStyles.Selectable, true);
            SetStyle(ControlStyles.StandardDoubleClick, false);
            this.colors.Changed += Colors_Changed;
            this.commandBinding = new ControlCommand(this);
            this.commandBinding.CanExecuteChanged += CommandBinding_CanExecuteChanged;
        }


        /* Legacy sizes the control like a WinForms Button, Modern like WinUI 3. */
        [Category("Layout")]
        [Description("Legacy sizes the control like a WinForms Button: 75 by 23 pixels. Modern uses the WinUI 3 size: 120 by 32 pixels. A control placed from the Toolbox starts Modern, one created in code starts Legacy.")]
        [RefreshProperties(RefreshProperties.All)]
        public ControlSizing Sizing
        {
            get { return this.SizingMode; }
            set { this.SetSizing(value); }
        }


        /* Always written, so a control placed as Modern and one kept Legacy both open the way they were saved. */
        private bool ShouldSerializeSizing()
        {
            return true;
        }


        protected override bool HasSizing
        {
            get { return true; }
        }


        protected override Size DefaultSize
        {
            get { return this.IsModern ? new Size(120, 32) : new Size(75, 23); }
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
            this.commandBinding.Execute();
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
            if (this.UseMnemonic && this.CanSelect && IsMnemonic(charCode, this.Text))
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

            if (this.DisplayImage != null)
                width += this.DipInt(this.Text.Length > 0 ? 24 : 16);

            return new Size(Math.Max(width, this.DipInt(32)), this.DipInt(32));
        }






        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            Palette palette = this.Palette;
            VisualState state = this.CurrentState;
            bool isEnabled = this.IsEnabled;
            RectangleF bounds = new RectangleF(0f, 0f, this.Width, this.Height);
            float radius = this.Dip(Rendering.ControlCornerRadius);

            Color fill;
            Color borderTop;
            Color borderBottom;
            Color text;
            GetColors(palette, this.style, state, isEnabled, out fill, out borderTop, out borderBottom, out text);
            text = this.GetTextColor(text);
            ApplyColors(this.colors.Fill, this.colors.Border, this.colors.Text, this.GetColorState(false), ref fill, ref borderTop, ref borderBottom, ref text);

            Rendering.FillRoundedRectangle(graphics, fill, bounds, radius);
            Rendering.DrawElevationBorder(graphics, bounds, radius, borderTop, borderBottom, this.ScaleFactor);

            if (this.isDefault && this.style == ButtonStyle.Standard && isEnabled)
                Rendering.DrawRoundedRectangle(graphics, Rendering.Compose(palette.AccentDefault, this.SurfaceColor), bounds, radius, Math.Max(1f, this.ScaleFactor));

            Color background = Rendering.Compose(fill, this.SurfaceColor);
            Image image = this.DisplayImage;
            Size textSize = Rendering.MeasureText(this.Text, this.Font);
            int imageSize = this.DipInt(16);
            int gap = this.Text.Length > 0 ? this.DipInt(8) : 0;
            int contentWidth = textSize.Width + (image != null ? imageSize + gap : 0);
            int x = this.GetContentLeft(contentWidth);

            if (image != null)
            {
                Rectangle imageRect = new Rectangle(x, (this.Height - imageSize) / 2, imageSize, imageSize);
                if (isEnabled)
                    graphics.DrawImage(image, imageRect);
                else
                    ControlPaint.DrawImageDisabled(graphics, image, imageRect.X, imageRect.Y, background);

                x += imageSize + gap;
            }

            Rectangle textRect = new Rectangle(x, 0, this.Width - x, this.Height);
            Rendering.DrawText(graphics, this.Text, this.Font, textRect, text, background, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | this.PrefixFlag);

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
    public partial class LightHyperlinkButton : LightControl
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


        protected override StateColors TextStateColors
        {
            get { return this.colors.Text; }
        }


        public LightHyperlinkButton()
        {
            SetStyle(ControlStyles.StandardClick | ControlStyles.Selectable, true);
            this.SetAutoSizeMode(AutoSizeMode.GrowAndShrink);
            this.imageSource = new ImageSource(this.ImageSource_Changed);
            this.Cursor = Cursors.Hand;
            this.colors.Changed += Colors_Changed;
        }


        /* Legacy sizes the control like a WinForms LinkLabel, Modern like WinUI 3. */
        [Category("Layout")]
        [Description("Legacy sizes the control like a WinForms LinkLabel: 100 by 23 pixels. Modern uses the WinUI 3 size: 120 by 32 pixels. A control placed from the Toolbox starts Modern, one created in code starts Legacy.")]
        [RefreshProperties(RefreshProperties.All)]
        public ControlSizing Sizing
        {
            get { return this.SizingMode; }
            set { this.SetSizing(value); }
        }


        /* Always written, so a control placed as Modern and one kept Legacy both open the way they were saved. */
        private bool ShouldSerializeSizing()
        {
            return true;
        }


        protected override bool HasSizing
        {
            get { return true; }
        }


        protected override Size DefaultSize
        {
            get { return this.IsModern ? new Size(120, 32) : new Size(100, 23); }
        }


        public override Size GetPreferredSize(Size proposedSize)
        {
            Size text = Rendering.MeasureText(this.Text, this.Font);
            int imageWidth = this.imageSource.Image != null ? this.DipInt(16) + (text.Width > 0 ? this.DipInt(8) : 0) : 0;
            return new Size(text.Width + imageWidth + this.DipInt(24), this.DipInt(32));
        }


        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            this.OnLinkClicked(new LinkLabelLinkClickedEventArgs(new LinkLabel.Link(0, this.Text.Length, this.NavigateUri), MouseButtons.Left));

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

            Color fill = this.IsEnabled == false ? Color.Transparent : state == VisualState.Pressed ? palette.SubtleFillTertiary : state == VisualState.PointerOver ? palette.SubtleFillSecondary : Color.Transparent;
            Color text = this.IsEnabled == false ? palette.TextDisabled : state == VisualState.Pressed ? palette.AccentTextTertiary : state == VisualState.PointerOver ? palette.AccentTextSecondary : palette.AccentTextPrimary;

            ColorState colorState = this.GetColorState(false);
            fill = this.colors.Fill.Resolve(colorState, fill);
            text = this.colors.Text.Resolve(colorState, this.GetTextColor(text));

            Rendering.FillRoundedRectangle(graphics, fill, bounds, radius);

            Rectangle textBounds = Rectangle.Round(bounds);
            Image image = this.imageSource.Image;
            if (image != null)
            {
                textBounds = this.PaintImage(graphics, image, textBounds);
            }

            Rendering.DrawText(graphics, this.Text, this.Font, textBounds, text, Rendering.Compose(fill, this.SurfaceColor), WinFormsLayout.GetTextFlags(this.TextAlign) | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | this.PrefixFlag);

            if (this.IsFocusVisible)
                Rendering.DrawFocusVisual(graphics, bounds, radius, this.ScaleFactor);
        }
    }
}
