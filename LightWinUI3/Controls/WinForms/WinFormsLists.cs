using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Globalization;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* ComboBox members, including data binding with DataSource, DisplayMember and ValueMember. */
    public partial class LightComboBox
    {
        private ComboBoxStyle editableStyle = ComboBoxStyle.DropDown;
        private int maxLength = 0;
        private bool sorted = false;
        private int dropDownWidth = 0;
        private object dataSource = null;
        private IBindingList boundList = null;
        private string displayMember = "";
        private string valueMember = "";
        private string formatString = "";
        private bool formattingEnabled = false;
        private IFormatProvider formatInfo = null;
        private readonly AutoCompleteStringCollection autoCompleteCustomSource = new AutoCompleteStringCollection();


        /* DropDownList is a plain list, DropDown and Simple add a text field. Simple shows the same box as DropDown. */
        [Category("Appearance")]
        [Description("DropDownList only allows the items of the list, DropDown and Simple let text be typed as well. Same as IsEditable.")]
        [DefaultValue(ComboBoxStyle.DropDownList)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [RefreshProperties(RefreshProperties.All)]
        public ComboBoxStyle DropDownStyle
        {
            get
            {
                if (this.IsEditable == false)
                    return ComboBoxStyle.DropDownList;

                return this.editableStyle;
            }
            set
            {
                ComboBoxStyle oldStyle = this.DropDownStyle;
                if (value != ComboBoxStyle.DropDownList)
                    this.editableStyle = value;

                this.IsEditable = value != ComboBoxStyle.DropDownList;

                if (oldStyle != this.DropDownStyle)
                    this.OnDropDownStyleChanged(EventArgs.Empty);
            }
        }


        [Category("Behavior")]
        [Description("The longest text that can be typed into an editable combo box, 0 for no limit.")]
        [DefaultValue(0)]
        [Localizable(true)]
        public int MaxLength
        {
            get { return this.maxLength; }
            set
            {
                this.maxLength = Math.Max(0, value);
                if (this.textBox != null)
                    this.textBox.MaxLength = this.maxLength;
            }
        }


        [Category("Behavior")]
        [Description("Keeps the items in alphabetical order.")]
        [DefaultValue(false)]
        public bool Sorted
        {
            get { return this.sorted; }
            set
            {
                this.sorted = value;
                if (value)
                {
                    this.SortItems();
                    this.Invalidate();
                }
            }
        }


        [Category("Behavior")]
        [Description("Width of the open list, it's never narrower than the combo box. 0 matches the combo box.")]
        [DefaultValue(0)]
        public int DropDownWidth
        {
            get { return this.dropDownWidth; }
            set { this.dropDownWidth = Math.Max(0, value); }
        }


        [Category("Data")]
        [Description("A list, DataTable or BindingSource the items are taken from.")]
        [DefaultValue(null)]
        [AttributeProvider(typeof(IListSource))]
        [RefreshProperties(RefreshProperties.Repaint)]
        public object DataSource
        {
            get { return this.dataSource; }
            set
            {
                if (this.boundList != null)
                    this.boundList.ListChanged -= BoundList_ListChanged;

                bool hadSource = this.dataSource != null;
                this.dataSource = value;
                this.boundList = this.GetDataList() as IBindingList;

                if (this.boundList != null)
                    this.boundList.ListChanged += BoundList_ListChanged;

                if (value != null || hadSource)
                    this.FillFromDataSource();

                this.OnDataSourceChanged(EventArgs.Empty);
            }
        }


        [Category("Data")]
        [Description("Property of the items shown as their text, empty uses ToString.")]
        [DefaultValue("")]
        [Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        [TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
        public string DisplayMember
        {
            get { return this.displayMember; }
            set
            {
                this.displayMember = value ?? "";
                this.RefreshItemText();
                this.OnDisplayMemberChanged(EventArgs.Empty);
            }
        }


        [Category("Data")]
        [Description("Property of the items returned by SelectedValue, empty returns the item itself.")]
        [DefaultValue("")]
        [Editor("System.Windows.Forms.Design.DataMemberFieldEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        [TypeConverter("System.Windows.Forms.Design.DataMemberFieldConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
        public string ValueMember
        {
            get { return this.valueMember; }
            set
            {
                this.valueMember = value ?? "";
                this.OnValueMemberChanged(EventArgs.Empty);
            }
        }


        [Category("Appearance")]
        [Description("A .NET format string applied to the shown text of the items when FormattingEnabled is on, e.g. C2 or dd.MM.yyyy.")]
        [DefaultValue("")]
        public string FormatString
        {
            get { return this.formatString; }
            set
            {
                this.formatString = value ?? "";
                this.RefreshItemText();
                this.OnFormatStringChanged(EventArgs.Empty);
            }
        }


        /* Like ListControl, FormatString, FormatInfo and the Format event only apply while it's on. */
        [Category("Behavior")]
        [Description("Whether FormatString, FormatInfo and the Format event change the shown text of the items.")]
        [DefaultValue(false)]
        public bool FormattingEnabled
        {
            get { return this.formattingEnabled; }
            set
            {
                if (this.formattingEnabled == value)
                    return;

                this.formattingEnabled = value;
                this.RefreshItemText();
                this.OnFormattingEnabledChanged(EventArgs.Empty);
            }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public IFormatProvider FormatInfo
        {
            get { return this.formatInfo; }
            set
            {
                if (object.Equals(this.formatInfo, value))
                    return;

                this.formatInfo = value;
                this.RefreshItemText();
                this.OnFormatInfoChanged(EventArgs.Empty);
            }
        }


        /* The CurrencyManager of DataSource, null while there's no data source or the combo box isn't on a form yet. */
        [Browsable(false)]
        public CurrencyManager DataManager
        {
            get
            {
                if (this.dataSource == null || this.BindingContext == null)
                    return null;

                return this.BindingContext[this.dataSource] as CurrencyManager;
            }
        }


        [Browsable(false)]
        public int PreferredHeight
        {
            get { return this.Height; }
        }


        [Category("Property Changed")]
        public event EventHandler FormatStringChanged;


        [Category("Property Changed")]
        public event EventHandler FormattingEnabledChanged;


        [Category("Property Changed")]
        public event EventHandler FormatInfoChanged;


        /* Lets the shown text of an item be changed, raised for every item when FormattingEnabled is on. */
        [Category("Property Changed")]
        public event ListControlConvertEventHandler Format;


        /* The items are always drawn the WinUI way, so DrawItem and MeasureItem are accepted but never raised. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public event DrawItemEventHandler DrawItem
        {
            add
            {
            }
            remove
            {
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public event MeasureItemEventHandler MeasureItem
        {
            add
            {
            }
            remove
            {
            }
        }


        /* Height of a row in the open list, the same for every item. */
        public int GetItemHeight(int index)
        {
            if (index < 0 || index >= this.items.Count)
                throw new ArgumentOutOfRangeException("index");

            return this.DipInt(36);
        }


        protected virtual void OnFormatStringChanged(EventArgs e)
        {
            EventHandler handler = this.FormatStringChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnFormattingEnabledChanged(EventArgs e)
        {
            EventHandler handler = this.FormattingEnabledChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnFormatInfoChanged(EventArgs e)
        {
            EventHandler handler = this.FormatInfoChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnFormat(ListControlConvertEventArgs e)
        {
            ListControlConvertEventHandler handler = this.Format;
            if (handler != null)
                handler(this, e);
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        [Bindable(true)]
        public object SelectedValue
        {
            get { return this.selectedIndex >= 0 ? this.GetItemValue(this.items[this.selectedIndex]) : null; }
            set
            {
                /* A value of another type, like 3 for a Double line, is converted to ValueType before it's compared. */
                object target = value;
                if (value != null && this.valueType != ItemValueType.None)
                {
                    try
                    {
                        target = this.ConvertValue(value);
                    }
                    catch (Exception)
                    {
                        target = value;
                    }
                }

                for (int i = 0; i < this.items.Count; i++)
                {
                    if (object.Equals(this.GetItemValue(this.items[i]), target))
                    {
                        this.SelectedIndex = i;
                        return;
                    }
                }

                this.SelectedIndex = -1;
            }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionStart
        {
            get { return this.textBox == null ? 0 : this.textBox.SelectionStart; }
            set
            {
                if (this.textBox != null)
                    this.textBox.SelectionStart = value;
            }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectionLength
        {
            get { return this.textBox == null ? 0 : this.textBox.SelectionLength; }
            set
            {
                if (this.textBox != null)
                    this.textBox.SelectionLength = value;
            }
        }


        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string SelectedText
        {
            get { return this.textBox == null ? "" : this.textBox.SelectedText; }
            set
            {
                if (this.textBox != null)
                    this.textBox.SelectedText = value;
            }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int DropDownHeight { get; set; } = 106;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool IntegralHeight { get; set; } = true;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int ItemHeight { get; set; } = 15;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DrawMode DrawMode { get; set; } = DrawMode.Normal;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public FlatStyle FlatStyle { get; set; } = FlatStyle.Standard;


        /* An editable combo box always completes typed text from its items, these settings have no effect. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AutoCompleteMode AutoCompleteMode { get; set; } = AutoCompleteMode.None;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AutoCompleteSource AutoCompleteSource { get; set; } = AutoCompleteSource.None;


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public AutoCompleteStringCollection AutoCompleteCustomSource
        {
            get { return this.autoCompleteCustomSource; }
        }


        [Category("Behavior")]
        public event EventHandler DropDownStyleChanged;


        [Category("Behavior")]
        public event EventHandler SelectedValueChanged;


        /* Raised only when the user picks an item, not when SelectedIndex is set from code. */
        [Category("Behavior")]
        public event EventHandler SelectionChangeCommitted;


        /* Raised when the user types in an editable combo box, not when Text is set from code. */
        [Category("Behavior")]
        public event EventHandler TextUpdate;


        [Category("Property Changed")]
        public event EventHandler DataSourceChanged;


        [Category("Property Changed")]
        public event EventHandler DisplayMemberChanged;


        [Category("Property Changed")]
        public event EventHandler ValueMemberChanged;


        /* The text shown for an item: its DisplayMember property, then with FormattingEnabled the Format event and FormatString. */
        public string GetItemText(object item)
        {
            object value = GetMemberValue(item, this.displayMember);

            if (this.formattingEnabled)
            {
                ListControlConvertEventArgs e = new ListControlConvertEventArgs(value, typeof(string), item);
                this.OnFormat(e);

                string text = e.Value as string;
                if (text != null && object.ReferenceEquals(e.Value, value) == false)
                    return text;

                IFormattable formattable = value as IFormattable;
                if (formattable != null && this.formatString.Length > 0)
                    return formattable.ToString(this.formatString, this.formatInfo ?? CultureInfo.CurrentCulture);
            }

            return value == null ? "" : Convert.ToString(value, this.formatInfo ?? CultureInfo.CurrentCulture);
        }


        public int FindString(string text)
        {
            return this.FindString(text, -1);
        }


        /* Searches after startIndex and wraps around, like ComboBox.FindString. */
        public int FindString(string text, int startIndex)
        {
            return this.FindItem(text, startIndex, false);
        }


        public int FindStringExact(string text)
        {
            return this.FindStringExact(text, -1);
        }


        public int FindStringExact(string text, int startIndex)
        {
            return this.FindItem(text, startIndex, true);
        }


        public void Select(int start, int length)
        {
            if (this.textBox != null)
                this.textBox.Select(start, length);
        }


        public void SelectAll()
        {
            if (this.textBox != null)
                this.textBox.SelectAll();
        }


        /* Kept for ComboBox code, the box repaints once per change of the items anyway. */
        public void BeginUpdate()
        {
            this.SuspendLayout();
        }


        public void EndUpdate()
        {
            this.ResumeLayout();
            this.Invalidate();
        }


        protected virtual void OnDropDownStyleChanged(EventArgs e)
        {
            EventHandler handler = this.DropDownStyleChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnSelectedValueChanged(EventArgs e)
        {
            EventHandler handler = this.SelectedValueChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnSelectionChangeCommitted(EventArgs e)
        {
            EventHandler handler = this.SelectionChangeCommitted;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnTextUpdate(EventArgs e)
        {
            EventHandler handler = this.TextUpdate;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnDataSourceChanged(EventArgs e)
        {
            EventHandler handler = this.DataSourceChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnDisplayMemberChanged(EventArgs e)
        {
            EventHandler handler = this.DisplayMemberChanged;
            if (handler != null)
                handler(this, e);
        }


        protected virtual void OnValueMemberChanged(EventArgs e)
        {
            EventHandler handler = this.ValueMemberChanged;
            if (handler != null)
                handler(this, e);
        }


        private void SelectByUser(int index)
        {
            int oldIndex = this.selectedIndex;
            this.SelectedIndex = index;

            if (this.selectedIndex != oldIndex)
                this.OnSelectionChangeCommitted(EventArgs.Empty);
        }


        private void SortItems()
        {
            if (this.items.Count < 2)
                return;

            object selected = this.SelectedItem;
            this.items.Sort(CompareItems);
            this.selectedIndex = selected == null ? -1 : this.items.IndexOf(selected);
        }


        private int CompareItems(object first, object second)
        {
            return string.Compare(this.GetItemText(first), this.GetItemText(second), StringComparison.CurrentCulture);
        }


        private int FindItem(string text, int startIndex, bool isExact)
        {
            if (text == null || this.items.Count == 0)
                return -1;

            for (int offset = 1; offset <= this.items.Count; offset++)
            {
                int index = (startIndex + offset + this.items.Count) % this.items.Count;
                string itemText = this.GetItemText(this.items[index]);
                bool isMatch = isExact ? string.Equals(itemText, text, StringComparison.CurrentCultureIgnoreCase) : itemText.StartsWith(text, StringComparison.CurrentCultureIgnoreCase);

                if (isMatch)
                    return index;
            }

            return -1;
        }


        private void RefreshItemText()
        {
            if (this.sorted)
                this.SortItems();

            if (this.textBox != null && this.selectedIndex >= 0)
                this.SetTextBoxText(this.GetItemText(this.items[this.selectedIndex]), false);

            this.Invalidate();
        }


        private IList GetDataList()
        {
            IListSource listSource = this.dataSource as IListSource;
            if (listSource != null)
                return listSource.GetList();

            return this.dataSource as IList;
        }


        /* Like ComboBox, binding replaces the items and selects the first one. */
        private void FillFromDataSource()
        {
            IList list = this.GetDataList();
            object selectedValue = this.SelectedValue;

            this.items.Clear();
            if (list != null)
            {
                object[] copy = new object[list.Count];
                list.CopyTo(copy, 0);
                this.items.AddRange(copy);
            }

            if (selectedValue != null)
                this.SelectedValue = selectedValue;

            if (this.selectedIndex < 0 && this.items.Count > 0)
                this.SelectedIndex = 0;
        }


        private void BoundList_ListChanged(object sender, ListChangedEventArgs e)
        {
            if (e.ListChangedType == ListChangedType.ItemChanged)
                this.RefreshItemText();
            else
                this.FillFromDataSource();
        }


        private static object GetMemberValue(object item, string member)
        {
            if (item == null || string.IsNullOrEmpty(member))
                return item;

            /* A member like Customers.Name names the Name property, the part before belongs to the data source. */
            string name = member.Substring(member.LastIndexOf('.') + 1);
            PropertyDescriptor property = TypeDescriptor.GetProperties(item).Find(name, true);
            return property == null ? item : property.GetValue(item);
        }
    }
}
