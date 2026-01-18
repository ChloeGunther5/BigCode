namespace FastReport.Export.XAML
{
    using DOOX0Td2uR1kbgB4j6p;
    using FastReport;
    using FastReport.Export;
    using FastReport.Table;
    using FastReport.Utils;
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

    public class XAMLExport : ExportBase
    {
        private int FuvIoSd0gfW;
        private XamlImageFormat AUjIo7bVU9E;
        private bool KcnIo4mIpgW;
        private string GBhIo1WeTPI;
        private string Fs3IoOPcVoT;
        private string YkWIovibKKu;
        private List<Stream> zGcIoN1LYDP;
        private Hashtable EUkIoLglXsC;
        private string irEIoTdZ4uV = "WpfApplication";
        private int ehHIosjTtJ5;
        private bool xBGIotxCqpj = true;
        private bool N8aIoR4hCEN = true;
        private bool gDpIoCHJVBl = true;
        private bool Aa4IojdZFRA = true;
        private bool Kc3IoEDCo9R = true;
        private bool a3oIoU8da5r = true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XAMLExport()
        {
            base.HasMultipleFiles = true;
            this.KcnIo4mIpgW = true;
            this.ehHIosjTtJ5 = 90;
            this.AUjIo7bVU9E = XamlImageFormat.Png;
            this.zGcIoN1LYDP = new List<Stream>();
            this.EUkIoLglXsC = new Hashtable();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AXsIoYlecJq(XAMLDocument  , LineObject  )
        {
            float absLeft =  .AbsLeft;
            float absTop =  .AbsTop;
            float width =  .Width;
            float height =  .Height;
            string fill = Convert.ToString(this.U8mIokZ3lCr( .Fill));
            float num5 =  .Border.Width;
            if (this.gDpIoCHJVBl)
            {
                 .AddResourceLine();
                this.gDpIoCHJVBl = false;
            }
            string stroke = this.ToARGB( .Border.Color.A,  .Border.Color.R,  .Border.Color.G,  .Border.Color.B);
            if ( .StartCap.Style == CapStyle.Arrow)
            {
                float num6;
                float num7;
                float num8;
                float num9;
                this.sNPIoA0fDCs( .StartCap, num5, width + absLeft, height + absTop, absLeft, absTop, out num6, out num7, out num8, out num9);
                 .AddLine(absLeft, absTop, num6, num7, stroke, num5, fill);
                 .AddLine(absLeft, absTop, num8, num9, stroke, num5, fill);
            }
            if ( .EndCap.Style == CapStyle.Arrow)
            {
                float num10;
                float num11;
                float num12;
                float num13;
                this.sNPIoA0fDCs( .EndCap, num5, absLeft, absTop, width + absLeft, height + absTop, out num10, out num11, out num12, out num13);
                 .AddLine(width + absLeft, absTop + height, num10, num11, stroke, num5, fill);
                 .AddLine(width + absLeft, absTop + height, num12, num13, stroke, num5, fill);
            }
             .AddLine(absLeft, absTop, absLeft + width, absTop + height, stroke, num5, fill);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BmcIonVP7Ov(TextObject  , out string  )
        {
             .FillColor = this.U8mIokZ3lCr( .Fill);
              = this.ToARGB( .Border.Color.A,  .Border.Color.R,  .Border.Color.G,  .Border.Color.B);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CkVIoIBK3h0(XAMLDocument  , TableBase  , bool  )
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
                            this.f0gIoVjDQOo( , cell.Border, cell.AbsLeft, cell.AbsTop, cell.Width, cell.Height);
                        }
                        else
                        {
                            Border border = cell.Border.Clone();
                            cell.Border.Lines = BorderLines.None;
                            if (cell != null)
                            {
                                this.FHTIoo1lPLS( , cell, false);
                            }
                            else
                            {
                                this.D1EIogeswb3( , cell);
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
        private void D1EIogeswb3(XAMLDocument  , ReportComponentBase  )
        {
            if (this.KcnIo4mIpgW)
            {
                System.Drawing.Imaging.ImageFormat format = (this.AUjIo7bVU9E == XamlImageFormat.Jpeg) ? System.Drawing.Imaging.ImageFormat.Jpeg : System.Drawing.Imaging.ImageFormat.Png;
                MemoryStream stream = new MemoryStream();
                using (Image image = new Bitmap((int)  .Width, (int)  .Height))
                {
                    using (Graphics graphics = Graphics.FromImage(image))
                    {
                        using (GraphicCache cache = new GraphicCache())
                        {
                            if (this.AUjIo7bVU9E == XamlImageFormat.Jpeg)
                            {
                                graphics.Clear(Color.White);
                            }
                            float num = ( .Width >= 0f) ?  .AbsLeft : ( .AbsLeft +  .Width);
                            float num2 = ( .Height >= 0f) ?  .AbsTop : ( .AbsTop +  .Height);
                            graphics.TranslateTransform(-num, -num2);
                             .Draw(new FRPaintEventArgs(graphics, 1f, 1f, cache));
                        }
                    }
                    if (this.AUjIo7bVU9E == XamlImageFormat.Jpeg)
                    {
                        w263TxfTVOCeGs55XTA.TD4IE01O0rT(image, stream, this.ehHIosjTtJ5);
                    }
                    else
                    {
                        image.Save(stream, format);
                    }
                    stream.Position = 0L;
                    string key = Crypter.ComputeHash(stream);
                    string str2 = this.Fs3IoOPcVoT + this.EUkIoLglXsC.Count.ToString() + "." + format.ToString().ToLower();
                    string item = Path.Combine(this.GBhIo1WeTPI, str2);
                    if (this.EUkIoLglXsC.ContainsKey(key))
                    {
                        str2 = Path.Combine(this.GBhIo1WeTPI, this.EUkIoLglXsC[key] as string);
                    }
                    else
                    {
                        this.EUkIoLglXsC.Add(key, str2);
                        base.GeneratedFiles.Add(item);
                        if (base.Stream == null)
                        {
                            this.zGcIoN1LYDP.Add(stream);
                        }
                        else
                        {
                            using (FileStream stream2 = new FileStream(item, FileMode.Create))
                            {
                                stream.WriteTo(stream2);
                            }
                        }
                    }
                     .AddImage(str2,  .AbsLeft,  .AbsTop,  .Width,  .Height);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void d64IoMC9xIl(TextObject  , out string  )
        {
             .FillColor = this.U8mIokZ3lCr( .Fill);
              = this.ToARGB( .TextColor.A,  .TextColor.R,  .TextColor.G,  .TextColor.B);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            this.xBGIotxCqpj = true;
            this.N8aIoR4hCEN = true;
            this.gDpIoCHJVBl = true;
            this.Aa4IojdZFRA = true;
            this.Kc3IoEDCo9R = true;
            this.a3oIoU8da5r = true;
            using (ReportPage page = base.GetPage(pageNo))
            {
                XAMLDocument document = new XAMLDocument(this.irEIoTdZ4uV, page.PaperWidth * Units.Millimeters, page.PaperHeight * Units.Millimeters);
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
                                        this.FHTIoo1lPLS(document, base3 as TextObject, false);
                                    }
                                    else if (base3 is BandBase)
                                    {
                                        this.TUHIopkCbdV(document, base3 as BandBase);
                                    }
                                    else if (base3 is LineObject)
                                    {
                                        this.AXsIoYlecJq(document, base3 as LineObject);
                                    }
                                    else if (base3 is ShapeObject)
                                    {
                                        this.XCuIoljsj7o(document, base3 as ShapeObject);
                                    }
                                    else
                                    {
                                        this.D1EIogeswb3(document, base3);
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
                                                            this.FHTIoo1lPLS(document, obj2, false);
                                                            this.CkVIoIBK3h0(document, base4, true);
                                                            this.CkVIoIBK3h0(document, base4, false);
                                                            this.f0gIoVjDQOo(document, obj2.Border, obj2.AbsLeft, obj2.AbsTop, obj2.Width, obj2.Height);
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
                string item = Path.Combine(this.GBhIo1WeTPI, this.Fs3IoOPcVoT + this.FuvIoSd0gfW.ToString() + this.YkWIovibKKu);
                if (base.Stream == null)
                {
                    MemoryStream stream = new MemoryStream();
                    document.Save(stream);
                    this.GeneratedStreams.Add(stream);
                    base.GeneratedFiles.Add(item);
                }
                else if (Directory.Exists(this.GBhIo1WeTPI))
                {
                    if (this.FuvIoSd0gfW == 0)
                    {
                        document.Save(base.Stream);
                        base.GeneratedFiles.Add(base.FileName);
                    }
                    else
                    {
                        document.Save(item);
                        base.GeneratedFiles.Add(item);
                    }
                }
                this.FuvIoSd0gfW++;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void f0gIoVjDQOo(XAMLDocument  , Border  , float  , float  , float  , float  )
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
                    this.FHTIoo1lPLS( , obj2, true);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FHTIoo1lPLS(XAMLDocument  , TextObject  , bool  )
        {
            string str6;
            string str7;
            string str8;
            float absLeft =  .AbsLeft;
            float absTop =  .AbsTop;
            float width =  .Width;
            float height =  .Height;
            string horizontalAlignment = Convert.ToString( .HorzAlign);
            string verticalAlignment = Convert.ToString( .VertAlign);
            float borderThickness =  .Border.Width;
            string borderLines = Convert.ToString( .Border.Lines);
            string text =  .Text;
            float size =  .Font.Size;
            string fontFamily = Convert.ToString( .Font.Name);
            bool bold =  .Font.Bold;
            bool italic =  .Font.Italic;
            bool underline =  .Font.Underline;
            float left =  .Padding.Left;
            float top =  .Padding.Top;
            float right =  .Padding.Right;
            float bottom =  .Padding.Bottom;
            bool wordWrap =  .WordWrap;
            float angle =  .Angle;
            float leftLine =  .Border.LeftLine.Width;
            float topLine =  .Border.TopLine.Width;
            float rightLine =  .Border.RightLine.Width;
            float bottomLine =  .Border.BottomLine.Width;
            string leftLineDashStile = Convert.ToString( .Border.LeftLine.fXuIcon9ktr());
            string topLineDashStile = Convert.ToString( .Border.TopLine.fXuIcon9ktr());
            string rightLineDashStile = Convert.ToString( .Border.RightLine.fXuIcon9ktr());
            string bottomLineDashStile = Convert.ToString( .Border.BottomLine.fXuIcon9ktr());
            string colorLeftLine = this.ToARGB( .Border.LeftLine.Color.A,  .Border.LeftLine.Color.R,  .Border.LeftLine.Color.G,  .Border.LeftLine.Color.B);
            string colorTopLine = this.ToARGB( .Border.TopLine.Color.A,  .Border.TopLine.Color.R,  .Border.TopLine.Color.G,  .Border.TopLine.Color.B);
            string colorRightLine = this.ToARGB( .Border.RightLine.Color.A,  .Border.RightLine.Color.R,  .Border.RightLine.Color.G,  .Border.RightLine.Color.B);
            string colorBottomLine = this.ToARGB( .Border.BottomLine.Color.A,  .Border.BottomLine.Color.R,  .Border.BottomLine.Color.G,  .Border.BottomLine.Color.B);
            bool glass = false;
            string colorTop = null;
            if ( .Fill is GlassFill)
            {
                glass = true;
                Color color = this.o3MIo5Mw9et(( .Fill as GlassFill).Color, ( .Fill as GlassFill).Blend);
                colorTop = this.ToARGB(color.A, color.R, color.G, color.B);
            }
            this.BmcIonVP7Ov( , out str6);
            this.d64IoMC9xIl( , out str8);
            this.yFJIoXFNUmU( , out str7);
            float shadowWidth =  .Border.ShadowWidth;
            string shadowColor = this.ToARGB( .Border.ShadowColor.A,  .Border.ShadowColor.R,  .Border.ShadowColor.G,  .Border.ShadowColor.B);
            if ( )
            {
                horizontalAlignment = null;
                verticalAlignment = null;
                text = null;
                size = 0f;
                str8 = null;
                fontFamily = null;
                bold = false;
                italic = false;
                underline = false;
                left = 0f;
                top = 0f;
                right = 0f;
                bottom = 0f;
                wordWrap = false;
            }
            if (angle != 0f)
            {
                if (this.N8aIoR4hCEN)
                {
                     .AddResourceTextObjectAngle();
                    this.N8aIoR4hCEN = false;
                }
                 .AddTextObject(absLeft, absTop, width, height, horizontalAlignment, verticalAlignment, str6, borderThickness, leftLine, topLine, rightLine, bottomLine, leftLineDashStile, topLineDashStile, rightLineDashStile, bottomLineDashStile, colorLeftLine, colorTopLine, colorRightLine, colorBottomLine,  .Border.Shadow, shadowColor, shadowWidth, str7, borderLines, text, size, str8, fontFamily, bold, italic, underline, left, top, right, bottom, wordWrap, angle, glass, colorTop);
            }
            else
            {
                if (this.xBGIotxCqpj)
                {
                     .AddResourceTextObject();
                    this.xBGIotxCqpj = false;
                }
                 .AddTextObject(absLeft, absTop, width, height, horizontalAlignment, verticalAlignment, str6, borderThickness, leftLine, topLine, rightLine, bottomLine, leftLineDashStile, topLineDashStile, rightLineDashStile, bottomLineDashStile, colorLeftLine, colorTopLine, colorRightLine, colorBottomLine,  .Border.Shadow, shadowColor, shadowWidth, str7, borderLines, text, size, str8, fontFamily, bold, italic, underline, left, top, right, bottom, wordWrap, glass, colorTop);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("XamlFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Color ng6Io84FBpe(Color  , Color  ) => 
            Color.FromArgb(0xff, ( .R +  .R) / 2, ( .G +  .G) / 2, ( .B +  .B) / 2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Color o3MIo5Mw9et(Color  , float  ) => 
            Color.FromArgb(0xff, (int) Math.Round((double) ( .R + ((0xff -  .R) *  ))), (int) Math.Round((double) ( .G + ((0xff -  .G) *  ))), (int) Math.Round((double) ( .B + ((0xff -  .B) *  ))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QTiIoiYcSoh(ShapeObject  , out string  , out string  )
        {
             .FillColor = this.U8mIokZ3lCr( .Fill);
              = this.ToARGB( .Border.Color.A,  .Border.Color.R,  .Border.Color.G,  .Border.Color.B);
            if ( .FillColor.Name == "Transparent")
            {
                  = null;
            }
            else
            {
                  = this.ToARGB( .FillColor.A,  .FillColor.R,  .FillColor.G,  .FillColor.B);
            }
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
            using (dX9wwjdfLbq4pwpwNgW gw = new dX9wwjdfLbq4pwpwNgW())
            {
                gw.Init(this);
                return (gw.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sNPIoA0fDCs(CapSettings  , float  , float  , float  , float  , float  , out float  , out float  , out float  , out float  )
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
        protected override void Start()
        {
            this.FuvIoSd0gfW = 0;
            this.GBhIo1WeTPI = Path.GetDirectoryName(base.FileName);
            this.Fs3IoOPcVoT = Path.GetFileNameWithoutExtension(base.FileName);
            this.YkWIovibKKu = Path.GetExtension(base.FileName);
            base.GeneratedFiles.Clear();
            this.GeneratedStreams.Clear();
            this.EUkIoLglXsC.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string ToARGB(int A, int R, int G, int B) => 
            "#" + Convert.ToString(Color.FromArgb(A, R, G, B).Name);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TUHIopkCbdV(XAMLDocument  , BandBase  )
        {
            using (TextObject obj2 = new TextObject())
            {
                obj2.Left =  .AbsLeft;
                obj2.Top =  .AbsTop;
                obj2.Width =  .Width;
                obj2.Height =  .Height;
                obj2.Fill =  .Fill;
                obj2.Border =  .Border;
                this.FHTIoo1lPLS( , obj2, true);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Color U8mIokZ3lCr(FillBase  ) => 
            !(  is SolidFill) ? (!(  is GlassFill) ? (!(  is HatchFill) ? (!(  is PathGradientFill) ? (!(  is LinearGradientFill) ? Color.White : this.ng6Io84FBpe((  as LinearGradientFill).StartColor, (  as LinearGradientFill).EndColor)) : (  as PathGradientFill).CenterColor) : (  as HatchFill).BackColor) : (  as GlassFill).Color) : (  as SolidFill).Color;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XCuIoljsj7o(XAMLDocument  , ShapeObject  )
        {
            string str;
            string str2;
            float absLeft =  .AbsLeft;
            float absTop =  .AbsTop;
            float width =  .Width;
            float height =  .Height;
            float strokeThickness =  .Border.Width;
            Convert.ToString( .Border.Lines);
            this.QTiIoiYcSoh( , out str, out str2);
            if ( .Shape == ShapeKind.Rectangle)
            {
                if (this.Aa4IojdZFRA)
                {
                     .AddResourceRectangle();
                    this.Aa4IojdZFRA = false;
                }
                 .AddRectangle(absLeft, absTop, width, height, str, strokeThickness, str2, false);
            }
            if ( .Shape == ShapeKind.RoundRectangle)
            {
                if (this.Aa4IojdZFRA)
                {
                     .AddResourceRectangle();
                    this.Aa4IojdZFRA = false;
                }
                 .AddRectangle(absLeft, absTop, width, height, str, strokeThickness, str2, true);
            }
            if ( .Shape == ShapeKind.Ellipse)
            {
                if (this.Kc3IoEDCo9R)
                {
                     .AddResourceEllipse();
                    this.Kc3IoEDCo9R = false;
                }
                 .AddEllipse(absLeft, absTop, width, height, str, strokeThickness, str2);
            }
            if ( .Shape == ShapeKind.Triangle)
            {
                if (this.a3oIoU8da5r)
                {
                     .AddResourcePolygon();
                    this.a3oIoU8da5r = false;
                }
                 .AddTriangle(absLeft, absTop, width, height, str, strokeThickness, str2);
            }
            if ( .Shape == ShapeKind.Diamond)
            {
                if (this.a3oIoU8da5r)
                {
                     .AddResourcePolygon();
                    this.a3oIoU8da5r = false;
                }
                 .AddDiamond(absLeft, absTop, width, height, str, strokeThickness, str2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yFJIoXFNUmU(TextObject  , out string  )
        {
             .FillColor = this.U8mIokZ3lCr( .Fill);
            if ( .FillColor.Name == "Transparent")
            {
                  = null;
            }
            else
            {
                  = this.ToARGB( .FillColor.A,  .FillColor.R,  .FillColor.G,  .FillColor.B);
            }
        }

        public string WPFClassName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.irEIoTdZ4uV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.irEIoTdZ4uV = value;
        }

        public bool Pictures
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KcnIo4mIpgW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KcnIo4mIpgW = value;
        }

        public List<Stream> GeneratedStreams =>
            this.zGcIoN1LYDP;

        public XamlImageFormat ImageFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.AUjIo7bVU9E;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.AUjIo7bVU9E = value;
        }
    }
}

