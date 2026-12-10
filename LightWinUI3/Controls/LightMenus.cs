using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* Paints menus, tool bars, status bars and context menus in the WinUI look. */
    public class LightToolStripRenderer : ToolStripRenderer
    {
        private static float ScaleOf(ToolStrip toolStrip)
        {
            return toolStrip == null ? 1f : toolStrip.DeviceDpi / 96f;
        }


        private static bool IsDropDown(ToolStrip toolStrip)
        {
            return toolStrip is ToolStripDropDown;
        }


        /* The solid color behind an item: flyout color in menus, the surface behind the strip otherwise. */
        private static Color GetBackground(ToolStrip toolStrip)
        {
            if (IsDropDown(toolStrip))
                return Theme.Palette.FlyoutBackground;

            return Rendering.GetSurfaceColor(toolStrip);
        }


        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush brush = new SolidBrush(GetBackground(e.ToolStrip)))
            {
                e.Graphics.FillRectangle(brush, e.AffectedBounds);
            }
        }


        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            if (IsDropDown(e.ToolStrip) == false)
                return;

            using (Pen pen = new Pen(Theme.Palette.FlyoutStroke))
            {
                e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            }
        }


        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
        }


        protected override void OnRenderStatusStripSizingGrip(ToolStripRenderEventArgs e)
        {
        }


        protected override void OnRenderGrip(ToolStripGripRenderEventArgs e)
        {
        }


        private static void PaintItemBackground(Graphics graphics, ToolStripItem item, bool isChecked)
        {
            float scale = ScaleOf(item.Owner);
            bool isHot = item.Selected && item.Enabled;
            bool isPressed = item.Pressed && item.Enabled;

            Color fill = Glyphs.GetItemFill(isChecked, isHot, isPressed, item.Enabled);
            if (fill.A == 0)
                return;

            Rendering.Prepare(graphics);
            RectangleF bounds = IsDropDown(item.Owner)
                                                    ? new RectangleF(4f * scale, 1f * scale, item.Width - 8f * scale, item.Height - 2f * scale)
                                                    : new RectangleF(2f * scale, 2f * scale, item.Width - 4f * scale, item.Height - 4f * scale);

            Rendering.FillRoundedRectangle(graphics, fill, bounds, Rendering.ControlCornerRadius * scale);
        }


        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            PaintItemBackground(e.Graphics, e.Item, false);
        }


        protected override void OnRenderButtonBackground(ToolStripItemRenderEventArgs e)
        {
            ToolStripButton button = e.Item as ToolStripButton;
            PaintItemBackground(e.Graphics, e.Item, button != null && button.Checked);
        }


        protected override void OnRenderDropDownButtonBackground(ToolStripItemRenderEventArgs e)
        {
            PaintItemBackground(e.Graphics, e.Item, false);
        }


        protected override void OnRenderSplitButtonBackground(ToolStripItemRenderEventArgs e)
        {
            PaintItemBackground(e.Graphics, e.Item, false);

            ToolStripSplitButton button = (ToolStripSplitButton)e.Item;
            float scale = ScaleOf(e.ToolStrip);
            Rectangle arrow = button.DropDownButtonBounds;
            Color glyph = Rendering.Compose(button.Enabled ? Theme.Palette.TextSecondary : Theme.Palette.TextDisabled, GetBackground(e.ToolStrip));

            Rendering.Prepare(e.Graphics);
            Rendering.DrawChevron(e.Graphics, new PointF(arrow.X + arrow.Width / 2f, arrow.Y + arrow.Height / 2f), 8f * scale, ChevronDirection.Down, glyph, 1.2f * scale);
        }


        protected override void OnRenderOverflowButtonBackground(ToolStripItemRenderEventArgs e)
        {
            PaintItemBackground(e.Graphics, e.Item, false);

            float scale = ScaleOf(e.ToolStrip);
            Color glyph = Rendering.Compose(Theme.Palette.TextSecondary, GetBackground(e.ToolStrip));
            Rendering.Prepare(e.Graphics);
            Rendering.DrawChevron(e.Graphics, new PointF(e.Item.Width / 2f, e.Item.Height / 2f), 8f * scale, ChevronDirection.Down, glyph, 1.2f * scale);
        }


        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            Palette palette = Theme.Palette;
            Color background = Rendering.Compose(Glyphs.GetItemFill(false, e.Item.Selected, e.Item.Pressed, e.Item.Enabled), GetBackground(e.ToolStrip));

            e.TextColor = Rendering.Compose(e.Item.Enabled ? palette.TextPrimary : palette.TextDisabled, background);

            /* Shortcut keys are drawn in the secondary color, like WinUI menu accelerators. */
            if (e.Item is ToolStripMenuItem && e.TextFormat.HasFlag(TextFormatFlags.Right))
                e.TextColor = Rendering.Compose(e.Item.Enabled ? palette.TextSecondary : palette.TextDisabled, background);

            base.OnRenderItemText(e);
        }


        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            /* Arrow events carry no ToolStrip, the item's owner is used instead. */
            ToolStrip toolStrip = e.Item != null ? e.Item.Owner : null;
            float scale = ScaleOf(toolStrip);
            Color glyph = Rendering.Compose(e.Item != null && e.Item.Enabled == false ? Theme.Palette.TextDisabled : Theme.Palette.TextSecondary, GetBackground(toolStrip));
            ChevronDirection direction = e.Direction == ArrowDirection.Right ? ChevronDirection.Right : e.Direction == ArrowDirection.Left ? ChevronDirection.Left : e.Direction == ArrowDirection.Up ? ChevronDirection.Up : ChevronDirection.Down;

            Rendering.Prepare(e.Graphics);
            Rendering.DrawChevron(e.Graphics, new PointF(e.ArrowRectangle.X + e.ArrowRectangle.Width / 2f, e.ArrowRectangle.Y + e.ArrowRectangle.Height / 2f), 8f * scale, direction, glyph, 1.2f * scale);
        }


        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            float scale = ScaleOf(e.ToolStrip);
            Color glyph = Rendering.Compose(e.Item.Enabled ? Theme.Palette.TextPrimary : Theme.Palette.TextDisabled, GetBackground(e.ToolStrip));
            Rectangle box = e.ImageRectangle;
            float size = 16f * scale;

            Rendering.Prepare(e.Graphics);
            Rendering.DrawCheckMark(e.Graphics, new RectangleF(box.X + (box.Width - size) / 2f, box.Y + (box.Height - size) / 2f, size, size), glyph, 1.3f * scale);
        }


        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            Color color = Rendering.Compose(Theme.Palette.DividerStroke, GetBackground(e.ToolStrip));
            float scale = ScaleOf(e.ToolStrip);

            using (Pen pen = new Pen(color, Math.Max(1f, (float)Math.Floor(scale))))
            {
                if (e.Vertical)
                {
                    int x = e.Item.Width / 2;
                    e.Graphics.DrawLine(pen, x, (int)(4 * scale), x, e.Item.Height - (int)(4 * scale));
                }
                else
                {
                    int y = e.Item.Height / 2;
                    e.Graphics.DrawLine(pen, 0, y, e.Item.Width, y);
                }
            }
        }
    }






    /* Gives every menu opened from a strip the LightWinUI3 renderer, including sub menus added later. */
    internal static class ToolStripTheming
    {
        public static void Attach(ToolStrip toolStrip)
        {
            toolStrip.Renderer = new LightToolStripRenderer();
            toolStrip.ItemAdded += ToolStrip_ItemAdded;

            foreach (ToolStripItem item in toolStrip.Items)
                AttachItem(item, toolStrip.Renderer);
        }


        private static void ToolStrip_ItemAdded(object sender, ToolStripItemEventArgs e)
        {
            AttachItem(e.Item, ((ToolStrip)sender).Renderer);
        }


        private static void AttachItem(ToolStripItem item, ToolStripRenderer renderer)
        {
            ToolStripDropDownItem dropDownItem = item as ToolStripDropDownItem;
            if (dropDownItem == null)
                return;

            dropDownItem.DropDownOpening -= DropDownItem_DropDownOpening;
            dropDownItem.DropDownOpening += DropDownItem_DropDownOpening;
        }


        private static void DropDownItem_DropDownOpening(object sender, EventArgs e)
        {
            ToolStripDropDownItem item = (ToolStripDropDownItem)sender;
            ToolStripRenderer renderer = item.Owner != null ? item.Owner.Renderer : new LightToolStripRenderer();

            if (item.DropDown.Renderer is LightToolStripRenderer == false)
            {
                item.DropDown.Renderer = renderer;
                item.DropDown.Padding = new Padding(2, 4, 2, 4);
            }

            foreach (ToolStripItem child in item.DropDownItems)
                AttachItem(child, renderer);
        }


        public static void Refresh(ToolStrip toolStrip)
        {
            toolStrip.ForeColor = Rendering.Compose(Theme.Palette.TextPrimary, Rendering.GetSurfaceColor(toolStrip));
            toolStrip.Invalidate();
        }
    }






    [ToolboxBitmap(typeof(MenuStrip))]
    public class LightMenuStrip : MenuStrip
    {
        public LightMenuStrip()
        {
            ToolStripTheming.Attach(this);
            this.Padding = new Padding(4, 2, 0, 2);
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
            ToolStripTheming.Refresh(this);
        }
    }






    [ToolboxBitmap(typeof(ContextMenuStrip))]
    public class LightContextMenuStrip : ContextMenuStrip
    {
        public LightContextMenuStrip()
        {
            this.Init();
        }


        public LightContextMenuStrip(IContainer container) : base(container)
        {
            this.Init();
        }


        private void Init()
        {
            ToolStripTheming.Attach(this);
            this.ShowImageMargin = false;
            this.Padding = new Padding(2, 4, 2, 4);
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
            this.Invalidate();
        }


        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Theme.ApplyWindowFrame(this.Handle, true);
        }
    }






    [ToolboxBitmap(typeof(ToolStrip))]
    public class LightToolStrip : ToolStrip
    {
        public LightToolStrip()
        {
            ToolStripTheming.Attach(this);
            this.GripStyle = ToolStripGripStyle.Hidden;
            this.Padding = new Padding(4, 2, 4, 2);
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
            ToolStripTheming.Refresh(this);
        }
    }






    [ToolboxBitmap(typeof(StatusStrip))]
    public class LightStatusStrip : StatusStrip
    {
        public LightStatusStrip()
        {
            ToolStripTheming.Attach(this);
            this.SizingGrip = false;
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
            ToolStripTheming.Refresh(this);
        }
    }
}