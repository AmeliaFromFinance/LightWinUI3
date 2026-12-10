using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* An entry of a LightContextMenu: a command, a check item, a sub menu or a separator. */
    [ToolboxItem(false)]
    [DesignTimeVisible(false)]
    [DefaultEvent("Click")]
    [DefaultProperty("Text")]
    public class LightMenuItem : Component
    {
        private readonly LightMenuItemCollection items;


        [Category("Appearance")]
        [Description("The command text, \"-\" makes a separator.")]
        [DefaultValue("")]
        [Localizable(true)]
        public string Text { get; set; } = "";


        [Category("Appearance")]
        [Description("Shortcut shown at the right edge, e.g. Ctrl+C. Only a label, the shortcut itself is handled by the form.")]
        [DefaultValue("")]
        [Localizable(true)]
        public string ShortcutText { get; set; } = "";


        [Category("Appearance")]
        [Description("A 16x16 icon shown before the text.")]
        [DefaultValue(null)]
        public Image Image { get; set; } = null;


        [Category("Appearance")]
        [Description("Shows a check mark before the text.")]
        [DefaultValue(false)]
        public bool Checked { get; set; } = false;


        [Category("Behavior")]
        [Description("Whether clicking the item toggles Checked.")]
        [DefaultValue(false)]
        public bool CheckOnClick { get; set; } = false;


        [Category("Behavior")]
        [DefaultValue(true)]
        public bool Enabled { get; set; } = true;


        [Category("Behavior")]
        [DefaultValue(true)]
        public bool Visible { get; set; } = true;


        [Category("Data")]
        [DefaultValue(null)]
        [TypeConverter(typeof(StringConverter))]
        public object Tag { get; set; } = null;


        [Category("Behavior")]
        [Description("Items of the sub menu opened from this item.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public LightMenuItemCollection Items
        {
            get { return this.items; }
        }


        [Category("Action")]
        public event EventHandler Click;


        public LightMenuItem()
        {
            this.items = new LightMenuItemCollection();
        }


        public LightMenuItem(string text) : this()
        {
            this.Text = text;
        }


        public LightMenuItem(string text, EventHandler click) : this(text)
        {
            if (click != null)
                this.Click += click;
        }


        [Browsable(false)]
        public bool IsSeparator
        {
            get { return this.Text == "-"; }
        }


        [Browsable(false)]
        public bool HasSubMenu
        {
            get { return this.items.Any(item => item.Visible); }
        }


        public void PerformClick()
        {
            if (this.Enabled == false)
                return;

            if (this.CheckOnClick)
                this.Checked = !this.Checked;

            EventHandler handler = this.Click;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }


        public override string ToString()
        {
            return this.Text;
        }
    }






    public class LightMenuItemCollection : Collection<LightMenuItem>
    {
        public LightMenuItem Add(string text)
        {
            LightMenuItem item = new LightMenuItem(text);
            this.Add(item);
            return item;
        }


        public LightMenuItem Add(string text, EventHandler click)
        {
            LightMenuItem item = new LightMenuItem(text, click);
            this.Add(item);
            return item;
        }


        public void AddSeparator()
        {
            this.Add(new LightMenuItem("-"));
        }


        public void AddRange(LightMenuItem[] items)
        {
            foreach (LightMenuItem item in items)
                this.Add(item);
        }
    }






    /* The rounded window of a menu or sub menu. */
    [ToolboxItem(false)]
    public class LightMenuPopup : LightPopupWindow
    {
        private readonly List<LightMenuItem> items;
        private readonly Timer subMenuTimer = new Timer();
        private int hotIndex = -1;
        private int pressedIndex = -1;
        private LightMenuPopup subMenu = null;
        private int subMenuIndex = -1;


        /* Raised by the root menu when an item was clicked anywhere in the menu tree. */
        public event EventHandler<LightMenuItem> ItemClicked;


        /* The optional colors of the menu, those of the LightContextMenu that opens it. Sub menus share them. Null keeps the theme's. */
        public MenuColors Colors { get; set; } = null;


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


        private Color GlyphColor(Color theme)
        {
            return this.Colors == null ? theme : this.Colors.Glyph.Resolve(ColorState.Default, theme);
        }


        public LightMenuPopup(IEnumerable<LightMenuItem> items)
        {
            this.items = items.Where(item => item.Visible).ToList();
            this.subMenuTimer.Interval = 300;
            this.subMenuTimer.Tick += SubMenuTimer_Tick;
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.subMenuTimer.Dispose();
                if (this.subMenu != null)
                    this.subMenu.Dispose();
            }

            base.Dispose(disposing);
        }


        public int HotIndex
        {
            get { return this.hotIndex; }
            set
            {
                this.hotIndex = value;
                this.Redraw();
            }
        }


        private LightMenuPopup RootMenu
        {
            get
            {
                LightMenuPopup current = this;
                while (current.ParentPopup is LightMenuPopup)
                    current = (LightMenuPopup)current.ParentPopup;

                return current;
            }
        }


        private bool HasChecks
        {
            get { return this.items.Any(item => item.Checked || item.CheckOnClick); }
        }


        private bool HasImages
        {
            get { return this.items.Any(item => item.Image != null); }
        }


        private int ItemHeight
        {
            get { return this.DipInt(32f); }
        }


        private int SeparatorHeight
        {
            get { return this.DipInt(9f); }
        }


        private int Padding4
        {
            get { return this.DipInt(4f); }
        }


        private float TextLeft
        {
            get
            {
                float left = 12f;
                if (this.HasChecks)
                    left += 28f;
                if (this.HasImages)
                    left += 28f;

                return this.Dip(left);
            }
        }


        protected override Size MeasureContent()
        {
            Font font = Typography.Body;
            int textWidth = 0;
            int shortcutWidth = 0;
            int height = this.Padding4 * 2;

            foreach (LightMenuItem item in this.items)
            {
                if (item.IsSeparator)
                {
                    height += this.SeparatorHeight;
                    continue;
                }

                height += this.ItemHeight;
                textWidth = Math.Max(textWidth, Rendering.MeasureText(item.Text, font).Width);

                if (item.ShortcutText.Length > 0)
                    shortcutWidth = Math.Max(shortcutWidth, Rendering.MeasureText(item.ShortcutText, font).Width);
            }

            int width = (int)this.TextLeft + textWidth + this.DipInt(24f) + (shortcutWidth > 0 ? shortcutWidth + this.DipInt(24f) : 0) + (this.items.Any(item => item.HasSubMenu) ? this.DipInt(20f) : 0);
            return new Size(Math.Max(this.DipInt(120f), width + this.Padding4 * 2), height);
        }


        private Rectangle GetItemBounds(int index)
        {
            int y = this.Padding4;
            for (int i = 0; i < index; i++)
                y += this.items[i].IsSeparator ? this.SeparatorHeight : this.ItemHeight;

            return new Rectangle(0, y, this.ContentSize.Width, this.items[index].IsSeparator ? this.SeparatorHeight : this.ItemHeight);
        }


        private int IndexAt(Point point)
        {
            if (point.X < 0 || point.X >= this.ContentSize.Width)
                return -1;

            for (int i = 0; i < this.items.Count; i++)
            {
                if (this.GetItemBounds(i).Contains(point))
                    return this.items[i].IsSeparator ? -1 : i;
            }

            return -1;
        }


        private bool IsSelectable(int index)
        {
            return index >= 0 && index < this.items.Count && this.items[index].IsSeparator == false && this.items[index].Enabled;
        }






        private void OpenSubMenu(int index, bool selectFirst)
        {
            if (this.subMenuIndex == index && this.subMenu != null && this.subMenu.IsOpen)
                return;

            this.CloseSubMenu();

            if (this.IsSelectable(index) == false || this.items[index].HasSubMenu == false)
                return;

            this.subMenu = new LightMenuPopup(this.items[index].Items);
            this.subMenu.ParentPopup = this;
            this.subMenu.Colors = this.Colors;
            this.subMenuIndex = index;

            Rectangle item = this.GetItemBounds(index);
            Rectangle content = this.ContentScreenBounds;
            this.subMenu.ShowAt(this.OwnerControl, new Point(content.Right - this.DipInt(4f), content.Top + item.Top - this.Padding4));

            /* No room on the right: open on the left side instead. */
            Rectangle screen = Screen.FromPoint(content.Location).WorkingArea;
            if (this.subMenu.ContentScreenBounds.Left < content.Right - this.DipInt(8f))
                this.subMenu.ShowAt(this.OwnerControl, new Point(Math.Max(screen.Left, content.Left - this.subMenu.ContentScreenBounds.Width + this.DipInt(4f)), content.Top + item.Top - this.Padding4));

            if (selectFirst)
                this.subMenu.MoveHot(1);
        }


        private void CloseSubMenu()
        {
            if (this.subMenu == null)
                return;

            this.subMenu.Dismiss();
            this.subMenu.Dispose();
            this.subMenu = null;
            this.subMenuIndex = -1;
        }


        private void SubMenuTimer_Tick(object sender, EventArgs e)
        {
            this.subMenuTimer.Stop();
            this.OpenSubMenu(this.hotIndex, false);
        }


        private void ActivateItem(int index)
        {
            if (this.IsSelectable(index) == false)
                return;

            LightMenuItem item = this.items[index];
            if (item.HasSubMenu)
            {
                this.OpenSubMenu(index, true);
                return;
            }

            LightMenuPopup root = this.RootMenu;
            root.Dismiss();
            item.PerformClick();

            EventHandler<LightMenuItem> handler = root.ItemClicked;
            if (handler != null)
                handler(root, item);
        }


        private void MoveHot(int direction)
        {
            if (this.items.Count == 0)
                return;

            int index = this.hotIndex < 0 ? (direction > 0 ? -1 : this.items.Count) : this.hotIndex;
            for (int step = 0; step < this.items.Count; step++)
            {
                index += direction;
                if (index >= this.items.Count)
                    index = 0;
                else if (index < 0)
                    index = this.items.Count - 1;

                if (this.IsSelectable(index))
                {
                    this.HotIndex = index;
                    return;
                }
            }
        }


        protected override void OnPopupClosed(EventArgs e)
        {
            this.subMenuTimer.Stop();
            this.hotIndex = -1;
            base.OnPopupClosed(e);
        }






        protected override void OnContentMouseMove(Point point)
        {
            int index = this.IndexAt(point);
            if (index == this.hotIndex || index < 0)
                return;

            this.HotIndex = index;
            this.subMenuTimer.Stop();

            if (index != this.subMenuIndex)
                this.subMenuTimer.Start();
        }


        protected override void OnContentMouseDown(Point point, MouseButtons button)
        {
            this.pressedIndex = this.IndexAt(point);
            this.Redraw();
        }


        protected override void OnContentMouseUp(Point point, MouseButtons button)
        {
            int index = this.IndexAt(point);
            bool isClick = index >= 0 && index == this.pressedIndex;
            this.pressedIndex = -1;

            if (isClick)
                this.ActivateItem(index);
            else
                this.Redraw();
        }


        protected override bool ProcessPopupKey(Keys keyData)
        {
            switch (keyData)
            {
                case Keys.Down:
                    this.MoveHot(1);
                    return true;
                case Keys.Up:
                    this.MoveHot(-1);
                    return true;
                case Keys.Right:
                    this.OpenSubMenu(this.hotIndex, true);
                    return true;
                case Keys.Left:
                    if (this.ParentPopup is LightMenuPopup)
                    {
                        this.Dismiss();
                        return true;
                    }

                    return false;
                case Keys.Enter:
                case Keys.Space:
                    this.ActivateItem(this.hotIndex);
                    return true;
                case Keys.Escape:
                    this.Dismiss();
                    return true;
                case Keys.Menu:
                case Keys.Tab:
                    this.RootMenu.Dismiss();
                    return true;
            }

            return true;
        }






        protected override void PaintContent(Graphics graphics, Rectangle bounds)
        {
            Rendering.Prepare(graphics);

            Palette palette = Theme.Palette;
            float scale = this.ScaleFactor;
            Color surface = this.BackgroundColor;
            Font font = Typography.Body;
            int padding = this.Padding4;
            bool hasChecks = this.HasChecks;

            for (int i = 0; i < this.items.Count; i++)
            {
                LightMenuItem item = this.items[i];
                Rectangle itemBounds = this.GetItemBounds(i);

                if (item.IsSeparator)
                {
                    Color separator = this.Colors == null ? palette.DividerStroke : this.Colors.Separator.Resolve(ColorState.Default, palette.DividerStroke);
                    using (Pen pen = new Pen(Rendering.Compose(separator, surface), Math.Max(1f, (float)Math.Floor(scale))))
                    {
                        float y = itemBounds.Y + itemBounds.Height / 2f;
                        graphics.DrawLine(pen, 0f, y, bounds.Width, y);
                    }

                    continue;
                }

                bool isHot = (i == this.hotIndex || i == this.subMenuIndex) && item.Enabled;
                bool isPressed = i == this.pressedIndex && isHot;
                RectangleF row = new RectangleF(padding, itemBounds.Y + 2f * scale, bounds.Width - padding * 2, itemBounds.Height - 4f * scale);
                Color fill = Glyphs.GetItemFill(false, isHot, isPressed, item.Enabled, this.Colors != null ? this.Colors.ItemFill : null);
                Rendering.FillRoundedRectangle(graphics, fill, row, Rendering.ControlCornerRadius * scale);

                Color background = Rendering.Compose(fill, surface);
                Color text = Glyphs.GetItemText(item.Enabled ? palette.TextPrimary : palette.TextDisabled, false, isHot, isPressed, item.Enabled, this.Colors != null ? this.Colors.ItemText : null);
                float x = row.X + 12f * scale;

                if (hasChecks)
                {
                    if (item.Checked)
                    {
                        float size = 16f * scale;
                        Rendering.DrawCheckMark(graphics, new RectangleF(x - 2f * scale, row.Y + (row.Height - size) / 2f, size, size), Rendering.Compose(this.GlyphColor(text), background), 1.3f * scale);
                    }

                    x += 28f * scale;
                }

                if (this.HasImages)
                {
                    if (item.Image != null)
                    {
                        int size = (int)(16f * scale);
                        Rectangle imageRect = new Rectangle((int)x, (int)(row.Y + (row.Height - size) / 2f), size, size);
                        if (item.Enabled)
                            graphics.DrawImage(item.Image, imageRect);
                        else
                            ControlPaint.DrawImageDisabled(graphics, item.Image, imageRect.X, imageRect.Y, background);
                    }

                    x += 28f * scale;
                }

                Rectangle textRect = new Rectangle((int)x, itemBounds.Y, (int)(row.Right - x - 12f * scale), itemBounds.Height);
                Rendering.DrawText(graphics, item.Text, font, textRect, text, background, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

                float right = row.Right - 12f * scale;
                if (item.HasSubMenu)
                {
                    Rendering.DrawChevron(graphics, new PointF(right - 4f * scale, row.Y + row.Height / 2f), 8f * scale, ChevronDirection.Right, Rendering.Compose(this.GlyphColor(item.Enabled ? palette.TextSecondary : palette.TextDisabled), background), 1.2f * scale);
                    right -= 20f * scale;
                }

                if (item.ShortcutText.Length > 0)
                    Rendering.DrawText(graphics, item.ShortcutText, font, new Rectangle((int)x, itemBounds.Y, (int)(right - x), itemBounds.Height), this.GlyphColor(item.Enabled ? palette.TextSecondary : palette.TextDisabled), background, TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);
            }
        }
    }






    /*
        * A context menu with rounded corners and a shadow on every Windows version, drawn by LightWinUI3.
        * Attach it to controls with the "ShowsContextMenu on ..." property in the designer, or call Show() yourself.
        * LightContextMenuStrip is the variant based on the native ContextMenuStrip, for menus that need ToolStrip features.
    */
    [ToolboxBitmap(typeof(ContextMenuStrip))]
    [DefaultProperty("Items")]
    [DefaultEvent("ItemClicked")]
    [ProvideProperty("ShowsContextMenu", typeof(Control))]
    public class LightContextMenu : Component, IExtenderProvider
    {
        private readonly LightMenuItemCollection items = new LightMenuItemCollection();
        private readonly HashSet<Control> attachedControls = new HashSet<Control>();
        private readonly MenuColors colors = new MenuColors();
        private LightMenuPopup popup = null;


        [Category("Data")]
        [Description("The items of the menu.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public LightMenuItemCollection Items
        {
            get { return this.items; }
        }


        /* Raised before the menu opens, set Cancel to keep it closed or change the items. */
        [Category("Behavior")]
        public event CancelEventHandler Opening;


        [Category("Behavior")]
        public event EventHandler Closed;


        [Category("Action")]
        public event EventHandler<LightMenuItem> ItemClicked;


        [Browsable(false)]
        public Control SourceControl { get; private set; }


        [Category("Appearance")]
        [Description("Colors that replace the theme's in single states, every color left empty follows the theme.")]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public MenuColors Colors
        {
            get { return this.colors; }
        }


        public LightContextMenu()
        {
        }


        public LightContextMenu(IContainer container) : this()
        {
            container.Add(this);
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                foreach (Control control in this.attachedControls.ToArray())
                    this.SetShowsContextMenu(control, false);

                if (this.popup != null)
                    this.popup.Dispose();
            }

            base.Dispose(disposing);
        }






        public bool CanExtend(object extendee)
        {
            return extendee is Control && (extendee is Form) == false;
        }


        [DefaultValue(false)]
        [Category("Behavior")]
        [Description("Whether right-clicking the control, the Menu key and Shift+F10 open this menu.")]
        public bool GetShowsContextMenu(Control control)
        {
            return this.attachedControls.Contains(control);
        }


        public void SetShowsContextMenu(Control control, bool value)
        {
            if (value == this.attachedControls.Contains(control))
                return;

            if (value)
            {
                this.attachedControls.Add(control);
                control.MouseUp += Control_MouseUp;
                control.KeyUp += Control_KeyUp;
            }
            else
            {
                this.attachedControls.Remove(control);
                control.MouseUp -= Control_MouseUp;
                control.KeyUp -= Control_KeyUp;
            }
        }


        private void Control_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
                this.Show((Control)sender, e.Location);
        }


        private void Control_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Apps || (e.KeyCode == Keys.F10 && e.Shift))
            {
                Control control = (Control)sender;
                this.Show(control, new Point(control.Width / 2, control.Height / 2));
                e.Handled = true;
            }
        }






        /* Opens the menu at a point in the control's client coordinates. */
        public void Show(Control control, Point position)
        {
            CancelEventArgs args = new CancelEventArgs();
            CancelEventHandler opening = this.Opening;
            if (opening != null)
                opening(this, args);

            if (args.Cancel || this.items.All(item => item.Visible == false))
                return;

            if (this.popup != null)
            {
                this.popup.Dismiss();
                this.popup.Dispose();
            }

            this.SourceControl = control;
            this.popup = new LightMenuPopup(this.items);
            this.popup.Colors = this.colors;
            this.popup.ItemClicked += Popup_ItemClicked;
            this.popup.PopupClosed += Popup_PopupClosed;
            this.popup.ShowAt(control, control.PointToScreen(position));
        }


        public void Close()
        {
            if (this.popup != null)
                this.popup.Dismiss();
        }


        private void Popup_ItemClicked(object sender, LightMenuItem item)
        {
            EventHandler<LightMenuItem> handler = this.ItemClicked;
            if (handler != null)
                handler(this, item);
        }


        private void Popup_PopupClosed(object sender, EventArgs e)
        {
            EventHandler handler = this.Closed;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }


        /* The menu as it would appear on screen, for previews. */
        public Bitmap RenderPreview(Control owner, int hotIndex)
        {
            using (LightMenuPopup preview = new LightMenuPopup(this.items))
            {
                preview.HotIndex = hotIndex;
                preview.Colors = this.colors;
                return preview.RenderPreview(owner);
            }
        }
    }
}
