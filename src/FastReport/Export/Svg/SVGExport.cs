namespace FastReport.Export.Svg
{
    using FastReport;
    using FastReport.Export;
    using FastReport.Table;
    using FastReport.Utils;
    using HT51AGyo7qWGbevgCH0;
    using qDbrHWHWTxfws3JAL4L;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;
    using UDVCqqf7l4GPQkmaFZk;

    public class SVGExport : ExportBase
    {
        private int QZHI0yMgcpY;
        private SVGImageFormat zXuI0u4BlJu;
        private bool n8CI0ripPDt;
        private string B38I0c234Zu;
        private string KUFI0JZC8MK;
        private string uhZI0ziTTlJ;
        private List<Stream> dn6IPZ2RROZ;
        private Hashtable Du9IP2jn7P6;
        private int snCIPIGnwbv;
        private bool mHFIPgYhPqC = true;
        private bool wavIPVVuMIT = true;
        private bool aViIPoX3k8Z = true;
        private bool uf4IPpZN27x = true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SVGExport()
        {
            base.HasMultipleFiles = true;
            this.n8CI0ripPDt = true;
            this.snCIPIGnwbv = 90;
            this.zXuI0u4BlJu = SVGImageFormat.Png;
            this.dn6IPZ2RROZ = new List<Stream>();
            this.Du9IP2jn7P6 = new Hashtable();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Color AHRI0fUH83K(Color  , float  ) => 
            Color.FromArgb(0xff, (int) Math.Round((double) ( .R + ((0xff -  .R) *  ))), (int) Math.Round((double) ( .G + ((0xff -  .G) *  ))), (int) Math.Round((double) ( .B + ((0xff -  .B) *  ))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Color BaVI0xjSh0Q(Color  , Color  ) => 
            Color.FromArgb(0xff, ( .R +  .R) / 2, ( .G +  .G) / 2, ( .B +  .B) / 2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CkeI0DFUnk4(IfLllWyDnRdKQiAMfTl  , ReportComponentBase  )
        {
            if (this.n8CI0ripPDt)
            {
                System.Drawing.Imaging.ImageFormat format = (this.zXuI0u4BlJu == SVGImageFormat.Jpeg) ? System.Drawing.Imaging.ImageFormat.Jpeg : System.Drawing.Imaging.ImageFormat.Png;
                MemoryStream stream = new MemoryStream();
                using (Image image = new Bitmap((int)  .Width, (int)  .Height))
                {
                    using (Graphics graphics = Graphics.FromImage(image))
                    {
                        using (GraphicCache cache = new GraphicCache())
                        {
                            if (this.zXuI0u4BlJu == SVGImageFormat.Jpeg)
                            {
                                graphics.Clear(Color.White);
                            }
                            float num = ( .Width >= 0f) ?  .AbsLeft : ( .AbsLeft +  .Width);
                            float num2 = ( .Height >= 0f) ?  .AbsTop : ( .AbsTop +  .Height);
                            graphics.TranslateTransform(-num, -num2);
                             .Draw(new FRPaintEventArgs(graphics, 1f, 1f, cache));
                        }
                    }
                    if (this.zXuI0u4BlJu == SVGImageFormat.Jpeg)
                    {
                        w263TxfTVOCeGs55XTA.TD4IE01O0rT(image, stream, this.snCIPIGnwbv);
                    }
                    else
                    {
                        image.Save(stream, format);
                    }
                    stream.Position = 0L;
                    string key = Crypter.ComputeHash(stream);
                    string str2 = this.KUFI0JZC8MK + this.Du9IP2jn7P6.Count.ToString() + "." + format.ToString().ToLower();
                    string item = Path.Combine(this.B38I0c234Zu, str2);
                    if (this.Du9IP2jn7P6.ContainsKey(key))
                    {
                        str2 = Path.Combine(this.B38I0c234Zu, this.Du9IP2jn7P6[key] as string);
                    }
                    else
                    {
                        this.Du9IP2jn7P6.Add(key, str2);
                        base.GeneratedFiles.Add(item);
                        if (base.Stream == null)
                        {
                            this.dn6IPZ2RROZ.Add(stream);
                        }
                        else
                        {
                            using (FileStream stream2 = new FileStream(item, FileMode.Create))
                            {
                                stream.WriteTo(stream2);
                            }
                        }
                    }
                     .WCVgXLDUdPe(str2,  .AbsLeft,  .AbsTop,  .Width,  .Height);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void e1rI0Py6Sk8(IfLllWyDnRdKQiAMfTl  , ShapeObject  )
        {
            string str;
            string str2;
            float absLeft =  .AbsLeft;
            float absTop =  .AbsTop;
            float width =  .Width;
            float height =  .Height;
            float num5 =  .Border.Width;
            Convert.ToString( .Border.Lines);
            this.TLeI0BhhYbP( , out str, out str2);
            if ( .Shape == ShapeKind.Rectangle)
            {
                bool wavIPVVuMIT = this.wavIPVVuMIT;
                 .ttfgX7AMZFQ(absLeft, absTop, width, height, str, num5, str2, false);
            }
            if ( .Shape == ShapeKind.RoundRectangle)
            {
                bool wavIPVVuMIT = this.wavIPVVuMIT;
                 .ttfgX7AMZFQ(absLeft, absTop, width, height, str, num5, str2, true);
            }
            if ( .Shape == ShapeKind.Ellipse)
            {
                bool flag3 = this.aViIPoX3k8Z;
                 .lyQgX4dn5EL(absLeft, absTop, width, height, str, num5, str2);
            }
            if ( .Shape == ShapeKind.Triangle)
            {
                bool flag4 = this.uf4IPpZN27x;
                 .JjogX1tSXk0(absLeft, absTop, width, height, str, num5, str2);
            }
            if ( .Shape == ShapeKind.Diamond)
            {
                bool flag5 = this.uf4IPpZN27x;
                 .BpcgXOfH0PT(absLeft, absTop, width, height, str, num5, str2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eoiI0drDBUg(TextObject  , out string  )
        {
             .FillColor = this.uO3I0Hrb8xr( .Fill);
            if ( .FillColor.Name == "Transparent")
            {
                  = "none";
            }
            else
            {
                  = this.ToARGB( .FillColor.R,  .FillColor.G,  .FillColor.B);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            this.mHFIPgYhPqC = true;
            this.wavIPVVuMIT = true;
            this.aViIPoX3k8Z = true;
            this.uf4IPpZN27x = true;
            using (ReportPage page = base.GetPage(pageNo))
            {
                IfLllWyDnRdKQiAMfTl tl = new IfLllWyDnRdKQiAMfTl(this.KUFI0JZC8MK, page.PaperWidth * Units.Millimeters, page.PaperHeight * Units.Millimeters);
                foreach (Base base2 in page.AllObjects)
                {
                    switch (base2)
                    {
                        case (ReportComponentBase _):
                        {
                            ReportComponentBase base3 = base2 as ReportComponentBase;
                            if (base3 is CellularTextObject)
                            {
                                base3 = (base3 as CellularTextObject).EXf22UbSxIM();
                            }
                            if (!(base3 is TableCell))
                            {
                                if (!(base3 is TableBase))
                                {
                                    if (base3 is TextObject)
                                    {
                                        this.JcmI0K1sqGP(tl, base3 as TextObject, false);
                                    }
                                    else if (base3 is BandBase)
                                    {
                                        this.JqOI0axttqL(tl, base3 as BandBase);
                                    }
                                    else if (base3 is LineObject)
                                    {
                                        this.X9ZI0mTdFSc(tl, base3 as LineObject);
                                    }
                                    else if (base3 is ShapeObject)
                                    {
                                        this.e1rI0Py6Sk8(tl, base3 as ShapeObject);
                                    }
                                    else
                                    {
                                        this.CkeI0DFUnk4(tl, base3);
                                    }
                                }
                                else
                                {
                                    TableBase base4 = base3 as TableBase;
                                    if ((base4.ColumnCount > 0) && (base4.RowCount > 0))
                                    {
                                        using (TextObject obj2 = new TextObject())
                                        {
                                            obj2.Border = base4.Border;
                                            obj2.Fill = base4.Fill;
                                            obj2.FillColor = base4.FillColor;
                                            obj2.Left = base4.AbsLeft;
                                            obj2.Top = base4.AbsTop;
                                            float num = 0f;
                                            float num2 = 0f;
                                            int num3 = 0;
                                            while (true)
                                            {
                                                if (num3 >= base4.ColumnCount)
                                                {
                                                    int num4 = 0;
                                                    while (true)
                                                    {
                                                        if (num4 >= base4.RowCount)
                                                        {
                                                            obj2.Width = (num < base4.Width) ? num : base4.Width;
                                                            obj2.Height = num2;
                                                            this.JcmI0K1sqGP(tl, obj2, false);
                                                            this.HxiI0FLPN5k(tl, base4, true);
                                                            this.HxiI0FLPN5k(tl, base4, false);
                                                            this.EyKI0qJxs9y(tl, obj2.Border, obj2.AbsLeft, obj2.AbsTop, obj2.Width, obj2.Height);
                                                            break;
                                                        }
                                                        num2 += base4.Rows[num4].Height;
                                                        num4++;
                                                    }
                                                    break;
                                                }
                                                num += base4[num3, 0].Width;
                                                num3++;
                                            }
                                        }
                                    }
                                }
                            }
                            break;
                        }
                    }
                }
                string item = Path.Combine(this.B38I0c234Zu, this.KUFI0JZC8MK + this.QZHI0yMgcpY.ToString() + this.uhZI0ziTTlJ);
                if (base.Stream == null)
                {
                    MemoryStream stream = new MemoryStream();
                    tl.sR1gXsqWJYl(stream);
                    this.GeneratedStreams.Add(stream);
                    base.GeneratedFiles.Add(item);
                }
                else if (Directory.Exists(this.B38I0c234Zu))
                {
                    if (this.QZHI0yMgcpY == 0)
                    {
                        tl.sR1gXsqWJYl(base.Stream);
                        base.GeneratedFiles.Add(base.FileName);
                    }
                    else
                    {
                        tl.uUygXTbkYmB(item);
                        base.GeneratedFiles.Add(item);
                    }
                }
                this.QZHI0yMgcpY++;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EyKI0qJxs9y(IfLllWyDnRdKQiAMfTl  , Border  , float  , float  , float  , float  )
        {
            if ( .Lines != BorderLines.None)
            {
                using (TextObject obj2 = new TextObject())
                {
                    obj2.Left =  ;
                    obj2.Top =  ;
                    obj2.Width =  ;
                    obj2.Height =  ;
                    obj2.Border =  ;
                    obj2.Text = string.Empty;
                    obj2.FillColor = Color.Transparent;
                    this.JcmI0K1sqGP( , obj2, true);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("SVGFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HxiI0FLPN5k(IfLllWyDnRdKQiAMfTl  , TableBase  , bool  )
        {
            float num = 0f;
            int num2 = 0;
            while (num2 <  .RowCount)
            {
                float num3 = 0f;
                int num4 = 0;
                while (true)
                {
                    if (num4 >=  .ColumnCount)
                    {
                        num +=  .Rows[num2].Height;
                        num2++;
                        break;
                    }
                    if (! .N9128DmGeAF( [num4, num2]))
                    {
                        TableCell cell =  [num4, num2];
                        cell.Left = num3;
                        cell.Top = num;
                        if (! )
                        {
                            this.EyKI0qJxs9y( , cell.Border, cell.AbsLeft, cell.AbsTop, cell.Width, cell.Height);
                        }
                        else
                        {
                            Border border = cell.Border.Clone();
                            cell.Border.Lines = BorderLines.None;
                            if (cell != null)
                            {
                                this.JcmI0K1sqGP( , cell, false);
                            }
                            else
                            {
                                this.CkeI0DFUnk4( , cell);
                            }
                            cell.Border = border;
                        }
                    }
                    num3 +=  .Columns[num4].Width;
                    num4++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JcmI0K1sqGP(IfLllWyDnRdKQiAMfTl  , TextObject  , bool  )
        {
            string str5;
            string str6;
            string str7;
            Font font =  .Font;
            float absLeft =  .AbsLeft;
            float absTop =  .AbsTop;
            float width =  .Width;
            float height =  .Height;
            string str = Convert.ToString( .HorzAlign);
            string str2 = Convert.ToString( .VertAlign);
            float num5 =  .Border.Width;
            string str3 = Convert.ToString( .Border.Lines);
            string text =  .Text;
            float size =  .Font.Size;
            Convert.ToString( .Font.Name);
            bool bold =  .Font.Bold;
            bool italic =  .Font.Italic;
            bool underline =  .Font.Underline;
            float left =  .Padding.Left;
            float top =  .Padding.Top;
            float right =  .Padding.Right;
            float bottom =  .Padding.Bottom;
            bool wordWrap =  .WordWrap;
            float angle =  .Angle;
            float num11 =  .Border.LeftLine.Width;
            float num12 =  .Border.TopLine.Width;
            float num13 =  .Border.RightLine.Width;
            float num14 =  .Border.BottomLine.Width;
            string str8 = Convert.ToString( .Border.LeftLine.Style);
            string str9 = Convert.ToString( .Border.TopLine.Style);
            string str10 = Convert.ToString( .Border.RightLine.Style);
            string str11 = Convert.ToString( .Border.BottomLine.Style);
            string str12 = this.ToARGB( .Border.LeftLine.Color.R,  .Border.LeftLine.Color.G,  .Border.LeftLine.Color.B);
            string str13 = this.ToARGB( .Border.TopLine.Color.R,  .Border.TopLine.Color.G,  .Border.TopLine.Color.B);
            string str14 = this.ToARGB( .Border.RightLine.Color.R,  .Border.RightLine.Color.G,  .Border.RightLine.Color.B);
            string str15 = this.ToARGB( .Border.BottomLine.Color.R,  .Border.BottomLine.Color.G,  .Border.BottomLine.Color.B);
            bool flag2 = false;
            string str16 = null;
            if ( .Fill is GlassFill)
            {
                flag2 = true;
                Color color = this.AHRI0fUH83K(( .Fill as GlassFill).Color, ( .Fill as GlassFill).Blend);
                str16 = this.ToARGB(color.R, color.G, color.B);
            }
            this.ouyI0QoCMmt( , out str5);
            this.nQ2I06sqWiZ( , out str7);
            this.eoiI0drDBUg( , out str6);
            float shadowWidth =  .Border.ShadowWidth;
            string str17 = this.ToARGB( .Border.ShadowColor.R,  .Border.ShadowColor.G,  .Border.ShadowColor.B);
            if ( )
            {
                str = null;
                str2 = null;
                text = null;
                str7 = null;
                left = 0f;
                top = 0f;
                right = 0f;
                bottom = 0f;
                wordWrap = false;
            }
             .vdJgXS1xNq2(absLeft, absTop, width, height, str, str2, str5, num5, num11, num12, num13, num14, str8, str9, str10, str11, str12, str13, str14, str15,  .Border.Shadow, str17, shadowWidth, str6, str3, text, str7, left, top, right, bottom, wordWrap, angle, flag2, str16, font);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JqOI0axttqL(IfLllWyDnRdKQiAMfTl  , BandBase  )
        {
            using (TextObject obj2 = new TextObject())
            {
                obj2.Left =  .AbsLeft;
                obj2.Top =  .AbsTop;
                obj2.Width =  .Width;
                obj2.Height =  .Height;
                obj2.Fill =  .Fill;
                obj2.Border =  .Border;
                this.JcmI0K1sqGP( , obj2, true);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nQ2I06sqWiZ(TextObject  , out string  )
        {
             .FillColor = this.uO3I0Hrb8xr( .Fill);
              = this.ToARGB( .TextColor.R,  .TextColor.G,  .TextColor.B);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ouyI0QoCMmt(TextObject  , out string  )
        {
             .FillColor = this.uO3I0Hrb8xr( .Fill);
              = this.ToARGB( .Border.Color.R,  .Border.Color.G,  .Border.Color.B);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteValue("ImageFormat", this.ImageFormat);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (Sv2ZgrHRSR3IkrdndUy uy = new Sv2ZgrHRSR3IkrdndUy())
            {
                uy.Init(this);
                return (uy.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            this.QZHI0yMgcpY = 0;
            this.B38I0c234Zu = Path.GetDirectoryName(base.FileName);
            this.KUFI0JZC8MK = Path.GetFileNameWithoutExtension(base.FileName);
            this.uhZI0ziTTlJ = Path.GetExtension(base.FileName);
            base.GeneratedFiles.Clear();
            this.GeneratedStreams.Clear();
            this.Du9IP2jn7P6.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TLeI0BhhYbP(ShapeObject  , out string  , out string  )
        {
             .FillColor = this.uO3I0Hrb8xr( .Fill);
              = this.ToARGB( .Border.Color.R,  .Border.Color.G,  .Border.Color.B);
            if ( .FillColor.Name == "Transparent")
            {
                  = "none";
            }
            else
            {
                  = this.ToARGB( .FillColor.R,  .FillColor.G,  .FillColor.B);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string ToARGB(int R, int G, int B) => 
            $"#{R:X2}{G:X2}{B:X2}";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Color uO3I0Hrb8xr(FillBase  ) => 
            !(  is SolidFill) ? (!(  is GlassFill) ? (!(  is HatchFill) ? (!(  is PathGradientFill) ? (!(  is LinearGradientFill) ? Color.White : this.BaVI0xjSh0Q((  as LinearGradientFill).StartColor, (  as LinearGradientFill).EndColor)) : (  as PathGradientFill).CenterColor) : (  as HatchFill).BackColor) : (  as GlassFill).Color) : (  as SolidFill).Color;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wygI00oVQpf(CapSettings  , float  , float  , float  , float  , float  , out float  , out float  , out float  , out float  )
        {
            float num6;
            float num7;
            float num8 =  .Width *  ;
            float num9 =  .Height *  ;
            if (Math.Abs((float) (  -  )) <= 0f)
            {
                num6 =  ;
                num7 =   - num9;
                if (((num7 >  ) && (num7 >  )) || ((num7 <  ) && (num7 <  )))
                {
                    num7 =   + num9;
                }
                  = num6 - num8;
                  = num7;
                  = num6 + num8;
                  = num7;
            }
            else
            {
                float num = (  -  ) / (  -  );
                float num2 = (float) (Math.Pow((double) num, 2.0) + 1.0);
                float num3 = 2f * ((num * ((((  *  ) - (  *  )) / (  -  )) -  )) -  );
                float num4 = ((float) (((Math.Pow((double)  , 2.0) + Math.Pow((double)  , 2.0)) - Math.Pow((double) num9, 2.0)) + Math.Pow((double) (((  *  ) - (  *  )) / (  -  )), 2.0))) - (((2f *  ) * ((  *  ) - (  *  ))) / (  -  ));
                float num5 = ((float) Math.Pow((double) num3, 2.0)) - ((4f * num2) * num4);
                num6 = (float) ((-num3 + Math.Sqrt((double) num5)) / ((double) (2f * num2)));
                if (((num6 >  ) && (num6 >  )) || ((num6 <  ) && (num6 <  )))
                {
                    num6 = (float) ((-num3 - Math.Sqrt((double) num5)) / ((double) (2f * num2)));
                }
                num7 = (num6 * num) + (((  *  ) - (  *  )) / (  -  ));
                if (  !=  )
                {
                      = num6 + ((float) (num8 * Math.Sin(Math.Atan((double) num))));
                      = num7 - ((float) (num8 * Math.Cos(Math.Atan((double) num))));
                      = num6 - ((float) (num8 * Math.Sin(Math.Atan((double) num))));
                      = num7 + ((float) (num8 * Math.Cos(Math.Atan((double) num))));
                }
                else
                {
                      = num6;
                      = num7 - num8;
                      = num6;
                      = num7 + num8;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void X9ZI0mTdFSc(IfLllWyDnRdKQiAMfTl  , LineObject  )
        {
            float absLeft =  .AbsLeft;
            float absTop =  .AbsTop;
            float width =  .Width;
            float height =  .Height;
            Convert.ToString(this.uO3I0Hrb8xr( .Fill));
            float num5 =  .Border.Width;
            bool mHFIPgYhPqC = this.mHFIPgYhPqC;
            string str = this.ToARGB( .Border.Color.R,  .Border.Color.G,  .Border.Color.B);
            if ( .StartCap.Style == CapStyle.Arrow)
            {
                float num6;
                float num7;
                float num8;
                float num9;
                this.wygI00oVQpf( .StartCap, num5, width + absLeft, height + absTop, absLeft, absTop, out num6, out num7, out num8, out num9);
                 .xE1gXvU3XjQ(absLeft, absTop, num6, num7, str, num5);
                 .xE1gXvU3XjQ(absLeft, absTop, num8, num9, str, num5);
            }
            if ( .EndCap.Style == CapStyle.Arrow)
            {
                float num10;
                float num11;
                float num12;
                float num13;
                this.wygI00oVQpf( .EndCap, num5, absLeft, absTop, width + absLeft, height + absTop, out num10, out num11, out num12, out num13);
                 .xE1gXvU3XjQ(width + absLeft, absTop + height, num10, num11, str, num5);
                 .xE1gXvU3XjQ(width + absLeft, absTop + height, num12, num13, str, num5);
            }
             .xE1gXvU3XjQ(absLeft, absTop, absLeft + width, absTop + height, str, num5);
        }

        public bool Pictures
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.n8CI0ripPDt;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.n8CI0ripPDt = value;
        }

        public List<Stream> GeneratedStreams =>
            this.dn6IPZ2RROZ;

        public SVGImageFormat ImageFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zXuI0u4BlJu;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zXuI0u4BlJu = value;
        }
    }
}

