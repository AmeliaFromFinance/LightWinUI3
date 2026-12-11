using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Design.Serialization;
using System.Drawing.Design;
using System.Globalization;
using System.Reflection;






namespace LightWinUI3
{
    /* The type the values of LightComboBox.ValueItems are read as. None hands them out as they were stored. */
    public enum ItemValueType
    {
        None,
        Boolean,
        Int32,
        Int64,
        Single,
        Double,
        Decimal,
        String,
        DateTime,
    }






    /*
        * A line of a combo box: the text the user sees and the value the program gets.
        * In the designer the value is typed as text, LightComboBox reads it as its ValueType.
    */
    [TypeConverter(typeof(LightComboBoxItemConverter))]
    public class LightComboBoxItem
    {
        private string text = "";
        private object value = null;


        public LightComboBoxItem()
        {
        }


        public LightComboBoxItem(string text, object value)
        {
            this.text = text ?? "";
            this.value = value;
        }


        [Description("The text shown in the combo box.")]
        [DefaultValue("")]
        public string Text
        {
            get { return this.text; }
            set
            {
                this.text = value ?? "";
                this.OnChanged();
            }
        }


        /* Typed as text in the designer, from code any value can be set. */
        [Description("The value of the line, read as the ValueType of the combo box.")]
        [DefaultValue(null)]
        [TypeConverter(typeof(StringConverter))]
        public object Value
        {
            get { return this.value; }
            set
            {
                this.value = value;
                this.OnChanged();
            }
        }


        internal Action Changed { get; set; }


        public override string ToString()
        {
            return this.text;
        }


        private void OnChanged()
        {
            Action changed = this.Changed;
            if (changed != null)
                changed();
        }
    }






    /* Writes a LightComboBoxItem to the designer file as new LightComboBoxItem(text, value). */
    public class LightComboBoxItemConverter : ExpandableObjectConverter
    {
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            return destinationType == typeof(InstanceDescriptor) || base.CanConvertTo(context, destinationType);
        }


        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            LightComboBoxItem item = value as LightComboBoxItem;
            if (destinationType == typeof(InstanceDescriptor) && item != null)
            {
                ConstructorInfo constructor = typeof(LightComboBoxItem).GetConstructor(new Type[] { typeof(string), typeof(object) });
                return new InstanceDescriptor(constructor, new object[] { item.Text, item.Value }, true);
            }

            return base.ConvertTo(context, culture, value, destinationType);
        }
    }






    /* The lines of LightComboBox.ValueItems, every change refills the combo box. */
    public class LightComboBoxItemCollection : Collection<LightComboBoxItem>
    {
        private readonly Action changed;


        internal LightComboBoxItemCollection(Action changed)
        {
            this.changed = changed;
        }


        public void Add(string text, object value)
        {
            this.Add(new LightComboBoxItem(text, value));
        }


        public void AddRange(LightComboBoxItem[] items)
        {
            foreach (LightComboBoxItem item in items)
            {
                item.Changed = this.changed;
                this.Items.Add(item);
            }

            this.changed();
        }


        protected override void InsertItem(int index, LightComboBoxItem item)
        {
            item.Changed = this.changed;
            base.InsertItem(index, item);
            this.changed();
        }


        protected override void SetItem(int index, LightComboBoxItem item)
        {
            this[index].Changed = null;
            item.Changed = this.changed;
            base.SetItem(index, item);
            this.changed();
        }


        protected override void RemoveItem(int index)
        {
            this[index].Changed = null;
            base.RemoveItem(index);
            this.changed();
        }


        protected override void ClearItems()
        {
            foreach (LightComboBoxItem item in this)
                item.Changed = null;

            base.ClearItems();
            this.changed();
        }
    }






    /*
        * Lines with a text and a typed value, an alternative to filling Items with text only.
        * While ValueItems has lines, they are the items of the combo box and SelectedValue is the value of the chosen line as ValueType.
        * DataSource wins over ValueItems.
    */
    public partial class LightComboBox
    {
        private LightComboBoxItemCollection valueItems;
        private ItemValueType valueType = ItemValueType.None;
        private bool isFillingValueItems = false;


        [Category("Data")]
        [Description("Lines with a shown text and a value, used instead of Items. SelectedValue gives the value of the chosen line as ValueType.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Editor("System.ComponentModel.Design.CollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
        public LightComboBoxItemCollection ValueItems
        {
            get
            {
                if (this.valueItems == null)
                    this.valueItems = new LightComboBoxItemCollection(this.ValueItems_Changed);

                return this.valueItems;
            }
        }


        [Category("Data")]
        [Description("The type the values of ValueItems are read as: Boolean, Int32, Int64, Single, Double, Decimal, String or DateTime. None leaves them as stored.")]
        [DefaultValue(ItemValueType.None)]
        public ItemValueType ValueType
        {
            get { return this.valueType; }
            set { this.valueType = value; }
        }


        /* SelectedValue converted to T, the default of T when nothing is chosen. */
        public T GetSelectedValue<T>()
        {
            object selected = this.SelectedValue;
            if (selected == null)
                return default(T);

            if (selected is T)
                return (T)selected;

            return (T)Convert.ChangeType(selected, typeof(T), CultureInfo.InvariantCulture);
        }


        /* The value of a line: a ValueItems line gives its typed value, any other item what ValueMember picks. */
        public object GetItemValue(object item)
        {
            LightComboBoxItem valueItem = item as LightComboBoxItem;
            if (valueItem != null && this.valueMember.Length == 0)
                return this.ConvertValue(valueItem.Value);

            return GetMemberValue(item, this.valueMember);
        }


        /* Text from the designer is read with the invariant culture: 1.5 for numbers, true or false, 1 or 0, and yyyy-MM-dd for dates. */
        private object ConvertValue(object raw)
        {
            if (raw == null || this.valueType == ItemValueType.None)
                return raw;

            try
            {
                return this.ConvertToValueType(raw);
            }
            catch (Exception exception) when (exception is FormatException || exception is InvalidCastException || exception is OverflowException)
            {
                throw new FormatException("The value \"" + raw + "\" can't be read as " + this.valueType + ".", exception);
            }
        }


        private object ConvertToValueType(object raw)
        {
            Type target = GetValueType(this.valueType);
            if (target.IsInstanceOfType(raw))
                return raw;

            string text = raw as string;
            if (text == null)
                return Convert.ChangeType(raw, target, CultureInfo.InvariantCulture);

            text = text.Trim();
            switch (this.valueType)
            {
                case ItemValueType.Boolean:
                    if (text == "1")
                        return true;
                    if (text == "0")
                        return false;
                    return bool.Parse(text);

                case ItemValueType.DateTime:
                    return DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.AllowWhiteSpaces);

                case ItemValueType.String:
                    return raw;

                default:
                    return Convert.ChangeType(text, target, CultureInfo.InvariantCulture);
            }
        }


        private static Type GetValueType(ItemValueType type)
        {
            switch (type)
            {
                case ItemValueType.Boolean:
                    return typeof(bool);
                case ItemValueType.Int32:
                    return typeof(int);
                case ItemValueType.Int64:
                    return typeof(long);
                case ItemValueType.Single:
                    return typeof(float);
                case ItemValueType.Double:
                    return typeof(double);
                case ItemValueType.Decimal:
                    return typeof(decimal);
                case ItemValueType.DateTime:
                    return typeof(DateTime);
                default:
                    return typeof(string);
            }
        }


        /* Refills the combo box from ValueItems, the chosen line stays chosen when it's still there. */
        private void ValueItems_Changed()
        {
            if (this.dataSource != null || this.isFillingValueItems)
            {
                this.Invalidate();
                return;
            }

            this.isFillingValueItems = true;
            object selected = this.SelectedItem;

            this.items.Clear();
            List<object> lines = new List<object>();
            foreach (LightComboBoxItem item in this.valueItems)
                lines.Add(item);

            this.items.AddRange(lines);

            int index = selected == null ? -1 : this.items.IndexOf(selected);
            if (index >= 0)
                this.SelectedIndex = index;

            this.isFillingValueItems = false;
            this.RefreshItemText();
        }


        /* Items filled from ValueItems aren't written to the designer file a second time. */
        private bool ShouldSerializeItems()
        {
            return this.valueItems == null || this.valueItems.Count == 0;
        }
    }
}
