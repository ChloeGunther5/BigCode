namespace FastReport.Export.Image
{
    using FastReport;
    using FastReport.Export;
    using FastReport.Utils;
    using ihfpGFgikNAoC5CWqg;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using UDVCqqf7l4GPQkmaFZk;

    public class ImageExport : ExportBase
    {
        private ImageExportFormat C9FIgWMnqyg;
        private bool NfJIge2yFL8;
        private int BUjIgbpWM09;
        private int sCRIgwNxaWN;
        private int fKGIghpKgRU;
        private bool VhIIgFmn4Ug;
        private bool YXiIgDxX9MK;
        private EncoderValue T5WIgq9rvqu;
        private Image VrZIgKTAOpF;
        private Image WLEIga9Bajv;
        private Graphics zu5IgmQMaZU;
        private float EpfIg0tvnxO;
        private bool jfXIgPnZNNH;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ImageExport()
        {
            base.HasMultipleFiles = true;
            this.C9FIgWMnqyg = ImageExportFormat.Jpeg;
            this.NfJIge2yFL8 = true;
            this.Resolution = 0x60;
            this.fKGIghpKgRU = 100;
            this.T5WIgq9rvqu = EncoderValue.CompressionCCITT4;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Image aVQIgjDWW8f(int  , int  , string  ) => 
            (this.ImageFormat != ImageExportFormat.Metafile) ? new Bitmap( ,  ) : this.wlKIgE4RPRe( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eQIIg9IqqGx(Image  , string  )
        {
            if (  is Bitmap)
            {
                (  as Bitmap).SetResolution((float) this.ResolutionX, (float) this.ResolutionY);
            }
            if (this.JerIgGFh6u8())
            {
                ImageCodecInfo encoder = w263TxfTVOCeGs55XTA.saBIEmAbjQu("image/tiff");
                EncoderParameters encoderParams = new EncoderParameters(2);
                encoderParams.Param[0] = new EncoderParameter(Encoder.Compression, this.MonochromeTiff ? ((long) this.MonochromeTiffCompression) : 2L);
                if (ReferenceEquals( , this.VrZIgKTAOpF))
                {
                    if (this.MonochromeTiff)
                    {
                        this.VrZIgKTAOpF = this.YjvIgU3pbGB(  as Bitmap);
                    }
                    encoderParams.Param[1] = new EncoderParameter(Encoder.SaveFlag, (long) 0x12);
                    this.VrZIgKTAOpF.Save(base.Stream, encoder, encoderParams);
                }
                else
                {
                    if (this.MonochromeTiff)
                    {
                        Image image =  ;
                          = this.YjvIgU3pbGB(  as Bitmap);
                        image.Dispose();
                    }
                    encoderParams.Param[1] = new EncoderParameter(Encoder.SaveFlag, (long) 0x17);
                    this.VrZIgKTAOpF.SaveAdd( , encoderParams);
                }
            }
            else if (this.ImageFormat != ImageExportFormat.Metafile)
            {
                string path = Path.ChangeExtension(base.FileName,   + Path.GetExtension(base.FileName));
                Stream stream = (  == "") ? base.Stream : new FileStream(path, FileMode.Create);
                if (  != "")
                {
                    base.GeneratedFiles.Add(path);
                }
                if (this.ImageFormat == ImageExportFormat.Jpeg)
                {
                    w263TxfTVOCeGs55XTA.TD4IE01O0rT( , stream, this.JpegQuality);
                }
                else if ((this.ImageFormat == ImageExportFormat.Tiff) && this.MonochromeTiff)
                {
                    ImageCodecInfo encoder = w263TxfTVOCeGs55XTA.saBIEmAbjQu("image/tiff");
                    EncoderParameters encoderParams = new EncoderParameters();
                    encoderParams.Param[0] = new EncoderParameter(Encoder.Compression, (long) this.MonochromeTiffCompression);
                    using (Bitmap bitmap = this.YjvIgU3pbGB(  as Bitmap))
                    {
                        bitmap.Save(stream, encoder, encoderParams);
                    }
                }
                else
                {
                    System.Drawing.Imaging.ImageFormat bmp = System.Drawing.Imaging.ImageFormat.Bmp;
                    switch (this.ImageFormat)
                    {
                        case ImageExportFormat.Png:
                            bmp = System.Drawing.Imaging.ImageFormat.Png;
                            break;

                        case ImageExportFormat.Gif:
                            bmp = System.Drawing.Imaging.ImageFormat.Gif;
                            break;

                        case ImageExportFormat.Tiff:
                            bmp = System.Drawing.Imaging.ImageFormat.Tiff;
                            break;

                        default:
                            break;
                    }
                     .Save(stream, bmp);
                }
                if (  != "")
                {
                    stream.Dispose();
                }
            }
            if (!ReferenceEquals( , this.VrZIgKTAOpF))
            {
                 .Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            ReportPage page = base.GetPage(pageNo);
            float scaleX = ((float) this.ResolutionX) / 96f;
            float num2 = ((float) this.ResolutionY) / 96f;
            int num3 = (int) ((page.PaperWidth * Units.Millimeters) * scaleX);
            int num4 = (int) ((page.PaperHeight * Units.Millimeters) * num2);
            int length = base.Pages[base.Pages.Length - 1].ToString().Length;
            string str = this.jfXIgPnZNNH ? "" : (pageNo + 1).ToString("".PadLeft(length, '0'));
            Image image = null;
            if (!this.SeparateFiles && !this.JerIgGFh6u8())
            {
                image = this.WLEIga9Bajv;
            }
            else
            {
                image = this.aVQIgjDWW8f(num3, num4, str);
                if (this.JerIgGFh6u8())
                {
                    this.VrZIgKTAOpF ??= image;
                }
            }
            Graphics g = null;
            try
            {
                g = (this.zu5IgmQMaZU == null) ? Graphics.FromImage(image) : this.zu5IgmQMaZU;
                GraphicsState gstate = g.Save();
                if (ReferenceEquals(image, this.WLEIga9Bajv))
                {
                    g.TranslateTransform(0f, this.EpfIg0tvnxO);
                }
                g.ScaleTransform(1f, num2 / scaleX);
                page.Draw(new FRPaintEventArgs(g, scaleX, scaleX, base.Report.GraphicCache));
                g.Restore(gstate);
            }
            finally
            {
                if (!ReferenceEquals(g, this.zu5IgmQMaZU))
                {
                    g.Dispose();
                }
            }
            if (this.SeparateFiles || this.JerIgGFh6u8())
            {
                this.eQIIg9IqqGx(image, str);
            }
            page.Dispose();
            this.EpfIg0tvnxO += num4;
            this.jfXIgPnZNNH = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            if (this.JerIgGFh6u8())
            {
                EncoderParameters encoderParams = new EncoderParameters(1);
                encoderParams.Param[0] = new EncoderParameter(Encoder.SaveFlag, (long) 20);
                this.VrZIgKTAOpF.SaveAdd(encoderParams);
            }
            else if (!this.SeparateFiles)
            {
                this.zu5IgmQMaZU.Dispose();
                this.zu5IgmQMaZU = null;
                this.eQIIg9IqqGx(this.WLEIga9Bajv, "");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter()
        {
            string str = this.ImageFormat.ToString();
            return Res.Get("FileFilters," + str + "File");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool JerIgGFh6u8() => 
            (this.ImageFormat == ImageExportFormat.Tiff) && this.MultiFrameTiff;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteValue("ImageFormat", this.ImageFormat);
            writer.WriteBool("SeparateFiles", this.SeparateFiles);
            writer.WriteInt("ResolutionX", this.ResolutionX);
            writer.WriteInt("ResolutionY", this.ResolutionY);
            writer.WriteInt("JpegQuality", this.JpegQuality);
            writer.WriteBool("MultiFrameTiff", this.MultiFrameTiff);
            writer.WriteBool("MonochromeTiff", this.MonochromeTiff);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (N5DK3r1mRoeskjsU3K suk = new N5DK3r1mRoeskjsU3K())
            {
                suk.Init(this);
                return (suk.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            this.EpfIg0tvnxO = 0f;
            this.jfXIgPnZNNH = true;
            if (!this.SeparateFiles && !this.JerIgGFh6u8())
            {
                float width = 0f;
                float num2 = 0f;
                int[] pages = base.Pages;
                int index = 0;
                while (true)
                {
                    if (index >= pages.Length)
                    {
                        this.WLEIga9Bajv = this.aVQIgjDWW8f((int) ((width * this.ResolutionX) / 96f), (int) ((num2 * this.ResolutionY) / 96f), "");
                        this.zu5IgmQMaZU = Graphics.FromImage(this.WLEIga9Bajv);
                        break;
                    }
                    int num3 = pages[index];
                    SizeF pageSize = base.Report.PreparedPages.GetPageSize(num3);
                    if (pageSize.Width > width)
                    {
                        width = pageSize.Width;
                    }
                    num2 += pageSize.Height;
                    index++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Image wlKIgE4RPRe(string  )
        {
            Image image;
            string fileName = Path.ChangeExtension(base.FileName,   + Path.GetExtension(base.FileName));
            using (Bitmap bitmap = new Bitmap(1, 1))
            {
                using (Graphics graphics = Graphics.FromImage(bitmap))
                {
                    IntPtr hdc = graphics.GetHdc();
                    if (  == "")
                    {
                        image = new Metafile(base.Stream, hdc);
                    }
                    else
                    {
                        image = new Metafile(fileName, hdc);
                        if (!base.GeneratedFiles.Contains(fileName))
                        {
                            base.GeneratedFiles.Add(fileName);
                        }
                    }
                    graphics.ReleaseHdc(hdc);
                }
            }
            return image;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Bitmap YjvIgU3pbGB(Bitmap  )
        {
            Bitmap image = null;
            if ( .PixelFormat == PixelFormat.Format32bppArgb)
            {
                image =  ;
            }
            else
            {
                image = new Bitmap( .Width,  .Height, PixelFormat.Format32bppArgb);
                image.SetResolution( .HorizontalResolution,  .VerticalResolution);
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    graphics.DrawImageUnscaled( , 0, 0);
                }
            }
            BitmapData bitmapdata = image.LockBits(new Rectangle(0, 0, image.Width, image.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
            int length = bitmapdata.Stride * bitmapdata.Height;
            byte[] destination = new byte[length];
            Marshal.Copy(bitmapdata.Scan0, destination, 0, length);
            image.UnlockBits(bitmapdata);
            Bitmap bitmap2 = new Bitmap(image.Width, image.Height, PixelFormat.Format1bppIndexed);
            BitmapData data2 = bitmap2.LockBits(new Rectangle(0, 0, bitmap2.Width, bitmap2.Height), ImageLockMode.WriteOnly, PixelFormat.Format1bppIndexed);
            length = data2.Stride * data2.Height;
            byte[] source = new byte[length];
            int num2 = 0;
            int index = 0;
            int num4 = 0;
            byte num5 = 0;
            int num6 = 0x80;
            int height = image.Height;
            int width = image.Width;
            int num9 = 500;
            int num10 = 0;
            while (num10 < height)
            {
                num2 = num10 * bitmapdata.Stride;
                index = num10 * data2.Stride;
                num5 = 0;
                num6 = 0x80;
                int num11 = 0;
                while (true)
                {
                    if (num11 >= width)
                    {
                        if (num6 != 0x80)
                        {
                            source[index] = num5;
                        }
                        num10++;
                        break;
                    }
                    num4 = (destination[num2 + 1] + destination[num2 + 2]) + destination[num2 + 3];
                    if (num4 > num9)
                    {
                        num5 = (byte) (num5 + ((byte) num6));
                    }
                    if (num6 != 1)
                    {
                        num6 = num6 >> 1;
                    }
                    else
                    {
                        source[index] = num5;
                        index++;
                        num5 = 0;
                        num6 = 0x80;
                    }
                    num2 += 4;
                    num11++;
                }
            }
            Marshal.Copy(source, 0, data2.Scan0, length);
            bitmap2.UnlockBits(data2);
            if (!ReferenceEquals(image,  ))
            {
                image.Dispose();
            }
            bitmap2.SetResolution((float) this.ResolutionX, (float) this.ResolutionY);
            return bitmap2;
        }

        public ImageExportFormat ImageFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.C9FIgWMnqyg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.C9FIgWMnqyg = value;
        }

        public bool SeparateFiles
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NfJIge2yFL8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NfJIge2yFL8 = value;
        }

        public int Resolution
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BUjIgbpWM09;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.BUjIgbpWM09 = value;
                this.sCRIgwNxaWN = value;
            }
        }

        public int ResolutionX
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.BUjIgbpWM09;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.BUjIgbpWM09 = value;
        }

        public int ResolutionY
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sCRIgwNxaWN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sCRIgwNxaWN = value;
        }

        public int JpegQuality
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fKGIghpKgRU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fKGIghpKgRU = value;
        }

        public bool MultiFrameTiff
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.VhIIgFmn4Ug;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.VhIIgFmn4Ug = value;
        }

        public bool MonochromeTiff
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.YXiIgDxX9MK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.YXiIgDxX9MK = value;
        }

        public EncoderValue MonochromeTiffCompression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.T5WIgq9rvqu;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.T5WIgq9rvqu = value;
        }
    }
}

