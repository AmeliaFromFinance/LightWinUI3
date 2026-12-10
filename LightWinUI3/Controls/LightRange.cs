using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* TrackBar in the WinUI Slider look. */
    [DefaultEvent("ValueChanged")]
    [ToolboxBitmap(typeof(TrackBar))]
    public class LightSlider : LightControl
    {
        private readonly SliderColors colors = new SliderColors();
        private int minimum = 0;
        private int maximum = 100;
        private int value = 0;
        private Orientation orientation = Orientation.Horizontal;
        private bool isDragging = false;


        [Category("Behavior")]
        [Description("The current value.")]
        [DefaultValue(0)]
        [Bindable(true)]
        public int Value
        {
            get { return this.value; }
            set
            {
                int clamped = Math.Max(this.minimum, Math.Min(this.maximum, value));
                if (clamped == this.value)
                    return;

                this.value = clamped;
                this.Invalidate();
                this.OnValueChanged(EventArgs.Empty);
            }
        }


        [Category("Behavior")]
        [Description("The smallest value.")]
        [DefaultValue(0)]
        public int Minimum
        {
            get { return this.minimum; }
            set
            {
                this.minimum = value;
                this.maximum = Math.Max(this.maximum, value);
                this.Value = this.value;
                this.Invalidate();
            }
        }


        [Category("Behavior")]
        [Description("The largest value.")]
        [DefaultValue(100)]
        public int Maximum
        {
            get { return this.maximum; }
            set
            {
                this.maximum = value;
                this.minimum = Math.Min(this.minimum, value);
                this.Value = this.value;
                this.Invalidate();
            }
        }


        [Category("Behavior")]
        [Description("Change made by the arrow keys.")]
        [DefaultValue(1)]
        public int SmallChange { get; set; } = 1;


        [Category("Behavior")]
        [Description("Change made by Page Up and Page Down.")]
        [DefaultValue(10)]
        public int LargeChange { get; set; } = 10;


        [Category("Appearance")]
        [Description("Distance between tick marks, 0 hides them.")]
        [DefaultValue(0)]
        public int TickFrequency { get; set; } = 0;


        [Category("Appearance")]
        [Description("Whether the slider runs left to right or bottom to top.")]
        [DefaultValue(Orientation.Horizontal)]
        public Orientation Orientation
        {
            get { return this.orientation; }
            set
            {
                if (this.orientation == value)
                    return;

                this.orientation = value;
                if (this.IsHandleCreated)
                    this.Size = new Size(this.Height, this.Width);

                this.Invalidate();
            }
        }


        [Category("Action")]
        public event EventHandler ValueChanged;


        [Category("Appearance")]
        [Description("Colors that replace the theme's in single states, every color left empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public SliderColors Colors
        {
            get { return this.colors; }
        }


        public LightSlider()
        {
            this.colors.Changed += Colors_Changed;
            SetStyle(ControlStyles.Selectable, true);
        }


        protected override Size DefaultSize
        {
            get { return new Size(200, 32); }
        }


        protected virtual void OnValueChanged(EventArgs e)
        {
            EventHandler handler = this.ValueChanged;
            if (handler != null)
                handler(this, e);
        }






        private bool IsVertical
        {
            get { return this.orientation == Orientation.Vertical; }
        }


        private float TrackStart
        {
            get { return this.Dip(10f); }
        }


        private float TrackLength
        {
            get { return Math.Max(1f, (this.IsVertical ? this.Height : this.Width) - this.Dip(20f)); }
        }


        private float Fraction
        {
            get { return this.maximum == this.minimum ? 0f : (float)(this.value - this.minimum) / (this.maximum - this.minimum); }
        }


        /* Position along the track, measured from the left or from the bottom. */
        private float PositionOf(float fraction)
        {
            return this.TrackStart + this.TrackLength * fraction;
        }


        private PointF ToPoint(float position, float across)
        {
            return this.IsVertical ? new PointF(across, this.Height - position) : new PointF(position, across);
        }


        private void SetValueFromPoint(Point point)
        {
            float position = this.IsVertical ? this.Height - point.Y : point.X;
            float fraction = Math.Max(0f, Math.Min(1f, (position - this.TrackStart) / this.TrackLength));
            this.Value = this.minimum + (int)Math.Round(fraction * (this.maximum - this.minimum));
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button != MouseButtons.Left)
                return;

            this.isDragging = true;
            this.SetValueFromPoint(e.Location);
        }


        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (this.isDragging)
                this.SetValueFromPoint(e.Location);
        }


        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            this.isDragging = false;
        }


        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            if (this.Focused)
                this.Value += e.Delta > 0 ? this.SmallChange : -this.SmallChange;
        }


        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                    return true;
                default:
                    return base.IsInputKey(keyData);
            }
        }


        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            switch (e.KeyCode)
            {
                case Keys.Right:
                case Keys.Up:
                    this.Value += this.SmallChange;
                    break;
                case Keys.Left:
                case Keys.Down:
                    this.Value -= this.SmallChange;
                    break;
                case Keys.PageUp:
                    this.Value += this.LargeChange;
                    break;
                case Keys.PageDown:
                    this.Value -= this.LargeChange;
                    break;
                case Keys.Home:
                    this.Value = this.minimum;
                    break;
                case Keys.End:
                    this.Value = this.maximum;
                    break;
            }
        }






        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            Palette palette = this.Palette;
            VisualState state = this.CurrentState;
            bool isEnabled = this.Enabled;
            float across = (this.IsVertical ? this.Width : this.Height) / 2f;
            float thickness = this.Dip(4f);
            float thumb = this.PositionOf(this.Fraction);

            ColorState surfaceState = ColorStates.ForSurface(isEnabled);
            ColorState thumbState = ColorStates.ForButton(isEnabled, state == VisualState.Pressed || this.isDragging, state == VisualState.PointerOver);
            Color trackColor = this.colors.Track.Resolve(surfaceState, isEnabled ? palette.ControlStrongFillDefault : palette.ControlStrongFillDisabled);
            Color fillColor = this.colors.Value.Resolve(surfaceState, isEnabled ? palette.AccentDefault : palette.AccentDisabled);

            this.FillTrack(graphics, trackColor, this.TrackStart, this.TrackStart + this.TrackLength, across, thickness);
            this.FillTrack(graphics, fillColor, this.TrackStart, thumb, across, thickness);

            if (this.TickFrequency > 0 && this.maximum > this.minimum)
            {
                using (SolidBrush brush = new SolidBrush(trackColor))
                {
                    for (int tick = this.minimum; tick <= this.maximum; tick += this.TickFrequency)
                    {
                        float position = this.PositionOf((float)(tick - this.minimum) / (this.maximum - this.minimum));
                        PointF point = this.ToPoint(position, across + this.Dip(8f));
                        RectangleF mark = this.IsVertical ? new RectangleF(point.X, point.Y - this.Dip(0.5f), this.Dip(4f), this.Dip(1f)) : new RectangleF(point.X - this.Dip(0.5f), point.Y, this.Dip(1f), this.Dip(4f));
                        graphics.FillRectangle(brush, mark);
                    }
                }
            }

            /* The thumb: a raised disc with an accent dot that grows on hover and shrinks while pressed. */
            PointF center = this.ToPoint(thumb, across);
            float outer = this.Dip(10f);
            Color thumbColor = this.colors.Thumb.Resolve(thumbState, palette.ControlSolidFill);
            Rendering.FillCircle(graphics, thumbColor, center, outer);
            Rendering.DrawElevationBorder(graphics, new RectangleF(center.X - outer, center.Y - outer, outer * 2f, outer * 2f), outer, palette.ControlStrokeDefault, palette.ControlStrokeSecondary, this.ScaleFactor);

            float inner = isEnabled == false ? 6f : state == VisualState.Pressed || this.isDragging ? 5f : state == VisualState.PointerOver ? 7f : 6f;
            Color innerColor = isEnabled == false ? palette.AccentDisabled : state == VisualState.Pressed ? palette.AccentTertiary : state == VisualState.PointerOver ? palette.AccentSecondary : palette.AccentDefault;
            innerColor = this.colors.ThumbCenter.Resolve(thumbState, innerColor);
            Rendering.FillCircle(graphics, Rendering.Compose(innerColor, thumbColor), center, this.Dip(inner));

            if (this.IsFocusVisible)
                Rendering.DrawFocusVisual(graphics, new RectangleF(0f, 0f, this.Width, this.Height), this.Dip(Rendering.ControlCornerRadius), this.ScaleFactor);
        }


        private void FillTrack(Graphics graphics, Color color, float from, float to, float across, float thickness)
        {
            if (to <= from)
                return;

            RectangleF rect = this.IsVertical
                                            ? new RectangleF(across - thickness / 2f, this.Height - to, thickness, to - from)
                                            : new RectangleF(from, across - thickness / 2f, to - from, thickness);

            Rendering.FillRoundedRectangle(graphics, color, rect, thickness / 2f);
        }
    }






    public enum ProgressState
    {
        Normal,
        Paused,
        Error,
    }






    [ToolboxBitmap(typeof(ProgressBar))]
    public class LightProgressBar : LightControl
    {
        private readonly ProgressBarColors colors = new ProgressBarColors();
        private int minimum = 0;
        private int maximum = 100;
        private int value = 0;
        private bool isIndeterminate = false;
        private ProgressState state = ProgressState.Normal;
        private readonly AnimatedValue displayedValue;


        [Category("Behavior")]
        [Description("Progress between Minimum and Maximum.")]
        [DefaultValue(0)]
        [Bindable(true)]
        public int Value
        {
            get { return this.value; }
            set
            {
                this.value = Math.Max(this.minimum, Math.Min(this.maximum, value));
                this.displayedValue.Set(this.Fraction, this.IsAnimated);
                this.Invalidate();
            }
        }


        [Category("Behavior")]
        [DefaultValue(0)]
        public int Minimum
        {
            get { return this.minimum; }
            set
            {
                this.minimum = value;
                this.maximum = Math.Max(this.maximum, value);
                this.Value = this.value;
            }
        }


        [Category("Behavior")]
        [DefaultValue(100)]
        public int Maximum
        {
            get { return this.maximum; }
            set
            {
                this.maximum = value;
                this.minimum = Math.Min(this.minimum, value);
                this.Value = this.value;
            }
        }


        [Category("Behavior")]
        [Description("Shows endless motion instead of a value, for work of unknown length.")]
        [DefaultValue(false)]
        public bool IsIndeterminate
        {
            get { return this.isIndeterminate; }
            set
            {
                this.isIndeterminate = value;
                this.UpdateAnimation();
                this.Invalidate();
            }
        }


        [Category("Appearance")]
        [Description("Paused shows the bar in the caution color, Error in the critical color.")]
        [DefaultValue(ProgressState.Normal)]
        public ProgressState State
        {
            get { return this.state; }
            set
            {
                this.state = value;
                this.UpdateAnimation();
                this.Invalidate();
            }
        }


        /* A fixed point of the indeterminate animation from 0 to 1, used by previews. -1 animates normally. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float ForcedPhase { get; set; } = -1f;


        [Category("Appearance")]
        [Description("Colors that replace the theme's in single states, every color left empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ProgressBarColors Colors
        {
            get { return this.colors; }
        }


        public LightProgressBar()
        {
            this.colors.Changed += Colors_Changed;
            this.displayedValue = new AnimatedValue(this, 0f);
            SetStyle(ControlStyles.Selectable, false);
            this.TabStop = false;
        }


        protected override Size DefaultSize
        {
            get { return new Size(200, 4); }
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Animator.Unsubscribe(Animator_Frame);

            base.Dispose(disposing);
        }


        private float Fraction
        {
            get { return this.maximum == this.minimum ? 0f : (float)(this.value - this.minimum) / (this.maximum - this.minimum); }
        }


        private void UpdateAnimation()
        {
            if (this.isIndeterminate && this.state == ProgressState.Normal && this.DesignMode == false && this.Visible)
                Animator.Subscribe(Animator_Frame);
            else
                Animator.Unsubscribe(Animator_Frame);
        }


        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            this.UpdateAnimation();
        }


        private void Animator_Frame(object sender, EventArgs e)
        {
            this.Invalidate();
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            Palette palette = this.Palette;
            float center = this.Height / 2f;
            float thickness = Math.Min(this.Height, this.Dip(3f));
            float width = this.Width;

            ColorState colorState = ColorStates.ForSurface(this.Enabled);
            Color indicator = this.Enabled == false ? palette.AccentDisabled : this.state == ProgressState.Paused ? palette.Caution : this.state == ProgressState.Error ? palette.Critical : palette.AccentDefault;
            StateColors indicatorColors = this.state == ProgressState.Paused ? this.colors.PausedIndicator : this.state == ProgressState.Error ? this.colors.ErrorIndicator : this.colors.Indicator;
            indicator = indicatorColors.Resolve(colorState, indicator);

            /* Determinate bars show a thin track, indeterminate ones only the moving segment. */
            if (this.isIndeterminate == false)
            {
                float trackThickness = Math.Max(1f, (float)Math.Floor(this.ScaleFactor));
                using (SolidBrush brush = new SolidBrush(this.colors.Track.Resolve(colorState, palette.ControlStrongStrokeDefault)))
                {
                    graphics.FillRectangle(brush, 0f, center - trackThickness / 2f, width, trackThickness);
                }

                float filled = width * this.displayedValue.Value;
                if (filled > 0f)
                    Rendering.FillRoundedRectangle(graphics, indicator, new RectangleF(0f, center - thickness / 2f, filled, thickness), thickness / 2f);

                return;
            }

            if (this.state != ProgressState.Normal)
            {
                Rendering.FillRoundedRectangle(graphics, indicator, new RectangleF(0f, center - thickness / 2f, width, thickness), thickness / 2f);
                return;
            }

            /* Two segments chase each other across the bar, the second one faster and wider, as in WinUI. */
            float phase = this.ForcedPhase >= 0f ? this.ForcedPhase : (Animator.Clock % 2000) / 2000f;
            this.PaintSegment(graphics, indicator, phase * 1.6f - 0.4f, 0.4f, center, thickness);
            this.PaintSegment(graphics, indicator, ((phase + 0.45f) % 1f) * 1.9f - 0.9f, 0.6f, center, thickness);
        }


        private void PaintSegment(Graphics graphics, Color color, float start, float length, float center, float thickness)
        {
            float from = Math.Max(0f, start) * this.Width;
            float to = Math.Min(1f, start + length) * this.Width;

            if (to - from > 1f)
                Rendering.FillRoundedRectangle(graphics, color, new RectangleF(from, center - thickness / 2f, to - from, thickness), thickness / 2f);
        }
    }






    [ToolboxBitmap(typeof(ProgressBar))]
    public class LightProgressRing : LightControl
    {
        private readonly ProgressRingColors colors = new ProgressRingColors();
        private bool isActive = true;
        private bool isIndeterminate = true;
        private int value = 0;


        [Category("Behavior")]
        [Description("Whether the ring is shown and spinning.")]
        [DefaultValue(true)]
        public bool IsActive
        {
            get { return this.isActive; }
            set
            {
                this.isActive = value;
                this.UpdateAnimation();
                this.Invalidate();
            }
        }


        [Category("Behavior")]
        [Description("Spins endlessly when true, shows Value out of 100 when false.")]
        [DefaultValue(true)]
        public bool IsIndeterminate
        {
            get { return this.isIndeterminate; }
            set
            {
                this.isIndeterminate = value;
                this.UpdateAnimation();
                this.Invalidate();
            }
        }


        [Category("Behavior")]
        [Description("Progress from 0 to 100 when the ring isn't indeterminate.")]
        [DefaultValue(0)]
        public int Value
        {
            get { return this.value; }
            set
            {
                this.value = Math.Max(0, Math.Min(100, value));
                this.Invalidate();
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public float ForcedPhase { get; set; } = -1f;


        [Category("Appearance")]
        [Description("Colors that replace the theme's in single states, every color left empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ProgressRingColors Colors
        {
            get { return this.colors; }
        }


        public LightProgressRing()
        {
            this.colors.Changed += Colors_Changed;
            SetStyle(ControlStyles.Selectable, false);
            this.TabStop = false;
        }


        protected override Size DefaultSize
        {
            get { return new Size(32, 32); }
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Animator.Unsubscribe(Animator_Frame);

            base.Dispose(disposing);
        }


        private void UpdateAnimation()
        {
            if (this.isActive && this.isIndeterminate && this.DesignMode == false && this.Visible)
                Animator.Subscribe(Animator_Frame);
            else
                Animator.Unsubscribe(Animator_Frame);
        }


        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            this.UpdateAnimation();
        }


        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);
            this.UpdateAnimation();
        }


        private void Animator_Frame(object sender, EventArgs e)
        {
            this.Invalidate();
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            if (this.isActive == false)
                return;

            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            Palette palette = this.Palette;
            float size = Math.Min(this.Width, this.Height);
            float thickness = Math.Max(2f, size / 8f);
            RectangleF ring = new RectangleF((this.Width - size) / 2f + thickness / 2f, (this.Height - size) / 2f + thickness / 2f, size - thickness, size - thickness);
            ColorState colorState = ColorStates.ForSurface(this.Enabled);
            Color color = this.colors.Indicator.Resolve(colorState, this.Enabled ? palette.AccentDefault : palette.AccentDisabled);

            using (Pen pen = new Pen(color, thickness))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;

                if (this.isIndeterminate == false)
                {
                    using (Pen track = new Pen(this.colors.Track.Resolve(colorState, palette.ControlStrongStrokeDisabled), thickness))
                    {
                        graphics.DrawEllipse(track, ring);
                    }

                    if (this.value > 0)
                        graphics.DrawArc(pen, ring, -90f, 360f * this.value / 100f);

                    return;
                }

                /* The arc keeps turning while its length breathes between short and long. */
                float phase = this.ForcedPhase >= 0f ? this.ForcedPhase : (Animator.Clock % 1600) / 1600f;
                float sweep = 30f + 220f * (float)(0.5 - 0.5 * Math.Cos(phase * Math.PI * 2.0));
                float start = phase * 720f - 90f;
                graphics.DrawArc(pen, ring, start, sweep);
            }
        }
    }






    /* A scroll bar that stays thin until the pointer comes near, as in WinUI. */
    [DefaultEvent("Scroll")]
    [ToolboxBitmap(typeof(VScrollBar))]
    public class LightScrollBar : LightControl
    {
        private readonly ScrollBarColors colors = new ScrollBarColors();
        private enum ScrollPart
        {
            None,
            Decrease,
            Increase,
            TrackBefore,
            TrackAfter,
            Thumb,
        }


        private int minimum = 0;
        private int maximum = 100;
        private int value = 0;
        private int largeChange = 10;
        private Orientation orientation = Orientation.Vertical;
        private ScrollPart pressedPart = ScrollPart.None;
        private float dragOffset = 0f;
        private readonly AnimatedValue expansion;
        private readonly Timer repeatTimer = new Timer();


        [Category("Behavior")]
        [DefaultValue(0)]
        [Bindable(true)]
        public int Value
        {
            get { return this.value; }
            set
            {
                int clamped = Math.Max(this.minimum, Math.Min(this.MaximumValue, value));
                if (clamped == this.value)
                    return;

                this.value = clamped;
                this.Invalidate();
                this.OnValueChanged(EventArgs.Empty);
            }
        }


        [Category("Behavior")]
        [DefaultValue(0)]
        public int Minimum
        {
            get { return this.minimum; }
            set
            {
                this.minimum = value;
                this.Value = this.value;
                this.Invalidate();
            }
        }


        [Category("Behavior")]
        [DefaultValue(100)]
        public int Maximum
        {
            get { return this.maximum; }
            set
            {
                this.maximum = value;
                this.Value = this.value;
                this.Invalidate();
            }
        }


        [Category("Behavior")]
        [Description("Change made by the arrow buttons.")]
        [DefaultValue(1)]
        public int SmallChange { get; set; } = 1;


        [Category("Behavior")]
        [Description("Change made by clicking the track, also the size of the thumb relative to the range.")]
        [DefaultValue(10)]
        public int LargeChange
        {
            get { return this.largeChange; }
            set
            {
                this.largeChange = Math.Max(1, value);
                this.Value = this.value;
                this.Invalidate();
            }
        }


        [Category("Appearance")]
        [DefaultValue(Orientation.Vertical)]
        public Orientation Orientation
        {
            get { return this.orientation; }
            set
            {
                if (this.orientation == value)
                    return;

                this.orientation = value;
                if (this.IsHandleCreated)
                    this.Size = new Size(this.Height, this.Width);

                this.Invalidate();
            }
        }


        [Category("Action")]
        public event ScrollEventHandler Scroll;


        [Category("Action")]
        public event EventHandler ValueChanged;


        [Category("Appearance")]
        [Description("Colors that replace the theme's in single states, every color left empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public ScrollBarColors Colors
        {
            get { return this.colors; }
        }


        public LightScrollBar()
        {
            this.colors.Changed += Colors_Changed;
            SetStyle(ControlStyles.Selectable, false);
            this.TabStop = false;
            this.expansion = new AnimatedValue(this, 0f);
            this.repeatTimer.Tick += RepeatTimer_Tick;
        }


        protected override Size DefaultSize
        {
            get { return new Size(16, 160); }
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
                this.repeatTimer.Dispose();

            base.Dispose(disposing);
        }


        protected virtual void OnValueChanged(EventArgs e)
        {
            EventHandler handler = this.ValueChanged;
            if (handler != null)
                handler(this, e);
        }


        /* Like the native scroll bar the thumb stops LargeChange - 1 before Maximum. */
        private int MaximumValue
        {
            get { return Math.Max(this.minimum, this.maximum - this.largeChange + 1); }
        }


        private bool IsVertical
        {
            get { return this.orientation == Orientation.Vertical; }
        }


        private float Length
        {
            get { return this.IsVertical ? this.Height : this.Width; }
        }


        private float ArrowLength
        {
            get { return this.Dip(16f); }
        }


        private void GetThumb(out float start, out float length)
        {
            float track = Math.Max(1f, this.Length - this.ArrowLength * 2f);
            int range = Math.Max(1, this.maximum - this.minimum + 1);

            length = Math.Max(this.Dip(24f), Math.Min(track, track * this.largeChange / range));
            float fraction = this.MaximumValue == this.minimum ? 0f : (float)(this.value - this.minimum) / (this.MaximumValue - this.minimum);
            start = this.ArrowLength + (track - length) * fraction;
        }


        private ScrollPart HitTest(Point point)
        {
            float position = this.IsVertical ? point.Y : point.X;
            float start;
            float length;
            this.GetThumb(out start, out length);

            if (position < this.ArrowLength)
                return ScrollPart.Decrease;

            if (position > this.Length - this.ArrowLength)
                return ScrollPart.Increase;

            if (position < start)
                return ScrollPart.TrackBefore;

            if (position > start + length)
                return ScrollPart.TrackAfter;

            return ScrollPart.Thumb;
        }


        private void ApplyPart(ScrollPart part)
        {
            int oldValue = this.value;
            ScrollEventType type;

            switch (part)
            {
                case ScrollPart.Decrease:
                    this.Value -= this.SmallChange;
                    type = ScrollEventType.SmallDecrement;
                    break;
                case ScrollPart.Increase:
                    this.Value += this.SmallChange;
                    type = ScrollEventType.SmallIncrement;
                    break;
                case ScrollPart.TrackBefore:
                    this.Value -= this.largeChange;
                    type = ScrollEventType.LargeDecrement;
                    break;
                case ScrollPart.TrackAfter:
                    this.Value += this.largeChange;
                    type = ScrollEventType.LargeIncrement;
                    break;
                default:
                    return;
            }

            this.RaiseScroll(type, oldValue);
        }


        private void RaiseScroll(ScrollEventType type, int oldValue)
        {
            ScrollEventHandler handler = this.Scroll;
            if (handler != null)
                handler(this, new ScrollEventArgs(type, oldValue, this.value, this.IsVertical ? ScrollOrientation.VerticalScroll : ScrollOrientation.HorizontalScroll));
        }






        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.expansion.Set(1f, this.IsAnimated);
        }


        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);

            if (this.pressedPart == ScrollPart.None)
                this.expansion.Set(0f, this.IsAnimated);
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button != MouseButtons.Left)
                return;

            this.pressedPart = this.HitTest(e.Location);

            if (this.pressedPart == ScrollPart.Thumb)
            {
                float start;
                float length;
                this.GetThumb(out start, out length);
                this.dragOffset = (this.IsVertical ? e.Y : e.X) - start;
                return;
            }

            this.ApplyPart(this.pressedPart);
            this.repeatTimer.Interval = 400;
            this.repeatTimer.Start();
        }


        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (this.pressedPart != ScrollPart.Thumb)
                return;

            float start;
            float length;
            this.GetThumb(out start, out length);

            float track = Math.Max(1f, this.Length - this.ArrowLength * 2f - length);
            float fraction = ((this.IsVertical ? e.Y : e.X) - this.dragOffset - this.ArrowLength) / track;
            int oldValue = this.value;
            this.Value = this.minimum + (int)Math.Round(Math.Max(0f, Math.Min(1f, fraction)) * (this.MaximumValue - this.minimum));

            if (oldValue != this.value)
                this.RaiseScroll(ScrollEventType.ThumbTrack, oldValue);
        }


        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (this.pressedPart == ScrollPart.Thumb)
                this.RaiseScroll(ScrollEventType.EndScroll, this.value);

            this.pressedPart = ScrollPart.None;
            this.repeatTimer.Stop();

            if (this.ClientRectangle.Contains(e.Location) == false)
                this.expansion.Set(0f, this.IsAnimated);
        }


        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            int oldValue = this.value;
            this.Value -= Math.Sign(e.Delta) * this.SmallChange * SystemInformation.MouseWheelScrollLines;
            this.RaiseScroll(e.Delta > 0 ? ScrollEventType.SmallDecrement : ScrollEventType.SmallIncrement, oldValue);
        }


        private void RepeatTimer_Tick(object sender, EventArgs e)
        {
            this.repeatTimer.Interval = 50;

            ScrollPart part = this.HitTest(this.PointToClient(Cursor.Position));
            if (part == this.pressedPart)
                this.ApplyPart(part);
        }






        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            Palette palette = this.Palette;
            float expanded = this.ForcedState == VisualState.Rest ? 0f : this.ForcedState != VisualState.Auto ? 1f : this.expansion.Value;
            ColorState colorState = ColorStates.ForSurface(this.Enabled);
            float across = this.IsVertical ? this.Width : this.Height;
            float thickness = this.Dip(2f + 4f * expanded);
            float start;
            float length;
            this.GetThumb(out start, out length);

            if (expanded > 0.01f)
            {
                Color trackBase = this.colors.Track.Resolve(colorState, palette.FlyoutBackground);
                Color track = Color.FromArgb((int)(trackBase.A * expanded), trackBase);
                Rendering.FillRoundedRectangle(graphics, track, new RectangleF(0f, 0f, this.Width, this.Height), this.Dip(6f));

                Color arrowBase = this.colors.Arrow.Resolve(colorState, palette.ControlStrongFillDefault);
                Color arrow = Color.FromArgb((int)(255 * expanded), Rendering.Compose(arrowBase, Rendering.Compose(trackBase, this.SurfaceColor)));
                float half = this.ArrowLength / 2f;

                if (this.IsVertical)
                {
                    this.FillArrow(graphics, new PointF(across / 2f, half), ChevronDirection.Up, arrow);
                    this.FillArrow(graphics, new PointF(across / 2f, this.Height - half), ChevronDirection.Down, arrow);
                }
                else
                {
                    this.FillArrow(graphics, new PointF(half, across / 2f), ChevronDirection.Left, arrow);
                    this.FillArrow(graphics, new PointF(this.Width - half, across / 2f), ChevronDirection.Right, arrow);
                }
            }

            /* The thin thumb rests near the outer edge, the expanded one sits in the middle. */
            float offset = (across - thickness) / 2f + (across / 2f - this.Dip(4f)) * (1f - expanded) * 0.5f;
            Color thumbColor = this.colors.Thumb.Resolve(colorState, this.Enabled ? palette.ControlStrongFillDefault : palette.ControlStrongFillDisabled);
            RectangleF thumb = this.IsVertical
                                            ? new RectangleF(offset, start, thickness, length)
                                            : new RectangleF(start, offset, length, thickness);

            Rendering.FillRoundedRectangle(graphics, thumbColor, thumb, thickness / 2f);
        }


        private void FillArrow(Graphics graphics, PointF center, ChevronDirection direction, Color color)
        {
            float size = this.Dip(4f);
            PointF[] points;

            switch (direction)
            {
                case ChevronDirection.Up:
                    points = new PointF[] { new PointF(center.X, center.Y - size / 2f), new PointF(center.X + size, center.Y + size / 2f), new PointF(center.X - size, center.Y + size / 2f) };
                    break;
                case ChevronDirection.Down:
                    points = new PointF[] { new PointF(center.X - size, center.Y - size / 2f), new PointF(center.X + size, center.Y - size / 2f), new PointF(center.X, center.Y + size / 2f) };
                    break;
                case ChevronDirection.Left:
                    points = new PointF[] { new PointF(center.X - size / 2f, center.Y), new PointF(center.X + size / 2f, center.Y - size), new PointF(center.X + size / 2f, center.Y + size) };
                    break;
                default:
                    points = new PointF[] { new PointF(center.X - size / 2f, center.Y - size), new PointF(center.X + size / 2f, center.Y), new PointF(center.X - size / 2f, center.Y + size) };
                    break;
            }

            using (SolidBrush brush = new SolidBrush(color))
            {
                graphics.FillPolygon(brush, points);
            }
        }
    }
}
