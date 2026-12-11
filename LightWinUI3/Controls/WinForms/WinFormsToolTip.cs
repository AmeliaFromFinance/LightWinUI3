using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* ToolTip members, so a ToolTip converts by changing its type in the designer file. */
    public partial class LightToolTip
    {
        private string toolTipTitle = "";
        private ToolTipIcon toolTipIcon = ToolTipIcon.None;
        private int automaticDelay = 500;
        private int lastHideTicks = int.MinValue;


        [Category("Appearance")]
        [Description("A bold line shown above the text of every tip, empty for none.")]
        [DefaultValue("")]
        [Localizable(true)]
        public string ToolTipTitle
        {
            get { return this.toolTipTitle; }
            set { this.toolTipTitle = value ?? ""; }
        }


        [Category("Appearance")]
        [Description("Icon before the title, it's only shown when ToolTipTitle isn't empty.")]
        [DefaultValue(ToolTipIcon.None)]
        public ToolTipIcon ToolTipIcon
        {
            get { return this.toolTipIcon; }
            set { this.toolTipIcon = value; }
        }


        [Category("Behavior")]
        [Description("Milliseconds before the next tip appears when the pointer moves from one control to another.")]
        [DefaultValue(100)]
        public int ReshowDelay { get; set; } = 100;


        /* Sets the other delays from one value, the way ToolTip does. */
        [Category("Behavior")]
        [Description("Sets InitialDelay to this value, AutoPopDelay to ten times it and ReshowDelay to a fifth of it.")]
        [DefaultValue(500)]
        [RefreshProperties(RefreshProperties.All)]
        public int AutomaticDelay
        {
            get { return this.automaticDelay; }
            set
            {
                this.automaticDelay = Math.Max(0, value);
                this.InitialDelay = this.automaticDelay;
                this.AutoPopDelay = this.automaticDelay * 10;
                this.ReshowDelay = this.automaticDelay / 5;
            }
        }


        [Category("Behavior")]
        [Description("Whether tips also appear while the program isn't the active one.")]
        [DefaultValue(false)]
        public bool ShowAlways { get; set; } = false;


        [Category("Behavior")]
        [Description("Whether ampersands are removed from the text, && keeps one.")]
        [DefaultValue(false)]
        public bool StripAmpersands { get; set; } = false;


        [Category("Data")]
        [Description("Any object to keep with the component.")]
        [DefaultValue(null)]
        [Bindable(true)]
        [TypeConverter(typeof(StringConverter))]
        public object Tag { get; set; } = null;


        /* Colors.Fill.Default under another name, SystemColors.Info, the ToolTip default, counts as no color. */
        [Category("Appearance")]
        [Description("Background of the tips, same as Colors.Fill.Default. Empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [RefreshProperties(RefreshProperties.Repaint)]
        public Color BackColor
        {
            get { return this.colors.Fill.Default.IsEmpty ? SystemColors.Info : this.colors.Fill.Default; }
            set { this.colors.Fill.Default = IsSystemColor(value, KnownColor.Info) ? Color.Empty : value; }
        }


        /* Colors.Text.Default under another name, SystemColors.InfoText, the ToolTip default, counts as no color. */
        [Category("Appearance")]
        [Description("Text color of the tips, same as Colors.Text.Default. Empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [RefreshProperties(RefreshProperties.Repaint)]
        public Color ForeColor
        {
            get { return this.colors.Text.Default.IsEmpty ? SystemColors.InfoText : this.colors.Text.Default; }
            set { this.colors.Text.Default = IsSystemColor(value, KnownColor.InfoText) ? Color.Empty : value; }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsBalloon { get; set; } = false;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseAnimation { get; set; } = true;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseFading { get; set; } = true;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool OwnerDraw { get; set; } = false;


        /* Raised before a tip opens, setting Cancel keeps it closed. */
        [Category("Behavior")]
        public event PopupEventHandler Popup;


        /* LightWinUI3 always draws the tips itself, so a handler of Draw is accepted but never called. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public event DrawToolTipEventHandler Draw
        {
            add
            {
            }
            remove
            {
            }
        }


        /* Shows the text below the pointer until Hide is called. */
        public void Show(string text, IWin32Window window)
        {
            Control control = GetControl(window);
            Point cursor = Cursor.Position;
            this.ShowPopup(control, text, new Point(cursor.X, cursor.Y + (int)Math.Round(20 * control.DeviceDpi / 96f)), 0);
        }


        public void Show(string text, IWin32Window window, int duration)
        {
            Control control = GetControl(window);
            Point cursor = Cursor.Position;
            this.ShowPopup(control, text, new Point(cursor.X, cursor.Y + (int)Math.Round(20 * control.DeviceDpi / 96f)), duration);
        }


        /* The point is in the client coordinates of the window. */
        public void Show(string text, IWin32Window window, Point point)
        {
            this.Show(text, window, point, 0);
        }


        public void Show(string text, IWin32Window window, Point point, int duration)
        {
            Control control = GetControl(window);
            this.ShowPopup(control, text, control.PointToScreen(point), duration);
        }


        public void Show(string text, IWin32Window window, int x, int y)
        {
            this.Show(text, window, new Point(x, y), 0);
        }


        public void Show(string text, IWin32Window window, int x, int y, int duration)
        {
            this.Show(text, window, new Point(x, y), duration);
        }


        public void Hide(IWin32Window window)
        {
            this.Hide();
        }


        public void RemoveAll()
        {
            Control[] controls = new Control[this.texts.Count];
            this.texts.Keys.CopyTo(controls, 0);

            foreach (Control control in controls)
                this.SetToolTip(control, null);
        }


        /* Moving straight from one control to another uses ReshowDelay, as long as the last tip closed less than InitialDelay ago. */
        private bool IsReshowing
        {
            get { return this.lastHideTicks != int.MinValue && Environment.TickCount - this.lastHideTicks < this.InitialDelay; }
        }


        private bool OnPopup(Control control)
        {
            PopupEventHandler handler = this.Popup;
            if (handler == null)
                return true;

            PopupEventArgs e = new PopupEventArgs(control, control, false, this.popup.TipSize);
            handler(this, e);
            return e.Cancel == false;
        }


        private static Control GetControl(IWin32Window window)
        {
            Control control = window as Control ?? Control.FromHandle(window.Handle);
            if (control == null)
                throw new ArgumentException("The window must be a control of this program.", "window");

            return control;
        }


        private static string RemoveAmpersands(string text)
        {
            return string.IsNullOrEmpty(text) ? text : text.Replace("&&", "\0").Replace("&", "").Replace("\0", "&");
        }


        private static bool IsSystemColor(Color color, KnownColor knownColor)
        {
            return color.IsKnownColor && color.ToKnownColor() == knownColor;
        }
    }
}
