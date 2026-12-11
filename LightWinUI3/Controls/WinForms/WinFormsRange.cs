using System;
using System.ComponentModel;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* TrackBar members. The designer casts TrackBar to ISupportInitialize, so the interface is required. */
    public partial class LightSlider : ISupportInitialize
    {
        /* TrackBar's name for TickPlacement: Both is Outside. Only TickPlacement is written to the designer file. */
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public TickStyle TickStyle
        {
            get
            {
                switch (this.TickPlacement)
                {
                    case TickPlacement.None:
                        return TickStyle.None;
                    case TickPlacement.TopLeft:
                        return TickStyle.TopLeft;
                    case TickPlacement.Outside:
                        return TickStyle.Both;
                    default:
                        return TickStyle.BottomRight;
                }
            }
            set
            {
                switch (value)
                {
                    case TickStyle.None:
                        this.TickPlacement = TickPlacement.None;
                        break;
                    case TickStyle.TopLeft:
                        this.TickPlacement = TickPlacement.TopLeft;
                        break;
                    case TickStyle.Both:
                        this.TickPlacement = TickPlacement.Outside;
                        break;
                    default:
                        this.TickPlacement = TickPlacement.BottomRight;
                        break;
                }
            }
        }


        /* Raised when the user moves the slider, not when Value is set from code. */
        [Category("Behavior")]
        public event EventHandler Scroll;


        public void SetRange(double minValue, double maxValue)
        {
            this.Minimum = minValue;
            this.Maximum = maxValue;
        }


        /* The designer sets Maximum and Minimum before Value, so there's nothing to defer. */
        public void BeginInit()
        {
        }


        public void EndInit()
        {
        }


        protected virtual void OnScroll(EventArgs e)
        {
            EventHandler handler = this.Scroll;
            if (handler != null)
                handler(this, e);
        }


        private void SetValueByUser(double newValue)
        {
            double oldValue = this.value;
            this.Value = newValue;

            if (this.value != oldValue)
                this.OnScroll(EventArgs.Empty);
        }
    }






    public partial class LightScrollBar
    {
        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool ScaleScrollBarForDpiChange { get; set; } = true;
    }






    public partial class LightProgressBar
    {
        [Category("Behavior")]
        [Description("How much PerformStep advances the bar.")]
        [DefaultValue(10)]
        public int Step { get; set; } = 10;


        /* Marquee is IsIndeterminate, Blocks and Continuous both draw the WinUI bar. */
        [Category("Behavior")]
        [Description("Marquee shows endless motion like IsIndeterminate, Blocks and Continuous show the value.")]
        [DefaultValue(ProgressBarStyle.Blocks)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ProgressBarStyle Style
        {
            get { return this.IsIndeterminate ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks; }
            set { this.IsIndeterminate = value == ProgressBarStyle.Marquee; }
        }


        [Browsable(false)]
        [EditorBrowsable(EditorBrowsableState.Never)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int MarqueeAnimationSpeed { get; set; } = 100;


        public void PerformStep()
        {
            this.Value += this.Step;
        }


        public void Increment(int value)
        {
            this.Value += value;
        }
    }
}
