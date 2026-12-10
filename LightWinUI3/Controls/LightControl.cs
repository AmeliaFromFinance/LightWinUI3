using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* Auto follows the mouse and keyboard, the other values pin a look for previews and screenshots. */
    public enum VisualState
    {
        Auto,
        Rest,
        PointerOver,
        Pressed,
    }






    /* Base of the controls LightWinUI3 paints from scratch. */
    [ToolboxItem(false)]
    public abstract class LightControl : Control
    {
        private bool isPointerOver = false;
        private bool isPressed = false;
        private VisualState forcedState = VisualState.Auto;
        private bool forceFocusVisual = false;


        [Browsable(false)] // Hides it from the Properties window.
        [EditorBrowsable(EditorBrowsableState.Never)] // Hides it from IntelliSense.
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public VisualState ForcedState
        {
            get { return this.forcedState; }
            set
            {
                this.forcedState = value;
                this.OnVisualStateChanged();
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ForceFocusVisual
        {
            get { return this.forceFocusVisual; }
            set
            {
                this.forceFocusVisual = value;
                this.OnVisualStateChanged();
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public override Color BackColor
        {
            get { return base.BackColor; }
            set { base.BackColor = value; }
        }






        protected LightControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            this.BackColor = Color.Transparent;

            Theme.Changed += Theme_Changed;
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
                Theme.Changed -= Theme_Changed;

            base.Dispose(disposing);
        }


        private void Theme_Changed(object sender, EventArgs e)
        {
            if (this.IsDisposed == false)
                this.OnThemeChanged();
        }


        protected virtual void OnThemeChanged()
        {
            this.Invalidate();
        }


        protected virtual void OnVisualStateChanged()
        {
            this.Invalidate();
        }






        protected Palette Palette
        {
            get { return Theme.Palette; }
        }


        /* The solid color behind the control, used to compose translucent colors and text. */
        protected Color SurfaceColor
        {
            get { return Rendering.GetSurfaceColor(this.Parent); }
        }


        protected float ScaleFactor
        {
            get { return this.DeviceDpi / 96f; }
        }


        /* Converts a size in device independent pixels to pixels of the current monitor. */
        protected float Dip(float value)
        {
            return value * this.ScaleFactor;
        }


        protected int DipInt(float value)
        {
            return (int)Math.Round(value * this.ScaleFactor);
        }


        protected bool IsPointerOver
        {
            get { return this.isPointerOver; }
        }


        protected VisualState CurrentState
        {
            get
            {
                if (this.forcedState != VisualState.Auto)
                    return this.forcedState;

                if (this.isPressed)
                    return VisualState.Pressed;

                return this.isPointerOver ? VisualState.PointerOver : VisualState.Rest;
            }
        }


        /* The state the optional colors are picked for, checked controls use the Checked states. */
        protected ColorState GetColorState(bool isChecked)
        {
            VisualState state = this.CurrentState;
            return ColorStates.ForToggle(this.Enabled, state == VisualState.Pressed, state == VisualState.PointerOver, isChecked);
        }


        /* Repaints when one of the control's optional colors changes. */
        protected void Colors_Changed(object sender, EventArgs e)
        {
            this.Invalidate();
        }


        protected bool IsFocusVisible
        {
            get { return this.forceFocusVisual || (this.Focused && this.ShowFocusCues); }
        }


        protected bool IsAnimated
        {
            get { return this.DesignMode == false && this.forcedState == VisualState.Auto; }
        }






        protected void SetPressed(bool isPressed)
        {
            if (this.isPressed == isPressed)
                return;

            this.isPressed = isPressed;
            this.OnVisualStateChanged();
        }


        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.isPointerOver = true;
            this.OnVisualStateChanged();
        }


        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.isPointerOver = false;
            this.OnVisualStateChanged();
        }


        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);

            if (e.Button != MouseButtons.Left)
                return;

            if (this.CanSelect)
                this.Focus();

            this.SetPressed(true);
        }


        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);

            if (e.Button == MouseButtons.Left)
                this.SetPressed(false);
        }


        protected override void OnMouseCaptureChanged(EventArgs e)
        {
            base.OnMouseCaptureChanged(e);

            if (this.Capture == false)
                this.SetPressed(false);
        }


        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);

            if (this.Enabled == false)
            {
                this.isPressed = false;
                this.isPointerOver = false;
            }

            this.OnVisualStateChanged();
        }


        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            this.Invalidate();
        }


        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            this.SetPressed(false);
            this.Invalidate();
        }


        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);
            this.Invalidate();
        }


        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            this.Invalidate();
        }
    }
}
