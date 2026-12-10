using System;
using System.Collections.Generic;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* A number that eases toward its target and repaints its owner while it moves. */
    public sealed class AnimatedValue
    {
        private readonly Control owner;
        private float value;
        private float target;


        public AnimatedValue(Control owner, float initialValue)
        {
            this.owner = owner;
            this.value = initialValue;
            this.target = initialValue;
        }


        public float Value
        {
            get { return this.value; }
        }


        public float Target
        {
            get { return this.target; }
        }


        public void Set(float target, bool isAnimated)
        {
            this.target = target;

            if (isAnimated == false || Animator.IsEnabled == false || this.owner.IsHandleCreated == false || this.owner.Visible == false)
            {
                this.value = target;
                return;
            }

            if (Math.Abs(this.value - target) > 0.001f)
                Animator.Start(this);
        }


        /* Exponential ease-out: covers about a third of the remaining distance each frame, roughly 150 ms in total. */
        internal bool Step()
        {
            this.value += (this.target - this.value) * 0.32f;

            if (Math.Abs(this.target - this.value) < 0.01f || this.owner.IsDisposed)
            {
                this.value = this.target;
                this.Invalidate();
                return false;
            }

            this.Invalidate();
            return true;
        }


        private void Invalidate()
        {
            if (this.owner.IsDisposed == false)
                this.owner.Invalidate();
        }
    }






    public static class Animator
    {
        private const int frameInterval = 15;

        private static readonly List<AnimatedValue> activeValues = new List<AnimatedValue>();
        private static readonly List<EventHandler> frameHandlers = new List<EventHandler>();
        private static Timer timer = null;


        /* Turn off to make every transition instant, e.g. on slow remote sessions. */
        public static bool IsEnabled { get; set; } = true;


        /* Milliseconds since the animation clock started, used by continuous animations such as progress rings. */
        public static int Clock
        {
            get { return Environment.TickCount; }
        }


        internal static void Start(AnimatedValue value)
        {
            if (activeValues.Contains(value) == false)
                activeValues.Add(value);

            EnsureTimer();
        }


        /* Continuous animations get called every frame until they unsubscribe. */
        public static void Subscribe(EventHandler handler)
        {
            if (frameHandlers.Contains(handler) == false)
                frameHandlers.Add(handler);

            EnsureTimer();
        }


        public static void Unsubscribe(EventHandler handler)
        {
            frameHandlers.Remove(handler);
        }


        private static void EnsureTimer()
        {
            if (timer == null)
            {
                timer = new Timer();
                timer.Interval = frameInterval;
                timer.Tick += Timer_Tick;
            }

            if (timer.Enabled == false)
                timer.Start();
        }


        private static void Timer_Tick(object sender, EventArgs e)
        {
            for (int i = activeValues.Count - 1; i >= 0; i--)
            {
                if (activeValues[i].Step() == false)
                    activeValues.RemoveAt(i);
            }

            EventHandler[] handlers = frameHandlers.ToArray();
            foreach (EventHandler handler in handlers)
                handler(null, EventArgs.Empty);

            if (activeValues.Count == 0 && frameHandlers.Count == 0)
                timer.Stop();
        }
    }
}
