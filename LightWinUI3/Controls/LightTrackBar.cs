using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;






namespace LightWinUI3
{
    /*
        * TrackBar in the WinUI look, it works like the WinForms TrackBar so a form converts by changing the type.
        * Its thumb is an upright bar like the TrackBar's, where the WinUI Slider has a disc.
        * Ticks mark every TickFrequency steps on the sides TickStyle picks, Minimum and Maximum are always marked.
        * A click beside the thumb moves it by LargeChange toward the pointer and repeats while the button is held.
        * LightSlider is the WinUI Slider, where the thumb jumps to the click.
    */
    [DefaultEvent("Scroll")]
    [DefaultProperty("Value")]
    [DefaultBindingProperty("Value")]
    [ToolboxBitmap(typeof(TrackBar))]
    public class LightTrackBar : LightControl, ISupportInitialize
    {
        private readonly TrackBarColors colors = new TrackBarColors();
        private readonly Timer pageTimer = new Timer();
        private int minimum = 0;
        private int maximum = 10;
        private int value = 0;
        private int smallChange = 1;
        private int largeChange = 5;
        private int tickFrequency = 1;
        private TickStyle tickStyle = TickStyle.BottomRight;
        private Orientation orientation = Orientation.Horizontal;
        private bool isInitializing = false;
        private bool isDragging = false;
        private bool isPaging = false;
        private float dragOffset = 0f;
        private int wheelDelta = 0;


        [Category("Behavior")]
        [Description("The position of the thumb, between Minimum and Maximum.")]
        [DefaultValue(0)]
        [Bindable(true)]
        public int Value
        {
            get { return this.value; }
            set
            {
                /* The designer may set Value before Minimum and Maximum, it's clamped in EndInit. */
                if (this.isInitializing)
                {
                    this.value = value;
                    return;
                }

                int clamped = Math.Max(this.minimum, Math.Min(this.maximum, value));
                if (clamped == this.value)
                    return;

                this.value = clamped;
                this.Invalidate();
                this.OnValueChanged(EventArgs.Empty);
            }
        }


        [Category("Behavior")]
        [Description("The lowest value.")]
        [DefaultValue(0)]
        [RefreshProperties(RefreshProperties.All)]
        public int Minimum
        {
            get { return this.minimum; }
            set { this.SetRange(value, Math.Max(this.maximum, value)); }
        }


        [Category("Behavior")]
        [Description("The highest value.")]
        [DefaultValue(10)]
        [RefreshProperties(RefreshProperties.All)]
        public int Maximum
        {
            get { return this.maximum; }
            set { this.SetRange(Math.Min(this.minimum, value), value); }
        }


        [Category("Behavior")]
        [Description("How far the arrow keys move the thumb.")]
        [DefaultValue(1)]
        public int SmallChange
        {
            get { return this.smallChange; }
            set { this.smallChange = Math.Max(0, value); }
        }


        [Category("Behavior")]
        [Description("How far Page Up, Page Down and a click beside the thumb move it.")]
        [DefaultValue(5)]
        public int LargeChange
        {
            get { return this.largeChange; }
            set { this.largeChange = Math.Max(0, value); }
        }


        [Category("Appearance")]
        [Description("Steps between two tick marks, Minimum and Maximum are always marked.")]
        [DefaultValue(1)]
        public int TickFrequency
        {
            get { return this.tickFrequency; }
            set
            {
                this.tickFrequency = value;
                this.Invalidate();
            }
        }


        [Category("Appearance")]
        [Description("Which sides of the track show tick marks: above or left, below or right, both or none.")]
        [DefaultValue(TickStyle.BottomRight)]
        public TickStyle TickStyle
        {
            get { return this.tickStyle; }
            set
            {
                this.tickStyle = value;
                this.Invalidate();
            }
        }


        /* Vertical puts Minimum at the top, like the WinForms TrackBar. */
        [Category("Appearance")]
        [Description("Horizontal or vertical, a vertical track bar has Minimum at the top.")]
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


        /* With AutoSize on, the track bar keeps its WinUI thickness of 32 pixels and only its length can change. */
        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Category("Layout")]
        [Description("Whether the thickness stays fixed, only the length can then be changed.")]
        [DefaultValue(true)]
        public override bool AutoSize
        {
            get { return base.AutoSize; }
            set
            {
                base.AutoSize = value;
                this.ApplyThickness();
            }
        }


        [Category("Appearance")]
        [Description("Colors that replace the theme's in single states, every color left empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public TrackBarColors Colors
        {
            get { return this.colors; }
        }


        /* Raised when the user moves the thumb, not when Value is set from code. */
        [Category("Behavior")]
        public event EventHandler Scroll;


        [Category("Action")]
        public event EventHandler ValueChanged;


        public LightTrackBar()
        {
            SetStyle(ControlStyles.Selectable, true);
            base.AutoSize = true;
            this.colors.Changed += Colors_Changed;
            this.pageTimer.Tick += PageTimer_Tick;
        }


        protected override Size DefaultSize
        {
            get { return new Size(104, 32); }
        }


        public void SetRange(int minValue, int maxValue)
        {
            this.minimum = minValue;
            this.maximum = Math.Max(minValue, maxValue);

            if (this.isInitializing == false)
            {
                int clamped = Math.Max(this.minimum, Math.Min(this.maximum, this.value));
                if (clamped != this.value)
                {
                    this.value = clamped;
                    this.OnValueChanged(EventArgs.Empty);
                }
            }

            this.Invalidate();
        }


        public void BeginInit()
        {
            this.isInitializing = true;
        }


        public void EndInit()
        {
            this.isInitializing = false;
            this.value = Math.Max(this.minimum, Math.Min(this.maximum, this.value));
            this.Invalidate();
        }


        public override string ToString()
        {
            return base.ToString() + ", Minimum: " + this.minimum + ", Maximum: " + this.maximum + ", Value: " + this.value;
        }


        protected virtual void OnScroll(EventArgs e)
        {
            EventHandler handler = this.Scroll;
            if (handler != null)
                handler(this, e);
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


        private int Thickness
        {
            get { return this.DipInt(32); }
        }


        /* Half of the thumb bar along the track and across it, without its outline. */
        private float ThumbHalfWidth
        {
            get { return this.Dip(3f); }
        }


        private float ThumbHalfLength
        {
            get { return this.Dip(9f); }
        }


        private float TrackStart
        {
            get { return this.Dip(6f); }
        }


        private float TrackLength
        {
            get { return Math.Max(1f, (this.IsVertical ? this.Height : this.Width) - this.TrackStart * 2f); }
        }


        /* Position along the track of a value, from the left or, for a vertical track bar, from the top. */
        private float PositionOf(int position)
        {
            if (this.maximum == this.minimum)
                return this.TrackStart;

            return this.TrackStart + this.TrackLength * (position - this.minimum) / (this.maximum - this.minimum);
        }


        private float AlongOf(Point point)
        {
            return this.IsVertical ? point.Y : point.X;
        }


        private int ValueAt(float along)
        {
            float fraction = Math.Max(0f, Math.Min(1f, (along - this.TrackStart) / this.TrackLength));
            return this.minimum + (int)Math.Round(fraction * (this.maximum - this.minimum));
        }


        private PointF ToPoint(float along, float across)
        {
            return this.IsVertical ? new PointF(across, along) : new PointF(along, across);
        }


        private void SetValueByUser(int newValue)
        {
            int oldValue = this.value;
            this.Value = newValue;

            if (this.value != oldValue)
                this.OnScroll(EventArgs.Empty);
        }


        public override Size GetPreferredSize(Size proposedSize)
        {
            return this.IsVertical ? new Size(this.Thickness, this.Height) : new Size(this.Width, this.Thickness);
        }


        protected override void SetBoundsCore(int x, int y, int width, int height, BoundsSpecified specified)
        {
            if (this.AutoSize)
            {
                if (this.IsVertical)
                    width = this.Thickness;
                else
                    height = this.Thickness;
            }

            base.SetBoundsCore(x, y, width, height, specified);
        }


        /* Bounds that stay the same never reach SetBoundsCore, so the thickness is applied directly. */
        private void ApplyThickness()
        {
            this.SetBoundsCore(this.Left, this.Top, this.Width, this.Height, BoundsSpecified.Size);
        }


        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            this.ApplyThickness();
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button != MouseButtons.Left)
                return;

            if (this.CanFocus)
                this.Focus();

            float along = this.AlongOf(e.Location);
            float thumb = this.PositionOf(this.value);

            /* Grabbing the thumb keeps it where it was taken, a click beside it pages toward the pointer. */
            if (Math.Abs(along - thumb) <= this.ThumbHalfWidth + this.Dip(4f))
            {
                this.isDragging = true;
                this.dragOffset = along - thumb;
                this.Invalidate();
                return;
            }

            this.isPaging = true;
            this.PageTowardPointer();
            this.pageTimer.Interval = Math.Max(1, SystemInformation.KeyboardDelay * 250 + 250);
            this.pageTimer.Start();
        }


        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            if (this.isDragging)
                this.SetValueByUser(this.ValueAt(this.AlongOf(e.Location) - this.dragOffset));
        }


        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            this.StopTracking();
        }


        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);

            if (this.Capture == false)
                this.StopTracking();
        }


        /* Like TrackBar, a notch moves as many steps as Windows scrolls lines, or one tick when it scrolls whole pages. */
        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);

            HandledMouseEventArgs handled = e as HandledMouseEventArgs;
            if (handled != null)
            {
                if (handled.Handled)
                    return;

                handled.Handled = true;
            }

            int lines = SystemInformation.MouseWheelScrollLines;
            if (lines == 0)
                return;

            if (lines == -1)
                lines = Math.Max(1, this.tickFrequency);

            this.wheelDelta += e.Delta;
            int steps = (int)(lines * (this.wheelDelta / (float)SystemInformation.MouseWheelScrollDelta));
            if (steps == 0)
                return;

            this.wheelDelta -= (int)(steps * (SystemInformation.MouseWheelScrollDelta / (float)lines));
            this.SetValueByUser(this.value + steps);
        }


        protected override bool IsInputKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Left:
                case Keys.Right:
                case Keys.Up:
                case Keys.Down:
                case Keys.PageUp:
                case Keys.PageDown:
                case Keys.Home:
                case Keys.End:
                    return true;
                default:
                    return base.IsInputKey(keyData);
            }
        }


        /* The keys of the Windows track bar: Left and Up lower the value, Right and Down raise it, Page Up lowers it by LargeChange. */
        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);

            switch (e.KeyCode)
            {
                case Keys.Left:
                case Keys.Up:
                    this.SetValueByUser(this.value - this.smallChange);
                    break;
                case Keys.Right:
                case Keys.Down:
                    this.SetValueByUser(this.value + this.smallChange);
                    break;
                case Keys.PageUp:
                    this.SetValueByUser(this.value - this.largeChange);
                    break;
                case Keys.PageDown:
                    this.SetValueByUser(this.value + this.largeChange);
                    break;
                case Keys.Home:
                    this.SetValueByUser(this.minimum);
                    break;
                case Keys.End:
                    this.SetValueByUser(this.maximum);
                    break;
                default:
                    return;
            }

            e.Handled = true;
        }


        /* One LargeChange toward the pointer, until the thumb is under it. */
        private void PageTowardPointer()
        {
            float along = this.AlongOf(this.PointToClient(Cursor.Position));
            float thumb = this.PositionOf(this.value);

            if (Math.Abs(along - thumb) <= this.ThumbHalfWidth + this.Dip(1f))
            {
                this.pageTimer.Stop();
                return;
            }

            this.SetValueByUser(this.value + (along > thumb ? this.largeChange : -this.largeChange));
        }


        private void PageTimer_Tick(object sender, EventArgs e)
        {
            if (this.isPaging == false || (Control.MouseButtons & MouseButtons.Left) == 0)
            {
                this.StopTracking();
                return;
            }

            /* After the first delay the steps repeat at the keyboard repeat rate. */
            this.pageTimer.Interval = Math.Max(1, 400 - SystemInformation.KeyboardSpeed * 12);
            this.PageTowardPointer();
        }


        private void StopTracking()
        {
            this.pageTimer.Stop();
            this.isPaging = false;

            if (this.isDragging)
            {
                this.isDragging = false;
                this.Invalidate();
            }
        }


        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            Rendering.Prepare(graphics);

            Palette palette = this.Palette;
            VisualState state = this.CurrentState;
            bool isEnabled = this.IsEnabled;
            float across = (this.IsVertical ? this.Width : this.Height) / 2f;
            float thumb = this.PositionOf(this.value);
            ColorState surfaceState = ColorStates.ForSurface(isEnabled);
            ColorState thumbState = ColorStates.ForButton(isEnabled, state == VisualState.Pressed || this.isDragging, state == VisualState.PointerOver);

            Color trackColor = this.colors.Track.Resolve(surfaceState, isEnabled ? palette.ControlStrongFillDefault : palette.ControlStrongFillDisabled);
            Color fillColor = this.colors.Value.Resolve(surfaceState, isEnabled ? palette.AccentDefault : palette.AccentDisabled);
            this.FillTrack(graphics, trackColor, this.TrackStart, this.TrackStart + this.TrackLength, across);
            this.FillTrack(graphics, fillColor, this.TrackStart, thumb, across);

            if (this.tickStyle != TickStyle.None)
                this.PaintTicks(graphics, across, this.colors.Tick.Resolve(surfaceState, trackColor));

            /* The thumb: an upright accent bar in a raised outline, its color follows hover and press like a WinUI button. */
            PointF center = this.ToPoint(thumb, across);
            float ring = this.Dip(2f);
            RectangleF bar = this.ThumbRect(center, this.ThumbHalfWidth, this.ThumbHalfLength);
            RectangleF outline = this.ThumbRect(center, this.ThumbHalfWidth + ring, this.ThumbHalfLength + ring);

            Color borderColor = this.colors.ThumbBorder.Resolve(thumbState, palette.ControlSolidFill);
            Rendering.FillRoundedRectangle(graphics, borderColor, outline, this.ThumbHalfWidth + ring);
            Rendering.DrawElevationBorder(graphics, outline, this.ThumbHalfWidth + ring, palette.ControlStrokeDefault, palette.ControlStrokeSecondary, this.ScaleFactor);

            Color barColor = isEnabled == false ? palette.AccentDisabled : state == VisualState.Pressed || this.isDragging ? palette.AccentTertiary : state == VisualState.PointerOver ? palette.AccentSecondary : palette.AccentDefault;
            barColor = this.colors.Thumb.Resolve(thumbState, barColor);
            Rendering.FillRoundedRectangle(graphics, Rendering.Compose(barColor, borderColor), bar, this.ThumbHalfWidth);

            if (this.IsFocusVisible)
                Rendering.DrawFocusVisual(graphics, new RectangleF(0f, 0f, this.Width, this.Height), this.Dip(Rendering.ControlCornerRadius), this.ScaleFactor);
        }


        /* The thumb lies across the track: upright on a horizontal track bar, flat on a vertical one. */
        private RectangleF ThumbRect(PointF center, float halfWidth, float halfLength)
        {
            return this.IsVertical
                ? new RectangleF(center.X - halfLength, center.Y - halfWidth, halfLength * 2f, halfWidth * 2f)
                : new RectangleF(center.X - halfWidth, center.Y - halfLength, halfWidth * 2f, halfLength * 2f);
        }


        /* Ticks sit just outside the thumb, on the sides TickStyle picks. The steps between are left out when they'd be closer than 2 pixels. */
        private void PaintTicks(Graphics graphics, float across, Color color)
        {
            bool isBefore = this.tickStyle == TickStyle.TopLeft || this.tickStyle == TickStyle.Both;
            bool isAfter = this.tickStyle == TickStyle.BottomRight || this.tickStyle == TickStyle.Both;
            float gap = this.ThumbHalfLength + this.Dip(3f);
            float length = this.Dip(4f);

            using (SolidBrush brush = new SolidBrush(color))
            {
                int range = this.maximum - this.minimum;
                bool isDrawingSteps = this.tickFrequency > 0 && range > 0 && this.TrackLength * this.tickFrequency / range >= this.Dip(2f);

                if (isDrawingSteps)
                {
                    for (long tick = this.minimum; tick < this.maximum; tick += this.tickFrequency)
                        this.PaintTick(graphics, brush, this.PositionOf((int)tick), across, gap, length, isBefore, isAfter);
                }
                else
                {
                    this.PaintTick(graphics, brush, this.PositionOf(this.minimum), across, gap, length, isBefore, isAfter);
                }

                this.PaintTick(graphics, brush, this.PositionOf(this.maximum), across, gap, length, isBefore, isAfter);
            }
        }


        private void PaintTick(Graphics graphics, Brush brush, float along, float across, float gap, float length, bool isBefore, bool isAfter)
        {
            float width = Math.Max(1f, this.ScaleFactor);

            if (isBefore)
                graphics.FillRectangle(brush, this.TickRect(along, across - gap - length, width, length));

            if (isAfter)
                graphics.FillRectangle(brush, this.TickRect(along, across + gap, width, length));
        }


        private RectangleF TickRect(float along, float start, float width, float length)
        {
            return this.IsVertical
                ? new RectangleF(start, along - width / 2f, length, width)
                : new RectangleF(along - width / 2f, start, width, length);
        }


        private void FillTrack(Graphics graphics, Color color, float from, float to, float across)
        {
            if (to <= from)
                return;

            float thickness = this.Dip(4f);
            RectangleF rect = this.IsVertical
                ? new RectangleF(across - thickness / 2f, from, thickness, to - from)
                : new RectangleF(from, across - thickness / 2f, to - from, thickness);

            Rendering.FillRoundedRectangle(graphics, color, rect, thickness / 2f);
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
                this.pageTimer.Dispose();

            base.Dispose(disposing);
        }
    }
}
