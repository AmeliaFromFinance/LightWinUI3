using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Input;






namespace LightWinUI3
{
    /* CheckBox and RadioButton members shared by the check box, radio button and toggle switch. */
    public abstract partial class LightToggleBase
    {
        private bool useMnemonic = true;
        private readonly LightFlatAppearance flatAppearance = new LightFlatAppearance();
        private readonly ImageSource imageSource;
        private readonly ControlCommand commandBinding;
        private Appearance appearance = Appearance.Normal;


        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Category("Layout")]
        [Description("Whether the control resizes to fit its text.")]
        [DefaultValue(false)]
        public override bool AutoSize
        {
            get { return base.AutoSize; }
            set { base.AutoSize = value; }
        }


        /* With AutoSize on, the control always fits its text like a WinForms CheckBox, so the designer shows no resize handles. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AutoSizeMode AutoSizeMode
        {
            get { return this.GetAutoSizeMode(); }
        }


        [Category("Behavior")]
        [Description("Whether a click changes the state, turn it off to change it only from code.")]
        [DefaultValue(true)]
        public bool AutoCheck { get; set; } = true;


        [Category("Appearance")]
        [Description("Whether an ampersand in the text underlines the next letter as the access key.")]
        [DefaultValue(true)]
        public bool UseMnemonic
        {
            get { return this.useMnemonic; }
            set
            {
                this.useMnemonic = value;
                this.Invalidate();
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseVisualStyleBackColor { get; set; } = true;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FlatStyle FlatStyle { get; set; } = FlatStyle.Standard;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LightFlatAppearance FlatAppearance
        {
            get { return this.flatAppearance; }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ContentAlignment CheckAlign { get; set; } = ContentAlignment.MiddleLeft;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ContentAlignment TextAlign { get; set; } = ContentAlignment.MiddleLeft;


        /* Button appearance isn't drawn, the control always looks like a WinUI check box, radio button or switch. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Appearance Appearance
        {
            get { return this.appearance; }
            set
            {
                if (this.appearance == value)
                    return;

                this.appearance = value;
                this.OnAppearanceChanged(EventArgs.Empty);
            }
        }


        [Category("Property Changed")]
        public event EventHandler AppearanceChanged;


        [Category("Appearance")]
        [Description("A 16 pixel icon between the glyph and the text.")]
        [DefaultValue(null)]
        public Image Image
        {
            get { return this.imageSource.OwnImage; }
            set { this.imageSource.OwnImage = value; }
        }


        [Category("Appearance")]
        [Description("Images the control can take its icon from with ImageIndex or ImageKey. Image wins when both are set.")]
        [DefaultValue(null)]
        public ImageList ImageList
        {
            get { return this.imageSource.ImageList; }
            set { this.imageSource.ImageList = value; }
        }


        [Category("Appearance")]
        [Description("Index of the icon in ImageList, -1 for none.")]
        [DefaultValue(-1)]
        [TypeConverter(typeof(ImageIndexConverter))]
        public int ImageIndex
        {
            get { return this.imageSource.ImageIndex; }
            set { this.imageSource.ImageIndex = value; }
        }


        [Category("Appearance")]
        [Description("Key of the icon in ImageList, empty for none.")]
        [DefaultValue("")]
        [TypeConverter(typeof(ImageKeyConverter))]
        public string ImageKey
        {
            get { return this.imageSource.ImageKey; }
            set { this.imageSource.ImageKey = value; }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ContentAlignment ImageAlign { get; set; } = ContentAlignment.MiddleCenter;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TextImageRelation TextImageRelation { get; set; } = TextImageRelation.ImageBeforeText;


        /* Executed on every click, its CanExecute turns the control on and off. Same as ButtonBase.Command of .NET 7 and later. */
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Bindable(true)]
        public ICommand Command
        {
            get { return this.commandBinding.Command; }
            set
            {
                if (this.commandBinding.Command == value)
                    return;

                this.commandBinding.Command = value;
                this.OnCommandChanged(EventArgs.Empty);
            }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Bindable(true)]
        public object CommandParameter
        {
            get { return this.commandBinding.Parameter; }
            set
            {
                if (object.Equals(this.commandBinding.Parameter, value))
                    return;

                this.commandBinding.Parameter = value;
                this.OnCommandParameterChanged(EventArgs.Empty);
            }
        }


        [Category("Property Changed")]
        public event EventHandler CommandChanged;


        [Category("Property Changed")]
        public event EventHandler CommandParameterChanged;


        [Category("Property Changed")]
        public event EventHandler CommandCanExecuteChanged;


        protected virtual void OnCommandChanged(EventArgs e)
        {
            EventHandler handler = this.CommandChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnCommandParameterChanged(EventArgs e)
        {
            EventHandler handler = this.CommandParameterChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnCommandCanExecuteChanged(EventArgs e)
        {
            EventHandler handler = this.CommandCanExecuteChanged;
            if (handler != null)
                handler(this, e);
        }


        private void CommandBinding_CanExecuteChanged(object sender, EventArgs e)
        {
            this.OnCommandCanExecuteChanged(e);
        }


        protected virtual void OnAppearanceChanged(EventArgs e)
        {
            EventHandler handler = this.AppearanceChanged;
            if (handler != null)
                handler(this, e);
        }


        private void ImageSource_Changed()
        {
            this.RequestAutoSize();
            this.Invalidate();
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.imageSource.Dispose();
                this.commandBinding.Detach();
            }

            base.Dispose(disposing);
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AutoEllipsis { get; set; } = true;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseCompatibleTextRendering { get; set; } = false;


        private TextFormatFlags PrefixFlag
        {
            get
            {
                if (this.useMnemonic == false)
                    return TextFormatFlags.Default;

                return this.ShowKeyboardCues ? Rendering.Mnemonic : Rendering.Mnemonic | TextFormatFlags.HidePrefix;
            }
        }
    }






    public partial class LightRadioButton
    {
        /* Clicks the radio button from code, like RadioButton.PerformClick. */
        public void PerformClick()
        {
            if (this.CanSelect)
                this.OnClick(EventArgs.Empty);
        }
    }






    public partial class LightToggleSwitch
    {
        /* CheckBox names for IsOn and Toggled, so a check box converts to a switch without code changes. */
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Checked
        {
            get { return this.IsOn; }
            set { this.IsOn = value; }
        }


        [Browsable(false)]
        public event EventHandler CheckedChanged
        {
            add { this.Toggled += value; }
            remove { this.Toggled -= value; }
        }


        /* A switch has no third state, Indeterminate turns it on like CheckBox.Checked does. */
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public CheckState CheckState
        {
            get { return this.IsOn ? CheckState.Checked : CheckState.Unchecked; }
            set { this.IsOn = value != CheckState.Unchecked; }
        }


        [Browsable(false)]
        public event EventHandler CheckStateChanged
        {
            add { this.Toggled += value; }
            remove { this.Toggled -= value; }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ThreeState { get; set; } = false;
    }
}
