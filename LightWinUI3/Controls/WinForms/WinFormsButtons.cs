using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Input;






namespace LightWinUI3
{
    /*
        * Members of the WinForms controls LightWinUI3 replaces, so a form converts by changing the control types in its Designer.cs.
        * Settings without a WinUI counterpart are accepted but have no effect. They're hidden and not written back, the designer drops them on the next save.
    */
    internal static class WinFormsLayout
    {
        public static TextFormatFlags GetTextFlags(ContentAlignment alignment)
        {
            TextFormatFlags flags;

            if (IsLeft(alignment))
                flags = TextFormatFlags.Left;
            else if (IsRight(alignment))
                flags = TextFormatFlags.Right;
            else
                flags = TextFormatFlags.HorizontalCenter;

            if ((alignment & (ContentAlignment.TopLeft | ContentAlignment.TopCenter | ContentAlignment.TopRight)) != 0)
                return flags | TextFormatFlags.Top;

            if ((alignment & (ContentAlignment.BottomLeft | ContentAlignment.BottomCenter | ContentAlignment.BottomRight)) != 0)
                return flags | TextFormatFlags.Bottom;

            return flags | TextFormatFlags.VerticalCenter;
        }


        public static bool IsLeft(ContentAlignment alignment)
        {
            return (alignment & (ContentAlignment.TopLeft | ContentAlignment.MiddleLeft | ContentAlignment.BottomLeft)) != 0;
        }


        public static bool IsRight(ContentAlignment alignment)
        {
            return (alignment & (ContentAlignment.TopRight | ContentAlignment.MiddleRight | ContentAlignment.BottomRight)) != 0;
        }
    }






    /* Stand-in for FlatButtonAppearance, whose constructor isn't public. Its settings have no effect, Colors replaces them. */
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public sealed class LightFlatAppearance
    {
        internal LightFlatAppearance()
        {
        }


        public Color BorderColor { get; set; } = Color.Empty;
        public int BorderSize { get; set; } = 1;
        public Color CheckedBackColor { get; set; } = Color.Empty;
        public Color MouseDownBackColor { get; set; } = Color.Empty;
        public Color MouseOverBackColor { get; set; } = Color.Empty;
    }






    public partial class LightButton
    {
        private readonly ControlCommand commandBinding;
        private ContentAlignment textAlign = ContentAlignment.MiddleCenter;
        private bool useMnemonic = true;
        private ImageList imageList = null;
        private int imageIndex = -1;
        private string imageKey = "";
        private Image listImage = null;
        private bool isListImageValid = false;
        private readonly LightFlatAppearance flatAppearance = new LightFlatAppearance();


        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Category("Layout")]
        [Description("Whether the button resizes to fit its text and image.")]
        [DefaultValue(false)]
        public override bool AutoSize
        {
            get { return base.AutoSize; }
            set { base.AutoSize = value; }
        }


        [Category("Appearance")]
        [Description("Where the text and image sit horizontally, they're always centered vertically.")]
        [DefaultValue(ContentAlignment.MiddleCenter)]
        public ContentAlignment TextAlign
        {
            get { return this.textAlign; }
            set
            {
                this.textAlign = value;
                this.Invalidate();
            }
        }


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


        [Category("Appearance")]
        [Description("Images the button can take its icon from with ImageIndex or ImageKey. Image wins when both are set.")]
        [DefaultValue(null)]
        public ImageList ImageList
        {
            get { return this.imageList; }
            set
            {
                this.imageList = value;
                this.ResetListImage();
            }
        }


        [Category("Appearance")]
        [Description("Index of the icon in ImageList, -1 for none.")]
        [DefaultValue(-1)]
        [TypeConverter(typeof(ImageIndexConverter))]
        public int ImageIndex
        {
            get { return this.imageIndex; }
            set
            {
                this.imageIndex = value;
                if (value >= 0)
                    this.imageKey = "";

                this.ResetListImage();
            }
        }


        [Category("Appearance")]
        [Description("Key of the icon in ImageList, empty for none.")]
        [DefaultValue("")]
        [TypeConverter(typeof(ImageKeyConverter))]
        public string ImageKey
        {
            get { return this.imageKey; }
            set
            {
                this.imageKey = value ?? "";
                if (this.imageKey.Length > 0)
                    this.imageIndex = -1;

                this.ResetListImage();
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
        public ContentAlignment ImageAlign { get; set; } = ContentAlignment.MiddleCenter;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TextImageRelation TextImageRelation { get; set; } = TextImageRelation.ImageBeforeText;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AutoEllipsis { get; set; } = true;


        [Category("Layout")]
        [Description("GrowOnly never makes the button smaller than its set size, GrowAndShrink always fits the content. Used with AutoSize.")]
        [DefaultValue(AutoSizeMode.GrowOnly)]
        public AutoSizeMode AutoSizeMode
        {
            get { return this.GetAutoSizeMode(); }
            set
            {
                this.SetAutoSizeMode(value);
                this.RequestAutoSize();
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseCompatibleTextRendering { get; set; } = false;


        /* Image if set, otherwise the icon picked from ImageList. */
        private Image DisplayImage
        {
            get
            {
                if (this.Image != null)
                    return this.Image;

                if (this.isListImageValid == false)
                {
                    this.listImage = this.GetListImage();
                    this.isListImageValid = true;
                }

                return this.listImage;
            }
        }


        private TextFormatFlags PrefixFlag
        {
            get
            {
                if (this.useMnemonic == false)
                    return TextFormatFlags.Default;

                return this.ShowKeyboardCues ? Rendering.Mnemonic : Rendering.Mnemonic | TextFormatFlags.HidePrefix;
            }
        }


        private Image GetListImage()
        {
            if (this.imageList == null)
                return null;

            /* ImageList.Images hands out a new bitmap on every read, so the icon is taken once and kept. */
            if (this.imageKey.Length > 0)
                return this.imageList.Images.ContainsKey(this.imageKey) ? this.imageList.Images[this.imageKey] : null;

            if (this.imageIndex >= 0 && this.imageIndex < this.imageList.Images.Count)
                return this.imageList.Images[this.imageIndex];

            return null;
        }


        private void ResetListImage()
        {
            if (this.listImage != null)
                this.listImage.Dispose();

            this.listImage = null;
            this.isListImageValid = false;
            this.RequestAutoSize();
            this.Invalidate();
        }


        private int GetContentLeft(int contentWidth)
        {
            int padding = this.DipInt(12);

            if (WinFormsLayout.IsLeft(this.textAlign))
                return padding;

            if (WinFormsLayout.IsRight(this.textAlign))
                return this.Width - padding - contentWidth;

            return (this.Width - contentWidth) / 2;
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.commandBinding.Detach();
                if (this.listImage != null)
                {
                    this.listImage.Dispose();
                    this.listImage = null;
                }
            }

            base.Dispose(disposing);
        }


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
    }






    public partial class LightHyperlinkButton
    {
        private readonly ImageSource imageSource;
        private ContentAlignment textAlign = ContentAlignment.MiddleCenter;
        private bool useMnemonic = true;


        [Browsable(true)]
        [EditorBrowsable(EditorBrowsableState.Always)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
        [Category("Layout")]
        [Description("Whether the link resizes to fit its text.")]
        [DefaultValue(false)]
        public override bool AutoSize
        {
            get { return base.AutoSize; }
            set { base.AutoSize = value; }
        }


        /* With AutoSize on, the link always fits its text like a WinForms LinkLabel, so the designer shows no resize handles. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AutoSizeMode AutoSizeMode
        {
            get { return this.GetAutoSizeMode(); }
        }


        [Category("Appearance")]
        [Description("Where the text sits inside the link.")]
        [DefaultValue(ContentAlignment.MiddleCenter)]
        public ContentAlignment TextAlign
        {
            get { return this.textAlign; }
            set
            {
                if (this.textAlign == value)
                    return;

                this.textAlign = value;
                this.Invalidate();
                this.OnTextAlignChanged(EventArgs.Empty);
            }
        }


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


        [Category("Appearance")]
        [Description("A 16 pixel icon before the text.")]
        [DefaultValue(null)]
        public Image Image
        {
            get { return this.imageSource.OwnImage; }
            set { this.imageSource.OwnImage = value; }
        }


        [Category("Appearance")]
        [Description("Images the link can take its icon from with ImageIndex or ImageKey. Image wins when both are set.")]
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
        public int PreferredHeight
        {
            get { return this.GetPreferredSize(Size.Empty).Height; }
        }


#if NETCOREAPP
        /* What screen readers announce when the text changes, the type exists only in .NET. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public System.Windows.Forms.Automation.AutomationLiveSetting LiveSetting { get; set; } = System.Windows.Forms.Automation.AutomationLiveSetting.Off;
#endif


        [Browsable(false)]
        public int PreferredWidth
        {
            get { return this.GetPreferredSize(Size.Empty).Width; }
        }


        [Category("Property Changed")]
        public event EventHandler TextAlignChanged;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ContentAlignment ImageAlign { get; set; } = ContentAlignment.MiddleCenter;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool AutoEllipsis { get; set; } = false;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BorderStyle BorderStyle { get; set; } = BorderStyle.None;


        private TextFormatFlags PrefixFlag
        {
            get
            {
                if (this.useMnemonic == false)
                    return TextFormatFlags.Default;

                return this.ShowKeyboardCues ? Rendering.Mnemonic : Rendering.Mnemonic | TextFormatFlags.HidePrefix;
            }
        }


        protected virtual void OnTextAlignChanged(EventArgs e)
        {
            EventHandler handler = this.TextAlignChanged;
            if (handler != null)
                handler(this, e);
        }


        protected override bool ProcessMnemonic(char charCode)
        {
            if (this.useMnemonic && this.CanSelect && IsMnemonic(charCode, this.Text))
            {
                this.Focus();
                this.OnClick(EventArgs.Empty);
                return true;
            }

            return base.ProcessMnemonic(charCode);
        }


        /* Draws the icon where the content starts and returns the bounds left for the text. */
        private Rectangle PaintImage(Graphics graphics, Image image, Rectangle bounds)
        {
            int size = this.DipInt(16);
            int gap = this.Text.Length > 0 ? this.DipInt(8) : 0;
            int textWidth = Rendering.MeasureText(this.Text, this.Font).Width + this.DipInt(4);
            int contentWidth = size + gap + textWidth;

            int left;
            if (WinFormsLayout.IsLeft(this.textAlign))
                left = bounds.X + this.DipInt(4);
            else if (WinFormsLayout.IsRight(this.textAlign))
                left = bounds.Right - this.DipInt(4) - contentWidth;
            else
                left = bounds.X + (bounds.Width - contentWidth) / 2;

            Rectangle imageRect = new Rectangle(left, bounds.Y + (bounds.Height - size) / 2, size, size);
            if (this.IsEnabled)
                graphics.DrawImage(image, imageRect);
            else
                ControlPaint.DrawImageDisabled(graphics, image, imageRect.X, imageRect.Y, this.SurfaceColor);

            /* The text gets exactly its own width, so every alignment draws it right after the icon. */
            int textLeft = imageRect.Right + gap;
            return new Rectangle(textLeft, bounds.Y, Math.Max(0, Math.Min(textWidth, bounds.Right - textLeft)), bounds.Height);
        }


        private void ImageSource_Changed()
        {
            this.RequestAutoSize();
            this.Invalidate();
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
                this.imageSource.Dispose();

            base.Dispose(disposing);
        }


        /* Raised on every click like LinkLabel.LinkClicked, the whole text is the link and its LinkData is NavigateUri. */
        [Category("Action")]
        public event LinkLabelLinkClickedEventHandler LinkClicked;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool LinkVisited { get; set; } = false;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color LinkColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color ActiveLinkColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color VisitedLinkColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color DisabledLinkColor { get; set; } = Color.Empty;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LinkBehavior LinkBehavior { get; set; } = LinkBehavior.SystemDefault;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LinkArea LinkArea { get; set; } = new LinkArea(0, -1);


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FlatStyle FlatStyle { get; set; } = FlatStyle.Standard;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool UseCompatibleTextRendering { get; set; } = false;


        protected virtual void OnLinkClicked(LinkLabelLinkClickedEventArgs e)
        {
            LinkLabelLinkClickedEventHandler handler = this.LinkClicked;
            if (handler != null)
                handler(this, e);
        }
    }
}
