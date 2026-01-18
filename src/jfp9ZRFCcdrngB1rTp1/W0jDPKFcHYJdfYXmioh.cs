namespace jfp9ZRFCcdrngB1rTp1
{
    using FastReport;
    using FastReport.Export.OoXML;
    using FastReport.Format;
    using kEUBsQGmxeV7HQxOXVZ;
    using LZiA8HA591HYXOLRBMy;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using UDVCqqf7l4GPQkmaFZk;
    using VINaT4FhCGjWWalm5f9;

    internal class W0jDPKFcHYJdfYXmioh : GZQpuwAmKu9xibXG3C2
    {
        private List<C418fcGle5B61VhHYFl> TI4IMA3oQVK = new List<C418fcGle5B61VhHYFl>();
        private int zULIMlNc4fE = 0xa4;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aAGIXB1TvUF(Stream  )
        {
            StringBuilder builder = new StringBuilder();
            int num = 0;
            for (int i = 0; i < this.TI4IMA3oQVK.Count; i++)
            {
                C418fcGle5B61VhHYFl fl = this.TI4IMA3oQVK[i];
                FormatBase format = fl.Format;
                if ((format is CurrencyFormat) || (format is NumberFormat))
                {
                    num++;
                    object[] args = new object[] { this.zULIMlNc4fE + num, w263TxfTVOCeGs55XTA.TdXIE4JytlO(format) };
                    builder.AppendFormat(CultureInfo.InvariantCulture, "<numFmt numFmtId=\"{0}\" formatCode=\"{1}\" />", args);
                }
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<numFmts count=\"" + num + "\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , builder.ToString());
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</numFmts>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string d5EIXdt8FEH(LineStyle  , float  )
        {
            if (  < 2f)
            {
                switch ( )
                {
                    case LineStyle.Solid:
                        return "\"thin\"";

                    case LineStyle.Dash:
                        return "\"dashed\"";

                    case LineStyle.Dot:
                        return "\"dotted\"";

                    case LineStyle.DashDot:
                        return "\"dashDot\"";

                    case LineStyle.DashDotDot:
                        return "\"dashDotDot\"";

                    case LineStyle.Double:
                        return "\"double\"";

                    default:
                        break;
                }
            }
            else if (  < 3.5)
            {
                switch ( )
                {
                    case LineStyle.Solid:
                        return "\"medium\"";

                    case LineStyle.Dash:
                        return "\"mediumDashed\"";

                    case LineStyle.Dot:
                        return "\"mediumDashed\"";

                    case LineStyle.DashDot:
                        return "\"mediumDashDot\"";

                    case LineStyle.DashDotDot:
                        return "\"mediumDashDotDot\"";

                    case LineStyle.Double:
                        return "\"double\"";

                    default:
                        break;
                }
            }
            else
            {
                switch ( )
                {
                    case LineStyle.Solid:
                        return "\"thick\"";

                    case LineStyle.Dash:
                        return "\"mediumDashed\"";

                    case LineStyle.Dot:
                        return "\"mediumDashed\"";

                    case LineStyle.DashDot:
                        return "\"slantDashDot\"";

                    case LineStyle.DashDotDot:
                        return "\"mediumDashDotDot\"";

                    case LineStyle.Double:
                        return "\"double\"";

                    default:
                        break;
                }
            }
            return "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private VertAlign giZIXJPXK8u(HorzAlign  )
        {
            switch ( )
            {
                case HorzAlign.Left:
                    return VertAlign.Bottom;

                case HorzAlign.Right:
                    return VertAlign.Top;
            }
            return VertAlign.Center;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gTFIXr9Guu0(Stream  )
        {
            StringBuilder builder = new StringBuilder(0x1000);
            builder.Append("<fills count=\"").Append((this.TI4IMA3oQVK.Count + 2).ToString()).AppendLine("\">");
            builder.AppendLine("<fill><patternFill patternType=\"none\"/></fill>");
            builder.AppendLine("<fill><patternFill patternType=\"gray125\"/></fill>");
            for (int i = 0; i < this.TI4IMA3oQVK.Count; i++)
            {
                C418fcGle5B61VhHYFl fl = this.TI4IMA3oQVK[i];
                builder.AppendLine("<fill>");
                if (fl.Fill is LinearGradientFill)
                {
                    LinearGradientFill fill = fl.Fill as LinearGradientFill;
                    builder.Append("<gradientFill degree=\"").Append(fill.Angle.ToString()).AppendLine("\">");
                    builder.AppendLine("<stop position=\"0\">");
                    builder.Append("<color rgb=").Append(this.vy0IXxwIEFs(fill.StartColor)).AppendLine(" /> ");
                    builder.AppendLine("</stop>");
                    builder.AppendLine("<stop position=\"1\">");
                    builder.Append("<color rgb=").Append(this.vy0IXxwIEFs(fill.EndColor)).AppendLine(" /> ");
                    builder.AppendLine("</stop>");
                    builder.AppendLine("</gradientFill>");
                }
                else if (!(fl.Fill is HatchFill))
                {
                    builder.AppendLine("<patternFill patternType=\"solid\">");
                    builder.Append("<fgColor rgb=").Append(this.vy0IXxwIEFs(fl.FillColor)).AppendLine("/>");
                    builder.AppendLine("</patternFill>");
                }
                else
                {
                    bool flag = false;
                    string str = "none";
                    HatchFill fill = fl.Fill as HatchFill;
                    switch (fill.Style)
                    {
                        case HatchStyle.ForwardDiagonal:
                            flag = true;
                            str = "darkDown";
                            break;

                        case HatchStyle.BackwardDiagonal:
                            str = "lightUp";
                            break;

                        case HatchStyle.Cross:
                        case HatchStyle.SmallGrid:
                            str = "lightGrid";
                            break;

                        case HatchStyle.Percent05:
                            str = "gray0625";
                            break;

                        case HatchStyle.DarkDownwardDiagonal:
                            str = "darkDown";
                            break;

                        case HatchStyle.DarkUpwardDiagonal:
                            str = "lightUp";
                            flag = true;
                            break;

                        case HatchStyle.LightVertical:
                            str = "lightVertical";
                            break;

                        case HatchStyle.LightHorizontal:
                            str = "lightHorizontal";
                            break;

                        case HatchStyle.DarkVertical:
                            str = "darkVertical";
                            break;

                        case HatchStyle.DarkHorizontal:
                            str = "darkHorizontal";
                            break;

                        case HatchStyle.Trellis:
                            str = "darkTrellis";
                            break;

                        default:
                            break;
                    }
                    builder.Append("<patternFill patternType=").Append(base.s3O2Fgidygv(str)).AppendLine(" >");
                    if (!flag)
                    {
                        builder.Append("<fgColor rgb=").Append(this.vy0IXxwIEFs(fill.ForeColor)).AppendLine("/>");
                        builder.Append("<bgColor rgb=").Append(this.vy0IXxwIEFs(fill.BackColor)).Append("/>");
                    }
                    else
                    {
                        builder.Append("<fgColor rgb=").Append(this.vy0IXxwIEFs(fill.BackColor)).AppendLine("/>");
                        builder.Append("<bgColor rgb=").Append(this.vy0IXxwIEFs(fill.ForeColor)).AppendLine("/>");
                    }
                    builder.AppendLine("</patternFill>");
                }
                builder.AppendLine("</fill>");
            }
            builder.AppendLine("</fills>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , builder.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string H8gIXQj76ST(VertAlign  )
        {
            switch ( )
            {
                case VertAlign.Top:
                    return "top";

                case VertAlign.Center:
                    return "center";

                case VertAlign.Bottom:
                    return "bottom";
            }
            return "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hPjIMoafFPA(Stream  )
        {
            StringBuilder builder = new StringBuilder(0x1000);
            builder.Append("<cellXfs count=\"").Append(this.TI4IMA3oQVK.Count.ToString()).AppendLine("\">");
            for (int i = 0; i < this.TI4IMA3oQVK.Count; i++)
            {
                C418fcGle5B61VhHYFl fl = this.TI4IMA3oQVK[i];
                builder.Append("<xf numFmtId=\"").Append(this.lRiIXyLm0ob(fl)).AppendLine("\"");
                builder.Append("fontId=\"").Append(i.ToString()).AppendLine("\" ");
                int num3 = i + 2;
                builder.Append("fillId=\"").Append(num3.ToString()).Append("\" ");
                builder.Append("borderId=\"").Append(i.ToString()).AppendLine("\" ");
                builder.AppendLine("xfId=\"0\" ");
                builder.AppendLine("applyAlignment=\"1\">");
                this.i7ZIMVJfa12(builder, fl);
                builder.AppendLine("</xf>");
            }
            builder.AppendLine("</cellXfs>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , builder.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i7ZIMVJfa12(StringBuilder  , C418fcGle5B61VhHYFl  )
        {
            HorzAlign center =  .PQBg2HKPXQ5();
            VertAlign center =  .sGPg2mRUEF0();
            if ( .Angle != 0)
            {
                if ( .Angle == 90)
                {
                    center = this.YfbIMZJV7Hr( .PQBg2HKPXQ5());
                    center = this.MZqIM2N0sus( .sGPg2mRUEF0());
                }
                else if ( .Angle == 180)
                {
                    center = this.NYfIMIhwv2L( .sGPg2mRUEF0());
                    center = this.RYYIMg8UY2H( .PQBg2HKPXQ5());
                }
                else if ( .Angle == 270)
                {
                    center = this.giZIXJPXK8u( .PQBg2HKPXQ5());
                    center = this.VdWIXz39ZcS( .sGPg2mRUEF0());
                }
                else if ( .Angle < 90)
                {
                    center = HorzAlign.Center;
                    center = VertAlign.Center;
                }
                else if ( .Angle > 270)
                {
                    center = HorzAlign.Center;
                    center = VertAlign.Center;
                }
            }
             .Append("<alignment horizontal=\"").Append(this.ofkIXfwYcw2(center)).Append("\" vertical=\"").Append(this.H8gIXQj76ST(center)).Append("\" textRotation=\"").Append(this.JiQIX6jb56K( .Angle)).AppendLine("\" wrapText=\"1\" />");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string JiQIX6jb56K(int  )
        {
              = ((  == 0) || (  > 90)) ? ((  < 270) ? 0 : (360 -  )) : (90 +  );
            return  .ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LlsIXcdD9wy(Stream  )
        {
            StringBuilder builder = new StringBuilder(0x100);
            builder.Append("<borders count=\"").Append(this.TI4IMA3oQVK.Count.ToString()).AppendLine("\">");
            for (int i = 0; i < this.TI4IMA3oQVK.Count; i++)
            {
                Border border = this.TI4IMA3oQVK[i].Border;
                builder.AppendLine("<border>");
                if ((border.Lines & BorderLines.Left) == BorderLines.None)
                {
                    builder.AppendLine("<left />");
                }
                else
                {
                    builder.AppendLine("<left style=" + this.d5EIXdt8FEH(border.LeftLine.Style, border.LeftLine.Width) + "><color rgb=" + this.vy0IXxwIEFs(border.LeftLine.Color) + " /></left>");
                }
                if ((border.Lines & BorderLines.Right) == BorderLines.None)
                {
                    builder.AppendLine("<right />");
                }
                else
                {
                    builder.AppendLine("<right style=" + this.d5EIXdt8FEH(border.RightLine.Style, border.RightLine.Width) + "><color rgb=" + this.vy0IXxwIEFs(border.RightLine.Color) + " /></right>");
                }
                if ((border.Lines & BorderLines.Top) == BorderLines.None)
                {
                    builder.AppendLine("<top />");
                }
                else
                {
                    builder.AppendLine("<top style=" + this.d5EIXdt8FEH(border.TopLine.Style, border.TopLine.Width) + "><color rgb=" + this.vy0IXxwIEFs(border.TopLine.Color) + " /></top>");
                }
                if ((border.Lines & BorderLines.Bottom) == BorderLines.None)
                {
                    builder.AppendLine("<bottom />");
                }
                else
                {
                    builder.AppendLine("<bottom style=" + this.d5EIXdt8FEH(border.BottomLine.Style, border.BottomLine.Width) + "><color rgb=" + this.vy0IXxwIEFs(border.BottomLine.Color) + " /></bottom>");
                }
                builder.AppendLine("<diagonal />");
                builder.AppendLine("</border>");
            }
            builder.AppendLine("</borders>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , builder.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int lRiIXyLm0ob(C418fcGle5B61VhHYFl  )
        {
            int num = 0;
            for (int i = 0; i < this.TI4IMA3oQVK.Count; i++)
            {
                C418fcGle5B61VhHYFl fl = this.TI4IMA3oQVK[i];
                FormatBase format = fl.Format;
                if ((format is CurrencyFormat) || (format is NumberFormat))
                {
                    num++;
                    if (  == this.TI4IMA3oQVK[i])
                    {
                        return (this.zULIMlNc4fE + num);
                    }
                }
            }
            return 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private HorzAlign MZqIM2N0sus(VertAlign  )
        {
            switch ( )
            {
                case VertAlign.Top:
                    return HorzAlign.Right;

                case VertAlign.Bottom:
                    return HorzAlign.Left;
            }
            return HorzAlign.Center;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private VertAlign NYfIMIhwv2L(VertAlign  )
        {
            switch ( )
            {
                case VertAlign.Top:
                    return VertAlign.Bottom;

                case VertAlign.Bottom:
                    return VertAlign.Top;
            }
            return VertAlign.Center;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string ofkIXfwYcw2(HorzAlign  )
        {
            switch ( )
            {
                case HorzAlign.Left:
                    return "left";

                case HorzAlign.Center:
                    return "center";

                case HorzAlign.Right:
                    return "right";

                case HorzAlign.Justify:
                    return "justify";
            }
            return "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rEMIXuixrck(Stream  )
        {
            StringBuilder builder = new StringBuilder(0x1000);
            builder.Append("<fonts count=\"").Append(this.TI4IMA3oQVK.Count.ToString()).AppendLine("\">");
            for (int i = 0; i < this.TI4IMA3oQVK.Count; i++)
            {
                C418fcGle5B61VhHYFl fl = this.TI4IMA3oQVK[i];
                Font font = fl.Font;
                builder.Append("<font>");
                if (font.Bold)
                {
                    builder.Append("<b/>");
                }
                if (font.Italic)
                {
                    builder.Append("<i/>");
                }
                if (font.Underline)
                {
                    builder.Append("<u/>");
                }
                builder.Append("<sz val=\"").Append(font.Size.ToString(CultureInfo.InvariantCulture.NumberFormat)).AppendLine("\" />");
                Color textColor = fl.TextColor;
                if ((textColor.A == 0) && ((textColor.R == 0xff) && ((textColor.G == 0xff) && (textColor.B == 0xff))))
                {
                    textColor = Color.Black;
                }
                builder.Append("<color rgb=").Append(this.vy0IXxwIEFs(textColor)).AppendLine(" />");
                builder.Append("<name val=\"").Append(font.Name).AppendLine("\" />");
                builder.AppendLine("</font>");
            }
            builder.AppendLine("</fonts>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , builder.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rSZIMpy0LA3(Excel2007Export  )
        {
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">");
            this.aAGIXB1TvUF(stream);
            this.rEMIXuixrck(stream);
            this.gTFIXr9Guu0(stream);
            this.LlsIXcdD9wy(stream);
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<cellStyleXfs count=\"1\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</cellStyleXfs>");
            this.hPjIMoafFPA(stream);
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<cellStyles count=\"1\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</cellStyles>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<dxfs count=\"0\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<tableStyles count=\"0\" defaultTableStyle=\"TableStyleMedium9\" defaultPivotStyle=\"PivotStyleLight16\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</styleSheet>");
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream("xl/" + this.FileName, stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private HorzAlign RYYIMg8UY2H(HorzAlign  )
        {
            switch ( )
            {
                case HorzAlign.Left:
                    return HorzAlign.Right;

                case HorzAlign.Right:
                    return HorzAlign.Left;
            }
            return HorzAlign.Center;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private HorzAlign VdWIXz39ZcS(VertAlign  )
        {
            switch ( )
            {
                case VertAlign.Top:
                    return HorzAlign.Left;

                case VertAlign.Bottom:
                    return HorzAlign.Right;
            }
            return HorzAlign.Center;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int vFDIMYrGko7(eS3evHFYy7ZJat2cWVd  )
        {
            C418fcGle5B61VhHYFl item = new C418fcGle5B61VhHYFl {
                Border = { 
                    Color = Color.Red,
                    Lines = BorderLines.All
                }
            };
            this.TI4IMA3oQVK.Add(item);
            this.TI4IMA3oQVK.AddRange( .Matrix.Styles);
            return this.TI4IMA3oQVK.Count;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string vy0IXxwIEFs(Color  )
        {
            string[] strArray = new string[] { "\"", w263TxfTVOCeGs55XTA.OjjIEOU5Qip( .A), w263TxfTVOCeGs55XTA.OjjIEOU5Qip( .R), w263TxfTVOCeGs55XTA.OjjIEOU5Qip( .G), w263TxfTVOCeGs55XTA.OjjIEOU5Qip( .B), "\"" };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private VertAlign YfbIMZJV7Hr(HorzAlign  )
        {
            switch ( )
            {
                case HorzAlign.Left:
                    return VertAlign.Top;

                case HorzAlign.Right:
                    return VertAlign.Bottom;
            }
            return VertAlign.Center;
        }

        public override string FileName =>
            "styles.xml";
    }
}

