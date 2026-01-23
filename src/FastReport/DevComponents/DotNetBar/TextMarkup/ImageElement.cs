namespace FastReport.DevComponents.DotNetBar.TextMarkup
{
    using System;
    using System.Drawing;
    using System.Reflection;
    using System.Resources;
    using System.Xml;

    internal class ImageElement : MarkupElement
    {
        private Size m_ImageSize = Size.Empty;
        private string m_ImageSource = "";
        private Image m_Image;

        protected override void ArrangeCore(Rectangle finalRect, MarkupDrawContext d)
        {
        }

        private Image GetImage()
        {
            if (this.m_Image == null)
            {
                Assembly a = null;
                ResolveImageEventArgs e = new ResolveImageEventArgs {
                    Key = this.m_ImageSource,
                    ResolvedImage = null
                };
                MarkupSettings.InvokeResolveImage(e);
                if (e.Handled)
                {
                    return e.ResolvedImage;
                }
                if (this.m_ImageSource.IndexOf('/') >= 0)
                {
                    string[] strArray = this.m_ImageSource.Split(new char[] { '/' });
                    a = Assembly.Load(strArray[0]);
                    string text1 = strArray[1];
                    if (a != null)
                    {
                        this.m_Image = this.LoadImageGlobalResource(strArray[1], a);
                        this.m_Image ??= this.LoadImageResource(strArray[1], a);
                        if (this.m_Image != null)
                        {
                            return this.m_Image;
                        }
                    }
                }
                a = Assembly.GetExecutingAssembly();
                this.m_Image = this.LoadImageGlobalResource(this.m_ImageSource, a);
                this.m_Image ??= this.LoadImageResource(this.m_ImageSource, a);
                if (this.m_Image == null)
                {
                    a = Assembly.GetEntryAssembly();
                    this.m_Image = this.LoadImageGlobalResource(this.m_ImageSource, a);
                    this.m_Image ??= this.LoadImageResource(this.m_ImageSource, a);
                }
            }
            return this.m_Image;
        }

        private Image LoadImageGlobalResource(string imageSource, Assembly a)
        {
            Image image = null;
            if (imageSource.StartsWith("global::"))
            {
                string str = imageSource.Substring(8);
                if (str.Length > 0)
                {
                    try
                    {
                        int length = str.LastIndexOf('.');
                        image = (Bitmap) new ResourceManager(str.Substring(0, length), a).GetObject(str.Substring(length + 1));
                    }
                    catch
                    {
                        image = null;
                    }
                }
            }
            return image;
        }

        private Image LoadImageResource(string imageSource, Assembly a)
        {
            Image image = null;
            try
            {
                image = new Bitmap(a.GetManifestResourceStream(imageSource));
            }
            catch
            {
            }
            return image;
        }

        public override void Measure(Size availableSize, MarkupDrawContext d)
        {
            if (!this.m_ImageSize.IsEmpty)
            {
                base.Bounds = new Rectangle(Point.Empty, this.m_ImageSize);
            }
            else if (this.m_ImageSource.Length == 0)
            {
                base.Bounds = Rectangle.Empty;
            }
            else
            {
                Image image = this.GetImage();
                if (image != null)
                {
                    base.Bounds = new Rectangle(Point.Empty, image.Size);
                }
                else
                {
                    base.Bounds = new Rectangle(Point.Empty, new Size(0x10, 0x10));
                }
            }
        }

        public override void ReadAttributes(XmlTextReader reader)
        {
            this.m_ImageSize = Size.Empty;
            this.m_ImageSource = "";
            this.m_Image = null;
            for (int i = 0; i < reader.AttributeCount; i++)
            {
                reader.MoveToAttribute(i);
                if (reader.Name.ToLower() == "width")
                {
                    string s = reader.Value;
                    this.m_ImageSize.Width = int.Parse(s);
                }
                else if (reader.Name.ToLower() == "height")
                {
                    string s = reader.Value;
                    this.m_ImageSize.Height = int.Parse(s);
                }
                else if (reader.Name.ToLower() == "src")
                {
                    this.m_ImageSource = reader.Value;
                }
            }
        }

        public override void Render(MarkupDrawContext d)
        {
            Rectangle bounds = base.Bounds;
            bounds.Offset(d.Offset);
            if (d.ClipRectangle.IsEmpty || bounds.IntersectsWith(d.ClipRectangle))
            {
                Image image = this.GetImage();
                if (image != null)
                {
                    Rectangle rect = bounds;
                    rect.Size = !this.m_ImageSize.IsEmpty ? this.m_ImageSize : image.Size;
                    d.Graphics.DrawImage(image, rect);
                }
                else
                {
                    using (SolidBrush brush = new SolidBrush(Color.White))
                    {
                        d.Graphics.FillRectangle(brush, bounds);
                    }
                    using (Pen pen = new Pen(Color.DarkGray, 1f))
                    {
                        d.Graphics.DrawRectangle(pen, bounds);
                        d.Graphics.DrawLine(pen, bounds.X, bounds.Y, bounds.Right, bounds.Bottom);
                        d.Graphics.DrawLine(pen, bounds.Right, bounds.Y, bounds.X, bounds.Bottom);
                    }
                }
                base.RenderBounds = bounds;
            }
        }

        public override bool IsBlockElement =>
            false;
    }
}

