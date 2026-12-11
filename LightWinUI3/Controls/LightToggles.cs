using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* Shared behavior of check boxes, radio buttons and toggle switches: a glyph on the left and a label after it. */
    public abstract partial class LightToggleBase : LightControl
    {
        private readonly ToggleColors colors = new ToggleColors();
        private int glyphSize = -1;


        /* Every part of the glyph, its gap to the text and the preferred height scale with it, 20 is the WinUI size. */
        [Category("Appearance")]
        [Description("Height of the check box, radio circle or switch at 100% scaling. 13 matches WinForms, 20 is the WinUI size.")]
        public int GlyphSize
        {
            get { return this.glyphSize < 0 ? this.DefaultGlyphSize : this.glyphSize; }
            set
            {
                this.glyphSize = Math.Max(8, Math.Min(40, value));
                this.RequestAutoSize();
                this.Invalidate();
            }
        }


        /* 13 for the check box and radio button like in WinForms, 20 in Modern sizing and for the toggle switch, which WinForms doesn't have. */
        protected virtual int DefaultGlyphSize
        {
            get { return this.IsModern ? 20 : 13; }
        }


        public void ResetGlyphSize()
        {
            this.GlyphSize = this.DefaultGlyphSize;
        }


        private bool ShouldSerializeGlyphSize()
        {
            return this.GlyphSize != this.DefaultGlyphSize;
        }


        /* A length of the 20 pixel WinUI glyph, scaled to GlyphSize and to the DPI. */
        protected float GlyphDip(float value)
        {
            return this.Dip(value * this.GlyphSize / 20f);
        }


        [Category("Appearance")]
        [Description("Colors that replace the theme's in single states, every color left empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ToggleColors Colors
        {
            get { return this.colors; }
        }


        protected override StateColors TextStateColors
        {
            get { return this.colors.Text; }
        }


        protected LightToggleBase()
        {
            SetStyle(ControlStyles.StandardClick | ControlStyles.Selectable, true);
            SetStyle(ControlStyles.StandardDoubleClick, false);
            this.SetAutoSizeMode(AutoSizeMode.GrowAndShrink);
            this.imageSource = new ImageSource(this.ImageSource_Changed);
            this.commandBinding = new ControlCommand(this);
            this.commandBinding.CanExecuteChanged += CommandBinding_CanExecuteChanged;
            this.colors.Changed += Colors_Changed;
        }


        /* Whether the control is checked or on, it picks between the normal and the Checked colors. */
        protected abstract bool IsToggledOn { get; }


        /* As tall as the preferred height of the default glyph: 18 for 13 like a WinForms check box, and 32 for 20 like WinUI. */
        /* Legacy sizes the control like a WinForms CheckBox or RadioButton, Modern like WinUI 3. */
        [Category("Layout")]
        [Description("Legacy sizes the control like a WinForms CheckBox or RadioButton: a 13 pixel glyph, 18 pixels tall. Modern uses the WinUI 3 size: a 20 pixel glyph, 32 pixels tall. A control placed from the Toolbox starts Modern, one created in code starts Legacy.")]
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
            get { return this.IsModern ? new Size(120, 2 * this.DefaultGlyphSize - 8) : new Size(104, 2 * this.DefaultGlyphSize - 8); }
        }


        protected abstract float GlyphWidth { get; }


        protected abstract void Toggle();


        protected virtual string DisplayText
        {
            get { return this.Text; }
        }


        public override Size GetPreferredSize(Size proposedSize)
        {
            Size text = Rendering.MeasureText(this.DisplayText, this.Font);
            int textWidth = text.Width > 0 ? text.Width + (int)Math.Ceiling(this.GlyphDip(8f)) : 0;
            int height = Math.Max(this.DipInt(2f * this.GlyphSize - 8f), text.Height + this.DipInt(4));
            int imageWidth = this.imageSource.Image != null ? this.DipInt(20) : 0;
            return new Size((int)Math.Ceiling(this.GlyphDip(this.GlyphWidth)) + imageWidth + textWidth + this.DipInt(4), height);
        }


        protected override void OnClick(EventArgs e)
        {
            if (this.AutoCheck)
                this.Toggle();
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
                this.OnClick(EventArgs.Empty);
            }
        }


        protected override bool ProcessMnemonic(char charCode)
        {
            if (this.UseMnemonic && this.CanSelect && IsMnemonic(charCode, this.Text))
            {
                this.Focus();
                this.OnClick(EventArgs.Empty);
                return true;
            }

            return base.ProcessMnemonic(charCode);
        }


        /* Paints the label after the glyph and the focus visual around the whole control. */
        protected void PaintLabel(Graphics graphics)
        {
            Palette palette = this.Palette;
            int x = (int)Math.Ceiling(this.GlyphDip(this.GlyphWidth + 8f));

            /* An optional 16 pixel image sits between the glyph and the text. */
            Image image = this.imageSource.Image;
            if (image != null)
            {
                int size = this.DipInt(16);
                Rectangle imageRect = new Rectangle(x, (this.Height - size) / 2, size, size);
                if (this.IsEnabled)
                    graphics.DrawImage(image, imageRect);
                else
                    ControlPaint.DrawImageDisabled(graphics, image, imageRect.X, imageRect.Y, this.SurfaceColor);

                x += size + this.DipInt(4);
            }

            Rectangle textRect = new Rectangle(x, 0, Math.Max(0, this.Width - x), this.Height);
            Color text = this.colors.Text.Resolve(this.GetColorState(this.IsToggledOn), this.GetTextColor(this.IsEnabled ? palette.TextPrimary : palette.TextDisabled));

            Rendering.DrawText(graphics, this.DisplayText, this.Font, textRect, text, this.SurfaceColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | this.PrefixFlag);

            if (this.IsFocusVisible)
                Rendering.DrawFocusVisual(graphics, new RectangleF(0f, 0f, this.Width, this.Height), this.Dip(Rendering.ControlCornerRadius), this.ScaleFactor);
        }


        /* Unchecked glyphs share their colors between check boxes, radio buttons and toggle switches. */
        protected void GetUncheckedColors(out Color fill, out Color border)
        {
            Palette palette = this.Palette;
            VisualState state = this.CurrentState;
            ColorState colorState = this.GetColorState(false);

            if (this.IsEnabled == false)
            {
                fill = palette.ControlAltFillDisabled;
                border = palette.ControlStrongStrokeDisabled;
            }
            else
            {
                fill = state == VisualState.Pressed ? palette.ControlAltFillQuarternary : state == VisualState.PointerOver ? palette.ControlAltFillTertiary : palette.ControlAltFillSecondary;
                border = state == VisualState.Pressed ? palette.ControlStrongStrokeDisabled : palette.ControlStrongStrokeDefault;
            }

            fill = this.colors.Fill.Resolve(colorState, fill);
            border = this.colors.Border.Resolve(colorState, border);
        }


        protected Color GetAccentFill()
        {
            Palette palette = this.Palette;
            VisualState state = this.CurrentState;
            Color fill = this.IsEnabled == false ? palette.AccentDisabled : state == VisualState.Pressed ? palette.AccentTertiary : state == VisualState.PointerOver ? palette.AccentSecondary : palette.AccentDefault;

            return this.colors.Fill.Resolve(this.GetColorState(true), fill);
        }


        /* The theme draws no outline around checked glyphs, Color.Empty unless one is set. */
        protected Color GetCheckedBorder()
        {
            return this.colors.Border.GetColor(this.GetColorState(true));
        }


        protected Color GetUncheckedGlyph(Color themeColor)
        {
            return this.colors.Glyph.Resolve(this.GetColorState(false), themeColor);
        }


        protected Color GetOnAccentGlyph()
        {
            Palette palette = this.Palette;
            Color glyph = this.IsEnabled == false ? palette.TextOnAccentDisabled : this.CurrentState == VisualState.Pressed ? palette.TextOnAccentSecondary : palette.TextOnAccentPrimary;

            return this.colors.Glyph.Resolve(this.GetColorState(true), glyph);
        }
    }






    [DefaultEvent("CheckedChanged")]
    [ToolboxBitmap(typeof(CheckBox))]
    public partial class LightCheckBox : LightToggleBase
    {
        private CheckState checkState = CheckState.Unchecked;


        [Category("Behavior")]
        [Description("Whether clicking cycles through an indeterminate state as well.")]
        [DefaultValue(false)]
        public bool ThreeState { get; set; } = false;


        [Category("Appearance")]
        [Description("Whether the box is checked.")]
        [DefaultValue(false)]
        [Bindable(true)]
        public bool Checked
        {
            get { return this.checkState != CheckState.Unchecked; }
            set { this.CheckState = value ? CheckState.Checked : CheckState.Unchecked; }
        }


        [Category("Appearance")]
        [Description("Checked, unchecked or indeterminate.")]
        [DefaultValue(CheckState.Unchecked)]
        public CheckState CheckState
        {
            get { return this.checkState; }
            set
            {
                if (this.checkState == value)
                    return;

                bool wasChecked = this.Checked;
                this.checkState = value;
                this.Invalidate();

                if (wasChecked != this.Checked)
                    this.OnCheckedChanged(EventArgs.Empty);

                this.OnCheckStateChanged(EventArgs.Empty);
            }
        }


        [Category("Behavior")]
        public event EventHandler CheckedChanged;


        [Category("Behavior")]
        public event EventHandler CheckStateChanged;


        protected virtual void OnCheckedChanged(EventArgs e)
        {
            EventHandler handler = this.CheckedChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnCheckStateChanged(EventArgs e)
        {
            EventHandler handler = this.CheckStateChanged;
            if (handler != null)
                handler(this, e);
        }


        protected override float GlyphWidth
        {
            get { return 20f; }
        }


        protected override bool IsToggledOn
        {
            get { return this.checkState != CheckState.Unchecked; }
        }


        protected override void Toggle()
        {
            if (this.checkState == CheckState.Unchecked)
                this.CheckState = CheckState.Checked;
            else if (this.checkState == CheckState.Checked && this.ThreeState)
                this.CheckState = CheckState.Indeterminate;
            else
                this.CheckState = CheckState.Unchecked;
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            float size = this.GlyphDip(20f);
            RectangleF box = new RectangleF(0f, (this.Height - size) / 2f, size, size);
            float radius = this.GlyphDip(Rendering.ControlCornerRadius);

            PaintGlyph(graphics, box, radius, this.checkState);
            this.PaintLabel(graphics);
        }


        internal void PaintGlyph(Graphics graphics, RectangleF box, float radius, CheckState state)
        {
            if (state == CheckState.Unchecked)
            {
                Color fill;
                Color border;
                this.GetUncheckedColors(out fill, out border);

                Rendering.FillRoundedRectangle(graphics, fill, box, radius);
                Rendering.DrawRoundedRectangle(graphics, border, box, radius, Math.Max(1f, this.ScaleFactor));
                return;
            }

            Rendering.FillRoundedRectangle(graphics, this.GetAccentFill(), box, radius);

            Color checkedBorder = this.GetCheckedBorder();
            if (checkedBorder.IsEmpty == false)
                Rendering.DrawRoundedRectangle(graphics, checkedBorder, box, radius, Math.Max(1f, this.ScaleFactor));

            Color glyph = Rendering.Compose(this.GetOnAccentGlyph(), Rendering.Compose(this.GetAccentFill(), this.SurfaceColor));
            float strokeWidth = box.Width * 0.075f;

            if (state == CheckState.Checked)
            {
                Rendering.DrawCheckMark(graphics, box, glyph, strokeWidth);
            }
            else
            {
                using (Pen pen = new Pen(glyph, strokeWidth))
                {
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    float y = box.Y + box.Height / 2f;
                    graphics.DrawLine(pen, box.X + box.Width * 0.3f, y, box.Right - box.Width * 0.3f, y);
                }
            }
        }
    }






    [DefaultEvent("CheckedChanged")]
    [ToolboxBitmap(typeof(RadioButton))]
    public partial class LightRadioButton : LightToggleBase
    {
        private bool isChecked = false;


        [Category("Appearance")]
        [Description("Whether the option is selected, selecting it clears the other radio buttons of the same parent.")]
        [DefaultValue(false)]
        [Bindable(true)]
        public bool Checked
        {
            get { return this.isChecked; }
            set
            {
                if (this.isChecked == value)
                    return;

                this.isChecked = value;
                this.Invalidate();

                if (value)
                    this.UncheckSiblings();

                this.OnCheckedChanged(EventArgs.Empty);
            }
        }


        [Category("Behavior")]
        public event EventHandler CheckedChanged;


        protected virtual void OnCheckedChanged(EventArgs e)
        {
            EventHandler handler = this.CheckedChanged;
            if (handler != null)
                handler(this, e);
        }


        private void UncheckSiblings()
        {
            if (this.Parent == null)
                return;

            foreach (Control sibling in this.Parent.Controls)
            {
                LightRadioButton radioButton = sibling as LightRadioButton;
                if (radioButton != null && radioButton != this)
                    radioButton.Checked = false;
            }
        }


        protected override float GlyphWidth
        {
            get { return 20f; }
        }


        protected override bool IsToggledOn
        {
            get { return this.isChecked; }
        }


        protected override void Toggle()
        {
            this.Checked = true;
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            float size = this.GlyphDip(20f);
            PointF center = new PointF(size / 2f, this.Height / 2f);
            VisualState state = this.CurrentState;

            if (this.isChecked == false)
            {
                Color fill;
                Color border;
                this.GetUncheckedColors(out fill, out border);

                Rendering.FillCircle(graphics, fill, center, size / 2f);
                Rendering.DrawCircle(graphics, border, center, size / 2f, Math.Max(1f, this.ScaleFactor));

                if (state == VisualState.Pressed && this.IsEnabled)
                    Rendering.FillCircle(graphics, Rendering.Compose(this.GetUncheckedGlyph(this.Palette.TextOnAccentPrimary), this.SurfaceColor), center, this.GlyphDip(5f));
            }
            else
            {
                Color fill = this.GetAccentFill();
                Rendering.FillCircle(graphics, fill, center, size / 2f);

                Color checkedBorder = this.GetCheckedBorder();
                if (checkedBorder.IsEmpty == false)
                    Rendering.DrawCircle(graphics, checkedBorder, center, size / 2f, Math.Max(1f, this.ScaleFactor));

                float dot = this.IsEnabled == false ? 6f : state == VisualState.Pressed ? 5f : state == VisualState.PointerOver ? 7f : 6f;
                Color glyph = Rendering.Compose(this.GetOnAccentGlyph(), Rendering.Compose(fill, this.SurfaceColor));
                Rendering.FillCircle(graphics, glyph, center, this.GlyphDip(dot));
            }

            this.PaintLabel(graphics);
        }
    }






    [DefaultEvent("Toggled")]
    [ToolboxBitmap(typeof(CheckBox))]
    public partial class LightToggleSwitch : LightToggleBase
    {
        private bool isOn = false;
        private readonly AnimatedValue knobPosition;


        [Category("Appearance")]
        [Description("Whether the switch is on.")]
        [DefaultValue(false)]
        [Bindable(true)]
        public bool IsOn
        {
            get { return this.isOn; }
            set
            {
                if (this.isOn == value)
                    return;

                this.isOn = value;
                this.knobPosition.Set(value ? 1f : 0f, this.IsAnimated);
                this.Invalidate();
                this.OnToggled(EventArgs.Empty);
            }
        }


        [Category("Appearance")]
        [Description("Text shown after the switch when it's on.")]
        [DefaultValue("On")]
        [Localizable(true)]
        public string OnContent { get; set; } = "On";


        [Category("Appearance")]
        [Description("Text shown after the switch when it's off.")]
        [DefaultValue("Off")]
        [Localizable(true)]
        public string OffContent { get; set; } = "Off";


        [Category("Behavior")]
        public event EventHandler Toggled;


        public LightToggleSwitch()
        {
            this.knobPosition = new AnimatedValue(this, 0f);
        }


        protected virtual void OnToggled(EventArgs e)
        {
            EventHandler handler = this.Toggled;
            if (handler != null)
                handler(this, e);
        }


        protected override float GlyphWidth
        {
            get { return 40f; }
        }


        protected override int DefaultGlyphSize
        {
            get { return 20; }
        }


        /* Like WinUI the label shows On or Off, the Text property is free for a header placed elsewhere. */
        protected override string DisplayText
        {
            get { return this.isOn ? this.OnContent : this.OffContent; }
        }


        protected override bool IsToggledOn
        {
            get { return this.isOn; }
        }


        protected override void Toggle()
        {
            this.IsOn = !this.isOn;
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            Palette palette = this.Palette;
            VisualState state = this.CurrentState;
            float width = this.GlyphDip(40f);
            float height = this.GlyphDip(20f);
            RectangleF track = new RectangleF(0f, (this.Height - height) / 2f, width, height);
            float progress = this.knobPosition.Value;

            Color offFill;
            Color offBorder;
            this.GetUncheckedColors(out offFill, out offBorder);
            Color onFill = this.GetAccentFill();

            Color surface = this.SurfaceColor;
            Color fill = Rendering.BlendColors(Rendering.Compose(offFill, surface), Rendering.Compose(onFill, surface), progress);
            Rendering.FillRoundedRectangle(graphics, fill, track, height / 2f);

            if (progress < 1f)
                Rendering.DrawRoundedRectangle(graphics, Color.FromArgb((int)(offBorder.A * (1f - progress)), offBorder), track, height / 2f, Math.Max(1f, this.ScaleFactor));

            Color onBorder = this.GetCheckedBorder();
            if (onBorder.IsEmpty == false && progress > 0f)
                Rendering.DrawRoundedRectangle(graphics, Color.FromArgb((int)(onBorder.A * progress), onBorder), track, height / 2f, Math.Max(1f, this.ScaleFactor));

            /* The knob grows on hover and stretches while pressed. */
            float knobHeight = this.GlyphDip(this.IsEnabled == false ? 12f : state == VisualState.Rest ? 12f : 14f);
            float knobWidth = this.IsEnabled && state == VisualState.Pressed ? this.GlyphDip(17f) : knobHeight;
            float margin = this.GlyphDip(4f);
            float left = track.X + margin + (track.Width - margin * 2f - knobWidth) * progress;
            RectangleF knob = new RectangleF(left, track.Y + (height - knobHeight) / 2f, knobWidth, knobHeight);

            Color offKnob = this.GetUncheckedGlyph(this.IsEnabled ? palette.ControlStrongFillDefault : palette.ControlStrongFillDisabled);
            Color knobColor = Rendering.BlendColors(Rendering.Compose(offKnob, fill), Rendering.Compose(this.GetOnAccentGlyph(), fill), progress);
            Rendering.FillRoundedRectangle(graphics, knobColor, knob, knobHeight / 2f);

            this.PaintLabel(graphics);
        }
    }
}
