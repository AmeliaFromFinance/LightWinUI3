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


        protected override Size MeasureContent()
        {
            Size text = this.TextSize;
            return new Size(text.Width + this.DipInt(18f), text.Height + this.DipInt(14f));
        }


        protected override void PaintContent(Graphics graphics, Rectangle bounds)
        {
            Rectangle textRect = new Rectangle(this.DipInt(9f), this.DipInt(6f), bounds.Width - this.DipInt(18f), bounds.Height - this.DipInt(12f));
            Rendering.DrawText(graphics, this.TipText, Typography.Body, textRect, Theme.Palette.TextPrimary, this.BackgroundColor, TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
        }
    }






    /*
        * Tool tips with rounded corners and a shadow on every Windows version, drawn by LightWinUI3.
        * Adds a "ToolTip on ..." property to every control in the designer, like the standard ToolTip component.
        * LightSystemToolTip is the variant based on the native tool tip window.
    */
    [ToolboxBitmap(typeof(ToolTip))]
    [ProvideProperty("ToolTip", typeof(Control))]
    public class LightToolTip : Component, IExtenderProvider
    {
        private readonly Dictionary<Control, string> texts = new Dictionary<Control, string>();
        private readonly Timer showTimer = new Timer();
        private readonly Timer hideTimer = new Timer();
        private LightToolTipPopup popup = null;
        private Control pendingControl = null;


        [Category("Behavior")]
        [Description("Milliseconds the pointer rests on a control before the tip appears.")]
        [DefaultValue(500)]
        public int InitialDelay { get; set; } = 500;


        [Category("Behavior")]
        [Description("Milliseconds the tip stays visible.")]
        [DefaultValue(5000)]
        public int AutoPopDelay { get; set; } = 5000;


        [Category("Behavior")]
        [DefaultValue(true)]
        public bool Active { get; set; } = true;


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

            if (this.popup != null)
                this.popup.Dismiss();
        }






        private void Control_MouseEnter(object sender, EventArgs e)
        {
            if (this.Active == false)
                return;

            this.pendingControl = (Control)sender;
            this.showTimer.Interval = Math.Max(1, this.InitialDelay);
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

            if (this.popup == null)
                this.popup = new LightToolTipPopup();

            this.popup.TipText = this.GetToolTip(control);

            /* Below the pointer, like the native tool tip. */
            Point cursor = Cursor.Position;
            this.popup.ShowAt(control, new Point(cursor.X, cursor.Y + (int)Math.Round(20 * control.DeviceDpi / 96f)));

            this.hideTimer.Interval = Math.Max(1, this.AutoPopDelay);
            this.hideTimer.Start();
        }


        private void HideTimer_Tick(object sender, EventArgs e)
        {
            this.Hide();
        }


        /* The tip as it would appear on screen, for previews. */
        public static Bitmap RenderPreview(Control owner, string text)
        {
            using (LightToolTipPopup preview = new LightToolTipPopup())
            {
                preview.TipText = text;
                return preview.RenderPreview(owner);
            }
        }
    }
}
