namespace FastReport
{
    using BU4NkGyC9JvGeWgxRyc;
    using EEu3B6ySrmW0VkWhVGV;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeConverters;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using fK9JAHP8E6A1iddD7E;
    using lhhSrIGTfLqLKnc1xIf;
    using R9px3sRuw9qQMWaLagU;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Drawing.Drawing2D;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class PictureObject : ReportComponentBase, IHasEditor
    {
        private System.Drawing.Image WKJ2agDqAYv;
        private PictureBoxSizeMode FOt2aVSjr48 = PictureBoxSizeMode.Zoom;
        private System.Windows.Forms.Padding Nbh2aobHQLd = new System.Windows.Forms.Padding();
        private int g4E2ap5HpDu;
        private string Th92aYVfVlx = "";
        private string Kuc2aAQ4Kj2 = "";
        private float Vxn2alwMoaQ;
        private float Pc02akpMsn9;
        private Color NEB2a8UHsA3 = Color.Transparent;
        private float GnT2a5XKdnt;
        private bool vnr2anhWJOj;
        private bool msL2aXj9btc;
        private Bitmap w4P2aM1fZw9;
        private byte[] zcB2aiUhBvF;
        private bool DUK2aSJADjJ;
        private bool pHV2a7iuGCE;
        private int gSR2a4ecU0X;
        private PictureBoxSizeMode sfo2a18tXLq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PictureObject()
        {
            base.SetFlags(Flags.HasSmartTag, true);
            this.DKM2KrW0SZm();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            PictureObject obj2 = source as PictureObject;
            this.SizeMode = obj2.SizeMode;
            this.MaxWidth = obj2.MaxWidth;
            this.MaxHeight = obj2.MaxHeight;
            this.Padding = obj2.Padding;
            this.ImageLocation = obj2.ImageLocation;
            this.DataColumn = obj2.DataColumn;
            this.TransparentColor = obj2.TransparentColor;
            this.Transparency = obj2.Transparency;
            this.ShowErrorImage = obj2.ShowErrorImage;
            this.Tile = obj2.Tile;
            this.Angle = obj2.Angle;
            this.Image = (obj2.Image == null) ? null : (obj2.Image.Clone() as System.Drawing.Image);
            if ((obj2.Image == null) && (obj2.zcB2aiUhBvF != null))
            {
                this.zcB2aiUhBvF = obj2.zcB2aiUhBvF;
            }
            this.ShouldDisposeImage = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool cC02KPxMPhr() => 
            !ReferenceEquals(this.Image, null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool Cnp2KxrjMys() => 
            this.TransparentColor != Color.Transparent;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool cs82KHadnfl()
        {
            System.Windows.Forms.Padding padding = new System.Windows.Forms.Padding();
            return (this.Padding != padding);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Deserialize(FRReader reader)
        {
            base.Deserialize(reader);
            if (reader.HasProperty("ImageIndex"))
            {
                this.g4E2ap5HpDu = reader.ReadInt("ImageIndex");
                if ((reader.Ha1Sn4OdSq() != null) && (this.g4E2ap5HpDu != -1))
                {
                    this.nXM2KyCv82a(reader.Ha1Sn4OdSq().T5nI2IlocmL(this.g4E2ap5HpDu));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                this.Wpa2KuYnO1l();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void DKM2KrW0SZm()
        {
            this.g4E2ap5HpDu = -1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            this.XT82KfTAe6r();
            base.Draw(e);
            this.DrawImage(e);
            base.DrawMarkers(e);
            this.Border.Draw(e, new RectangleF(this.AbsLeft, this.AbsTop, this.Width, this.Height));
            if (this.DUK2aSJADjJ)
            {
                this.DrawDragAcceptFrame(e, Color.Silver);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DrawImage(FRPaintEventArgs e)
        {
            Graphics graphics = e.Graphics;
            if (this.Image == null)
            {
                this.ForceLoadImage();
            }
            if (this.Image == null)
            {
                if (base.IsDesigning)
                {
                    graphics.DrawImage(Res.GetImage(0x67), (int) (((int) (this.AbsLeft * e.ScaleX)) + 3), (int) (((int) (this.AbsTop * e.ScaleY)) + 3));
                }
                else if (this.ShowErrorImage)
                {
                    graphics.DrawImage(Res.GetImage(80), (int) (((int) (this.AbsLeft * e.ScaleX)) + 3), (int) (((int) (this.AbsTop * e.ScaleY)) + 3));
                }
            }
            else
            {
                RectangleF rect = new RectangleF((this.AbsLeft + this.Padding.Left) * e.ScaleX, (this.AbsTop + this.Padding.Top) * e.ScaleY, (this.Width - this.Padding.Horizontal) * e.ScaleX, (this.Height - this.Padding.Vertical) * e.ScaleY);
                GraphicsState gstate = graphics.Save();
                try
                {
                    graphics.SetClip(rect);
                    Report report = base.Report;
                    if ((report != null) && report.SmoothGraphics)
                    {
                        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
                        graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    }
                    if (!this.Tile)
                    {
                        this.MEw2K6qkBGV(e, rect);
                    }
                    else
                    {
                        float top = rect.Top;
                        float width = this.Image.Width * e.ScaleX;
                        float height = this.Image.Height * e.ScaleY;
                        while (top < rect.Bottom)
                        {
                            float left = rect.Left;
                            while (true)
                            {
                                if (left >= rect.Right)
                                {
                                    top += height;
                                    break;
                                }
                                if (this.w4P2aM1fZw9 != null)
                                {
                                    graphics.DrawImage(this.w4P2aM1fZw9, left, top, width, height);
                                }
                                else
                                {
                                    graphics.DrawImage(this.Image, left, top, width, height);
                                }
                                left += width;
                            }
                        }
                    }
                }
                finally
                {
                    graphics.Restore(gstate);
                }
                if (base.IsPrinting)
                {
                    this.Wpa2KuYnO1l();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void FinalizeComponent()
        {
            base.FinalizeComponent();
            this.DKM2KrW0SZm();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ForceLoadImage()
        {
            if (this.zcB2aiUhBvF != null)
            {
                byte[] buffer = this.zcB2aiUhBvF;
                this.Image = DlOe2X6fE2j2I94S5B.IXSpYc717(this.zcB2aiUhBvF);
                this.zcB2aiUhBvF = buffer;
                this.ShouldDisposeImage = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override ContextMenuBar GetContextMenu() => 
            new SJgGM2yVuPk9Ev6UcQw(base.Report.Designer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                this.Image = null;
                this.zcB2aiUhBvF = null;
                object columnValueNullable = base.Report.GetColumnValueNullable(this.DataColumn);
                if (columnValueNullable is byte[])
                {
                    this.nXM2KyCv82a((byte[]) columnValueNullable);
                }
                else if (columnValueNullable is System.Drawing.Image)
                {
                    this.Image = columnValueNullable as System.Drawing.Image;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            list.AddRange(base.GetExpressions());
            if (!string.IsNullOrEmpty(this.DataColumn))
            {
                list.Add(this.DataColumn);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SizeF GetPreferredSize() => 
            !(base.Page as ReportPage).IsImperialUnitsUsed ? new SizeF(Units.Millimeters * 20f, Units.Millimeters * 20f) : new SizeF(Units.Inches * 1f, Units.Inches * 1f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints()
        {
            if ((this.SizeMode != PictureBoxSizeMode.AutoSize) || ((this.Image == null) || ((this.Image.Width == 0) || (this.Image.Height == 0))))
            {
                return base.GetSelectionPoints();
            }
            return new SelectionPoint[] { new SelectionPoint(this.AbsLeft, this.AbsTop, SizingPoint.LeftTop) };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SmartTagBase GetSmartTag() => 
            new nAwpXxycou7idfP9aHj(this);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDragDrop(FRMouseEventArgs e)
        {
            this.DataColumn = (e.DragSource as PictureObject).DataColumn;
            this.DUK2aSJADjJ = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleDragOver(FRMouseEventArgs e)
        {
            if (this.PointInObject(new PointF(e.X, e.Y)) && (e.DragSource is PictureObject))
            {
                e.Handled = true;
            }
            this.DUK2aSJADjJ = e.Handled;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeComponent()
        {
            base.InitializeComponent();
            this.DKM2KrW0SZm();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (csU1lGRQM9kPJJcKHwr hwr = new csU1lGRQM9kPJJcKHwr(this))
            {
                return (hwr.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iOp2KQ4sWv2()
        {
            if (this.w4P2aM1fZw9 != null)
            {
                this.w4P2aM1fZw9.Dispose();
            }
            this.w4P2aM1fZw9 = null;
            if (this.Image is Bitmap)
            {
                if (this.TransparentColor != Color.Transparent)
                {
                    this.w4P2aM1fZw9 = new Bitmap(this.Image);
                    this.w4P2aM1fZw9.MakeTransparent(this.TransparentColor);
                }
                else if (this.Transparency != 0f)
                {
                    this.w4P2aM1fZw9 = DlOe2X6fE2j2I94S5B.Y9lArvBSA(this.Image, this.Transparency);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe void MEw2K6qkBGV(FRPaintEventArgs  , RectangleF  )
        {
            if (this.Image != null)
            {
                RectangleF ef =  ;
                bool flag = (this.Angle == 90) || (this.Angle == 270);
                float num = flag ? ((float) this.Image.Height) : ((float) this.Image.Width);
                float num2 = flag ? ((float) this.Image.Width) : ((float) this.Image.Height);
                switch (this.SizeMode)
                {
                    case PictureBoxSizeMode.Normal:
                    case PictureBoxSizeMode.AutoSize:
                        ef.Width = num *  .ScaleX;
                        ef.Height = num2 *  .ScaleY;
                        if ((this.Angle == 90) || (this.Angle == 180))
                        {
                            RectangleF* efPtr1 = &ef;
                            efPtr1.X -= ef.Width -  .Width;
                        }
                        if (this.Angle == 180)
                        {
                            RectangleF* efPtr2 = &ef;
                            efPtr2.Y -= ef.Height -  .Height;
                        }
                        break;

                    case PictureBoxSizeMode.CenterImage:
                        ef.Offset(((this.Width - num) *  .ScaleX) / 2f, ((this.Height - num2) *  .ScaleY) / 2f);
                        ef.Width = num *  .ScaleX;
                        ef.Height = num2 *  .ScaleY;
                        break;

                    case PictureBoxSizeMode.Zoom:
                    {
                        float num3 =  .Width / num;
                        float num4 =  .Height / num2;
                        if (num3 < num4)
                        {
                            ef.Height = num2 * num3;
                        }
                        else
                        {
                            ef.Width = num * num4;
                        }
                        ef.Offset(((this.Width *  .ScaleX) - ef.Width) / 2f, ((this.Height *  .ScaleY) - ef.Height) / 2f);
                        break;
                    }
                    default:
                        break;
                }
                Matrix transform =  .Graphics.Transform;
                float x = transform.OffsetX + ef.X;
                x = ((int) x) - x;
                float y = transform.OffsetY + ef.Y;
                y = ((int) y) - y;
                if (x < 0f)
                {
                    x = 1f + x;
                }
                if (y < 0f)
                {
                    y = 1f + y;
                }
                ef.Offset(x, y);
                PointF empty = PointF.Empty;
                PointF tf2 = PointF.Empty;
                PointF tf3 = PointF.Empty;
                int angle = this.Angle;
                if (angle == 90)
                {
                    empty = new PointF(ef.Right, ef.Top);
                    tf2 = new PointF(ef.Right, ef.Bottom);
                    tf3 = new PointF(ef.Left, ef.Top);
                }
                else if (angle == 180)
                {
                    empty = new PointF(ef.Right, ef.Bottom);
                    tf2 = new PointF(ef.Left, ef.Bottom);
                    tf3 = new PointF(ef.Right, ef.Top);
                }
                else if (angle != 270)
                {
                    empty = new PointF(ef.Left, ef.Top);
                    tf2 = new PointF(ef.Right, ef.Top);
                    tf3 = new PointF(ef.Left, ef.Bottom);
                }
                else
                {
                    empty = new PointF(ef.Left, ef.Bottom);
                    tf2 = new PointF(ef.Left, ef.Top);
                    tf3 = new PointF(ef.Right, ef.Bottom);
                }
                PointF[] destPoints = new PointF[] { empty, tf2, tf3 };
                 .Graphics.DrawImage((this.w4P2aM1fZw9 != null) ? this.w4P2aM1fZw9 : this.Image, destPoints);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nXM2KyCv82a(byte[]  )
        {
            this.zcB2aiUhBvF =  ;
            if (this.SizeMode == PictureBoxSizeMode.AutoSize)
            {
                this.ForceLoadImage();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            base.RestoreState();
            this.FOt2aVSjr48 = this.sfo2a18tXLq;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Uri RgI2KdgNNRH()
        {
            try
            {
                return new Uri(this.ImageLocation);
            }
            catch (UriFormatException)
            {
                return new Uri(Path.GetFullPath(this.ImageLocation));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool rv52Kc31cWF() => 
            !string.IsNullOrEmpty(this.ImageLocation) ? this.RgI2KdgNNRH().IsFile : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            base.SaveState();
            this.sfo2a18tXLq = this.SizeMode;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            PictureObject diffObject = writer.DiffObject as PictureObject;
            base.Serialize(writer);
            if (this.SizeMode != diffObject.SizeMode)
            {
                writer.WriteValue("SizeMode", this.SizeMode);
            }
            if (base.FloatDiff(this.MaxWidth, diffObject.MaxWidth))
            {
                writer.WriteFloat("MaxWidth", this.MaxWidth);
            }
            if (base.FloatDiff(this.MaxHeight, diffObject.MaxHeight))
            {
                writer.WriteFloat("MaxHeight", this.MaxHeight);
            }
            if (this.Padding != diffObject.Padding)
            {
                writer.WriteValue("Padding", this.Padding);
            }
            if ((writer.SerializeTo != SerializeTo.Preview) && ((writer.SerializeTo != SerializeTo.SourcePages) && (this.ImageLocation != diffObject.ImageLocation)))
            {
                writer.WriteStr("ImageLocation", this.ImageLocation);
            }
            if (this.DataColumn != diffObject.DataColumn)
            {
                writer.WriteStr("DataColumn", this.DataColumn);
            }
            if (this.TransparentColor != diffObject.TransparentColor)
            {
                writer.WriteValue("TransparentColor", this.TransparentColor);
            }
            if (base.FloatDiff(this.Transparency, diffObject.Transparency))
            {
                writer.WriteFloat("Transparency", this.Transparency);
            }
            if (this.ShowErrorImage != diffObject.ShowErrorImage)
            {
                writer.WriteBool("ShowErrorImage", this.ShowErrorImage);
            }
            if (this.Tile != diffObject.Tile)
            {
                writer.WriteBool("Tile", this.Tile);
            }
            if (this.Angle != diffObject.Angle)
            {
                writer.WriteInt("Angle", this.Angle);
            }
            if ((writer.SerializeTo != SerializeTo.SourcePages) && ((writer.SerializeTo == SerializeTo.Preview) || (string.IsNullOrEmpty(this.ImageLocation) && string.IsNullOrEmpty(this.DataColumn))))
            {
                if (writer.e5JidhExBO() == null)
                {
                    if ((this.Image == null) && (this.zcB2aiUhBvF != null))
                    {
                        writer.WriteStr("Image", Convert.ToBase64String(this.zcB2aiUhBvF));
                    }
                    else if (!writer.AreEqual(this.Image, diffObject.Image))
                    {
                        writer.WriteValue("Image", this.Image);
                    }
                }
                else if ((this.g4E2ap5HpDu == -1) || (this.g4E2ap5HpDu >= writer.e5JidhExBO().Count))
                {
                    byte[] buffer = this.zcB2aiUhBvF;
                    if (buffer == null)
                    {
                        using (MemoryStream stream = new MemoryStream())
                        {
                            DlOe2X6fE2j2I94S5B.fBkVZe6q5(this.Image, stream, ImageFormat.Png);
                            buffer = stream.ToArray();
                        }
                    }
                    this.g4E2ap5HpDu = writer.e5JidhExBO().JASI22y2UY4(buffer);
                }
                if ((writer.e5JidhExBO() != null) || (writer.SerializeTo == SerializeTo.Undo))
                {
                    writer.WriteInt("ImageIndex", this.g4E2ap5HpDu);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool uJb2KzSg47R() => 
            !string.IsNullOrEmpty(this.ImageLocation) ? !this.RgI2KdgNNRH().IsFile : false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool vky2a26TrHI() => 
            !string.IsNullOrEmpty(this.DataColumn);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Wpa2KuYnO1l()
        {
            if ((this.Image != null) && this.ShouldDisposeImage)
            {
                this.Image.Dispose();
            }
            this.Image = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XT82KfTAe6r()
        {
            if (this.SizeMode == PictureBoxSizeMode.AutoSize)
            {
                if ((this.Image == null) || ((this.Image.Width == 0) || (this.Image.Height == 0)))
                {
                    if (base.IsRunning)
                    {
                        this.Width = 0f;
                        this.Height = 0f;
                    }
                }
                else
                {
                    bool flag = (this.Angle == 90) || (this.Angle == 270);
                    this.Width = (flag ? this.Image.Height : this.Image.Width) + this.Padding.Horizontal;
                    this.Height = (flag ? this.Image.Width : this.Image.Height) + this.Padding.Vertical;
                    if (base.IsRunning && ((this.MaxWidth != 0f) || (this.MaxHeight != 0f)))
                    {
                        this.SizeMode = PictureBoxSizeMode.Zoom;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yB52KB5a34W()
        {
            if (!string.IsNullOrEmpty(this.ImageLocation))
            {
                try
                {
                    Uri uri = this.RgI2KdgNNRH();
                    this.zcB2aiUhBvF = !uri.IsFile ? DlOe2X6fE2j2I94S5B.PnXYLUwEQ(uri.ToString()) : DlOe2X6fE2j2I94S5B.vgYo0SK7S(uri.LocalPath);
                }
                catch
                {
                    this.Image = null;
                }
                this.ShouldDisposeImage = true;
            }
        }

        [Category("Data"), Editor(typeof(i339AjGyMXfqlZGOKAG), typeof(UITypeEditor))]
        public System.Drawing.Image Image
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WKJ2agDqAYv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.WKJ2agDqAYv = value;
                this.zcB2aiUhBvF = null;
                this.XT82KfTAe6r();
                this.iOp2KQ4sWv2();
                this.DKM2KrW0SZm();
                this.ShouldDisposeImage = false;
            }
        }

        [DefaultValue(4), Category("Behavior")]
        public PictureBoxSizeMode SizeMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FOt2aVSjr48;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.FOt2aVSjr48 = value;
                this.XT82KfTAe6r();
            }
        }

        [TypeConverter(typeof(UnitsConverter)), Category("Layout"), DefaultValue((float) 0f)]
        public float MaxWidth
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Vxn2alwMoaQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Vxn2alwMoaQ = value;
        }

        [Category("Layout"), DefaultValue((float) 0f), TypeConverter(typeof(UnitsConverter))]
        public float MaxHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Pc02akpMsn9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Pc02akpMsn9 = value;
        }

        [Category("Layout")]
        public System.Windows.Forms.Padding Padding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Nbh2aobHQLd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Nbh2aobHQLd = value;
        }

        [Category("Data")]
        public string ImageLocation
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Th92aYVfVlx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Th92aYVfVlx = value;
                this.yB52KB5a34W();
                this.DKM2KrW0SZm();
            }
        }

        [Category("Data"), Editor(typeof(DataColumnEditor), typeof(UITypeEditor))]
        public string DataColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Kuc2aAQ4Kj2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Kuc2aAQ4Kj2 = value;
        }

        [Category("Appearance"), Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color TransparentColor
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NEB2a8UHsA3;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.NEB2a8UHsA3 = value;
                this.iOp2KQ4sWv2();
            }
        }

        [Category("Appearance"), DefaultValue((float) 0f)]
        public float Transparency
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GnT2a5XKdnt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value < 0f)
                {
                    value = 0f;
                }
                if (value > 1f)
                {
                    value = 1f;
                }
                this.GnT2a5XKdnt = value;
                this.iOp2KQ4sWv2();
            }
        }

        [DefaultValue(false), Category("Behavior")]
        public bool ShowErrorImage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vnr2anhWJOj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vnr2anhWJOj = value;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool Tile
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.msL2aXj9btc;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.msL2aXj9btc = value;
        }

        [DefaultValue(0), Category("Appearance")]
        public int Angle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gSR2a4ecU0X;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gSR2a4ecU0X = value;
        }

        [Browsable(false)]
        public bool ShouldDisposeImage
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.pHV2a7iuGCE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.pHV2a7iuGCE = value;
        }

        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if ((this.MaxWidth != 0f) && (value > this.MaxWidth))
                {
                    value = this.MaxWidth;
                }
                base.Width = value;
            }
        }

        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if ((this.MaxHeight != 0f) && (value > this.MaxHeight))
                {
                    value = this.MaxHeight;
                }
                base.Height = value;
            }
        }
    }
}

