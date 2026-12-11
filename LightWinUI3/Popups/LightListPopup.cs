using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* The rounded list of a combo box: owner drawn items, mouse wheel scrolling and keyboard navigation. */
    [ToolboxItem(false)]
    public class LightListPopup : LightPopupWindow
    {
        private IList<object> items = new List<object>();
        private int selectedIndex = -1;
        private int hotIndex = -1;
        private int pressedIndex = -1;
        private int firstVisible = 0;


        /* Raised when an item is clicked or confirmed with Enter. */
        public event EventHandler<int> ItemChosen;


        public int ListWidth { get; set; } = 200;
        public int MaxVisibleItems { get; set; } = 10;
        public Font ItemFont { get; set; } = null;


        /* Turns an item into the text shown for it, null uses the item's ToString. */
        public Func<object, string> ItemText { get; set; } = null;


        /* Set when the owner has a text field, Space and Home/End then keep typing instead of moving in the list. */
        public bool IsTextInput { get; set; } = false;


        /* The optional colors of the list, the DropDown colors of the combo box that opens it. Null keeps the theme's. */
        public DropDownColors Colors { get; set; } = null;


        protected override Color BackgroundColor
        {
            get
            {
                Color theme = base.BackgroundColor;
                return this.Colors == null ? theme : Rendering.Compose(this.Colors.Fill.Resolve(ColorState.Default, theme), theme);
            }
        }


        protected override Color BorderColor
        {
            get { return this.Colors == null ? base.BorderColor : this.Colors.Border.Resolve(ColorState.Default, base.BorderColor); }
        }


        public IList<object> Items
        {
            get { return this.items; }
            set
            {
                this.items = value ?? new List<object>();
                this.hotIndex = -1;
                this.firstVisible = 0;
            }
        }


        public int SelectedIndex
        {
            get { return this.selectedIndex; }
            set
            {
                this.selectedIndex = value;
                this.HotIndex = value;
            }
        }


        /* The highlighted item, moved by the mouse and the arrow keys. */
        public int HotIndex
        {
            get { return this.hotIndex; }
            set
            {
                this.hotIndex = Math.Max(-1, Math.Min(this.items.Count - 1, value));
                this.EnsureVisible(this.hotIndex);
                this.Redraw();
            }
        }


        protected override bool ClosesOnOwnerClick
        {
            get { return false; }
        }


        private int ItemHeight
        {
            get { return this.DipInt(36f); }
        }


        private int Padding4
        {
            get { return this.DipInt(4f); }
        }


        private int VisibleCount
        {
            get { return Math.Max(1, Math.Min(this.items.Count, this.MaxVisibleItems)); }
        }


        private Font EffectiveFont
        {
            get { return this.ItemFont ?? Typography.Body; }
        }


        protected override Size MeasureContent()
        {
            return new Size(this.ListWidth, this.VisibleCount * this.ItemHeight + this.Padding4 * 2);
        }


        private void EnsureVisible(int index)
        {
            if (index < 0)
                return;

            if (index < this.firstVisible)
                this.firstVisible = index;
            else if (index >= this.firstVisible + this.VisibleCount)
                this.firstVisible = index - this.VisibleCount + 1;
        }


        private int IndexAt(Point point)
        {
            if (point.X < 0 || point.X >= this.ContentSize.Width)
                return -1;

            int row = (point.Y - this.Padding4) / this.ItemHeight;
            if (point.Y < this.Padding4 || row >= this.VisibleCount)
                return -1;

            int index = this.firstVisible + row;
            return index < this.items.Count ? index : -1;
        }


        private void Choose(int index)
        {
            if (index < 0 || index >= this.items.Count)
                return;

            this.selectedIndex = index;
            this.Dismiss();

            EventHandler<int> handler = this.ItemChosen;
            if (handler != null)
                handler(this, index);
        }






        protected override void OnContentMouseMove(Point point)
        {
            int index = this.IndexAt(point);
            if (index != this.hotIndex && index >= 0)
            {
                this.hotIndex = index;
                this.Redraw();
            }
        }


        protected override void OnContentMouseDown(Point point, MouseButtons button)
        {
            this.pressedIndex = button == MouseButtons.Left ? this.IndexAt(point) : -1;
            this.Redraw();
        }


        protected override void OnContentMouseUp(Point point, MouseButtons button)
        {
            int index = this.IndexAt(point);
            bool isClick = index >= 0 && index == this.pressedIndex;
            this.pressedIndex = -1;

            if (isClick)
                this.Choose(index);
            else
                this.Redraw();
        }


        protected override void OnContentMouseWheel(int delta)
        {
            int maximum = Math.Max(0, this.items.Count - this.VisibleCount);
            this.firstVisible = Math.Max(0, Math.Min(maximum, this.firstVisible - Math.Sign(delta) * 3));
            this.Redraw();
        }


        protected override bool ProcessPopupKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Down:
                    this.HotIndex = this.hotIndex + 1;
                    return true;
                case Keys.Up:
                    this.HotIndex = Math.Max(0, this.hotIndex - 1);
                    return true;
                case Keys.PageDown:
                    this.HotIndex = this.hotIndex + this.VisibleCount;
                    return true;
                case Keys.PageUp:
                    this.HotIndex = Math.Max(0, this.hotIndex - this.VisibleCount);
                    return true;
                case Keys.Home:
                    if (this.IsTextInput)
                        return false;

                    this.HotIndex = 0;
                    return true;
                case Keys.End:
                    if (this.IsTextInput)
                        return false;

                    this.HotIndex = this.items.Count - 1;
                    return true;
                case Keys.Enter:
                    this.Choose(this.hotIndex);
                    return true;
                case Keys.Space:
                    if (this.IsTextInput)
                        return false;

                    this.Choose(this.hotIndex);
                    return true;
                case Keys.Tab:
                case Keys.F4:
                case Keys.Alt | Keys.Up:
                    this.Dismiss();
                    return keyData != Keys.Tab;
            }

            return base.ProcessPopupKey(keyData);
        }






        protected override void PaintContent(Graphics graphics, Rectangle bounds)
        {
            Rendering.Prepare(graphics);

            Palette palette = Theme.Palette;
            float scale = this.ScaleFactor;
            Color surface = this.BackgroundColor;
            int padding = this.Padding4;
            int itemHeight = this.ItemHeight;

            for (int row = 0; row < this.VisibleCount; row++)
            {
                int index = this.firstVisible + row;
                if (index >= this.items.Count)
                    break;

                Rectangle itemBounds = new Rectangle(0, padding + row * itemHeight, bounds.Width, itemHeight);
                RectangleF item = new RectangleF(padding, itemBounds.Y + 2f * scale, bounds.Width - padding * 2, itemHeight - 4f * scale);
                bool isSelected = index == this.selectedIndex;
                bool isHot = index == this.hotIndex;
                bool isPressed = index == this.pressedIndex;

                ItemStateColors itemFill = this.Colors != null ? this.Colors.ItemFill : null;
                ItemStateColors itemText = this.Colors != null ? this.Colors.ItemText : null;
                Color fill = Glyphs.GetItemFill(isSelected, isHot, isPressed, true, itemFill);
                Rendering.FillRoundedRectangle(graphics, fill, item, Rendering.ControlCornerRadius * scale);

                if (isSelected)
                    Glyphs.DrawSelectionIndicator(graphics, item, true, scale, this.Colors != null ? this.Colors.Indicator : null);

                Rectangle textRect = new Rectangle((int)(item.X + 12f * scale), itemBounds.Y, (int)(item.Width - 20f * scale), itemBounds.Height);
                Color text = Glyphs.GetItemText(palette.TextPrimary, isSelected, isHot, isPressed, true, itemText);
                Rendering.DrawText(graphics, this.ItemText != null ? this.ItemText(this.items[index]) : Convert.ToString(this.items[index]), this.EffectiveFont, textRect, text, Rendering.Compose(fill, surface), TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
            }

            /* A thin scroll indicator when not every item fits. */
            if (this.items.Count > this.VisibleCount)
            {
                float track = bounds.Height - padding * 2f;
                float length = Math.Max(this.Dip(24f), track * this.VisibleCount / this.items.Count);
                float top = padding + (track - length) * this.firstVisible / Math.Max(1, this.items.Count - this.VisibleCount);
                Rendering.FillRoundedRectangle(graphics, palette.ControlStrongFillDefault, new RectangleF(bounds.Width - this.Dip(5f), top, this.Dip(2f), length), this.Dip(1f));
            }
        }
    }
}
