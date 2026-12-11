using System;
using System.ComponentModel;
using System.Drawing;






namespace LightWinUI3
{
    /* The states a control can be painted in. Each kind of state colors uses the ones that apply to it. */
    public enum ColorState
    {
        Default,
        Hovered,
        Pressed,
        Focused,
        Selected,
        Disabled,
        CheckedDefault,
        CheckedHovered,
        CheckedPressed,
        CheckedDisabled
    }






    /*
        * Optional colors of one part of a control, one per state.
        * A color left empty keeps the theme's color for that state, so the control still follows Light, Dark and Black.
    */
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public abstract class StateColors
    {
        /* Raised when any of the colors changes, the owning control repaints on it. */
        public event EventHandler Changed;


        protected void SetColor(ref Color field, Color value)
        {
            if (field == value)
                return;

            field = value;
            this.RaiseChanged();
        }


        protected void RaiseChanged()
        {
            EventHandler handler = this.Changed;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }


        /* The color at rest, ForeColor of a control is its Text.Default. Changing it repaints the Properties window, so ForeColor shows the new value. */
        [RefreshProperties(RefreshProperties.Repaint)]
        public abstract Color Default { get; set; }


        /* The color set for the state, Color.Empty when it's left to the theme. */
        public abstract Color GetColor(ColorState state);


        /* Clears every color, the part follows the theme again. */
        public abstract void Reset();


        [Browsable(false)]
        public abstract bool IsEmpty { get; }


        /* The color set for the state, or the theme's color when none is. */
        public Color Resolve(ColorState state, Color themeColor)
        {
            Color color = this.GetColor(state);
            return color.IsEmpty ? themeColor : color;
        }


        /* Keeps the collapsed row in the Properties window empty. */
        public override string ToString()
        {
            return "";
        }
    }






    /* Optional colors of one part of a pressable control. */
    public sealed class ButtonStateColors : StateColors
    {
        private Color defaultColor = Color.Empty;
        private Color hoveredColor = Color.Empty;
        private Color pressedColor = Color.Empty;
        private Color disabledColor = Color.Empty;


        [Category("Appearance")]
        [Description("At rest. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public override Color Default
        {
            get { return this.defaultColor; }
            set { this.SetColor(ref this.defaultColor, value); }
        }


        [Category("Appearance")]
        [Description("While the pointer is over it. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Hovered
        {
            get { return this.hoveredColor; }
            set { this.SetColor(ref this.hoveredColor, value); }
        }


        [Category("Appearance")]
        [Description("While it's pressed. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Pressed
        {
            get { return this.pressedColor; }
            set { this.SetColor(ref this.pressedColor, value); }
        }


        [Category("Appearance")]
        [Description("While it's disabled. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Disabled
        {
            get { return this.disabledColor; }
            set { this.SetColor(ref this.disabledColor, value); }
        }


        public override Color GetColor(ColorState state)
        {
            switch (state)
            {
                case ColorState.Hovered:
                    return this.hoveredColor;

                case ColorState.Pressed:
                    return this.pressedColor;

                case ColorState.Disabled:
                    return this.disabledColor;

                default:
                    return this.defaultColor;
            }
        }


        public override void Reset()
        {
            this.defaultColor = Color.Empty;
            this.hoveredColor = Color.Empty;
            this.pressedColor = Color.Empty;
            this.disabledColor = Color.Empty;
            this.RaiseChanged();
        }


        public override bool IsEmpty
        {
            get { return this.defaultColor.IsEmpty && this.hoveredColor.IsEmpty && this.pressedColor.IsEmpty && this.disabledColor.IsEmpty; }
        }
    }






    /* Optional colors of one part of a control that can be checked. */
    public sealed class ToggleStateColors : StateColors
    {
        private Color defaultColor = Color.Empty;
        private Color hoveredColor = Color.Empty;
        private Color pressedColor = Color.Empty;
        private Color disabledColor = Color.Empty;
        private Color checkedDefaultColor = Color.Empty;
        private Color checkedHoveredColor = Color.Empty;
        private Color checkedPressedColor = Color.Empty;
        private Color checkedDisabledColor = Color.Empty;


        [Category("Appearance")]
        [Description("Unchecked, at rest. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public override Color Default
        {
            get { return this.defaultColor; }
            set { this.SetColor(ref this.defaultColor, value); }
        }


        [Category("Appearance")]
        [Description("Unchecked, while the pointer is over it. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Hovered
        {
            get { return this.hoveredColor; }
            set { this.SetColor(ref this.hoveredColor, value); }
        }


        [Category("Appearance")]
        [Description("Unchecked, while it's pressed. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Pressed
        {
            get { return this.pressedColor; }
            set { this.SetColor(ref this.pressedColor, value); }
        }


        [Category("Appearance")]
        [Description("Unchecked, while it's disabled. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Disabled
        {
            get { return this.disabledColor; }
            set { this.SetColor(ref this.disabledColor, value); }
        }


        [Category("Appearance")]
        [Description("Checked, at rest. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color CheckedDefault
        {
            get { return this.checkedDefaultColor; }
            set { this.SetColor(ref this.checkedDefaultColor, value); }
        }


        [Category("Appearance")]
        [Description("Checked, while the pointer is over it. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color CheckedHovered
        {
            get { return this.checkedHoveredColor; }
            set { this.SetColor(ref this.checkedHoveredColor, value); }
        }


        [Category("Appearance")]
        [Description("Checked, while it's pressed. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color CheckedPressed
        {
            get { return this.checkedPressedColor; }
            set { this.SetColor(ref this.checkedPressedColor, value); }
        }


        [Category("Appearance")]
        [Description("Checked, while it's disabled. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color CheckedDisabled
        {
            get { return this.checkedDisabledColor; }
            set { this.SetColor(ref this.checkedDisabledColor, value); }
        }


        public override Color GetColor(ColorState state)
        {
            switch (state)
            {
                case ColorState.Hovered:
                    return this.hoveredColor;

                case ColorState.Pressed:
                    return this.pressedColor;

                case ColorState.Disabled:
                    return this.disabledColor;

                case ColorState.CheckedDefault:
                    return this.checkedDefaultColor;

                case ColorState.CheckedHovered:
                    return this.checkedHoveredColor;

                case ColorState.CheckedPressed:
                    return this.checkedPressedColor;

                case ColorState.CheckedDisabled:
                    return this.checkedDisabledColor;

                default:
                    return this.defaultColor;
            }
        }


        public override void Reset()
        {
            this.defaultColor = Color.Empty;
            this.hoveredColor = Color.Empty;
            this.pressedColor = Color.Empty;
            this.disabledColor = Color.Empty;
            this.checkedDefaultColor = Color.Empty;
            this.checkedHoveredColor = Color.Empty;
            this.checkedPressedColor = Color.Empty;
            this.checkedDisabledColor = Color.Empty;
            this.RaiseChanged();
        }


        public override bool IsEmpty
        {
            get { return this.defaultColor.IsEmpty && this.hoveredColor.IsEmpty && this.pressedColor.IsEmpty && this.disabledColor.IsEmpty && this.checkedDefaultColor.IsEmpty && this.checkedHoveredColor.IsEmpty && this.checkedPressedColor.IsEmpty && this.checkedDisabledColor.IsEmpty; }
        }
    }






    /* Optional colors of one part of a control that takes typing. */
    public sealed class InputStateColors : StateColors
    {
        private Color defaultColor = Color.Empty;
        private Color hoveredColor = Color.Empty;
        private Color focusedColor = Color.Empty;
        private Color disabledColor = Color.Empty;


        [Category("Appearance")]
        [Description("At rest. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public override Color Default
        {
            get { return this.defaultColor; }
            set { this.SetColor(ref this.defaultColor, value); }
        }


        [Category("Appearance")]
        [Description("While the pointer is over it. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Hovered
        {
            get { return this.hoveredColor; }
            set { this.SetColor(ref this.hoveredColor, value); }
        }


        [Category("Appearance")]
        [Description("While it has the keyboard focus, or while the list of a combo box is open. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Focused
        {
            get { return this.focusedColor; }
            set { this.SetColor(ref this.focusedColor, value); }
        }


        [Category("Appearance")]
        [Description("While it's disabled. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Disabled
        {
            get { return this.disabledColor; }
            set { this.SetColor(ref this.disabledColor, value); }
        }


        public override Color GetColor(ColorState state)
        {
            switch (state)
            {
                case ColorState.Hovered:
                    return this.hoveredColor;

                case ColorState.Pressed:
                    return this.focusedColor;

                case ColorState.Focused:
                    return this.focusedColor;

                case ColorState.Disabled:
                    return this.disabledColor;

                default:
                    return this.defaultColor;
            }
        }


        public override void Reset()
        {
            this.defaultColor = Color.Empty;
            this.hoveredColor = Color.Empty;
            this.focusedColor = Color.Empty;
            this.disabledColor = Color.Empty;
            this.RaiseChanged();
        }


        public override bool IsEmpty
        {
            get { return this.defaultColor.IsEmpty && this.hoveredColor.IsEmpty && this.focusedColor.IsEmpty && this.disabledColor.IsEmpty; }
        }
    }






    /* Optional colors of one part of the items in a list or menu. */
    public sealed class ItemStateColors : StateColors
    {
        private Color defaultColor = Color.Empty;
        private Color hoveredColor = Color.Empty;
        private Color pressedColor = Color.Empty;
        private Color selectedColor = Color.Empty;
        private Color disabledColor = Color.Empty;


        [Category("Appearance")]
        [Description("An item at rest. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public override Color Default
        {
            get { return this.defaultColor; }
            set { this.SetColor(ref this.defaultColor, value); }
        }


        [Category("Appearance")]
        [Description("An item under the pointer. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Hovered
        {
            get { return this.hoveredColor; }
            set { this.SetColor(ref this.hoveredColor, value); }
        }


        [Category("Appearance")]
        [Description("An item being pressed. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Pressed
        {
            get { return this.pressedColor; }
            set { this.SetColor(ref this.pressedColor, value); }
        }


        [Category("Appearance")]
        [Description("The selected item. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Selected
        {
            get { return this.selectedColor; }
            set { this.SetColor(ref this.selectedColor, value); }
        }


        [Category("Appearance")]
        [Description("A disabled item. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Disabled
        {
            get { return this.disabledColor; }
            set { this.SetColor(ref this.disabledColor, value); }
        }


        public override Color GetColor(ColorState state)
        {
            switch (state)
            {
                case ColorState.Hovered:
                    return this.hoveredColor;

                case ColorState.Pressed:
                    return this.pressedColor;

                case ColorState.Selected:
                    return this.selectedColor;

                case ColorState.Disabled:
                    return this.disabledColor;

                default:
                    return this.defaultColor;
            }
        }


        public override void Reset()
        {
            this.defaultColor = Color.Empty;
            this.hoveredColor = Color.Empty;
            this.pressedColor = Color.Empty;
            this.selectedColor = Color.Empty;
            this.disabledColor = Color.Empty;
            this.RaiseChanged();
        }


        public override bool IsEmpty
        {
            get { return this.defaultColor.IsEmpty && this.hoveredColor.IsEmpty && this.pressedColor.IsEmpty && this.selectedColor.IsEmpty && this.disabledColor.IsEmpty; }
        }
    }






    /* Optional colors of one part of a control that doesn't react to the pointer. */
    public sealed class SurfaceStateColors : StateColors
    {
        private Color defaultColor = Color.Empty;
        private Color disabledColor = Color.Empty;


        [Category("Appearance")]
        [Description("While it's enabled. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public override Color Default
        {
            get { return this.defaultColor; }
            set { this.SetColor(ref this.defaultColor, value); }
        }


        [Category("Appearance")]
        [Description("While it's disabled. Empty keeps the theme's color.")]
        [DefaultValue(typeof(Color), "")]
        [NotifyParentProperty(true)]
        public Color Disabled
        {
            get { return this.disabledColor; }
            set { this.SetColor(ref this.disabledColor, value); }
        }


        public override Color GetColor(ColorState state)
        {
            switch (state)
            {
                case ColorState.Disabled:
                    return this.disabledColor;

                default:
                    return this.defaultColor;
            }
        }


        public override void Reset()
        {
            this.defaultColor = Color.Empty;
            this.disabledColor = Color.Empty;
            this.RaiseChanged();
        }


        public override bool IsEmpty
        {
            get { return this.defaultColor.IsEmpty && this.disabledColor.IsEmpty; }
        }
    }






    /* Picks the color state of a part from what the control is doing. */
    internal static class ColorStates
    {
        public static ColorState ForButton(bool isEnabled, bool isPressed, bool isHovered)
        {
            if (isEnabled == false)
                return ColorState.Disabled;

            return isPressed ? ColorState.Pressed : isHovered ? ColorState.Hovered : ColorState.Default;
        }


        public static ColorState ForToggle(bool isEnabled, bool isPressed, bool isHovered, bool isChecked)
        {
            if (isChecked == false)
                return ForButton(isEnabled, isPressed, isHovered);

            if (isEnabled == false)
                return ColorState.CheckedDisabled;

            return isPressed ? ColorState.CheckedPressed : isHovered ? ColorState.CheckedHovered : ColorState.CheckedDefault;
        }


        public static ColorState ForInput(bool isEnabled, bool isFocused, bool isHovered)
        {
            if (isEnabled == false)
                return ColorState.Disabled;

            return isFocused ? ColorState.Focused : isHovered ? ColorState.Hovered : ColorState.Default;
        }


        public static ColorState ForItem(bool isEnabled, bool isSelected, bool isPressed, bool isHovered)
        {
            if (isEnabled == false)
                return ColorState.Disabled;

            if (isSelected)
                return ColorState.Selected;

            return isPressed ? ColorState.Pressed : isHovered ? ColorState.Hovered : ColorState.Default;
        }


        public static ColorState ForSurface(bool isEnabled)
        {
            return isEnabled ? ColorState.Default : ColorState.Disabled;
        }
    }
}
