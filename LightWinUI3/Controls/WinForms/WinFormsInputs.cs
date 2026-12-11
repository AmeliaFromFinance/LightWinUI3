using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.IO;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* TextBoxBase members, passed through to the native edit box inside. */
    public abstract partial class LightInputHost
    {
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public BorderStyle BorderStyle { get; set; } = BorderStyle.Fixed3D;


        [Category("Behavior")]
        [Description("Whether the selection disappears while the box isn't focused.")]
        [DefaultValue(true)]
        public bool HideSelection
        {
            get { return this.innerBox.HideSelection; }
            set { this.innerBox.HideSelection = value; }
        }


        [Category("Behavior")]
        [Description("Whether the clipboard and editing shortcuts like Ctrl+C and Ctrl+Z work.")]
        [DefaultValue(true)]
        public bool ShortcutsEnabled
        {
            get { return this.innerBox.ShortcutsEnabled; }
            set { this.innerBox.ShortcutsEnabled = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string[] Lines
        {
            get { return this.innerBox.Lines; }
            set { this.innerBox.Lines = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedText
        {
            get { return this.innerBox.SelectedText; }
            set { this.innerBox.SelectedText = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Modified
        {
            get { return this.innerBox.Modified; }
            set { this.innerBox.Modified = value; }
        }


        [Browsable(false)]
        public int TextLength
        {
            get { return this.innerBox.TextLength; }
        }


        [Browsable(false)]
        public bool CanUndo
        {
            get { return this.innerBox.CanUndo; }
        }


        public void AppendText(string text)
        {
            this.innerBox.AppendText(text);
        }


        public void Select(int start, int length)
        {
            this.innerBox.Select(start, length);
        }


        public void DeselectAll()
        {
            this.innerBox.DeselectAll();
        }


        public void Copy()
        {
            this.innerBox.Copy();
        }


        public void Cut()
        {
            this.innerBox.Cut();
        }


        public void Paste()
        {
            this.innerBox.Paste();
        }


        public void Undo()
        {
            this.innerBox.Undo();
        }


        public void ClearUndo()
        {
            this.innerBox.ClearUndo();
        }


        public void ScrollToCaret()
        {
            this.innerBox.ScrollToCaret();
        }


        public int GetLineFromCharIndex(int index)
        {
            return this.innerBox.GetLineFromCharIndex(index);
        }


        public int GetFirstCharIndexFromLine(int lineNumber)
        {
            return this.innerBox.GetFirstCharIndexFromLine(lineNumber);
        }


        public int GetFirstCharIndexOfCurrentLine()
        {
            return this.innerBox.GetFirstCharIndexOfCurrentLine();
        }


        /* Positions are in the coordinates of this control, not of the edit box inside. */
        public int GetCharIndexFromPosition(Point point)
        {
            Point location = this.innerBox.Location;
            return this.innerBox.GetCharIndexFromPosition(new Point(point.X - location.X, point.Y - location.Y));
        }


        public Point GetPositionFromCharIndex(int index)
        {
            Point position = this.innerBox.GetPositionFromCharIndex(index);
            Point location = this.innerBox.Location;
            return new Point(position.X + location.X, position.Y + location.Y);
        }


        [Category("Property Changed")]
        public event EventHandler AcceptsTabChanged;


        [Category("Property Changed")]
        public event EventHandler HideSelectionChanged;


        [Category("Property Changed")]
        public event EventHandler ModifiedChanged;


        [Category("Property Changed")]
        public event EventHandler MultilineChanged;


        [Category("Property Changed")]
        public event EventHandler ReadOnlyChanged;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public event EventHandler BorderStyleChanged
        {
            add
            {
            }
            remove
            {
            }
        }


        [Browsable(false)]
        public int PreferredHeight
        {
            get { return this.GetPreferredSize(Size.Empty).Height; }
        }


        /* The point is in the coordinates of this control. */
        public char GetCharFromPosition(Point point)
        {
            Point location = this.innerBox.Location;
            return this.innerBox.GetCharFromPosition(new Point(point.X - location.X, point.Y - location.Y));
        }


        /* The change events of the edit box are raised again with this control as the sender. */
        private void HookInnerBoxEvents()
        {
            this.innerBox.AcceptsTabChanged += InnerBox_AcceptsTabChanged;
            this.innerBox.HideSelectionChanged += InnerBox_HideSelectionChanged;
            this.innerBox.ModifiedChanged += InnerBox_ModifiedChanged;
            this.innerBox.MultilineChanged += InnerBox_MultilineChanged;
            this.innerBox.ReadOnlyChanged += InnerBox_ReadOnlyChanged;
        }


        protected virtual void OnAcceptsTabChanged(EventArgs e)
        {
            EventHandler handler = this.AcceptsTabChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnHideSelectionChanged(EventArgs e)
        {
            EventHandler handler = this.HideSelectionChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnModifiedChanged(EventArgs e)
        {
            EventHandler handler = this.ModifiedChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnMultilineChanged(EventArgs e)
        {
            EventHandler handler = this.MultilineChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnReadOnlyChanged(EventArgs e)
        {
            EventHandler handler = this.ReadOnlyChanged;
            if (handler != null)
                handler(this, e);
        }


        private void InnerBox_AcceptsTabChanged(object sender, EventArgs e)
        {
            this.OnAcceptsTabChanged(e);
        }


        private void InnerBox_HideSelectionChanged(object sender, EventArgs e)
        {
            this.OnHideSelectionChanged(e);
        }


        private void InnerBox_ModifiedChanged(object sender, EventArgs e)
        {
            this.OnModifiedChanged(e);
        }


        private void InnerBox_MultilineChanged(object sender, EventArgs e)
        {
            this.OnMultilineChanged(e);
        }


        private void InnerBox_ReadOnlyChanged(object sender, EventArgs e)
        {
            this.OnReadOnlyChanged(e);
        }


        /* Key and click events of the edit box are raised by this control, the event arguments are shared so Handled still works. */
        private void InnerBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            this.OnKeyPress(e);
        }


        private void InnerBox_KeyUp(object sender, KeyEventArgs e)
        {
            this.OnKeyUp(e);
        }


        private void InnerBox_Click(object sender, EventArgs e)
        {
            this.OnClick(e);
        }


        private void InnerBox_DoubleClick(object sender, EventArgs e)
        {
            this.OnDoubleClick(e);
        }
    }






    public partial class LightTextBox
    {
        [Category("Property Changed")]
        public event EventHandler TextAlignChanged;


        protected virtual void OnTextAlignChanged(EventArgs e)
        {
            EventHandler handler = this.TextAlignChanged;
            if (handler != null)
                handler(this, e);
        }


        private void TextBox_TextAlignChanged(object sender, EventArgs e)
        {
            this.OnTextAlignChanged(e);
        }


        [Category("Behavior")]
        [Description("How typed text is completed from AutoCompleteSource.")]
        [DefaultValue(AutoCompleteMode.None)]
        public AutoCompleteMode AutoCompleteMode
        {
            get { return this.TextBox.AutoCompleteMode; }
            set { this.TextBox.AutoCompleteMode = value; }
        }


        [Category("Behavior")]
        [Description("Where completions come from.")]
        [DefaultValue(AutoCompleteSource.None)]
        public AutoCompleteSource AutoCompleteSource
        {
            get { return this.TextBox.AutoCompleteSource; }
            set { this.TextBox.AutoCompleteSource = value; }
        }


        [Category("Behavior")]
        [Description("Completions used when AutoCompleteSource is CustomSource.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Editor("System.Windows.Forms.Design.ListControlStringCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        [Localizable(true)]
        public AutoCompleteStringCollection AutoCompleteCustomSource
        {
            get { return this.TextBox.AutoCompleteCustomSource; }
            set { this.TextBox.AutoCompleteCustomSource = value; }
        }
    }






    public partial class LightRichTextBox
    {
        [Category("Behavior")]
        [Description("Whether Tab types a tab instead of moving the focus.")]
        [DefaultValue(false)]
        public bool AcceptsTab
        {
            get { return this.RichTextBox.AcceptsTab; }
            set { this.RichTextBox.AcceptsTab = value; }
        }


        [Category("Behavior")]
        [Description("Whether the text can span several lines.")]
        [DefaultValue(true)]
        public bool Multiline
        {
            get { return this.RichTextBox.Multiline; }
            set { this.RichTextBox.Multiline = value; }
        }


        [Category("Behavior")]
        [Description("Whether shortcuts like Ctrl+B and Ctrl+L change the formatting.")]
        [DefaultValue(true)]
        public bool RichTextShortcutsEnabled
        {
            get { return this.RichTextBox.RichTextShortcutsEnabled; }
            set { this.RichTextBox.RichTextShortcutsEnabled = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public RichTextBoxLanguageOptions LanguageOption
        {
            get { return this.RichTextBox.LanguageOption; }
            set { this.RichTextBox.LanguageOption = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string RedoActionName
        {
            get { return this.RichTextBox.RedoActionName; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string UndoActionName
        {
            get { return this.RichTextBox.UndoActionName; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionCharOffset
        {
            get { return this.RichTextBox.SelectionCharOffset; }
            set { this.RichTextBox.SelectionCharOffset = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionHangingIndent
        {
            get { return this.RichTextBox.SelectionHangingIndent; }
            set { this.RichTextBox.SelectionHangingIndent = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SelectionProtected
        {
            get { return this.RichTextBox.SelectionProtected; }
            set { this.RichTextBox.SelectionProtected = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionRightIndent
        {
            get { return this.RichTextBox.SelectionRightIndent; }
            set { this.RichTextBox.SelectionRightIndent = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int[] SelectionTabs
        {
            get { return this.RichTextBox.SelectionTabs; }
            set { this.RichTextBox.SelectionTabs = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public RichTextBoxSelectionTypes SelectionType
        {
            get { return this.RichTextBox.SelectionType; }
        }


        public bool CanPaste(DataFormats.Format clipFormat)
        {
            return this.RichTextBox.CanPaste(clipFormat);
        }


        public void Paste(DataFormats.Format clipFormat)
        {
            this.RichTextBox.Paste(clipFormat);
        }


        [Category("Behavior")]
        public event ContentsResizedEventHandler ContentsResized;


        [Category("Behavior")]
        public event EventHandler HScroll;


        [Category("Behavior")]
        public event EventHandler VScroll;


        [Category("Behavior")]
        public event EventHandler ImeChange;


        [Category("Behavior")]
        public event EventHandler Protected;


        private void HookRichTextBoxEvents()
        {
            this.RichTextBox.ContentsResized += RichTextBox_ContentsResized;
            this.RichTextBox.HScroll += RichTextBox_HScroll;
            this.RichTextBox.VScroll += RichTextBox_VScroll;
            this.RichTextBox.ImeChange += RichTextBox_ImeChange;
            this.RichTextBox.Protected += RichTextBox_Protected;
        }


        protected virtual void OnContentsResized(ContentsResizedEventArgs e)
        {
            ContentsResizedEventHandler handler = this.ContentsResized;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnHScroll(EventArgs e)
        {
            EventHandler handler = this.HScroll;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnVScroll(EventArgs e)
        {
            EventHandler handler = this.VScroll;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnImeChange(EventArgs e)
        {
            EventHandler handler = this.ImeChange;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnProtected(EventArgs e)
        {
            EventHandler handler = this.Protected;
            if (handler != null)
                handler(this, e);
        }


        private void RichTextBox_ContentsResized(object sender, ContentsResizedEventArgs e)
        {
            this.OnContentsResized(e);
        }


        private void RichTextBox_HScroll(object sender, EventArgs e)
        {
            this.OnHScroll(e);
        }


        private void RichTextBox_VScroll(object sender, EventArgs e)
        {
            this.OnVScroll(e);
        }


        private void RichTextBox_ImeChange(object sender, EventArgs e)
        {
            this.OnImeChange(e);
        }


        private void RichTextBox_Protected(object sender, EventArgs e)
        {
            this.OnProtected(e);
        }


        [Category("Behavior")]
        [Description("Raised when a web address in the text is clicked, needs DetectUrls.")]
        public event LinkClickedEventHandler LinkClicked;


        [Category("Behavior")]
        public event EventHandler SelectionChanged;


        [Category("Behavior")]
        [Description("Zoom of the text, 1 is 100%.")]
        [DefaultValue(1f)]
        public float ZoomFactor
        {
            get { return this.RichTextBox.ZoomFactor; }
            set { this.RichTextBox.ZoomFactor = value; }
        }


        [Category("Behavior")]
        [Description("Whether double-clicking and dragging selects whole words.")]
        [DefaultValue(false)]
        public bool AutoWordSelection
        {
            get { return this.RichTextBox.AutoWordSelection; }
            set { this.RichTextBox.AutoWordSelection = value; }
        }


        [Category("Behavior")]
        [Description("Whether text, images and files can be dropped into the box.")]
        [DefaultValue(false)]
        public bool EnableAutoDragDrop
        {
            get { return this.RichTextBox.EnableAutoDragDrop; }
            set { this.RichTextBox.EnableAutoDragDrop = value; }
        }


        [Category("Behavior")]
        [Description("Whether a margin on the left lets whole lines be selected.")]
        [DefaultValue(false)]
        public bool ShowSelectionMargin
        {
            get { return this.RichTextBox.ShowSelectionMargin; }
            set { this.RichTextBox.ShowSelectionMargin = value; }
        }


        [Category("Behavior")]
        [Description("Indent of bulleted text in pixels.")]
        [DefaultValue(0)]
        public int BulletIndent
        {
            get { return this.RichTextBox.BulletIndent; }
            set { this.RichTextBox.BulletIndent = value; }
        }


        [Category("Behavior")]
        [Description("Width a line can reach before it wraps, 0 wraps at the edge of the box.")]
        [DefaultValue(0)]
        public int RightMargin
        {
            get { return this.RichTextBox.RightMargin; }
            set { this.RichTextBox.RightMargin = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SelectionColor
        {
            get { return this.RichTextBox.SelectionColor; }
            set { this.RichTextBox.SelectionColor = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color SelectionBackColor
        {
            get { return this.RichTextBox.SelectionBackColor; }
            set { this.RichTextBox.SelectionBackColor = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Font SelectionFont
        {
            get { return this.RichTextBox.SelectionFont; }
            set { this.RichTextBox.SelectionFont = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public HorizontalAlignment SelectionAlignment
        {
            get { return this.RichTextBox.SelectionAlignment; }
            set { this.RichTextBox.SelectionAlignment = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool SelectionBullet
        {
            get { return this.RichTextBox.SelectionBullet; }
            set { this.RichTextBox.SelectionBullet = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionIndent
        {
            get { return this.RichTextBox.SelectionIndent; }
            set { this.RichTextBox.SelectionIndent = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedRtf
        {
            get { return this.RichTextBox.SelectedRtf; }
            set { this.RichTextBox.SelectedRtf = value; }
        }


        [Browsable(false)]
        public bool CanRedo
        {
            get { return this.RichTextBox.CanRedo; }
        }


        public void Redo()
        {
            this.RichTextBox.Redo();
        }


        public void LoadFile(string path)
        {
            this.RichTextBox.LoadFile(path);
        }


        public void LoadFile(string path, RichTextBoxStreamType fileType)
        {
            this.RichTextBox.LoadFile(path, fileType);
        }


        public void LoadFile(Stream data, RichTextBoxStreamType fileType)
        {
            this.RichTextBox.LoadFile(data, fileType);
        }


        public void SaveFile(string path)
        {
            this.RichTextBox.SaveFile(path);
        }


        public void SaveFile(string path, RichTextBoxStreamType fileType)
        {
            this.RichTextBox.SaveFile(path, fileType);
        }


        public void SaveFile(Stream data, RichTextBoxStreamType fileType)
        {
            this.RichTextBox.SaveFile(data, fileType);
        }


        public int Find(string text)
        {
            return this.RichTextBox.Find(text);
        }


        public int Find(string text, RichTextBoxFinds options)
        {
            return this.RichTextBox.Find(text, options);
        }


        public int Find(string text, int start, RichTextBoxFinds options)
        {
            return this.RichTextBox.Find(text, start, options);
        }


        public int Find(string text, int start, int end, RichTextBoxFinds options)
        {
            return this.RichTextBox.Find(text, start, end, options);
        }


        protected virtual void OnLinkClicked(LinkClickedEventArgs e)
        {
            LinkClickedEventHandler handler = this.LinkClicked;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnSelectionChanged(EventArgs e)
        {
            EventHandler handler = this.SelectionChanged;
            if (handler != null)
                handler(this, e);
        }


        private void RichTextBox_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            this.OnLinkClicked(e);
        }


        private void RichTextBox_SelectionChanged(object sender, EventArgs e)
        {
            this.OnSelectionChanged(e);
        }
    }






    public partial class LightMaskedTextBox
    {
        [Category("Behavior")]
        [Description("Kept for TextBoxBase, a masked text box never takes Tab.")]
        [DefaultValue(false)]
        public bool AcceptsTab
        {
            get { return this.MaskedTextBox.AcceptsTab; }
            set { this.MaskedTextBox.AcceptsTab = value; }
        }


        /* MaskedTextBox is always a single line, setting Multiline has no effect. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool Multiline
        {
            get { return this.MaskedTextBox.Multiline; }
            set { this.MaskedTextBox.Multiline = value; }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool WordWrap
        {
            get { return this.MaskedTextBox.WordWrap; }
            set { this.MaskedTextBox.WordWrap = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormatProvider FormatProvider
        {
            get { return this.MaskedTextBox.FormatProvider; }
            set { this.MaskedTextBox.FormatProvider = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IsOverwriteMode
        {
            get { return this.MaskedTextBox.IsOverwriteMode; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public MaskedTextProvider MaskedTextProvider
        {
            get { return this.MaskedTextBox.MaskedTextProvider; }
        }


        [Category("Property Changed")]
        public event EventHandler IsOverwriteModeChanged;


        [Category("Property Changed")]
        public event EventHandler MaskChanged;


        [Category("Property Changed")]
        public event EventHandler TextAlignChanged;


        private void HookMaskedTextBoxEvents()
        {
            this.MaskedTextBox.IsOverwriteModeChanged += MaskedTextBox_IsOverwriteModeChanged;
            this.MaskedTextBox.MaskChanged += MaskedTextBox_MaskChanged;
            this.MaskedTextBox.TextAlignChanged += MaskedTextBox_TextAlignChanged;
        }


        protected virtual void OnIsOverwriteModeChanged(EventArgs e)
        {
            EventHandler handler = this.IsOverwriteModeChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnMaskChanged(EventArgs e)
        {
            EventHandler handler = this.MaskChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnTextAlignChanged(EventArgs e)
        {
            EventHandler handler = this.TextAlignChanged;
            if (handler != null)
                handler(this, e);
        }


        private void MaskedTextBox_IsOverwriteModeChanged(object sender, EventArgs e)
        {
            this.OnIsOverwriteModeChanged(e);
        }


        private void MaskedTextBox_MaskChanged(object sender, EventArgs e)
        {
            this.OnMaskChanged(e);
        }


        private void MaskedTextBox_TextAlignChanged(object sender, EventArgs e)
        {
            this.OnTextAlignChanged(e);
        }


        [Category("Behavior")]
        public event MaskInputRejectedEventHandler MaskInputRejected;


        [Category("Focus")]
        public event TypeValidationEventHandler TypeValidationCompleted;


        [Category("Behavior")]
        [Description("Whether a rejected character beeps.")]
        [DefaultValue(false)]
        public bool BeepOnError
        {
            get { return this.MaskedTextBox.BeepOnError; }
            set { this.MaskedTextBox.BeepOnError = value; }
        }


        [Category("Behavior")]
        [Description("Whether the prompt characters hide while the box isn't focused.")]
        [DefaultValue(false)]
        public bool HidePromptOnLeave
        {
            get { return this.MaskedTextBox.HidePromptOnLeave; }
            set { this.MaskedTextBox.HidePromptOnLeave = value; }
        }


        [Category("Behavior")]
        [Description("Whether only ASCII letters are accepted.")]
        [DefaultValue(false)]
        public bool AsciiOnly
        {
            get { return this.MaskedTextBox.AsciiOnly; }
            set { this.MaskedTextBox.AsciiOnly = value; }
        }


        [Category("Behavior")]
        [Description("Whether the prompt character can be typed as input.")]
        [DefaultValue(true)]
        public bool AllowPromptAsInput
        {
            get { return this.MaskedTextBox.AllowPromptAsInput; }
            set { this.MaskedTextBox.AllowPromptAsInput = value; }
        }


        [Category("Behavior")]
        [Description("Which literals and prompts are copied to the clipboard.")]
        [DefaultValue(MaskFormat.IncludeLiterals)]
        public MaskFormat CutCopyMaskFormat
        {
            get { return this.MaskedTextBox.CutCopyMaskFormat; }
            set { this.MaskedTextBox.CutCopyMaskFormat = value; }
        }


        [Category("Behavior")]
        [Description("Whether typing inserts or overwrites.")]
        [DefaultValue(InsertKeyMode.Default)]
        public InsertKeyMode InsertKeyMode
        {
            get { return this.MaskedTextBox.InsertKeyMode; }
            set { this.MaskedTextBox.InsertKeyMode = value; }
        }


        [Category("Behavior")]
        [Description("Whether pasted text stops at the first rejected character.")]
        [DefaultValue(false)]
        public bool RejectInputOnFirstFailure
        {
            get { return this.MaskedTextBox.RejectInputOnFirstFailure; }
            set { this.MaskedTextBox.RejectInputOnFirstFailure = value; }
        }


        [Category("Behavior")]
        [Description("Whether typing the prompt character clears the position.")]
        [DefaultValue(true)]
        public bool ResetOnPrompt
        {
            get { return this.MaskedTextBox.ResetOnPrompt; }
            set { this.MaskedTextBox.ResetOnPrompt = value; }
        }


        [Category("Behavior")]
        [Description("Whether typing a space clears the position.")]
        [DefaultValue(true)]
        public bool ResetOnSpace
        {
            get { return this.MaskedTextBox.ResetOnSpace; }
            set { this.MaskedTextBox.ResetOnSpace = value; }
        }


        [Category("Behavior")]
        [Description("Whether typing a literal of the mask moves past it.")]
        [DefaultValue(true)]
        public bool SkipLiterals
        {
            get { return this.MaskedTextBox.SkipLiterals; }
            set { this.MaskedTextBox.SkipLiterals = value; }
        }


        [Category("Appearance")]
        [Description("Alignment of the text inside the box.")]
        [DefaultValue(HorizontalAlignment.Left)]
        public HorizontalAlignment TextAlign
        {
            get { return this.MaskedTextBox.TextAlign; }
            set { this.MaskedTextBox.TextAlign = value; }
        }


        [Category("Behavior")]
        [Description("Hides the text behind this character, leave empty to show the text.")]
        [DefaultValue('\0')]
        public char PasswordChar
        {
            get { return this.MaskedTextBox.PasswordChar; }
            set { this.MaskedTextBox.PasswordChar = value; }
        }


        [Category("Behavior")]
        [Description("Hides the text behind the system password character.")]
        [DefaultValue(false)]
        public bool UseSystemPasswordChar
        {
            get { return this.MaskedTextBox.UseSystemPasswordChar; }
            set { this.MaskedTextBox.UseSystemPasswordChar = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Type ValidatingType
        {
            get { return this.MaskedTextBox.ValidatingType; }
            set { this.MaskedTextBox.ValidatingType = value; }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public CultureInfo Culture
        {
            get { return this.MaskedTextBox.Culture; }
            set { this.MaskedTextBox.Culture = value; }
        }


        [Browsable(false)]
        public bool MaskFull
        {
            get { return this.MaskedTextBox.MaskFull; }
        }


        public object ValidateText()
        {
            return this.MaskedTextBox.ValidateText();
        }


        protected virtual void OnMaskInputRejected(MaskInputRejectedEventArgs e)
        {
            MaskInputRejectedEventHandler handler = this.MaskInputRejected;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnTypeValidationCompleted(TypeValidationEventArgs e)
        {
            TypeValidationEventHandler handler = this.TypeValidationCompleted;
            if (handler != null)
                handler(this, e);
        }


        private void MaskedTextBox_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            this.OnMaskInputRejected(e);
        }


        private void MaskedTextBox_TypeValidationCompleted(object sender, TypeValidationEventArgs e)
        {
            this.OnTypeValidationCompleted(e);
        }
    }






    /* NumericUpDown members. The designer casts NumericUpDown to ISupportInitialize, so the interface is required. */
    public partial class LightNumberBox : ISupportInitialize
    {
        private bool isInitializing = false;
        private bool hexadecimal = false;
        private bool thousandsSeparator = false;


        [Category("Appearance")]
        [Description("Shows and accepts the number in hexadecimal.")]
        [DefaultValue(false)]
        public bool Hexadecimal
        {
            get { return this.hexadecimal; }
            set
            {
                this.hexadecimal = value;
                this.UpdateText();
            }
        }


        [Category("Data")]
        [Description("Groups the digits with the thousands separator of the culture.")]
        [DefaultValue(false)]
        public bool ThousandsSeparator
        {
            get { return this.thousandsSeparator; }
            set
            {
                this.thousandsSeparator = value;
                this.UpdateText();
            }
        }


        [Category("Appearance")]
        [Description("Alignment of the number inside the box.")]
        [DefaultValue(HorizontalAlignment.Left)]
        public HorizontalAlignment TextAlign
        {
            get { return ((TextBox)this.InnerBox).TextAlign; }
            set { ((TextBox)this.InnerBox).TextAlign = value; }
        }


        [Category("Behavior")]
        [Description("Whether the Up and Down keys change the number.")]
        [DefaultValue(true)]
        public bool InterceptArrowKeys { get; set; } = true;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public LeftRightAlignment UpDownAlign { get; set; } = LeftRightAlignment.Right;


        /* Holding an arrow key repeats at the keyboard's rate, so the accelerations are kept but not used. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public NumericUpDownAccelerationCollection Accelerations { get; } = new NumericUpDownAccelerationCollection();


        public void BeginInit()
        {
            this.isInitializing = true;
        }


        public void EndInit()
        {
            this.isInitializing = false;
            this.value = Math.Max(this.minimum, Math.Min(this.maximum, Math.Round(this.value, this.decimalPlaces)));
            this.UpdateText();
        }


        private string FormatValue(decimal number)
        {
            if (this.hexadecimal)
                return ((long)Math.Truncate(number)).ToString("X", CultureInfo.InvariantCulture);

            string format = (this.thousandsSeparator ? "N" : "F") + this.decimalPlaces.ToString(CultureInfo.InvariantCulture);
            return number.ToString(format, CultureInfo.CurrentCulture);
        }


        private bool TryParseValue(string text, out decimal number)
        {
            if (this.hexadecimal == false)
                return decimal.TryParse(text, NumberStyles.Number, CultureInfo.CurrentCulture, out number);

            long parsed;
            bool isParsed = long.TryParse(text.Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out parsed);
            number = parsed;
            return isParsed;
        }
    }
}
