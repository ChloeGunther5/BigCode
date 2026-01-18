namespace gVKDkXWc6EIh7PP1Rlv
{
    using BvhK1nP5wGFNfbTyi6x;
    using FastReport;
    using FastReport.Barcode;
    using FastReport.Export.OoXML;
    using FastReport.Gauge;
    using FastReport.MSChart;
    using FastReport.Table;
    using hUydJnW4R0vC4X4bRhZ;
    using ksPGAQdAwU01Arm0xUb;
    using kVrw81JMLqt8pm2Fxkd;
    using LZiA8HA591HYXOLRBMy;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using UDVCqqf7l4GPQkmaFZk;

    internal class jmpQTTWkfE6N21TbYV3 : GZQpuwAmKu9xibXG3C2
    {
        private OOExportBase SJkIu8TRZXr;
        private StringBuilder skXIu5Ovpp7;
        private Dictionary<string, FEPJvJW8qZijS0guMCT> IStIunpEhmH;
        private int pDGIuX8Ivgw;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public jmpQTTWkfE6N21TbYV3(OOExportBase  )
        {
            this.SJkIu8TRZXr =  ;
            this.skXIu5Ovpp7 = new StringBuilder();
            this.IStIunpEhmH = new Dictionary<string, FEPJvJW8qZijS0guMCT>();
            this.pDGIuX8Ivgw = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string auMIydFl3Nv(VertAlign  )
        {
            switch ( )
            {
                case VertAlign.Top:
                    return base.s3O2Fgidygv("top");

                case VertAlign.Center:
                    return base.s3O2Fgidygv("center");

                case VertAlign.Bottom:
                    return base.s3O2Fgidygv("bottom");
            }
            return "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ayvIukTwv0E(CheckBoxObject  )
        {
            string key =  .Name +  .Checked.ToString();
            if (!this.IStIunpEhmH.ContainsKey(key))
            {
                this.IStIunpEhmH.Add(key, this.oHCIuoJh6UO( , "word/media/RichTextImage"));
            }
            else
            {
                FEPJvJW8qZijS0guMCT umct = this.IStIunpEhmH[key];
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cgnIyfYGxhT(F2sCl6Pmk3QkymV57UT  , Stream  )
        {
            float num = 96f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X());
            using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
            {
                using (Font font = new Font( .Style.Font.Name,  .Style.Font.Size * num,  .Style.Font.Style))
                {
                    using (GraphicCache cache = new GraphicCache())
                    {
                        RectangleF ef = new RectangleF( .Left,  .Top,  .Width,  .Height);
                        StringAlignment near = StringAlignment.Near;
                        if ( .Style.PQBg2HKPXQ5() == HorzAlign.Center)
                        {
                            near = StringAlignment.Center;
                        }
                        else if ( .Style.PQBg2HKPXQ5() == HorzAlign.Right)
                        {
                            near = StringAlignment.Far;
                        }
                        StringAlignment lineAlign = StringAlignment.Near;
                        if ( .Style.sGPg2mRUEF0() == VertAlign.Center)
                        {
                            lineAlign = StringAlignment.Center;
                        }
                        else if ( .Style.sGPg2mRUEF0() == VertAlign.Bottom)
                        {
                            lineAlign = StringAlignment.Far;
                        }
                        StringFormatFlags flags = 0;
                        if ( .Style.yffg2FL3MOw())
                        {
                            flags |= StringFormatFlags.DirectionRightToLeft;
                        }
                        WVkqXOJp4YCsooDZ2vT vt = new WVkqXOJp4YCsooDZ2vT( .Text, graphics, font, cache.GetBrush( .Style.TextColor), null, ef, cache.GetStringFormat(near, lineAlign, StringTrimming.Word, flags,  .Style.FirstTabOffset,  .Style.FirstTabOffset),  .Style.PQBg2HKPXQ5(),  .Style.sGPg2mRUEF0(), (float)  .Style.Font.Height,  .Style.Angle, 1f,  .Style.PQBg2HKPXQ5() == HorzAlign.Justify, true,  .HtmlTags, true);
                        int height = font.Height;
                        foreach (WVkqXOJp4YCsooDZ2vT.dtkchDJUM11tCf3B7rl cfbrl in vt.t1UIOWMdg0m())
                        {
                            string str = "";
                            HorzAlign align =  .Style.PQBg2HKPXQ5();
                            switch (align)
                            {
                                case HorzAlign.Left:
                                    str = "left";
                                    break;

                                case HorzAlign.Center:
                                    str = "center";
                                    break;

                                case HorzAlign.Right:
                                    str = "right";
                                    break;

                                case HorzAlign.Justify:
                                    str = "both";
                                    break;

                                default:
                                    break;
                            }
                            long num2 = (long) (font.Size * 2f);
                            float num3 =  .Style.FirstTabOffset * 16f;
                            this.skXIu5Ovpp7.AppendLine("<w:p><w:pPr><w:jc w:val=" + base.s3O2Fgidygv(str) + " />");
                            if (cfbrl.Text.StartsWith("\t") && (num3 != 0f))
                            {
                                this.skXIu5Ovpp7.AppendLine("<w:ind w:firstLine=" + base.aEp2FoK04NW(num3) + "/>");
                            }
                            long num4 = (long) ((15 *  .Style.Font.Height) + (10f *  .Style.LineHeight));
                            this.skXIu5Ovpp7.AppendLine("<w:spacing w:after=\"0\" w:line=" + base.L5L2FVJTfs3(num4) + " w:lineRule=\"auto\" />");
                            this.skXIu5Ovpp7.AppendLine("<w:rPr><w:sz w:val=" + base.L5L2FVJTfs3(num2) + " /><w:szCs w:val=" + base.L5L2FVJTfs3(num2) + " /></w:rPr>");
                            this.skXIu5Ovpp7.AppendLine("</w:pPr>");
                            if (!vt.HtmlTags)
                            {
                                string str2 = "";
                                foreach (WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE xxfae2 in cfbrl.CGoIvUVYxv1())
                                {
                                    str2 = str2 + " " + xxfae2.Text;
                                }
                                this.QfpIu2ucXbn(font,  .Style.TextColor, str2, false,  .Style.yffg2FL3MOw(), (WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 0);
                            }
                            else
                            {
                                foreach (WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE xxfae in cfbrl.CGoIvUVYxv1())
                                {
                                    foreach (WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd njd in xxfae.Fo8IvPBmYi0())
                                    {
                                        foreach (WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4 fwu in njd.KcPINNNQDNd())
                                        {
                                            using (Font font2 = fwu.HQmINFYrFeM())
                                            {
                                                this.QfpIu2ucXbn(font2, fwu.Style.Color, fwu.Text, true,  .Style.yffg2FL3MOw(), fwu.Style.uNTINGLwKy9());
                                            }
                                        }
                                    }
                                }
                            }
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , this.skXIu5Ovpp7.ToString() + "</w:p>");
                            this.skXIu5Ovpp7 = null;
                            this.skXIu5Ovpp7 = new StringBuilder();
                        }
                        if (vt.t1UIOWMdg0m().Count == 0)
                        {
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:p />");
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void CRVIuZMflJ0(ReportComponentBase  )
        {
            string str = "ctr";
            float num = 12f;
            TextObject obj2 = (  is TextObject) ? (  as TextObject) : null;
            if (  is TextObject)
            {
                switch (obj2.HorzAlign)
                {
                    case HorzAlign.Left:
                        str = "left";
                        break;

                    case HorzAlign.Center:
                        str = "center";
                        break;

                    case HorzAlign.Right:
                        str = "right";
                        break;

                    case HorzAlign.Justify:
                        str = "both";
                        break;

                    default:
                        break;
                }
                num = 2f * obj2.Font.Size;
            }
            long num2 = (long) ((15 * obj2.Font.Height) + (10f * obj2.LineHeight));
            this.skXIu5Ovpp7.AppendLine("<w:p><w:pPr><w:spacing w:after=\"0\" w:line=" + base.L5L2FVJTfs3(num2) + " w:lineRule=\"auto\"/><w:jc w:val=" + base.s3O2Fgidygv(str) + " /><w:rPr><w:sz w:val=" + base.aEp2FoK04NW(num) + "/><w:szCs w:val=" + base.aEp2FoK04NW(num) + "/></w:rPr></w:pPr>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cvhIyBwFlm1(F2sCl6Pmk3QkymV57UT  , int  , int  , int  , Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tc>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tcPr>");
            if (  != null)
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tcW w:w=" + base.aEp2FoK04NW( .Width * 15f) + " w:type=\"dxa\" />");
            }
            else
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tcW w:w=" + base.L5L2FVJTfs3((long)  ) + " w:type=\"dxa\" />");
            }
            if (  > 1)
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:gridSpan w:val=" + base.L5L2FVJTfs3((long)  ) + " />");
            }
            if (  != null)
            {
                Border border =  .Style.Border;
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tcBorders>");
                if ((border.Lines & BorderLines.Top) != BorderLines.None)
                {
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:top w:val=" + this.H01IyQRlc00(border.TopLine) + "w:sz=" + base.aEp2FoK04NW(8f * border.TopLine.Width) + " w:space=\"0\" w:color=" + this.nSXIy0Aitar(border.TopLine.Color) + " />");
                }
                if ((border.Lines & BorderLines.Left) != BorderLines.None)
                {
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:left w:val=" + this.H01IyQRlc00(border.LeftLine) + "w:sz=" + base.aEp2FoK04NW(8f * border.LeftLine.Width) + " w:space=\"0\" w:color=" + this.nSXIy0Aitar(border.LeftLine.Color) + " />");
                }
                if ((border.Lines & BorderLines.Bottom) != BorderLines.None)
                {
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:bottom w:val=" + this.H01IyQRlc00(border.BottomLine) + "w:sz=" + base.aEp2FoK04NW(8f * border.BottomLine.Width) + " w:space=\"0\" w:color=" + this.nSXIy0Aitar(border.BottomLine.Color) + " />");
                }
                if ((border.Lines & BorderLines.Right) != BorderLines.None)
                {
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:right w:val=" + this.H01IyQRlc00(border.RightLine) + "w:sz=" + base.aEp2FoK04NW(8f * border.RightLine.Width) + " w:space=\"0\" w:color=" + this.nSXIy0Aitar(border.RightLine.Color) + " />");
                }
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:tcBorders>");
                if (  > 1)
                {
                    if ( .iZX2Cu65Zlv() == 0)
                    {
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:vMerge w:val=\"restart\" />");
                    }
                    else
                    {
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:vMerge />");
                    }
                     .WQq2CrFNC9i( .iZX2Cu65Zlv() + 1);
                }
                string str = this.nSXIy0Aitar( .Style.TextColor);
                if ( .Style.Fill is SolidFill)
                {
                    SolidFill fill =  .Style.Fill as SolidFill;
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:shd w:val=\"clear\" w:color=" + str + " w:fill=" + this.nSXIy0Aitar(fill.Color) + " />");
                }
                else if ( .Style.Fill is GlassFill)
                {
                    GlassFill fill =  .Style.Fill as GlassFill;
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:shd w:val=\"clear\" w:color=" + str + " w:fill=" + this.nSXIy0Aitar(fill.Color) + " />");
                }
                else if ( .Style.Fill is LinearGradientFill)
                {
                    Color startColor = ( .Style.Fill as LinearGradientFill).StartColor;
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:shd w:val=\"clear\" w:color=" + str + " w:fill=" + this.nSXIy0Aitar(startColor) + " />");
                }
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:vAlign w:val=" + this.auMIydFl3Nv( .Style.sGPg2mRUEF0()) + " />");
                if ( .Style.Angle != 0)
                {
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:textDirection w:val=" + this.ORhIy6EyID9( ) + " />");
                }
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tcMar><w:top w:w=" + base.L5L2FVJTfs3((long) ( .Style.Padding.Top * 0x11)) + " w:type=\"dxa\"/><w:left w:w=" + base.L5L2FVJTfs3((long) (4 + ( .Style.Padding.Left * 0x11))) + " w:type=\"dxa\"/><w:bottom w:w=" + base.L5L2FVJTfs3((long) ( .Style.Padding.Bottom * 0x11)) + " w:type=\"dxa\"/><w:right w:w=" + base.L5L2FVJTfs3((long) (4 + ( .Style.Padding.Right * 0x11))) + " w:type=\"dxa\"/></w:tcMar>");
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:tcPr>");
            if ((  == null) || ( .iZX2Cu65Zlv() >= 2))
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:p />");
            }
            else if ( .KKD2Cwmfk3E())
            {
                this.cgnIyfYGxhT( ,  );
            }
            else
            {
                this.KqkIyx17H9A( ,  );
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:tc>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string f84IyPhSnhZ(string  )
        {
            StringBuilder builder = new StringBuilder();
            int startIndex = 0;
            while (true)
            {
                int num2 =  .IndexOfAny("&<>".ToCharArray(), startIndex);
                if (num2 == -1)
                {
                    builder.Append( .Substring(startIndex));
                    return builder.ToString();
                }
                builder.Append( .Substring(startIndex, num2 - startIndex));
                char ch =  [num2];
                if (ch == '&')
                {
                    builder.Append("&amp;");
                }
                else
                {
                    switch (ch)
                    {
                        case '<':
                            builder.Append("&lt;");
                            break;

                        case '>':
                            builder.Append("&gt;");
                            break;

                        default:
                            break;
                    }
                }
                startIndex = ++num2;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string H01IyQRlc00(BorderLine  )
        {
            switch ( .Style)
            {
                case LineStyle.Solid:
                    return base.s3O2Fgidygv("single");

                case LineStyle.Dash:
                    return base.s3O2Fgidygv("dash");

                case LineStyle.Dot:
                    return base.s3O2Fgidygv("dotted");

                case LineStyle.DashDot:
                    return base.s3O2Fgidygv("dotDash");

                case LineStyle.DashDotDot:
                    return base.s3O2Fgidygv("dashDotDot");

                case LineStyle.Double:
                    return base.s3O2Fgidygv("double");
            }
            return "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void H7yIupYkpum(TableBase  )
        {
            using (TextObject obj2 = new TextObject())
            {
                obj2.Left =  .AbsLeft;
                obj2.Top =  .AbsTop;
                float num = 0f;
                if ( .RowCount != 0)
                {
                    for (int i = 0; i <  .ColumnCount; i++)
                    {
                        num +=  [i, 0].Width;
                    }
                }
                obj2.Width = (num <  .Width) ? num :  .Width;
                obj2.Height =  .Height;
                obj2.Fill =  .Fill;
                obj2.Text = "";
                this.UExIugfgACy(obj2, null);
                float num3 = 0f;
                int num4 = 0;
                while (true)
                {
                    if (num4 >=  .Columns.Count)
                    {
                        obj2.Fill = new SolidFill();
                        obj2.Border =  .Border;
                        this.UExIugfgACy(obj2, null);
                        break;
                    }
                    float num5 = 0f;
                    int num6 = 0;
                    while (true)
                    {
                        if (num6 >=  .RowCount)
                        {
                            num3 +=  .Columns[num4].Width;
                            num4++;
                            break;
                        }
                        if (! .N9128DmGeAF( [num4, num6]))
                        {
                            TableCell cell =  [num4, num6];
                            cell.Left = num3;
                            cell.Top = num5;
                            this.UExIugfgACy(cell, null);
                        }
                        num5 +=  .Rows[num6].Height;
                        num6++;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void h8sIyrmNGXn(string  )
        {
            this.skXIu5Ovpp7.AppendLine( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void jj1IyzdFoDh(ReportPage  )
        {
            using ( )
            {
                foreach (Base base2 in  .AllObjects)
                {
                    ReportComponentBase base3 = base2 as ReportComponentBase;
                    switch (base3)
                    {
                        case (CellularTextObject _):
                            base3 = (base3 as CellularTextObject).EXf22UbSxIM();
                            break;
                    }
                    if (!(base3 is TableCell))
                    {
                        if (base3 is TextObject)
                        {
                            this.UExIugfgACy(base3 as TextObject, null);
                        }
                        else if (base3 is PictureObject)
                        {
                            this.oHCIuoJh6UO(base3, "word/media/image");
                        }
                        else if (base3 is ZipCodeObject)
                        {
                            this.oHCIuoJh6UO(base3, "word/media/ZipCodeImage");
                        }
                        else if (base3 is BarcodeObject)
                        {
                            this.oHCIuoJh6UO(base3, "word/media/BarcodeImage");
                        }
                        else if (base3 is MSChartObject)
                        {
                            this.oHCIuoJh6UO(base3, "word/media/MSChartImage");
                        }
                        else if (base3 is RichObject)
                        {
                            this.oHCIuoJh6UO(base3, "word/media/RichTextImage");
                        }
                        else if (base3 is TableBase)
                        {
                            this.H7yIupYkpum(base3 as TableBase);
                        }
                        else if (base3 is BandBase)
                        {
                            this.zy0IuYcWVXS(base3 as BandBase);
                        }
                        else if (base3 is LineObject)
                        {
                            this.RBxIuAISTAW(base3 as LineObject);
                        }
                        else if (base3 is ShapeObject)
                        {
                            this.lNLIuleGNdh(base3 as ShapeObject);
                        }
                        else if (base3 is CheckBoxObject)
                        {
                            this.ayvIukTwv0E(base3 as CheckBoxObject);
                        }
                        else if (base3 is GaugeObject)
                        {
                            this.oHCIuoJh6UO(base3, "word/media/GaugeImage");
                        }
                        else if (base3 != null)
                        {
                            this.oHCIuoJh6UO(base3, "ppt/media/FixMeImage");
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KqkIyx17H9A(F2sCl6Pmk3QkymV57UT  , Stream  )
        {
            this.pDGIuX8Ivgw++;
            FEPJvJW8qZijS0guMCT umct = new FEPJvJW8qZijS0guMCT("word/media/image" + this.pDGIuX8Ivgw.ToString() + ".png");
            base.PGW2Flfh8Wk(this.pDGIuX8Ivgw + 10, umct);
            MemoryStream stream = new MemoryStream();
            stream.Write( .mYu2jZYknf1().ToArray(), 0, (int)  .mYu2jZYknf1().Length);
            stream.Position = 0L;
            this.SJkIu8TRZXr.dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J("word/media/image" + this.pDGIuX8Ivgw.ToString() + ".png"), stream);
            long num = (long) (( .Width * 360000f) / 37.8f);
            long num2 = (long) (( .Height * 360000f) / 37.8f);
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:p><w:r>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:rPr><w:noProof /></w:rPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:drawing>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<wp:inline distT=\"0\" distB=\"0\" distL=\"0\" distR=\"0\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<wp:extent cx=" + base.L5L2FVJTfs3(num) + " cy=" + base.L5L2FVJTfs3(num2) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<wp:docPr id=" + base.L5L2FVJTfs3((long) this.pDGIuX8Ivgw) + " name=" + base.L5L2FVJTfs3((long) this.pDGIuX8Ivgw) + " descr=\"Autogenerated\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<wp:cNvGraphicFramePr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:graphicFrameLocks xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" noChangeAspect=\"1\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</wp:cNvGraphicFramePr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:graphic xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:graphicData uri=\"http://schemas.openxmlformats.org/drawingml/2006/picture\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<pic:pic xmlns:pic=\"http://schemas.openxmlformats.org/drawingml/2006/picture\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<pic:nvPicPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<pic:cNvPr id=" + base.L5L2FVJTfs3((long) this.pDGIuX8Ivgw) + " name=" + base.L5L2FVJTfs3((long) this.pDGIuX8Ivgw) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<pic:cNvPicPr />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</pic:nvPicPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<pic:blipFill><a:blip r:embed=" + base.s3O2Fgidygv(umct.rId) + " /><a:stretch><a:fillRect /></a:stretch></pic:blipFill>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<pic:spPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:xfrm><a:off x=\"0\" y=\"0\" /><a:ext cx=" + base.L5L2FVJTfs3(num) + " cy=" + base.L5L2FVJTfs3(num2) + " /></a:xfrm>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:prstGeom prst=\"rect\"><a:avLst /></a:prstGeom>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</pic:spPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</pic:pic>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:graphicData>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:graphic>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</wp:inline>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:drawing>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:r></w:p>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lNLIuleGNdh(ShapeObject  )
        {
            this.skXIu5Ovpp7.AppendLine("<w:r>");
            this.skXIu5Ovpp7.AppendLine("<w:pict>");
            switch ( .Shape)
            {
                case ShapeKind.Rectangle:
                    this.skXIu5Ovpp7.AppendLine(string.Concat(new object[] { "<v:rect style=\"position:absolute;margin-left:",  .AbsLeft, "pt;margin-top:",  .AbsTop, "pt;width:",  .Width, "pt;height:",  .Height, "pt\"" }));
                    break;

                case ShapeKind.RoundRectangle:
                    this.skXIu5Ovpp7.AppendLine(string.Concat(new object[] { "<v:roundrect style=\"position:absolute;margin-left:",  .AbsLeft, "pt;margin-top:",  .AbsTop, "pt;width:",  .Width, "pt;height:",  .Height, "pt\" arcsize=\"10923f\"" }));
                    break;

                case ShapeKind.Ellipse:
                    this.skXIu5Ovpp7.AppendLine(string.Concat(new object[] { "<v:oval style=\"position:absolute;margin-left:",  .AbsLeft, "pt;margin-top:",  .AbsTop, "pt;width:",  .Width, "pt;height:",  .Height, "pt\"" }));
                    break;

                case ShapeKind.Triangle:
                    this.skXIu5Ovpp7.AppendLine(string.Concat(new object[] { "<v:shape type=\"#_x0000_t5\" style=\"position:absolute;margin-left:",  .AbsLeft, "pt;margin-top:",  .AbsTop, "pt;width:",  .Width, "pt;height:",  .Height, "pt\"" }));
                    break;

                case ShapeKind.Diamond:
                    this.skXIu5Ovpp7.AppendLine(string.Concat(new object[] { "<v:shape type=\"#_x0000_t4\" style=\"position:absolute;margin-left:",  .AbsLeft, "pt;margin-top:",  .AbsTop, "pt;width:",  .Width, "pt;height:",  .Height, "pt\"" }));
                    break;

                default:
                    throw new Exception("Unsupported shape kind");
            }
            this.skXIu5Ovpp7.AppendLine(" strokeweight=\"" +  .Border.Width + "pt\" />");
            this.skXIu5Ovpp7.AppendLine("</w:pict>");
            this.skXIu5Ovpp7.AppendLine("</w:r>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void n3wIyu61ZLR(IMwb4VdPQMPdd1XvOR1  , Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tblGrid>");
            for (int i = 1; i <  .Width; i++)
            {
                float num2 = (float) Math.Round((double) (( .I5FCJIribH(i) -  .I5FCJIribH(i - 1)) * 15f), 0);
                string str = w263TxfTVOCeGs55XTA.u4RIEiciERA((double) num2);
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:gridCol w:w=" + base.s3O2Fgidygv(str) + " />");
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:tblGrid>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string nSXIy0Aitar(Color  )
        {
            string[] strArray = new string[] { "\"#", w263TxfTVOCeGs55XTA.OjjIEOU5Qip( .R), w263TxfTVOCeGs55XTA.OjjIEOU5Qip( .G), w263TxfTVOCeGs55XTA.OjjIEOU5Qip( .B), "\"" };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Nt2IycpT79H(IMwb4VdPQMPdd1XvOR1  , bool  , Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tbl>");
            this.P5oIyHVNbsx( );
            this.n3wIyu61ZLR( ,  );
            for (int i = 0; i < ( .Height - 1); i++)
            {
                this.QNMIyys1OYy( , i,  );
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:tbl>");
            if (! )
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:p><w:pPr><w:rPr> <w:sz w:val=\"0\" /><w:szCs w:val=\"0\"/></w:rPr></w:pPr><w:r><w:br w:type=\"page\" /></w:r></w:p>");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private FEPJvJW8qZijS0guMCT oHCIuoJh6UO(ReportComponentBase  , string  )
        {
            int num2;
            this.pDGIuX8Ivgw = num2 = this.pDGIuX8Ivgw + 1;
            int num = 10 + num2;
            string str = "png";
            FEPJvJW8qZijS0guMCT umct = new FEPJvJW8qZijS0guMCT(  + this.pDGIuX8Ivgw.ToString() + "." + str);
            umct.TRrIyaVgTnu( , this.SJkIu8TRZXr, false);
            base.PGW2Flfh8Wk(num, umct);
            string[] strArray = new string[] { "<v:fill r:id=", base.s3O2Fgidygv("rId" + num.ToString()), " o:title=", base.L5L2FVJTfs3((long) this.pDGIuX8Ivgw), " recolor=\"f\" type=\"frame\" />" };
            string str3 = string.Concat(strArray);
            this.UExIugfgACy( , str3);
            return umct;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string ORhIy6EyID9(F2sCl6Pmk3QkymV57UT  )
        {
            int angle =  .Style.Angle;
            return ((angle == 90) ? base.s3O2Fgidygv("tbRlV") : ((angle == 270) ? base.s3O2Fgidygv("btLr") : base.s3O2Fgidygv("lrTb")));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void P5oIyHVNbsx(Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tblPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tblW w:w=\"0\" w:type=\"auto\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tblCellMar><w:left w:w=\"0\" w:type=\"dxa\"/><w:right w:w=\"0\" w:type=\"dxa\"/></w:tblCellMar>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tblBorders>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:top w:val=\"none\" w:sz=\"0\" w:space=\"0\" w:color=\"auto\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:left w:val=\"none\" w:sz=\"0\" w:space=\"0\" w:color=\"auto\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:bottom w:val=\"none\" w:sz=\"0\" w:space=\"0\" w:color=\"auto\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:right w:val=\"none\" w:sz=\"0\" w:space=\"0\" w:color=\"auto\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:insideH w:val=\"none\" w:sz=\"0\" w:space=\"0\" w:color=\"auto\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:insideV w:val=\"none\" w:sz=\"0\" w:space=\"0\" w:color=\"auto\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:tblBorders>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:tblPr>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void pwAIuIiFYZk()
        {
            this.skXIu5Ovpp7.AppendLine("</w:p>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QfpIu2ucXbn(Font  , Color  , string  , bool  , bool  , WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs  )
        {
            long num = (long) ( .Size * 2f);
            bool italic =  .Italic;
            bool underline =  .Underline;
            if (  != null)
            {
                this.skXIu5Ovpp7.AppendLine("<w:r>");
                this.skXIu5Ovpp7.AppendLine("<w:rPr>");
                this.skXIu5Ovpp7.AppendLine("<w:rFonts w:ascii=" + base.s3O2Fgidygv( .Name) + " w:hAnsi=" + base.s3O2Fgidygv( .Name) + " w:cs=" + base.s3O2Fgidygv( .Name) + " /> ");
                switch ( )
                {
                    case ((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 1):
                        num = (long) (((double) ( .Size * 2f)) / 0.6);
                        this.skXIu5Ovpp7.AppendLine("<w:vertAlign w:val=\"subscript\"/>");
                        break;

                    case ((WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 2):
                        num = (long) (((double) ( .Size * 2f)) / 0.6);
                        this.skXIu5Ovpp7.AppendLine("<w:vertAlign w:val=\"superscript\"/>");
                        break;

                    default:
                        break;
                }
                if ( .Bold)
                {
                    this.skXIu5Ovpp7.AppendLine("<w:b />");
                }
                if ( .Italic)
                {
                    this.skXIu5Ovpp7.AppendLine("<w:i />");
                }
                if ( .Underline)
                {
                    this.skXIu5Ovpp7.AppendLine("<w:u w:val=" + base.s3O2Fgidygv("single") + "/>");
                }
                this.skXIu5Ovpp7.AppendLine("<w:color w:val=" + this.nSXIy0Aitar( ) + " />");
                this.skXIu5Ovpp7.AppendLine("<w:sz w:val=" + base.L5L2FVJTfs3(num) + " />");
                this.skXIu5Ovpp7.AppendLine("<w:szCs w:val=" + base.L5L2FVJTfs3(num) + " />");
                if ( )
                {
                    this.skXIu5Ovpp7.AppendLine("<w:rtl/>");
                }
                this.skXIu5Ovpp7.AppendLine("</w:rPr>");
                this.skXIu5Ovpp7.AppendLine("<w:t>" + this.f84IyPhSnhZ( ) + "</w:t>");
                this.skXIu5Ovpp7.AppendLine("</w:r>");
                if ( )
                {
                    this.skXIu5Ovpp7.AppendLine("<w:r><w:rPr /><w:t xml:space=\"preserve\"> </w:t></w:r>");
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QNMIyys1OYy(IMwb4VdPQMPdd1XvOR1  , int  , Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:tr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:trPr>");
            float num5 = ( .SAhCzPVACK(  + 1) -  .SAhCzPVACK( )) * 14.7f;
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<w:trHeight w:hRule=\"" +  .T9dEPlPueM() + "\" w:val=" + base.aEp2FoK04NW(num5) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:trPr>");
            int num6 = 0;
            while (num6 < ( .Width - 1))
            {
                int num;
                int num2;
                int num3;
                int num4;
                F2sCl6Pmk3QkymV57UT mvut = null;
                int num7 = (int) Math.Round((double) (( .I5FCJIribH(num6 + 1) -  .I5FCJIribH(num6)) * 15f), 0);
                int num8 =  .kjCCrGAU8g(num6,  );
                if (num8 == -1)
                {
                    this.cvhIyBwFlm1(null, num7, 0, 0,  );
                    num6++;
                    continue;
                }
                 .PXWjSlHW1M(num8, out num, out num2, out num3, out num4);
                mvut =  .Ua7Cc2bBei(num8);
                this.cvhIyBwFlm1(mvut, num7, num3, num4,  );
                num6 += num3;
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</w:tr>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RBxIuAISTAW(LineObject  )
        {
            this.skXIu5Ovpp7.AppendLine("<w:r>");
            this.skXIu5Ovpp7.AppendLine("<w:pict>");
            object[] objArray = new object[] { "<v:shape type=\"#_x0000_t32\" style=\"position:absolute;margin-left:",  .AbsLeft, "pt;margin-top:",  .AbsTop, "pt;width:",  .Width, "pt;height:",  .Height, "pt\" o:connectortype=\"straight\" strokecolor=" };
            objArray[9] = this.nSXIy0Aitar( .Border.Color);
            objArray[10] = " strokeweight=\"";
            objArray[11] =  .Width;
            objArray[12] = "pt\">";
            this.skXIu5Ovpp7.AppendLine(string.Concat(objArray));
            string str = null;
            string str2 = null;
            switch ( .StartCap.Style)
            {
                case CapStyle.Circle:
                    str = "oval";
                    break;

                case CapStyle.Square:
                    str = "diamond";
                    break;

                case CapStyle.Diamond:
                    str = "diamond";
                    break;

                case CapStyle.Arrow:
                    str = "arrow";
                    break;

                default:
                    break;
            }
            switch ( .EndCap.Style)
            {
                case CapStyle.Circle:
                    str2 = "oval";
                    break;

                case CapStyle.Square:
                    str2 = "diamond";
                    break;

                case CapStyle.Diamond:
                    str2 = "diamond";
                    break;

                case CapStyle.Arrow:
                    str2 = "arrow";
                    break;

                default:
                    break;
            }
            if (str2 != null)
            {
                this.skXIu5Ovpp7.AppendLine("<v:stroke endarrow=" + base.s3O2Fgidygv(str2) + "/>");
            }
            if (str != null)
            {
                this.skXIu5Ovpp7.AppendLine("<v:stroke startarrow=" + base.s3O2Fgidygv(str) + "/>");
            }
            this.skXIu5Ovpp7.AppendLine("</v:shape>");
            this.skXIu5Ovpp7.AppendLine("</w:pict>");
            this.skXIu5Ovpp7.AppendLine("</w:r>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void rDQIyJwtIj3(Word2007Export  , List<IMwb4VdPQMPdd1XvOR1> QxF1ggWCfjcL6yy0Bus)
        {
            MemoryStream stream = new MemoryStream();
            if (QxF1ggWCfjcL6yy0Bus != null)
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:document xmlns:ve=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\" xmlns:w10=\"urn:schemas-microsoft-com:office:word\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" xmlns:wne=\"http://schemas.microsoft.com/office/word/2006/wordml\">");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:body>");
                int num = 0;
                foreach (IMwb4VdPQMPdd1XvOR1 vor in QxF1ggWCfjcL6yy0Bus)
                {
                    num++;
                    this.Nt2IycpT79H(vor, num == QxF1ggWCfjcL6yy0Bus.Count, stream);
                }
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:p />");
            }
            else
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:document xmlns:ve=\"http://schemas.openxmlformats.org/markup-compatibility/2006\" xmlns:o=\"urn:schemas-microsoft-com:office:office\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:m=\"http://schemas.openxmlformats.org/officeDocument/2006/math\" xmlns:v=\"urn:schemas-microsoft-com:vml\" xmlns:wp=\"http://schemas.openxmlformats.org/drawingml/2006/wordprocessingDrawing\" xmlns:w10=\"urn:schemas-microsoft-com:office:word\" xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" xmlns:wne=\"http://schemas.microsoft.com/office/word/2006/wordml\">");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:body>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:shapetype id=\"_x0000_t32\" coordsize=\"21600,21600\" o:spt=\"32\" o:oned=\"t\" path=\"m,l21600,21600e\" filled=\"f\">");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:path arrowok=\"t\" fillok=\"f\" o:connecttype=\"none\"/>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</v:shapetype>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:shapetype id=\"_x0000_t4\" coordsize=\"21600,21600\" o:spt=\"4\" path=\"m10800,l,10800,10800,21600,21600,10800xe\">");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:stroke joinstyle=\"miter\" />");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:path gradientshapeok=\"t\" o:connecttype=\"rect\" textboxrect=\"5400,5400,16200,16200\" />");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</v:shapetype>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:shapetype id=\"_x0000_t5\" coordsize=\"21600,21600\" o:spt=\"5\" adj=\"10800\" path=\"m@0,l,21600r21600,xe\">");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:stroke joinstyle=\"miter\" /> ");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:formulas>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:f eqn=\"val #0\" />");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:f eqn=\"prod #0 1 2\" />");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:f eqn=\"sum @1 10800 0\" />");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</v:formulas>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:path gradientshapeok=\"t\" o:connecttype=\"custom\" o:connectlocs=\"@0,0;@1,10800;0,21600;10800,21600;21600,21600;@2,10800\" textboxrect=\"0,10800,10800,18000;5400,10800,16200,18000;10800,10800,21600,18000;0,7200,7200,21600;7200,7200,14400,21600;14400,7200,21600,21600\" />");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:handles>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<v:h position=\"#0,topLeft\" xrange=\"0,21600\" />");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</v:handles>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</v:shapetype>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:p>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, this.skXIu5Ovpp7.ToString());
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</w:p>");
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:sectPr>");
            long num2 = ((long) (( .PageWidth * 567f) + 4f)) / ((long) 10);
            long num3 = ((long) (( .PageHeight * 567f) + 4f)) / ((long) 10);
            long num4 = ((long) (( .TopMargin * 567f) + 4f)) / ((long) 10);
            long num5 = ((long) (( .BottomMargin * 540f) + 4f)) / ((long) 10);
            long num6 = ((long) (( .LeftMargin * 567f) + 4f)) / ((long) 10);
            long num7 = ((long) (( .RightMargin * 567f) + 4f)) / ((long) 10);
            if (! .Landscape)
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:pgSz w:w=" + base.L5L2FVJTfs3(num2) + " w:h=" + base.L5L2FVJTfs3(num3) + "/>");
                string[] strArray2 = new string[] { "<w:pgMar w:top=", base.L5L2FVJTfs3(num4), " w:right=", base.L5L2FVJTfs3(num7), " w:bottom=", base.L5L2FVJTfs3(num5), " w:left=", base.L5L2FVJTfs3(num6), " w:header=" };
                strArray2[9] = base.L5L2FVJTfs3(0x2c4L);
                strArray2[10] = " w:footer=";
                strArray2[11] = base.L5L2FVJTfs3(0x2c4L);
                strArray2[12] = " w:gutter=";
                strArray2[13] = base.L5L2FVJTfs3(0L);
                strArray2[14] = "/>";
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, string.Concat(strArray2));
            }
            else
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:pgSz w:w=" + base.L5L2FVJTfs3(num2) + " w:h=" + base.L5L2FVJTfs3(num3) + "w:orient=" + base.s3O2Fgidygv("landscape") + "/>");
                string[] strArray4 = new string[] { "<w:pgMar w:top=", base.L5L2FVJTfs3(num4), " w:right=", base.L5L2FVJTfs3(num7), " w:bottom=", base.L5L2FVJTfs3(num5), " w:left=", base.L5L2FVJTfs3(num6), " w:header=" };
                strArray4[9] = base.L5L2FVJTfs3(0x2c4L);
                strArray4[10] = " w:footer=";
                strArray4[11] = base.L5L2FVJTfs3(0x2c4L);
                strArray4[12] = " w:gutter=";
                strArray4[13] = base.L5L2FVJTfs3(0L);
                strArray4[14] = "/>";
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, string.Concat(strArray4));
            }
            if ( .FirstPage.Border.Lines != BorderLines.None)
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:pgBorders w:offsetFrom=\"page\">");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:top w:val=\"single\" w:sz=\"4\" w:space=\"24\" w:color=\"auto\"/>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:left w:val=\"single\" w:sz=\"4\" w:space=\"24\" w:color=\"auto\"/>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:bottom w:val=\"single\" w:sz=\"4\" w:space=\"24\" w:color=\"auto\"/>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:right w:val=\"single\" w:sz=\"4\" w:space=\"24\" w:color=\"auto\"/>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</w:pgBorders>");
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:cols w:space=" + base.L5L2FVJTfs3(0x2c4L) + "/>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<w:docGrid w:linePitch=" + base.L5L2FVJTfs3(360L) + "/>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</w:sectPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</w:body>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</w:document>");
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J(this.FileName), stream);
            base.L4B2FAxiUB0( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rMsIuVlHnnB(float  )
        {
            this.skXIu5Ovpp7.AppendLine("<w:pPr><w:ind w:firstLine=" + base.aEp2FoK04NW( ) + "/></w:pPr>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UExIugfgACy(ReportComponentBase  , string  )
        {
            string str = "";
            if (  is TextObject)
            {
                switch ((  as TextObject).VertAlign)
                {
                    case VertAlign.Top:
                        str = "top";
                        break;

                    case VertAlign.Center:
                        str = "middle";
                        break;

                    case VertAlign.Bottom:
                        str = "bottom";
                        break;

                    default:
                        break;
                }
            }
            string str2 = "";
            string str3 = "";
            string str4 = "";
            if ( .Fill is SolidFill)
            {
                SolidFill fill =  .Fill as SolidFill;
                if (fill.Color.A != 0)
                {
                    str2 = "fillcolor=" + this.nSXIy0Aitar(fill.Color) + " ";
                }
                else if (  == null)
                {
                    str4 = "filled=\"f\" ";
                }
            }
            else
            {
                int num4;
                if (  != null)
                {
                    throw new Exception("Fix me: fill conflict.");
                }
                this.pDGIuX8Ivgw = num4 = this.pDGIuX8Ivgw + 1;
                int num = 10 + num4;
                string str5 = "png";
                FEPJvJW8qZijS0guMCT umct = new FEPJvJW8qZijS0guMCT("word/media/FillMap" + this.pDGIuX8Ivgw.ToString() + "." + str5);
                umct.TRrIyaVgTnu( , this.SJkIu8TRZXr, true);
                base.PGW2Flfh8Wk(num, umct);
                string[] strArray = new string[] { "<v:fill r:id=", base.s3O2Fgidygv("rId" + num.ToString()), " o:title=", base.L5L2FVJTfs3((long) this.pDGIuX8Ivgw), " recolor=\"f\" type=\"frame\" />" };
                  = string.Concat(strArray);
            }
            if ( .Border.Lines == BorderLines.All)
            {
                str3 = " strokecolor=" + this.nSXIy0Aitar( .Border.Color) + " strokeweight=" + base.s3O2Fgidygv( .Border.Width.ToString());
            }
            this.skXIu5Ovpp7.AppendLine("<w:r>");
            this.skXIu5Ovpp7.AppendLine("<w:rPr><w:noProof /></w:rPr>");
            this.skXIu5Ovpp7.AppendLine("<w:pict>");
            object[] objArray = new object[] { "<v:rect id=", base.s3O2Fgidygv( .Name), " style=\"position:absolute;margin-left:",  .AbsLeft, ";margin-top:",  .AbsTop, ";width:",  .Width, ";height:" };
            objArray[9] =  .Height;
            objArray[10] = ";v-text-anchor:";
            objArray[11] = str;
            objArray[12] = "\" ";
            objArray[13] = str4;
            objArray[14] = "stroked=";
            objArray[15] = this.s3O2Fgidygv(( .Border.Lines == BorderLines.All) ? "t" : "f");
            objArray[0x10] = str2;
            objArray[0x11] = str3;
            objArray[0x12] = ">";
            this.skXIu5Ovpp7.AppendLine(string.Concat(objArray));
            if (  != null)
            {
                this.skXIu5Ovpp7.AppendLine( );
            }
            if ( .Border.Shadow)
            {
                this.skXIu5Ovpp7.AppendLine("<v:shadow on=\"t\" opacity=\".5\" offset=\"6pt,6pt\" />");
            }
            if (  is TextObject)
            {
                this.skXIu5Ovpp7.AppendLine("<v:textbox inset=\"0,0,0,0\">");
                this.skXIu5Ovpp7.AppendLine("<w:txbxContent>");
                float num2 = 96f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X());
                TextObject obj2 =   as TextObject;
                using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
                {
                    using (Font font = new Font(obj2.Font.Name, obj2.Font.Size * num2, obj2.Font.Style))
                    {
                        using (GraphicCache cache = new GraphicCache())
                        {
                            RectangleF ef = new RectangleF(obj2.AbsLeft + obj2.Padding.Left, obj2.AbsTop + obj2.Padding.Top, obj2.Width - obj2.Padding.Horizontal, obj2.Height - obj2.Padding.Vertical);
                            WVkqXOJp4YCsooDZ2vT vt = new WVkqXOJp4YCsooDZ2vT(obj2.Text, graphics, font, cache.GetBrush(obj2.TextColor), null, ef, obj2.AaB2ZuNyGyK(cache, 0), obj2.HorzAlign, obj2.VertAlign, obj2.LineHeight, obj2.Angle, obj2.FontWidthRatio, obj2.ForceJustify, obj2.Wysiwyg, obj2.HtmlTags, true);
                            int height = font.Height;
                            float firstTabOffset = obj2.FirstTabOffset;
                            firstTabOffset = (firstTabOffset != 0f) ? (firstTabOffset * 16f) : 720f;
                            foreach (WVkqXOJp4YCsooDZ2vT.dtkchDJUM11tCf3B7rl cfbrl in vt.t1UIOWMdg0m())
                            {
                                this.CRVIuZMflJ0(obj2);
                                if (!vt.HtmlTags)
                                {
                                    if ((cfbrl.CGoIvUVYxv1()[0].Text != "") && (cfbrl.CGoIvUVYxv1()[0].Text[0] == '\t'))
                                    {
                                        this.rMsIuVlHnnB(firstTabOffset);
                                    }
                                    string str7 = "";
                                    foreach (WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE xxfae2 in cfbrl.CGoIvUVYxv1())
                                    {
                                        str7 = str7 + " " + xxfae2.Text;
                                    }
                                    this.QfpIu2ucXbn(font, obj2.TextColor, str7, false, (  as TextObject).RightToLeft, (WVkqXOJp4YCsooDZ2vT.EFukLSJNFTcFVNXFmIs) 0);
                                }
                                else
                                {
                                    if ((cfbrl.CGoIvUVYxv1()[0].Text != "") && (cfbrl.CGoIvUVYxv1()[0].Text[0] == '\t'))
                                    {
                                        this.rMsIuVlHnnB(firstTabOffset);
                                    }
                                    foreach (WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE xxfae in cfbrl.CGoIvUVYxv1())
                                    {
                                        foreach (WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd njd in xxfae.Fo8IvPBmYi0())
                                        {
                                            foreach (WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4 fwu in njd.KcPINNNQDNd())
                                            {
                                                using (Font font2 = fwu.HQmINFYrFeM())
                                                {
                                                    this.QfpIu2ucXbn(font2, fwu.Style.Color, fwu.Text, true, (  as TextObject).RightToLeft, fwu.Style.uNTINGLwKy9());
                                                }
                                            }
                                        }
                                    }
                                }
                                this.pwAIuIiFYZk();
                            }
                        }
                    }
                }
            }
            else
            {
                goto TR_000A;
            }
            this.skXIu5Ovpp7.AppendLine("</w:txbxContent>");
            this.skXIu5Ovpp7.AppendLine("</v:textbox>");
        TR_000A:
            this.skXIu5Ovpp7.AppendLine("</v:rect>");
            this.skXIu5Ovpp7.AppendLine("</w:pict>");
            this.skXIu5Ovpp7.AppendLine("</w:r>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zy0IuYcWVXS(BandBase  )
        {
            if ( .edP2orWUhn6() ||  .u9D2oJZvhsp())
            {
                using (TextObject obj2 = new TextObject())
                {
                    obj2.Left =  .AbsLeft;
                    obj2.Top =  .AbsTop;
                    obj2.Width =  .Width;
                    obj2.Height =  .Height;
                    obj2.Fill =  .Fill;
                    obj2.Border =  .Border;
                    obj2.Text = "";
                    this.UExIugfgACy(obj2, null);
                }
            }
        }

        public override string FileName =>
            "word/document.xml";
    }
}

