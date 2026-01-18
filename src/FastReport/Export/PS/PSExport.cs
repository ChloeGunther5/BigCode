namespace FastReport.Export.PS
{
    using FastReport;
    using FastReport.Export;
    using FastReport.Table;
    using FastReport.Utils;
    using LO0P9A6NEi5tOVNb5ik;
    using swr8jA6EMs6UCVYkkDX;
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

    public class PSExport : ExportBase
    {
        private int a6VIPv7qF2v;
        private FastReport.Export.PS.ImageFormat SeWIPNV1t2L;
        private bool lZhIPLlBtEf;
        private string l2gIPTHXYjZ;
        private string tYIIPsFqDZD;
        private string VNoIPtKiTnF;
        private List<Stream> OrLIPR3G3Dr;
        private Hashtable WByIPCjJ2tD;
        private int np8IPjAI2uk;
        private bool EJvIPEYFCa2 = true;
        private bool wbcIPUiChwa = true;
        private bool KM9IP9CaRie = true;
        private bool V2HIPGgjIE0 = true;
        private float mW0IP3GjoI0;
        private float CZLIPWSl236;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PSExport()
        {
            base.HasMultipleFiles = true;
            this.lZhIPLlBtEf = true;
            this.np8IPjAI2uk = 90;
            this.SeWIPNV1t2L = FastReport.Export.PS.ImageFormat.Png;
            this.OrLIPR3G3Dr = new List<Stream>();
            this.WByIPCjJ2tD = new Hashtable();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EN3IP1x8bp3(TextObject  , out string  )
        {
             .FillColor = this.TxaIPMY6Wmc( .Fill);
              = this.ToARGB( .TextColor.R,  .TextColor.G,  .TextColor.B);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            using (ReportPage page = base.GetPage(pageNo))
            {
                XuX9ka6Z5XlN5I4U5BD lniubd = new XuX9ka6Z5XlN5I4U5BD(this.tYIIPsFqDZD, (page.PaperWidth * Units.Millimeters) * 0.75f, (page.PaperHeight * Units.Millimeters) * 0.75f);
                this.mW0IP3GjoI0 = page.LeftMargin * Units.Millimeters;
                this.CZLIPWSl236 = page.TopMargin * Units.Millimeters;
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
                                        this.m0IIPktu87P(lniubd, base3 as TextObject, false);
                                    }
                                    else if (base3 is BandBase)
                                    {
                                        this.G8GIP89GnSZ(lniubd, base3 as BandBase);
                                    }
                                    else if (base3 is LineObject)
                                    {
                                        this.FNDIP51cfUk(lniubd, base3 as LineObject);
                                    }
                                    else if (base3 is ShapeObject)
                                    {
                                        this.MgMIPX994NX(lniubd, base3 as ShapeObject);
                                    }
                                    else
                                    {
                                        this.oB7IPAifMa9(lniubd, base3);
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
                                                            this.m0IIPktu87P(lniubd, obj2, false);
                                                            this.wdRIPYlKYiq(lniubd, base4, true);
                                                            this.wdRIPYlKYiq(lniubd, base4, false);
                                                            this.so2IPlfEON8(lniubd, obj2.Border, obj2.AbsLeft, obj2.AbsTop, obj2.Width, obj2.Height);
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
                lniubd.QFr2izNskAq();
                string item = Path.Combine(this.l2gIPTHXYjZ, this.tYIIPsFqDZD + this.a6VIPv7qF2v.ToString() + this.VNoIPtKiTnF);
                if (base.Stream == null)
                {
                    MemoryStream stream = new MemoryStream();
                    lniubd.a9n2S2RfGBW(stream);
                    this.GeneratedStreams.Add(stream);
                    base.GeneratedFiles.Add(item);
                }
                else if (Directory.Exists(this.l2gIPTHXYjZ))
                {
                    if (this.a6VIPv7qF2v == 0)
                    {
                        lniubd.a9n2S2RfGBW(base.Stream);
                        base.GeneratedFiles.Add(base.FileName);
                    }
                    else
                    {
                        lniubd.ySX2SZiiB46(item);
                        base.GeneratedFiles.Add(item);
                    }
                }
                this.a6VIPv7qF2v++;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FNDIP51cfUk(XuX9ka6Z5XlN5I4U5BD  , LineObject  )
        {
            float num =  .AbsLeft + this.mW0IP3GjoI0;
            float num2 =  .AbsTop + this.CZLIPWSl236;
            float width =  .Width;
            float height =  .Height;
            Convert.ToString(this.TxaIPMY6Wmc( .Fill));
            float num5 =  .Border.Width;
            string style =  .Style;
            string str = this.ToARGB( .Border.Color.R,  .Border.Color.G,  .Border.Color.B);
            if ( .StartCap.Style == CapStyle.Arrow)
            {
                float num6;
                float num7;
                float num8;
                float num9;
                this.lKaIPnbXWsc( .StartCap, num5, width + num, height + num2, num, num2, out num6, out num7, out num8, out num9);
                 .A0v2ir3jkCW(num * 0.75f, num2 * 0.75f, num6 * 0.75f, num7 * 0.75f, str, num5 * 0.75f);
                 .A0v2ir3jkCW(num * 0.75f, num2 * 0.75f, num8 * 0.75f, num9 * 0.75f, str, num5 * 0.75f);
            }
            if ( .EndCap.Style == CapStyle.Arrow)
            {
                float num10;
                float num11;
                float num12;
                float num13;
                this.lKaIPnbXWsc( .EndCap, num5, num, num2, width + num, height + num2, out num10, out num11, out num12, out num13);
                 .A0v2ir3jkCW((width + num) * 0.75f, (num2 + height) * 0.75f, num10 * 0.75f, num11 * 0.75f, str, num5 * 0.75f);
                 .A0v2ir3jkCW((width + num) * 0.75f, (num2 + height) * 0.75f, num12 * 0.75f, num13 * 0.75f, str, num5 * 0.75f);
            }
             .A0v2ir3jkCW(num * 0.75f, num2 * 0.75f, (num + width) * 0.75f, (num2 + height) * 0.75f, str, num5 * 0.75f);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Color fuUIPSO3Dgq(Color  , float  ) => 
            Color.FromArgb(0xff, (int) Math.Round((double) ( .R + ((0xff -  .R) *  ))), (int) Math.Round((double) ( .G + ((0xff -  .G) *  ))), (int) Math.Round((double) ( .B + ((0xff -  .B) *  ))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void G8GIP89GnSZ(XuX9ka6Z5XlN5I4U5BD  , BandBase  )
        {
            using (TextObject obj2 = new TextObject())
            {
                obj2.Left =  .AbsLeft;
                obj2.Top =  .AbsTop;
                obj2.Width =  .Width;
                obj2.Height =  .Height;
                obj2.Fill =  .Fill;
                obj2.Border =  .Border;
                this.m0IIPktu87P( , obj2, true);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("PSFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Color hq1IPioNP85(Color  , Color  ) => 
            Color.FromArgb(0xff, ( .R +  .R) / 2, ( .G +  .G) / 2, ( .B +  .B) / 2);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void huQIPOkn65l(ShapeObject  , out string  , out string  )
        {
             .FillColor = this.TxaIPMY6Wmc( .Fill);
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
        private void lKaIPnbXWsc(CapSettings  , float  , float  , float  , float  , float  , out float  , out float  , out float  , out float  )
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
        private void m0IIPktu87P(XuX9ka6Z5XlN5I4U5BD  , TextObject  , bool  )
        {
            string str5;
            string str6;
            string str7;
            Font font =  .Font;
            float num =  .AbsLeft + this.mW0IP3GjoI0;
            float num2 =  .AbsTop + this.CZLIPWSl236;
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
                Color color = this.fuUIPSO3Dgq(( .Fill as GlassFill).Color, ( .Fill as GlassFill).Blend);
                str16 = this.ToARGB(color.R, color.G, color.B);
            }
            this.Us6IP7pKkCr( , out str5);
            this.EN3IP1x8bp3( , out str7);
            this.V6JIP40TYEg( , out str6);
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
             .B6m2idRMVoq(num * 0.75f, num2 * 0.75f, width * 0.75f, height * 0.75f, str, str2, str5, num5 * 0.75f, num11 * 0.75f, num12 * 0.75f, num13 * 0.75f, num14 * 0.75f, str8, str9, str10, str11, str12, str13, str14, str15,  .Border.Shadow, str17, shadowWidth * 0.75f, str6, str3, text, str7, left * 0.75f, top * 0.75f, right * 0.75f, bottom * 0.75f, wordWrap, angle, flag2, str16, font);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MgMIPX994NX(XuX9ka6Z5XlN5I4U5BD  , ShapeObject  )
        {
            string str;
            string str2;
            float num =  .AbsLeft + this.mW0IP3GjoI0;
            float num2 =  .AbsTop + this.CZLIPWSl236;
            float width =  .Width;
            float height =  .Height;
            float num5 =  .Border.Width;
            Convert.ToString( .Border.Lines);
            this.huQIPOkn65l( , out str, out str2);
            if ( .Shape == ShapeKind.Rectangle)
            {
                 .l8U2i6937fg(num * 0.75f, num2 * 0.75f, width * 0.75f, height * 0.75f, str, num5 * 0.75f, str2, false);
            }
            if ( .Shape == ShapeKind.RoundRectangle)
            {
                 .l8U2i6937fg(num * 0.75f, num2 * 0.75f, width * 0.75f, height * 0.75f, str, num5 * 0.75f, str2, true);
            }
            if ( .Shape == ShapeKind.Ellipse)
            {
                 .foH2iBfcmK5(num * 0.75f, num2 * 0.75f, width * 0.75f, height * 0.75f, str, num5 * 0.75f, str2);
            }
            if ( .Shape == ShapeKind.Triangle)
            {
                 .hqr2iyWnBIm(num * 0.75f, num2 * 0.75f, width * 0.75f, height * 0.75f, str, num5 * 0.75f, str2);
            }
            if ( .Shape == ShapeKind.Diamond)
            {
                 .ydi2iuxDNgd(num * 0.75f, num2 * 0.75f, width * 0.75f, height * 0.75f, str, num5 * 0.75f, str2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oB7IPAifMa9(XuX9ka6Z5XlN5I4U5BD  , ReportComponentBase  )
        {
            this.SeWIPNV1t2L = FastReport.Export.PS.ImageFormat.Jpeg;
            if (this.lZhIPLlBtEf)
            {
                System.Drawing.Imaging.ImageFormat format = (this.SeWIPNV1t2L == FastReport.Export.PS.ImageFormat.Jpeg) ? System.Drawing.Imaging.ImageFormat.Jpeg : System.Drawing.Imaging.ImageFormat.Png;
                MemoryStream stream = new MemoryStream();
                using (Image image = new Bitmap((int)  .Width, (int)  .Height))
                {
                    using (Graphics graphics = Graphics.FromImage(image))
                    {
                        using (GraphicCache cache = new GraphicCache())
                        {
                            if (this.SeWIPNV1t2L == FastReport.Export.PS.ImageFormat.Jpeg)
                            {
                                graphics.Clear(Color.White);
                            }
                            float num = ( .Width >= 0f) ?  .AbsLeft : ( .AbsLeft +  .Width);
                            float num2 = ( .Height >= 0f) ?  .AbsTop : ( .AbsTop +  .Height);
                            graphics.TranslateTransform(-num, -num2);
                             .Draw(new FRPaintEventArgs(graphics, 1f, 1f, cache));
                        }
                    }
                    if (this.SeWIPNV1t2L == FastReport.Export.PS.ImageFormat.Jpeg)
                    {
                        w263TxfTVOCeGs55XTA.TD4IE01O0rT(image, stream, this.np8IPjAI2uk);
                    }
                    else
                    {
                        image.Save(stream, format);
                    }
                    stream.Position = 0L;
                    string key = Crypter.ComputeHash(stream);
                    string str2 = this.tYIIPsFqDZD + this.WByIPCjJ2tD.Count.ToString() + "." + format.ToString().ToLower();
                    string item = Path.Combine(this.l2gIPTHXYjZ, str2);
                    if (this.WByIPCjJ2tD.ContainsKey(key))
                    {
                        str2 = Path.Combine(this.l2gIPTHXYjZ, this.WByIPCjJ2tD[key] as string);
                    }
                    else
                    {
                        this.WByIPCjJ2tD.Add(key, str2);
                        base.GeneratedFiles.Add(item);
                        if (base.Stream == null)
                        {
                            this.OrLIPR3G3Dr.Add(stream);
                        }
                        else
                        {
                            using (FileStream stream2 = new FileStream(item, FileMode.Create))
                            {
                                stream.WriteTo(stream2);
                            }
                        }
                    }
                    string str4 = "";
                    byte[] buffer = stream.ToArray();
                    int index = 0;
                    while (true)
                    {
                        if (index >= buffer.Length)
                        {
                             .kIk2iJs7GV9(str2, ( .AbsLeft + this.mW0IP3GjoI0) * 0.75f, ( .AbsTop + this.CZLIPWSl236) * 0.75f,  .Width * 0.75f,  .Height * 0.75f);
                            break;
                        }
                        byte num3 = buffer[index];
                        str4 = str4 + w263TxfTVOCeGs55XTA.OjjIEOU5Qip(num3);
                        index++;
                    }
                }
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
            using (aGjywe6X23djYIvRuMo mo = new aGjywe6X23djYIvRuMo())
            {
                mo.Init(this);
                return (mo.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void so2IPlfEON8(XuX9ka6Z5XlN5I4U5BD  , Border  , float  , float  , float  , float  )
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
                    this.m0IIPktu87P( , obj2, true);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            this.a6VIPv7qF2v = 0;
            this.l2gIPTHXYjZ = Path.GetDirectoryName(base.FileName);
            this.tYIIPsFqDZD = Path.GetFileNameWithoutExtension(base.FileName);
            this.VNoIPtKiTnF = Path.GetExtension(base.FileName);
            base.GeneratedFiles.Clear();
            this.GeneratedStreams.Clear();
            this.WByIPCjJ2tD.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string ToARGB(int R, int G, int B) => 
            $"#{R:X2}{G:X2}{B:X2}";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Color TxaIPMY6Wmc(FillBase  ) => 
            !(  is SolidFill) ? (!(  is GlassFill) ? (!(  is HatchFill) ? (!(  is PathGradientFill) ? (!(  is LinearGradientFill) ? Color.White : this.hq1IPioNP85((  as LinearGradientFill).StartColor, (  as LinearGradientFill).EndColor)) : (  as PathGradientFill).CenterColor) : (  as HatchFill).BackColor) : (  as GlassFill).Color) : (  as SolidFill).Color;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Us6IP7pKkCr(TextObject  , out string  )
        {
             .FillColor = this.TxaIPMY6Wmc( .Fill);
              = this.ToARGB( .Border.Color.R,  .Border.Color.G,  .Border.Color.B);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void V6JIP40TYEg(TextObject  , out string  )
        {
             .FillColor = this.TxaIPMY6Wmc( .Fill);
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
        private void wdRIPYlKYiq(XuX9ka6Z5XlN5I4U5BD  , TableBase  , bool  )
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
                            this.so2IPlfEON8( , cell.Border, cell.AbsLeft, cell.AbsTop, cell.Width, cell.Height);
                        }
                        else
                        {
                            Border border = cell.Border.Clone();
                            cell.Border.Lines = BorderLines.None;
                            if (cell != null)
                            {
                                this.m0IIPktu87P( , cell, false);
                            }
                            else
                            {
                                this.oB7IPAifMa9( , cell);
                            }
                            cell.Border = border;
                        }
                    }
                    num3 +=  .Columns[num4].Width;
                    num4++;
                }
            }
        }

        public bool Pictures
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lZhIPLlBtEf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lZhIPLlBtEf = value;
        }

        public List<Stream> GeneratedStreams =>
            this.OrLIPR3G3Dr;

        public FastReport.Export.PS.ImageFormat ImageFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.SeWIPNV1t2L;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.SeWIPNV1t2L = value;
        }
    }
}

