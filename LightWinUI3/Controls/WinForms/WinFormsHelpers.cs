using System;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Input;






namespace LightWinUI3
{
    /* The Command of a button or toggle: a click executes it, and CanExecute turns the control on and off, like ButtonBase.Command. */
    internal sealed class ControlCommand
    {
        private readonly Control owner;
        private ICommand command = null;
        private object parameter = null;


        public ControlCommand(Control owner)
        {
            this.owner = owner;
        }


        public event EventHandler CanExecuteChanged;


        public ICommand Command
        {
            get { return this.command; }
            set
            {
                if (this.command != null)
                    this.command.CanExecuteChanged -= Command_CanExecuteChanged;

                this.command = value;

                if (this.command != null)
                    this.command.CanExecuteChanged += Command_CanExecuteChanged;

                this.UpdateEnabled();
            }
        }


        public object Parameter
        {
            get { return this.parameter; }
            set
            {
                this.parameter = value;
                this.UpdateEnabled();
            }
        }


        public void Execute()
        {
            if (this.command != null && this.command.CanExecute(this.parameter))
                this.command.Execute(this.parameter);
        }


        public void Detach()
        {
            if (this.command != null)
                this.command.CanExecuteChanged -= Command_CanExecuteChanged;
        }


        private void UpdateEnabled()
        {
            if (this.command != null)
                this.owner.Enabled = this.command.CanExecute(this.parameter);
        }


        private void Command_CanExecuteChanged(object sender, EventArgs e)
        {
            this.UpdateEnabled();

            EventHandler handler = this.CanExecuteChanged;
            if (handler != null)
                handler(this.owner, e);
        }
    }






    /* Image, ImageList, ImageIndex and ImageKey of a control, resolved to the one image to draw. */
    internal sealed class ImageSource
    {
        private readonly Action changed;
        private Image image = null;
        private ImageList imageList = null;
        private int imageIndex = -1;
        private string imageKey = "";
        private Image listImage = null;
        private bool isListImageValid = false;


        public ImageSource(Action changed)
        {
            this.changed = changed;
        }


        /* Image if it's set, otherwise the one picked from ImageList. */
        public Image Image
        {
            get
            {
                if (this.image != null)
                    return this.image;

                if (this.isListImageValid == false)
                {
                    this.listImage = this.GetListImage();
                    this.isListImageValid = true;
                }

                return this.listImage;
            }
        }


        public Image OwnImage
        {
            get { return this.image; }
            set
            {
                this.image = value;
                this.changed();
            }
        }


        public ImageList ImageList
        {
            get { return this.imageList; }
            set
            {
                this.imageList = value;
                this.Reset();
            }
        }


        public int ImageIndex
        {
            get { return this.imageIndex; }
            set
            {
                this.imageIndex = value;
                if (value >= 0)
                    this.imageKey = "";

                this.Reset();
            }
        }


        public string ImageKey
        {
            get { return this.imageKey; }
            set
            {
                this.imageKey = value ?? "";
                if (this.imageKey.Length > 0)
                    this.imageIndex = -1;

                this.Reset();
            }
        }


        public void Dispose()
        {
            if (this.listImage != null)
                this.listImage.Dispose();

            this.listImage = null;
        }


        /* ImageList.Images hands out a new bitmap on every read, so the image is taken once and kept. */
        private Image GetListImage()
        {
            if (this.imageList == null)
                return null;

            if (this.imageKey.Length > 0)
                return this.imageList.Images.ContainsKey(this.imageKey) ? this.imageList.Images[this.imageKey] : null;

            if (this.imageIndex >= 0 && this.imageIndex < this.imageList.Images.Count)
                return this.imageList.Images[this.imageIndex];

            return null;
        }


        private void Reset()
        {
            this.Dispose();
            this.isListImageValid = false;
            this.changed();
        }
    }
}
