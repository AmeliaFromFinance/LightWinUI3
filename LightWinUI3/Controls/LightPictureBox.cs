using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;






namespace LightWinUI3
{
    /* How LightPictureBox smooths a picture it shows larger or smaller than the picture is. */
    public enum ImageScaling
    {
        /* Whatever PictureBox does, GDI+ chooses. */
        Default,

        /* Sharp pixels without smoothing, for pixel art and icons. */
        NearestNeighbor,

        Bilinear,
        Bicubic,
        HighQualityBilinear,

        /* The smoothest, best for photos made much smaller. */
        HighQualityBicubic,
    }






    /*
        * A PictureBox that plays animated GIF and APNG files, besides the still JPG, PNG, BMP and ICO images it shows anyway.
        * Every PictureBox setting works the same, the animation adds Play, Pause and Stop, frame and loop control.
        * GDI+ reads only the first frame of an APNG, so an APNG has to come from ImageLocation or one of the Load methods, where the file itself is read.
    */
    [ToolboxBitmap(typeof(PictureBox))]
    [DefaultProperty("Image")]
    public class LightPictureBox : PictureBox, ISupportInitialize
    {
        private readonly System.Windows.Forms.Timer frameTimer = new System.Windows.Forms.Timer();
        private Image image = null;
        private bool isImageOwned = false;
        private string imageLocation = null;
        private AnimatedImage animation = null;
        private int frameIndex = 0;
        private int playsDone = 0;
        private bool isPlaying = false;
        private bool autoPlay = true;
        private int repeatCount = -1;
        private bool isInitializing = false;
        private int loadVersion = 0;
        private ImageScaling scaling = ImageScaling.Default;
        private Dictionary<int, Bitmap> scaledFrames = new Dictionary<int, Bitmap>();


        /*
            * With any method but Default, a stretched or zoomed picture is scaled here to the size it's shown at, PictureBox then draws it 1:1.
            * The edges are scaled from the picture itself, so they don't fade like GDI+ edges do. Each frame of an animation is scaled once per size.
            * A picture that isn't resized, and every picture while AutoSize is on, is drawn as it is.
        */
        [Category("Appearance")]
        [Description("How a stretched or zoomed picture is smoothed: sharp pixels, bilinear or bicubic. Default leaves it to GDI+.")]
        [DefaultValue(ImageScaling.Default)]
        public ImageScaling Scaling
        {
            get { return this.scaling; }
            set
            {
                if (this.scaling == value)
                    return;

                this.scaling = value;
                this.RefreshScaled();
            }
        }


        [Category("Appearance")]
        [Description("The picture shown, an animated GIF plays.")]
        [DefaultValue(null)]
        [Localizable(true)]
        [Bindable(true)]
        public new Image Image
        {
            get { return this.image; }
            set
            {
                this.loadVersion++;
                this.imageLocation = null;
                this.SetImage(value, AnimatedImage.FromGif(value), false);
            }
        }


        /* Like PictureBox.ImageLocation, a file path or a web address. Read here, so an APNG plays as well. */
        [Category("Asynchronous")]
        [Description("A file path or web address to load the picture from, animated GIF and APNG files play.")]
        [DefaultValue(null)]
        [Localizable(true)]
        public new string ImageLocation
        {
            get { return this.imageLocation; }
            set
            {
                this.imageLocation = string.IsNullOrEmpty(value) ? null : value;
                if (this.isInitializing)
                    return;

                this.LoadFromLocation();
            }
        }


        [Category("Behavior")]
        [Description("Whether an animation starts by itself when the picture is set.")]
        [DefaultValue(true)]
        public bool AutoPlay
        {
            get { return this.autoPlay; }
            set
            {
                this.autoPlay = value;
                if (value && this.IsAnimated && this.isPlaying == false)
                    this.Play();
            }
        }


        /* -1 plays as often as the file says, 0 forever, any other number that many times. */
        [Category("Behavior")]
        [Description("How many times an animation plays: -1 as the file says, 0 forever, or a number of times.")]
        [DefaultValue(-1)]
        public int RepeatCount
        {
            get { return this.repeatCount; }
            set { this.repeatCount = Math.Max(-1, value); }
        }


        [Browsable(false)]
        public bool IsAnimated
        {
            get { return this.animation != null; }
        }


        [Browsable(false)]
        public bool IsPlaying
        {
            get { return this.isPlaying; }
        }


        [Browsable(false)]
        public int FrameCount
        {
            get { return this.animation == null ? (this.image == null ? 0 : 1) : this.animation.Frames.Count; }
        }


        /* The frame shown, setting it shows that frame without changing whether the animation plays. */
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int CurrentFrame
        {
            get { return this.frameIndex; }
            set
            {
                if (this.animation == null)
                    return;

                this.ShowFrame(Math.Max(0, Math.Min(this.animation.Frames.Count - 1, value)));
                if (this.isPlaying)
                    this.RestartTimer();
            }
        }


        /* Milliseconds the frame stays on screen, as the file says. */
        public int GetFrameDelay(int index)
        {
            if (this.animation == null || index < 0 || index >= this.animation.Delays.Count)
                return 0;

            return this.animation.Delays[index];
        }


        [Category("Action")]
        [Description("Raised when an animation has played as many times as RepeatCount allows.")]
        public event EventHandler AnimationCompleted;


        [Category("Action")]
        public event EventHandler FrameChanged;


        public LightPictureBox()
        {
            this.frameTimer.Tick += FrameTimer_Tick;
        }


        public void Play()
        {
            if (this.animation == null)
                return;

            if (this.isPlaying == false && this.HasPlayedOut)
            {
                this.playsDone = 0;
                this.ShowFrame(0);
            }

            this.isPlaying = true;
            this.RestartTimer();
        }


        public void Pause()
        {
            this.isPlaying = false;
            this.frameTimer.Stop();
        }


        /* Pauses and goes back to the first frame. */
        public void Stop()
        {
            this.Pause();
            this.playsDone = 0;

            if (this.animation != null)
                this.ShowFrame(0);
        }


        /* Loads ImageLocation and waits for it, like PictureBox.Load. */
        public new void Load()
        {
            if (this.imageLocation == null)
                throw new InvalidOperationException("ImageLocation isn't set.");

            int version = ++this.loadVersion;
            byte[] data = ReadData(this.imageLocation);
            this.Install(Decode(data), version);
        }


        public new void Load(string url)
        {
            this.imageLocation = string.IsNullOrEmpty(url) ? null : url;
            this.Load();
        }


        /* Shows a picture from a stream, for APNG files kept as resources or downloaded by the program. */
        public void Load(Stream stream)
        {
            using (MemoryStream copy = new MemoryStream())
            {
                stream.CopyTo(copy);
                this.Load(copy.ToArray());
            }
        }


        public void Load(byte[] data)
        {
            int version = ++this.loadVersion;
            this.imageLocation = null;
            this.Install(Decode(data), version);
        }


        /* Loads ImageLocation without waiting, InitialImage shows meanwhile and LoadCompleted is raised at the end, like PictureBox.LoadAsync. */
        public new void LoadAsync()
        {
            if (this.imageLocation == null)
                throw new InvalidOperationException("ImageLocation isn't set.");

            /* Without a UI context to come back to, like in some designer hosts, the picture is loaded at once. */
            if (SynchronizationContext.Current == null)
            {
                this.LoadAtOnce();
                return;
            }

            int version = ++this.loadVersion;
            string location = this.imageLocation;

            if (this.InitialImage != null)
                this.SetImage(this.InitialImage, null, false);

            Task<Decoded> task = Task.Run(() => Decode(ReadData(location)));
            task.ContinueWith(finished => this.CompleteAsync(finished, version), TaskScheduler.FromCurrentSynchronizationContext());
        }


        public new void LoadAsync(string url)
        {
            this.imageLocation = string.IsNullOrEmpty(url) ? null : url;
            this.LoadAsync();
        }


        /* Drops the load that is running, its picture is never shown. */
        public new void CancelAsync()
        {
            this.loadVersion++;
        }


        void ISupportInitialize.BeginInit()
        {
            this.isInitializing = true;
        }


        void ISupportInitialize.EndInit()
        {
            this.isInitializing = false;

            if (this.imageLocation != null)
                this.LoadFromLocation();
        }


        private bool HasPlayedOut
        {
            get
            {
                int plays = this.repeatCount >= 0 ? this.repeatCount : this.animation.PlayCount;
                return plays > 0 && this.playsDone >= plays;
            }
        }


        private void LoadFromLocation()
        {
            if (this.imageLocation == null)
            {
                this.loadVersion++;
                this.SetImage(null, null, false);
                return;
            }

            if (this.WaitOnLoad)
                this.LoadAtOnce();
            else
                this.LoadAsync();
        }


        /* Loads ImageLocation and shows ErrorImage when it fails, LoadCompleted reports how it went. */
        private void LoadAtOnce()
        {
            try
            {
                this.Load();
                this.OnLoadCompleted(new AsyncCompletedEventArgs(null, false, null));
            }
            catch (Exception exception)
            {
                this.SetImage(this.ErrorImage, null, false);
                this.OnLoadCompleted(new AsyncCompletedEventArgs(exception, false, null));
            }
        }


        private void CompleteAsync(Task<Decoded> task, int version)
        {
            if (version != this.loadVersion || this.IsDisposed)
            {
                if (task.Status == TaskStatus.RanToCompletion)
                    task.Result.Dispose();

                this.OnLoadCompleted(new AsyncCompletedEventArgs(null, true, null));
                return;
            }

            if (task.IsFaulted)
            {
                this.SetImage(this.ErrorImage, null, false);
                this.OnLoadCompleted(new AsyncCompletedEventArgs(task.Exception.InnerException, false, null));
                return;
            }

            this.Install(task.Result, version);
            this.OnLoadCompleted(new AsyncCompletedEventArgs(null, false, null));
        }


        private void Install(Decoded decoded, int version)
        {
            if (version != this.loadVersion)
            {
                decoded.Dispose();
                return;
            }

            this.SetImage(decoded.Image, decoded.Animation, true);
        }


        /* Shows a new picture. An owned picture was loaded here and is disposed when it's replaced. */
        private void SetImage(Image newImage, AnimatedImage newAnimation, bool isOwned)
        {
            this.Pause();

            if (this.animation != null)
                this.animation.Dispose();

            Image oldImage = this.image;
            bool wasOwned = this.isImageOwned;

            this.image = newImage;
            this.isImageOwned = isOwned;
            this.animation = newAnimation;
            this.frameIndex = 0;
            this.playsDone = 0;
            this.RefreshScaled();

            if (wasOwned && oldImage != null && oldImage != newImage)
                oldImage.Dispose();

            if (newAnimation != null && this.autoPlay)
                this.Play();
        }


        private void ShowFrame(int index)
        {
            this.frameIndex = index;
            this.ShowCurrent();

            EventHandler handler = this.FrameChanged;
            if (handler != null)
                handler(this, EventArgs.Empty);
        }


        private void RestartTimer()
        {
            this.frameTimer.Stop();
            this.frameTimer.Interval = Math.Max(1, this.animation.Delays[this.frameIndex]);
            this.frameTimer.Start();
        }


        private void FrameTimer_Tick(object sender, EventArgs e)
        {
            if (this.animation == null || this.isPlaying == false)
            {
                this.frameTimer.Stop();
                return;
            }

            int next = this.frameIndex + 1;
            if (next >= this.animation.Frames.Count)
            {
                this.playsDone++;
                if (this.HasPlayedOut)
                {
                    this.Pause();

                    EventHandler handler = this.AnimationCompleted;
                    if (handler != null)
                        handler(this, EventArgs.Empty);

                    return;
                }

                next = 0;
            }

            this.ShowFrame(next);
            this.RestartTimer();
        }


        /* Gives PictureBox the current frame or picture, scaled when Scaling asks for it. */
        private void ShowCurrent()
        {
            Image source = this.animation != null ? this.animation.Frames[this.frameIndex] : this.image;
            int key = this.animation != null ? this.frameIndex : -1;
            base.Image = this.GetScaled(source, key);
        }


        /* Drops the scaled frames after a change of size or method, the new ones are made when they're shown. */
        private void RefreshScaled()
        {
            Dictionary<int, Bitmap> old = this.scaledFrames;
            this.scaledFrames = new Dictionary<int, Bitmap>();
            this.ShowCurrent();

            foreach (Bitmap bitmap in old.Values)
                bitmap.Dispose();
        }


        private Image GetScaled(Image source, int key)
        {
            /* PictureBox draws ErrorImage and InitialImage small and centered, they stay as they are. */
            if (source == null || this.scaling == ImageScaling.Default || this.AutoSize || source == this.ErrorImage || source == this.InitialImage)
                return source;

            Size size = this.GetShownSize(source.Size);
            if (size.Width <= 0 || size.Height <= 0 || size == source.Size)
                return source;

            Bitmap scaled;
            if (this.scaledFrames.TryGetValue(key, out scaled) && scaled.Size == size)
                return scaled;

            if (scaled != null)
                scaled.Dispose();

            scaled = ScaleImage(source, size, this.scaling);
            this.scaledFrames[key] = scaled;
            return scaled;
        }


        /* The size PictureBox shows a picture at, only StretchImage and Zoom resize it. */
        private Size GetShownSize(Size imageSize)
        {
            Rectangle client = this.ClientRectangle;
            Padding padding = this.Padding;
            Rectangle area = new Rectangle(client.X + padding.Left, client.Y + padding.Top, Math.Max(0, client.Width - padding.Horizontal), Math.Max(0, client.Height - padding.Vertical));

            switch (this.SizeMode)
            {
                case PictureBoxSizeMode.StretchImage:
                    return area.Size;

                case PictureBoxSizeMode.Zoom:
                    if (imageSize.Width <= 0 || imageSize.Height <= 0)
                        return imageSize;

                    float ratio = Math.Min((float)area.Width / imageSize.Width, (float)area.Height / imageSize.Height);
                    return new Size((int)(imageSize.Width * ratio), (int)(imageSize.Height * ratio));

                default:
                    return imageSize;
            }
        }


        private static Bitmap ScaleImage(Image source, Size size, ImageScaling scaling)
        {
            Bitmap scaled = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppArgb);

            using (Graphics graphics = Graphics.FromImage(scaled))
            using (ImageAttributes attributes = new ImageAttributes())
            {
                switch (scaling)
                {
                    case ImageScaling.NearestNeighbor:
                        graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                        break;
                    case ImageScaling.Bilinear:
                        graphics.InterpolationMode = InterpolationMode.Bilinear;
                        break;
                    case ImageScaling.Bicubic:
                        graphics.InterpolationMode = InterpolationMode.Bicubic;
                        break;
                    case ImageScaling.HighQualityBilinear:
                        graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
                        break;
                    default:
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        break;
                }

                /* Half pixel offsets keep nearest neighbor pixels square, the edges repeat the picture inward instead of fading. */
                graphics.PixelOffsetMode = scaling == ImageScaling.NearestNeighbor ? PixelOffsetMode.Half : PixelOffsetMode.HighQuality;
                graphics.CompositingMode = CompositingMode.SourceCopy;
                graphics.CompositingQuality = CompositingQuality.HighQuality;
                attributes.SetWrapMode(WrapMode.TileFlipXY);

                graphics.DrawImage(source, new Rectangle(Point.Empty, size), 0, 0, source.Width, source.Height, GraphicsUnit.Pixel, attributes);
            }

            return scaled;
        }


        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);

            if (this.scaling != ImageScaling.Default)
                this.RefreshScaled();
        }


        protected override void OnPaddingChanged(EventArgs e)
        {
            base.OnPaddingChanged(e);

            if (this.scaling != ImageScaling.Default)
                this.RefreshScaled();
        }


        protected override void OnSizeModeChanged(EventArgs e)
        {
            base.OnSizeModeChanged(e);

            if (this.scaling != ImageScaling.Default)
                this.RefreshScaled();
        }


        /* Reads a file path, a file:// address or a web address. */
        private static byte[] ReadData(string location)
        {
            Uri uri;
            if (Uri.TryCreate(location, UriKind.Absolute, out uri) && uri.IsFile == false)
            {
#if NETCOREAPP
                using (System.Net.Http.HttpClient client = new System.Net.Http.HttpClient())
                    return Task.Run(() => client.GetByteArrayAsync(uri)).GetAwaiter().GetResult();
#else
                using (System.Net.WebClient client = new System.Net.WebClient())
                    return client.DownloadData(uri);
#endif
            }

            return File.ReadAllBytes(uri != null && uri.IsFile ? uri.LocalPath : location);
        }


        /* An APNG is read from the data itself, every other picture through GDI+, where an animated GIF keeps its frames. */
        private static Decoded Decode(byte[] data)
        {
            AnimatedImage apng = AnimatedImage.FromApng(data);
            if (apng != null)
                return new Decoded(new Bitmap(apng.Frames[0]), apng);

            /* GDI+ reads the frames of a GIF from the stream when they're selected, so the stream stays with the image. */
            MemoryStream stream = new MemoryStream(data);
            Image picture = Image.FromStream(stream);
            return new Decoded(picture, AnimatedImage.FromGif(picture));
        }


        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            /* Nobody sees a hidden animation, it continues where it was once it's shown again. */
            if (this.isPlaying)
            {
                if (this.Visible)
                    this.RestartTimer();
                else
                    this.frameTimer.Stop();
            }
        }


        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.loadVersion++;
                this.frameTimer.Dispose();
                base.Image = null;

                foreach (Bitmap bitmap in this.scaledFrames.Values)
                    bitmap.Dispose();

                this.scaledFrames.Clear();

                if (this.animation != null)
                    this.animation.Dispose();

                if (this.isImageOwned && this.image != null)
                    this.image.Dispose();

                this.animation = null;
                this.image = null;
            }

            base.Dispose(disposing);
        }






        /* A picture read from data, with its frames when it's animated. */
        private sealed class Decoded : IDisposable
        {
            public Decoded(Image image, AnimatedImage animation)
            {
                this.Image = image;
                this.Animation = animation;
            }


            public Image Image { get; private set; }
            public AnimatedImage Animation { get; private set; }


            public void Dispose()
            {
                if (this.Animation != null)
                    this.Animation.Dispose();

                this.Image.Dispose();
            }
        }
    }
}
