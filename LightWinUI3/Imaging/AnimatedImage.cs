using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;






namespace LightWinUI3
{
    /* The frames of an animated GIF or APNG, each one already composed to the full picture, with how long it stays. */
    internal sealed class AnimatedImage : IDisposable
    {
        private const int PropertyFrameDelay = 0x5100;
        private const int PropertyLoopCount = 0x5101;
        private static readonly byte[] pngSignature = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
        private static readonly uint[] crcTable = CreateCrcTable();


        private AnimatedImage(List<Bitmap> frames, List<int> delays, int playCount)
        {
            this.Frames = frames;
            this.Delays = delays;
            this.PlayCount = playCount;
        }


        public List<Bitmap> Frames { get; private set; }


        /* Milliseconds every frame stays. */
        public List<int> Delays { get; private set; }


        /* How many times the animation plays, 0 forever. */
        public int PlayCount { get; private set; }


        public void Dispose()
        {
            foreach (Bitmap frame in this.Frames)
                frame.Dispose();

            this.Frames.Clear();
        }


        /* The frames of an animated GIF, null when the image isn't one. GDI+ composes every frame itself. */
        public static AnimatedImage FromGif(Image image)
        {
            if (image == null || image.RawFormat.Guid != ImageFormat.Gif.Guid)
                return null;

            FrameDimension dimension = new FrameDimension(image.FrameDimensionsList[0]);
            int count = image.GetFrameCount(dimension);
            if (count < 2)
                return null;

            byte[] delayData = GetProperty(image, PropertyFrameDelay);
            byte[] loopData = GetProperty(image, PropertyLoopCount);
            List<Bitmap> frames = new List<Bitmap>(count);
            List<int> delays = new List<int>(count);

            for (int i = 0; i < count; i++)
            {
                image.SelectActiveFrame(dimension, i);
                frames.Add(new Bitmap(image));

                /* Delays are in hundredths of a second, browsers show 0 and 1 as a tenth of a second. */
                int delay = delayData != null && delayData.Length >= (i + 1) * 4 ? BitConverter.ToInt32(delayData, i * 4) : 10;
                delays.Add(delay <= 1 ? 100 : delay * 10);
            }

            image.SelectActiveFrame(dimension, 0);

            /* The loop count of the file repeats the animation that often after the first play. Without it the GIF loops forever, like it does in a PictureBox. */
            int playCount = 0;
            if (loopData != null && loopData.Length >= 2)
            {
                int loops = BitConverter.ToUInt16(loopData, 0);
                playCount = loops == 0 ? 0 : loops + 1;
            }

            return new AnimatedImage(frames, delays, playCount);
        }


        /* The frames of an APNG, null when the data is a still PNG or not a PNG. */
        public static AnimatedImage FromApng(byte[] data)
        {
            if (data == null || IsPng(data) == false)
                return null;

            byte[] header = null;
            int playCount = 0;
            bool isAnimated = false;
            List<byte[]> sharedChunks = new List<byte[]>();
            List<ApngFrame> frames = new List<ApngFrame>();
            ApngFrame current = null;
            int offset = pngSignature.Length;

            while (offset + 12 <= data.Length)
            {
                int length = ReadInt(data, offset);
                if (length < 0 || offset + 12 + length > data.Length)
                    break;

                string type = System.Text.Encoding.ASCII.GetString(data, offset + 4, 4);
                byte[] chunk = new byte[length];
                Buffer.BlockCopy(data, offset + 8, chunk, 0, length);

                switch (type)
                {
                    case "IHDR":
                        header = chunk;
                        break;

                    case "acTL":
                        isAnimated = true;
                        playCount = ReadInt(chunk, 4);
                        break;

                    case "fcTL":
                        current = new ApngFrame(chunk);
                        frames.Add(current);
                        break;

                    /* Image data before the first fcTL is the still picture for viewers without APNG support, not a frame. */
                    case "IDAT":
                        if (current != null)
                            current.Data.Add(chunk);
                        break;

                    case "fdAT":
                        if (current != null && length > 4)
                        {
                            byte[] frameData = new byte[length - 4];
                            Buffer.BlockCopy(chunk, 4, frameData, 0, frameData.Length);
                            current.Data.Add(frameData);
                        }
                        break;

                    case "IEND":
                        break;

                    default:
                        /* Palette, transparency and color chunks belong to every frame, they all come before the image data. */
                        if (frames.Count == 0)
                            sharedChunks.Add(BuildChunk(type, chunk));
                        break;
                }

                offset += length + 12;
            }

            if (isAnimated == false || header == null || frames.Count < 2)
                return null;

            return Compose(header, sharedChunks, frames, playCount);
        }


        public static bool IsPng(byte[] data)
        {
            if (data.Length < pngSignature.Length)
                return false;

            for (int i = 0; i < pngSignature.Length; i++)
            {
                if (data[i] != pngSignature[i])
                    return false;
            }

            return true;
        }


        private static AnimatedImage Compose(byte[] header, List<byte[]> sharedChunks, List<ApngFrame> apngFrames, int playCount)
        {
            int width = ReadInt(header, 0);
            int height = ReadInt(header, 4);
            List<Bitmap> frames = new List<Bitmap>(apngFrames.Count);
            List<int> delays = new List<int>(apngFrames.Count);

            using (Bitmap canvas = new Bitmap(width, height, PixelFormat.Format32bppArgb))
            using (Graphics graphics = Graphics.FromImage(canvas))
            {
                graphics.InterpolationMode = InterpolationMode.NearestNeighbor;
                graphics.PixelOffsetMode = PixelOffsetMode.Half;
                graphics.Clear(Color.Transparent);

                for (int i = 0; i < apngFrames.Count; i++)
                {
                    ApngFrame frame = apngFrames[i];
                    Rectangle area = Rectangle.Intersect(new Rectangle(frame.X, frame.Y, frame.Width, frame.Height), new Rectangle(0, 0, width, height));
                    Bitmap previous = null;

                    /* Restoring to the previous picture on the first frame means clearing, as the APNG specification says. */
                    int dispose = i == 0 && frame.DisposeOp == 2 ? 1 : frame.DisposeOp;
                    if (dispose == 2 && area.Width > 0 && area.Height > 0)
                        previous = canvas.Clone(area, PixelFormat.Format32bppArgb);

                    using (Bitmap picture = DecodeFrame(header, sharedChunks, frame))
                    {
                        if (picture != null)
                        {
                            graphics.CompositingMode = frame.BlendOp == 0 ? CompositingMode.SourceCopy : CompositingMode.SourceOver;
                            graphics.DrawImage(picture, new Rectangle(frame.X, frame.Y, frame.Width, frame.Height));
                        }
                    }

                    frames.Add(new Bitmap(canvas));
                    delays.Add(frame.Delay);

                    if (dispose == 1)
                    {
                        graphics.SetClip(area);
                        graphics.Clear(Color.Transparent);
                        graphics.ResetClip();
                    }
                    else if (previous != null)
                    {
                        graphics.CompositingMode = CompositingMode.SourceCopy;
                        graphics.DrawImage(previous, area);
                        previous.Dispose();
                    }
                }
            }

            return new AnimatedImage(frames, delays, playCount);
        }


        /* A frame becomes a PNG of its own: the header with the frame's size, the shared chunks and its image data. */
        private static Bitmap DecodeFrame(byte[] header, List<byte[]> sharedChunks, ApngFrame frame)
        {
            if (frame.Data.Count == 0 || frame.Width <= 0 || frame.Height <= 0)
                return null;

            byte[] frameHeader = (byte[])header.Clone();
            WriteInt(frameHeader, 0, frame.Width);
            WriteInt(frameHeader, 4, frame.Height);

            using (MemoryStream png = new MemoryStream())
            {
                png.Write(pngSignature, 0, pngSignature.Length);
                WriteBytes(png, BuildChunk("IHDR", frameHeader));

                foreach (byte[] chunk in sharedChunks)
                    WriteBytes(png, chunk);

                foreach (byte[] data in frame.Data)
                    WriteBytes(png, BuildChunk("IDAT", data));

                WriteBytes(png, BuildChunk("IEND", new byte[0]));
                png.Position = 0;

                try
                {
                    using (Image image = Image.FromStream(png))
                        return new Bitmap(image);
                }
                catch (Exception)
                {
                    /* A damaged frame is left out, the frames around it still play. */
                    return null;
                }
            }
        }


        private static byte[] GetProperty(Image image, int id)
        {
            foreach (int propertyId in image.PropertyIdList)
            {
                if (propertyId == id)
                    return image.GetPropertyItem(id).Value;
            }

            return null;
        }


        private static byte[] BuildChunk(string type, byte[] data)
        {
            byte[] chunk = new byte[data.Length + 12];
            WriteInt(chunk, 0, data.Length);
            System.Text.Encoding.ASCII.GetBytes(type, 0, 4, chunk, 4);
            Buffer.BlockCopy(data, 0, chunk, 8, data.Length);
            WriteInt(chunk, data.Length + 8, (int)Crc(chunk, 4, data.Length + 4));
            return chunk;
        }


        private static void WriteBytes(Stream stream, byte[] bytes)
        {
            stream.Write(bytes, 0, bytes.Length);
        }


        private static int ReadInt(byte[] data, int offset)
        {
            return (data[offset] << 24) | (data[offset + 1] << 16) | (data[offset + 2] << 8) | data[offset + 3];
        }


        private static int ReadShort(byte[] data, int offset)
        {
            return (data[offset] << 8) | data[offset + 1];
        }


        private static void WriteInt(byte[] data, int offset, int value)
        {
            data[offset] = (byte)(value >> 24);
            data[offset + 1] = (byte)(value >> 16);
            data[offset + 2] = (byte)(value >> 8);
            data[offset + 3] = (byte)value;
        }


        private static uint[] CreateCrcTable()
        {
            uint[] table = new uint[256];
            for (uint n = 0; n < 256; n++)
            {
                uint c = n;
                for (int k = 0; k < 8; k++)
                    c = (c & 1) != 0 ? 0xEDB88320u ^ (c >> 1) : c >> 1;

                table[n] = c;
            }

            return table;
        }


        private static uint Crc(byte[] data, int offset, int length)
        {
            uint c = 0xFFFFFFFFu;
            for (int i = offset; i < offset + length; i++)
                c = crcTable[(c ^ data[i]) & 0xFF] ^ (c >> 8);

            return c ^ 0xFFFFFFFFu;
        }






        /* One fcTL chunk with the image data that follows it. */
        private sealed class ApngFrame
        {
            public ApngFrame(byte[] control)
            {
                this.Width = ReadInt(control, 4);
                this.Height = ReadInt(control, 8);
                this.X = ReadInt(control, 12);
                this.Y = ReadInt(control, 16);

                /* The delay is a fraction of a second, a denominator of 0 means hundredths. Frames shorter than 10 ms are shown for 10 ms. */
                int numerator = ReadShort(control, 20);
                int denominator = ReadShort(control, 22);
                this.Delay = Math.Max(10, numerator * 1000 / (denominator == 0 ? 100 : denominator));

                this.DisposeOp = control[24];
                this.BlendOp = control[25];
                this.Data = new List<byte[]>();
            }


            public int Width { get; private set; }
            public int Height { get; private set; }
            public int X { get; private set; }
            public int Y { get; private set; }
            public int Delay { get; private set; }
            public int DisposeOp { get; private set; }
            public int BlendOp { get; private set; }
            public List<byte[]> Data { get; private set; }
        }
    }
}
