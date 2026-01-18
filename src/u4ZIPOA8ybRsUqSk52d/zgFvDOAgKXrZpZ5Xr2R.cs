namespace u4ZIPOA8ybRsUqSk52d
{
    using FastReport;
    using FastReport.Barcode;
    using FastReport.Export.OoXML;
    using FastReport.MSChart;
    using FastReport.Table;
    using FastReport.Utils;
    using kVrw81JMLqt8pm2Fxkd;
    using LZiA8HA591HYXOLRBMy;
    using NGWkDy0tBbARahnHGws;
    using OPY2nPJf5U9Ht5vxIXu;
    using sqiT89ASyCtmftgabPF;
    using System;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;
    using UDVCqqf7l4GPQkmaFZk;

    internal class zgFvDOAgKXrZpZ5Xr2R : GZQpuwAmKu9xibXG3C2
    {
        private NumberFormatInfo kmM2Fhoh2CC = CultureInfo.InvariantCulture.NumberFormat;
        private int LML2FFKxtBh;
        private int DKe2FDS0XyB;
        private XPSExport YZO2Fq1PaRR;
        private float af12FKiuIva;
        private float BSW2FaZtYZb;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal zgFvDOAgKXrZpZ5Xr2R(int  )
        {
            this.LML2FFKxtBh =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aQA2Fe7DeSd(Stream  , TableBase  )
        {
            TableBase base2 = new TableBase();
            base2.Assign( );
            base2.Left =  .AbsLeft;
            base2.Top =  .AbsTop;
            float num = 0f;
            float num2 = 0f;
            int num3 = 0;
            while (num3 <  .Columns.Count)
            {
                num2 = 0f;
                int num4 = 0;
                while (true)
                {
                    if (num4 >=  .RowCount)
                    {
                        num +=  .Columns[num3].Width;
                        num3++;
                        break;
                    }
                    if (! .N9128DmGeAF( [num3, num4]))
                    {
                        TableCell cell =  [num3, num4];
                        cell.Left = num;
                        cell.Top = num2;
                        this.ihp2FWB8auB( , cell);
                    }
                    num2 +=  .Rows[num4].Height;
                    num4++;
                }
            }
            base2.Width = num;
            base2.Height = num2;
            this.e6a2FRg9srF( , base2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AQj2F9Hpv1e(Stream  , ShapeObject  )
        {
            float num = this.af12FKiuIva + ( .AbsLeft + ( .Border.Width / 2f));
            float num2 = this.BSW2FaZtYZb + ( .AbsTop + ( .Border.Width / 2f));
            float num3 = ( .Width -  .Border.Width) - 1f;
            float num4 = ( .Height -  .Border.Width) - 1f;
            float num5 = num + num3;
            float num6 = num2 + num4;
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<Path Data=\"");
            switch ( .Shape)
            {
                case ShapeKind.Rectangle:
                {
                    string[] strArray3 = new string[] { "M ", num.ToString(this.kmM2Fhoh2CC), ",", num2.ToString(this.kmM2Fhoh2CC), " L ", num5.ToString(this.kmM2Fhoh2CC), ",", num2.ToString(this.kmM2Fhoh2CC), " " };
                    strArray3[9] = num5.ToString(this.kmM2Fhoh2CC);
                    strArray3[10] = ",";
                    strArray3[11] = num6.ToString(this.kmM2Fhoh2CC);
                    strArray3[12] = " ";
                    strArray3[13] = num.ToString(this.kmM2Fhoh2CC);
                    strArray3[14] = ",";
                    strArray3[15] = num6.ToString(this.kmM2Fhoh2CC);
                    strArray3[0x10] = " ";
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray3));
                    break;
                }
                case ShapeKind.RoundRectangle:
                {
                    float num7 = Math.Min(num3, num4);
                    num7 = ( .Curve != 0f) ? Math.Min(num7,  .Curve * 10f) : (num7 / 4f);
                    string[] strArray4 = new string[] { "M ", (num + num7).ToString(this.kmM2Fhoh2CC), ",", num2.ToString(this.kmM2Fhoh2CC), " L ", (num5 - num7).ToString(this.kmM2Fhoh2CC), ",", num2.ToString(this.kmM2Fhoh2CC), " A " };
                    strArray4[9] = num7.ToString(this.kmM2Fhoh2CC);
                    strArray4[10] = ",";
                    strArray4[11] = num7.ToString(this.kmM2Fhoh2CC);
                    strArray4[12] = " 0 0 1 ";
                    strArray4[13] = num5.ToString(this.kmM2Fhoh2CC);
                    strArray4[14] = ",";
                    strArray4[15] = (num2 + num7).ToString(this.kmM2Fhoh2CC);
                    strArray4[0x10] = " L ";
                    strArray4[0x11] = num5.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x12] = ",";
                    strArray4[0x13] = (num6 - num7).ToString(this.kmM2Fhoh2CC);
                    strArray4[20] = " A ";
                    strArray4[0x15] = num7.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x16] = ",";
                    strArray4[0x17] = num7.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x18] = " 0 0 1 ";
                    strArray4[0x19] = (num5 - num7).ToString(this.kmM2Fhoh2CC);
                    strArray4[0x1a] = ",";
                    strArray4[0x1b] = num6.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x1c] = " L ";
                    strArray4[0x1d] = (num + num7).ToString(this.kmM2Fhoh2CC);
                    strArray4[30] = ",";
                    strArray4[0x1f] = num6.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x20] = " A ";
                    strArray4[0x21] = num7.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x22] = ",";
                    strArray4[0x23] = num7.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x24] = " 0 0 1 ";
                    strArray4[0x25] = num.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x26] = ",";
                    strArray4[0x27] = (num6 - num7).ToString(this.kmM2Fhoh2CC);
                    strArray4[40] = " L ";
                    strArray4[0x29] = num.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x2a] = ",";
                    strArray4[0x2b] = (num2 + num7).ToString(this.kmM2Fhoh2CC);
                    strArray4[0x2c] = " A ";
                    strArray4[0x2d] = num7.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x2e] = ",";
                    strArray4[0x2f] = num7.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x30] = " 0 0 1 ";
                    strArray4[0x31] = (num + num7).ToString(this.kmM2Fhoh2CC);
                    strArray4[50] = ",";
                    strArray4[0x33] = num2.ToString(this.kmM2Fhoh2CC);
                    strArray4[0x34] = " ";
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray4));
                    break;
                }
                case ShapeKind.Ellipse:
                {
                    num5 = num + (num3 / 2f);
                    num3 /= 2f;
                    num4 /= 2f;
                    string[] strArray2 = new string[] { "M ", num5.ToString(this.kmM2Fhoh2CC), ",", num2.ToString(this.kmM2Fhoh2CC), " A ", num3.ToString(this.kmM2Fhoh2CC), ",", num4.ToString(this.kmM2Fhoh2CC), " 0 1 0 " };
                    strArray2[9] = (num5 + 0.1).ToString(this.kmM2Fhoh2CC);
                    strArray2[10] = ",";
                    strArray2[11] = num2.ToString(this.kmM2Fhoh2CC);
                    strArray2[12] = " ";
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray2));
                    break;
                }
                case ShapeKind.Triangle:
                {
                    string[] strArray5 = new string[] { "M ", num5.ToString(this.kmM2Fhoh2CC), ",", num6.ToString(this.kmM2Fhoh2CC), " L ", num.ToString(this.kmM2Fhoh2CC), ",", num6.ToString(this.kmM2Fhoh2CC), " " };
                    strArray5[9] = (num + (num3 / 2f)).ToString(this.kmM2Fhoh2CC);
                    strArray5[10] = ",";
                    strArray5[11] = num2.ToString(this.kmM2Fhoh2CC);
                    strArray5[12] = " ";
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray5));
                    break;
                }
                case ShapeKind.Diamond:
                {
                    string[] strArray = new string[] { "M ", (num + (num3 / 2f)).ToString(this.kmM2Fhoh2CC), ",", num2.ToString(this.kmM2Fhoh2CC), " L ", num5.ToString(this.kmM2Fhoh2CC), ",", (num2 + (num4 / 2f)).ToString(this.kmM2Fhoh2CC), " " };
                    strArray[9] = (num + (num3 / 2f)).ToString(this.kmM2Fhoh2CC);
                    strArray[10] = ",";
                    strArray[11] = num6.ToString(this.kmM2Fhoh2CC);
                    strArray[12] = " ";
                    strArray[13] = num.ToString(this.kmM2Fhoh2CC);
                    strArray[14] = ",";
                    strArray[15] = (num2 + (num4 / 2f)).ToString(this.kmM2Fhoh2CC);
                    strArray[0x10] = " ";
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray));
                    break;
                }
                default:
                    throw new Exception("Unsupported shape kind");
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "z\" Stroke=" + this.WAG2FOakExL( .Border.Color) + " StrokeThickness=" + base.aEp2FoK04NW( .Border.Width) + " >");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</Path>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BU82FGd5S6a(Stream  , LineObject  )
        {
            float num = this.af12FKiuIva +  .AbsLeft;
            float num2 = this.af12FKiuIva +  .AbsRight;
            float num3 = this.BSW2FaZtYZb +  .AbsTop;
            float num4 = this.BSW2FaZtYZb +  .AbsBottom;
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<Path Data=\"");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "M " + num.ToString(this.kmM2Fhoh2CC) + "," + num3.ToString(this.kmM2Fhoh2CC) + " L " + num2.ToString(this.kmM2Fhoh2CC) + "," + num4.ToString(this.kmM2Fhoh2CC));
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "\" Stroke=" + this.WAG2FOakExL( .Border.Color) + " StrokeThickness=" + base.aEp2FoK04NW( .Border.Width) + " >");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</Path>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string C9f2FtEAgdk(LineStyle  )
        {
            string str = "StrokeDashArray=";
            switch ( )
            {
                case LineStyle.Solid:
                    return "";

                case LineStyle.Dash:
                    str = str + base.s3O2Fgidygv("2.75 1.0");
                    break;

                case LineStyle.Dot:
                    str = str + base.s3O2Fgidygv("1.0 1.0");
                    break;

                case LineStyle.DashDot:
                    str = str + base.s3O2Fgidygv("2.75 1.0 1.0 1.0");
                    break;

                case LineStyle.DashDotDot:
                    str = str + base.s3O2Fgidygv("2.75 1.0 1.0 1.0 1.0 1.0");
                    break;

                default:
                    break;
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CRs2Fs03AAD(Stream  , ReportComponentBase  )
        {
            float num = this.af12FKiuIva +  .AbsLeft;
            float num2 = this.af12FKiuIva +  .AbsRight;
            float num3 = this.BSW2FaZtYZb +  .AbsTop;
            float num4 = this.BSW2FaZtYZb +  .AbsBottom;
            if ( .Fill is SolidFill)
            {
                if ( .FillColor.A != 0)
                {
                    string[] strArray = new string[] { "<Path Data=\"F1 M ", num.ToString(this.kmM2Fhoh2CC), ",", num3.ToString(this.kmM2Fhoh2CC), " H ", num2.ToString(this.kmM2Fhoh2CC), " V ", num4.ToString(this.kmM2Fhoh2CC), " H " };
                    strArray[9] = num.ToString(this.kmM2Fhoh2CC);
                    strArray[10] = " z\" Fill=";
                    strArray[11] = this.WAG2FOakExL( .FillColor);
                    strArray[12] = " />";
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray));
                }
            }
            else if ( .Fill is GlassFill)
            {
                GlassFill fill =  .Fill as GlassFill;
                string[] strArray2 = new string[] { "<Path Data=\"F1 M ", num.ToString(this.kmM2Fhoh2CC), ",", num3.ToString(this.kmM2Fhoh2CC), " H ", num2.ToString(this.kmM2Fhoh2CC), " V ", (num4 - ( .Height / 2f)).ToString(this.kmM2Fhoh2CC), " H " };
                strArray2[9] = num.ToString(this.kmM2Fhoh2CC);
                strArray2[10] = " z\" Opacity=";
                strArray2[11] = base.s3O2Fgidygv((1f - fill.Blend).ToString(this.kmM2Fhoh2CC));
                strArray2[12] = " Fill=";
                strArray2[13] = this.WAG2FOakExL(fill.Color);
                strArray2[14] = " />";
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray2));
                string[] strArray3 = new string[] { "<Path Data=\"F1 M ", num.ToString(this.kmM2Fhoh2CC), ",", (num3 + ( .Height / 2f)).ToString(this.kmM2Fhoh2CC), " H ", num2.ToString(this.kmM2Fhoh2CC), " V ", num4.ToString(this.kmM2Fhoh2CC), " H " };
                strArray3[9] = num.ToString(this.kmM2Fhoh2CC);
                strArray3[10] = " z\" Fill=";
                strArray3[11] = this.WAG2FOakExL(fill.Color);
                strArray3[12] = " />";
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray3));
            }
            else if ( .Fill is LinearGradientFill)
            {
                LinearGradientFill fill =  .Fill as LinearGradientFill;
                float num5 = 0f;
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<Path>");
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<Path.Fill><LinearGradientBrush MappingMode=\"Absolute\" StartPoint=" + base.s3O2Fgidygv(num5.ToString(this.kmM2Fhoh2CC) + "," + num3.ToString(this.kmM2Fhoh2CC)) + " EndPoint=" + base.s3O2Fgidygv(num5.ToString(this.kmM2Fhoh2CC) + "," + num4.ToString(this.kmM2Fhoh2CC)) + "><LinearGradientBrush.GradientStops><GradientStop Color=" + this.fcB2Fv6Nb3Z(fill.EndColor) + " Offset=\"0\" /><GradientStop Color=" + this.fcB2Fv6Nb3Z(fill.StartColor) + " Offset=\"1\" /></LinearGradientBrush.GradientStops></LinearGradientBrush></Path.Fill>");
                string[] strArray5 = new string[] { "<Path.Data><PathGeometry><PathFigure StartPoint=", base.s3O2Fgidygv(num.ToString(this.kmM2Fhoh2CC) + "," + num3.ToString(this.kmM2Fhoh2CC)), "><PolyLineSegment Points=" };
                string[] strArray6 = new string[] { num2.ToString(this.kmM2Fhoh2CC), ",", num3.ToString(this.kmM2Fhoh2CC), " ", num2.ToString(this.kmM2Fhoh2CC), ",", num4.ToString(this.kmM2Fhoh2CC), " ", num.ToString(this.kmM2Fhoh2CC) };
                strArray6[9] = ",";
                strArray6[10] = num4.ToString(this.kmM2Fhoh2CC);
                strArray5[3] = base.s3O2Fgidygv(string.Concat(strArray6));
                strArray5[4] = " /></PathFigure></PathGeometry></Path.Data>";
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray5));
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "</Path>");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void e6a2FRg9srF(Stream  , ReportComponentBase  )
        {
            Border border =  .Border;
            if (border.Lines != BorderLines.None)
            {
                float num = this.af12FKiuIva +  .AbsLeft;
                float num2 = this.af12FKiuIva +  .AbsRight;
                float num3 = this.BSW2FaZtYZb +  .AbsTop;
                float num4 = this.BSW2FaZtYZb +  .AbsBottom;
                if (((border.Lines == BorderLines.All) && ((border.BottomLine.Color == border.LeftLine.Color) && ((border.BottomLine.Color == border.TopLine.Color) && ((border.BottomLine.Color == border.RightLine.Color) && ((border.BottomLine.fXuIcon9ktr() == border.LeftLine.fXuIcon9ktr()) && ((border.BottomLine.fXuIcon9ktr() == border.TopLine.fXuIcon9ktr()) && ((border.BottomLine.fXuIcon9ktr() == border.RightLine.fXuIcon9ktr()) && ((border.BottomLine.Width == border.LeftLine.Width) && (border.BottomLine.Width == border.TopLine.Width))))))))) && (border.BottomLine.Width == border.RightLine.Width))
                {
                    string[] strArray = new string[] { "<Path Data=\"M ", num.ToString(this.kmM2Fhoh2CC), ",", num3.ToString(this.kmM2Fhoh2CC), " H ", num2.ToString(this.kmM2Fhoh2CC), " V ", num4.ToString(this.kmM2Fhoh2CC), " H " };
                    strArray[9] = num.ToString(this.kmM2Fhoh2CC);
                    strArray[10] = " z\" Stroke=";
                    strArray[11] = this.WAG2FOakExL( .Border.Color);
                    strArray[12] = this.C9f2FtEAgdk( .Border.Style);
                    strArray[13] = " StrokeThickness=";
                    strArray[14] = base.aEp2FoK04NW( .Border.Width);
                    strArray[15] = " />";
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray));
                }
                else
                {
                    if ((border.Lines & BorderLines.Left) == BorderLines.Left)
                    {
                        string[] strArray2 = new string[] { "<Path Data=\"M ", num.ToString(this.kmM2Fhoh2CC), ",", num3.ToString(this.kmM2Fhoh2CC), " V ", num4.ToString(this.kmM2Fhoh2CC), "\" Stroke=", this.WAG2FOakExL(border.LeftLine.Color), this.C9f2FtEAgdk(border.LeftLine.Style) };
                        strArray2[9] = " StrokeThickness=";
                        strArray2[10] = base.aEp2FoK04NW(border.LeftLine.Width);
                        strArray2[11] = " />";
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray2));
                    }
                    if ((border.Lines & BorderLines.Bottom) == BorderLines.Bottom)
                    {
                        string[] strArray3 = new string[] { "<Path Data=\"M ", num.ToString(this.kmM2Fhoh2CC), ",", num4.ToString(this.kmM2Fhoh2CC), " H ", num2.ToString(this.kmM2Fhoh2CC), "\" Stroke=", this.WAG2FOakExL(border.BottomLine.Color), this.C9f2FtEAgdk(border.BottomLine.Style) };
                        strArray3[9] = " StrokeThickness=";
                        strArray3[10] = base.aEp2FoK04NW(border.BottomLine.Width);
                        strArray3[11] = " />";
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray3));
                    }
                    if ((border.Lines & BorderLines.Right) == BorderLines.Right)
                    {
                        string[] strArray4 = new string[] { "<Path Data=\"M ", num2.ToString(this.kmM2Fhoh2CC), ",", num3.ToString(this.kmM2Fhoh2CC), " V ", num4.ToString(this.kmM2Fhoh2CC), "\" Stroke=", this.WAG2FOakExL(border.RightLine.Color), this.C9f2FtEAgdk(border.RightLine.Style) };
                        strArray4[9] = " StrokeThickness=";
                        strArray4[10] = base.aEp2FoK04NW(border.RightLine.Width);
                        strArray4[11] = " />";
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray4));
                    }
                    if ((border.Lines & BorderLines.Top) == BorderLines.Top)
                    {
                        string[] strArray5 = new string[] { "<Path Data=\"M ", num.ToString(this.kmM2Fhoh2CC), ",", num3.ToString(this.kmM2Fhoh2CC), " H ", num2.ToString(this.kmM2Fhoh2CC), "\" Stroke=", this.WAG2FOakExL(border.TopLine.Color), this.C9f2FtEAgdk(border.TopLine.Style) };
                        strArray5[9] = " StrokeThickness=";
                        strArray5[10] = base.aEp2FoK04NW(border.TopLine.Width);
                        strArray5[11] = " />";
                        w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray5));
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string fcB2Fv6Nb3Z(Color  ) => 
            base.s3O2Fgidygv("#" +  .R.ToString("x2") +  .G.ToString("x2") +  .B.ToString("x2"));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string gG02FNxZ7Zi(string  )
        {
            StringBuilder builder = new StringBuilder();
            int startIndex = 0;
            while (true)
            {
                int num2 =  .IndexOfAny("&<>\"".ToCharArray(), startIndex);
                if (num2 == -1)
                {
                    builder.Append( .Substring(startIndex));
                    return builder.ToString();
                }
                builder.Append( .Substring(startIndex, num2 - startIndex));
                char ch =  [num2];
                if (ch == '"')
                {
                    builder.Append("&quot;");
                }
                else if (ch == '&')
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
        private void ihp2FWB8auB(Stream  , TextObject  )
        {
            float num = 96f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X());
            this.CRs2Fs03AAD( ,  );
            this.l8J2FCGaW6f( ,  );
            this.e6a2FRg9srF( ,  );
            using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
            {
                using (Font font = new Font( .Font.Name,  .Font.Size * num,  .Font.Style))
                {
                    bool flag;
                    QBUumA0CSUr8JXLEMKG urjxlemkg = this.YZO2Fq1PaRR.ouS2FcfhiIF().H3O2F7W7pYP(this.YZO2Fq1PaRR, font, out flag);
                    if (base.PGW2Flfh8Wk(this.DKe2FDS0XyB, urjxlemkg))
                    {
                        this.DKe2FDS0XyB++;
                    }
                    using (GraphicCache cache = new GraphicCache())
                    {
                        RectangleF ef = new RectangleF((this.af12FKiuIva +  .AbsLeft) +  .Padding.Left, (this.BSW2FaZtYZb +  .AbsTop) +  .Padding.Top,  .Width -  .Padding.Horizontal,  .Height -  .Padding.Vertical);
                        WVkqXOJp4YCsooDZ2vT vt = new WVkqXOJp4YCsooDZ2vT( .Text, graphics, font, cache.GetBrush( .TextColor), null, ef,  .AaB2ZuNyGyK(cache, 0),  .HorzAlign,  .VertAlign,  .LineHeight,  .Angle,  .FontWidthRatio,  .ForceJustify,  .Wysiwyg,  .HtmlTags, true);
                        foreach (WVkqXOJp4YCsooDZ2vT.dtkchDJUM11tCf3B7rl cfbrl in vt.t1UIOWMdg0m())
                        {
                            foreach (WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE xxfae in cfbrl.CGoIvUVYxv1())
                            {
                                foreach (WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd njd in xxfae.Fo8IvPBmYi0())
                                {
                                    float num2 = font.Height * 0.1f;
                                    if ( .RightToLeft)
                                    {
                                        num2 = -num2;
                                    }
                                    if ( .HorzAlign == HorzAlign.Center)
                                    {
                                        num2 = 0f;
                                    }
                                    if (!vt.HtmlTags)
                                    {
                                        this.MJi2FTkX1YN( ,  , urjxlemkg,  .TextColor, num2 + njd.Left, njd.Top, njd.Width, njd.Text);
                                    }
                                    else
                                    {
                                        foreach (WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4 fwu in njd.KcPINNNQDNd())
                                        {
                                            QBUumA0CSUr8JXLEMKG urjxlemkg2 = this.YZO2Fq1PaRR.ouS2FcfhiIF().H3O2F7W7pYP(this.YZO2Fq1PaRR, fwu.HQmINFYrFeM(), out flag);
                                            if (base.PGW2Flfh8Wk(this.DKe2FDS0XyB, urjxlemkg2))
                                            {
                                                this.DKe2FDS0XyB++;
                                            }
                                            this.MJi2FTkX1YN( ,  , urjxlemkg2, fwu.Style.Color, num2 + fwu.Left, fwu.Top, fwu.Width, fwu.Text);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void l8J2FCGaW6f(Stream  , ReportComponentBase  )
        {
            if ( .Border.Shadow)
            {
                float shadowWidth =  .Border.ShadowWidth;
                float num = this.af12FKiuIva +  .AbsRight;
                float num2 = this.BSW2FaZtYZb +  .AbsTop;
                string[] strArray = new string[] { "<Path Data=\"F1 M ", num.ToString(this.kmM2Fhoh2CC), ",", (num2 + shadowWidth).ToString(this.kmM2Fhoh2CC), " H ", (num + shadowWidth).ToString(this.kmM2Fhoh2CC), " V ", ((num2 + shadowWidth) +  .Height).ToString(this.kmM2Fhoh2CC), " H " };
                strArray[9] = ((num + shadowWidth) -  .Width).ToString(this.kmM2Fhoh2CC);
                strArray[10] = " V ";
                strArray[11] = (num2 +  .Height).ToString(this.kmM2Fhoh2CC);
                strArray[12] = " H ";
                strArray[13] = num.ToString(this.kmM2Fhoh2CC);
                strArray[14] = " z\" Fill=";
                strArray[15] = this.WAG2FOakExL( .Border.ShadowColor);
                strArray[0x10] = " />";
                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool lK82FLtIWwT(string  , QBUumA0CSUr8JXLEMKG  )
        {
            bool flag = true;
            foreach (char ch in  )
            {
                if (flag && !char.IsWhiteSpace(ch))
                {
                    flag = false;
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MJi2FTkX1YN(Stream  , TextObject  , QBUumA0CSUr8JXLEMKG  , Color  , float  , float  , float  , string  )
        {
            string str = "";
            string str2 = "";
            string str3 = "";
            string str4 = "";
            if (!this.lK82FLtIWwT( ,  ))
            {
                bool rightToLeft =  .RightToLeft;
                string str5 =  .auw2r9NFnN2( ,  .RightToLeft);
                if (( .Angle != 0) || ( .FontWidthRatio != 1f))
                {
                    float num = (float) (( .Angle * 3.1415926535897931) / 180.0);
                    float num2 = (float) Math.Round(Math.Cos((double) num), 5);
                    float num3 = (float) Math.Round(Math.Sin((double) num), 5);
                    float num4 = 0f;
                    float num5 = 0f;
                    if ( .FontWidthRatio == 1f)
                    {
                        num4 = ( .AbsLeft + this.af12FKiuIva) + ( .Width / 2f);
                        num5 = ( .AbsTop + this.BSW2FaZtYZb) + ( .Height / 2f);
                    }
                    string[] strArray = new string[] { (num2 *  .FontWidthRatio).ToString(this.kmM2Fhoh2CC), ",", num3.ToString(this.kmM2Fhoh2CC), ",", -num3.ToString(this.kmM2Fhoh2CC), ",", num2.ToString(this.kmM2Fhoh2CC), ",", num4.ToString(this.kmM2Fhoh2CC) };
                    strArray[9] = ",";
                    strArray[10] = num5.ToString(this.kmM2Fhoh2CC);
                    str = "RenderTransform=" + base.s3O2Fgidygv(string.Concat(strArray));
                }
                str2 =  .tuf2r3jwZXH(str5);
                if (this.YZO2Fq1PaRR.HumanReadable)
                {
                    str3 = " UnicodeString=" + base.s3O2Fgidygv(this.gG02FNxZ7Zi( ));
                }
                if ( .TextFill is SolidFill)
                {
                    string[] strArray2 = new string[] { "<Glyphs Fill=", this.WAG2FOakExL( ), str4, " FontUri=", base.s3O2Fgidygv( .FileName), " FontRenderingEmSize=", base.aEp2FoK04NW( .JHG2rFXGg58 * 1.32805f), " StyleSimulations=", base.s3O2Fgidygv("None") };
                    strArray2[9] = " OriginX=";
                    strArray2[10] = base.aEp2FoK04NW( );
                    strArray2[11] = " OriginY=";
                    strArray2[12] = base.aEp2FoK04NW(  + ( .JHG2rFXGg58 * 1.32805f));
                    strArray2[13] = str2;
                    strArray2[14] = str3;
                    strArray2[15] = str;
                    strArray2[0x10] = " />";
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , string.Concat(strArray2));
                }
                else
                {
                    LinearGradientFill textFill =  .TextFill as LinearGradientFill;
                    float absRight =  .AbsRight;
                    float num6 =   + ( .JHG2rFXGg58 * 1.32805f);
                    float num7 = 0f;
                    string[] strArray3 = new string[] { "<Glyphs", str4, " FontUri=", base.s3O2Fgidygv( .FileName), " FontRenderingEmSize=", base.aEp2FoK04NW( .JHG2rFXGg58 * 1.32805f), " StyleSimulations=", base.s3O2Fgidygv("None"), " OriginX=" };
                    strArray3[9] = base.aEp2FoK04NW( );
                    strArray3[10] = " OriginY=";
                    strArray3[11] = base.aEp2FoK04NW(  + ( .JHG2rFXGg58 * 1.32805f));
                    strArray3[12] = str2;
                    strArray3[13] = str3;
                    strArray3[14] = str;
                    strArray3[15] = " >";
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , string.Concat(strArray3));
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<Glyphs.Fill><LinearGradientBrush MappingMode=\"Absolute\" StartPoint=" + base.s3O2Fgidygv(num7.ToString(this.kmM2Fhoh2CC) + "," +  .ToString(this.kmM2Fhoh2CC)) + " EndPoint=" + base.s3O2Fgidygv(num7.ToString(this.kmM2Fhoh2CC) + "," + num6.ToString(this.kmM2Fhoh2CC)) + "><LinearGradientBrush.GradientStops><GradientStop Color=" + this.fcB2Fv6Nb3Z(textFill.EndColor) + " Offset=\"0\" /><GradientStop Color=" + this.fcB2Fv6Nb3Z(textFill.StartColor) + " Offset=\"1\" /></LinearGradientBrush.GradientStops></LinearGradientBrush></Glyphs.Fill>");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</Glyphs>");
                }
                if (( .Nyh2rDRgTM4 & FontStyle.Underline) == FontStyle.Underline)
                {
                    float num8 =   + (( .JHG2rFXGg58 + 2f) * 1.32805f);
                    string[] strArray5 = new string[] { "<Path Data=" };
                    strArray5[1] = base.s3O2Fgidygv("M " +  .ToString(this.kmM2Fhoh2CC) + "," + num8.ToString(this.kmM2Fhoh2CC) + " L " + (  +  ).ToString(this.kmM2Fhoh2CC) + "," + num8.ToString(this.kmM2Fhoh2CC));
                    strArray5[2] = " Stroke=";
                    strArray5[3] = this.WAG2FOakExL( );
                    strArray5[4] = " StrokeThickness=";
                    strArray5[5] = base.s3O2Fgidygv(( .JHG2rFXGg58 / 16f).ToString(this.kmM2Fhoh2CC));
                    strArray5[6] = str;
                    strArray5[7] = " />";
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray5));
                }
                if (( .Nyh2rDRgTM4 & FontStyle.Strikeout) == FontStyle.Strikeout)
                {
                    float num9 =   + (( .RN92rq3D8bb / 2f) * 1.32805f);
                    string[] strArray7 = new string[] { "<Path Data=" };
                    strArray7[1] = base.s3O2Fgidygv("M " +  .ToString(this.kmM2Fhoh2CC) + "," + num9.ToString(this.kmM2Fhoh2CC) + " L " + (  +  ).ToString(this.kmM2Fhoh2CC) + "," + num9.ToString(this.kmM2Fhoh2CC));
                    strArray7[2] = " Stroke=";
                    strArray7[3] = this.WAG2FOakExL( );
                    strArray7[4] = " StrokeThickness=";
                    strArray7[5] = base.s3O2Fgidygv(( .JHG2rFXGg58 / 32f).ToString(this.kmM2Fhoh2CC));
                    strArray7[6] = str;
                    strArray7[7] = " />";
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray7));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void P8p2FwVZX0d(Stream  , ReportPage  )
        {
            PictureObject obj2 =  .Watermark.ktP22BmNOxF();
            if (obj2.Image != null)
            {
                RectangleF ef = new RectangleF(-this.af12FKiuIva, -this.BSW2FaZtYZb,  .PaperWidth * 3.776f,  .PaperHeight * 3.776f);
                obj2.Bounds = ef;
                PictureBoxSizeMode normal = PictureBoxSizeMode.Normal;
                if ( .Watermark.ImageSize == WatermarkImageSize.Stretch)
                {
                    normal = PictureBoxSizeMode.StretchImage;
                }
                else if ( .Watermark.ImageSize == WatermarkImageSize.Zoom)
                {
                    normal = PictureBoxSizeMode.Zoom;
                }
                else if ( .Watermark.ImageSize == WatermarkImageSize.Center)
                {
                    normal = PictureBoxSizeMode.CenterImage;
                }
                obj2.SizeMode = normal;
                obj2.Tile =  .Watermark.ImageSize == WatermarkImageSize.Tile;
                this.y2P2FUmXWbR( , base.rId, obj2, "BackgroundPic");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void rPC2FjDeXtG(XPSExport  , ReportPage  )
        {
            this.YZO2Fq1PaRR =  ;
            this.af12FKiuIva =  .LeftMargin * 3.776f;
            this.BSW2FaZtYZb =  .TopMargin * 3.776f;
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<FixedPage xmlns=\"http://schemas.microsoft.com/xps/2005/06\" Width=" + base.aEp2FoK04NW( .PaperWidth * 3.776f) + " Height=" + base.aEp2FoK04NW( .PaperHeight * 3.776f) + " xml:lang=\"und\">");
            if ( .Watermark.Enabled && ! .Watermark.ShowImageOnTop)
            {
                this.P8p2FwVZX0d(stream,  );
            }
            if ( .Watermark.Enabled && ! .Watermark.ShowTextOnTop)
            {
                this.y522FbsN5kq(stream,  );
            }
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
                        if (base3 is TableBase)
                        {
                            this.aQA2Fe7DeSd(stream, base3 as TableBase);
                        }
                        else if ((base3 is TextObject) && !(base3 as TextObject).TextOutline.Enabled)
                        {
                            this.ihp2FWB8auB(stream, base3 as TextObject);
                        }
                        else if (base3 is BandBase)
                        {
                            this.tBr2F3lL9Rj(stream, base3 as BandBase);
                        }
                        else if (base3 is LineObject)
                        {
                            this.BU82FGd5S6a(stream, base3 as LineObject);
                        }
                        else if (base3 is ShapeObject)
                        {
                            this.AQj2F9Hpv1e(stream, base3 as ShapeObject);
                        }
                        else if (base3 is PictureObject)
                        {
                            this.y2P2FUmXWbR(stream, base.rId, base3 as PictureObject, "ppt/media/image");
                        }
                        else if (base3 is BarcodeObject)
                        {
                            this.y2P2FUmXWbR(stream, base.rId, base3, "ppt/media/BarcodeImage");
                        }
                        else if (base3 is ZipCodeObject)
                        {
                            this.y2P2FUmXWbR(stream, base.rId, base3, "ppt/media/ZipCodeImage");
                        }
                        else if (base3 is MSChartObject)
                        {
                            this.y2P2FUmXWbR(stream, base.rId, base3, "ppt/media/MSChartImage");
                        }
                        else if (base3 is RichObject)
                        {
                            this.y2P2FUmXWbR(stream, base.rId, base3, "ppt/media/RichTextImage");
                        }
                        else if (base3 is CheckBoxObject)
                        {
                            this.TA92FEHQ1Yy(stream, base3 as CheckBoxObject);
                        }
                        else if (base3 != null)
                        {
                            this.y2P2FUmXWbR(stream, base.rId, base3, "ppt/media/FixMeImage");
                        }
                    }
                }
            }
            if ( .Watermark.Enabled &&  .Watermark.ShowImageOnTop)
            {
                this.P8p2FwVZX0d(stream,  );
            }
            if ( .Watermark.Enabled &&  .Watermark.ShowTextOnTop)
            {
                this.y522FbsN5kq(stream,  );
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</FixedPage>");
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J(this.FileName), stream);
            base.L4B2FAxiUB0(this.YZO2Fq1PaRR);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TA92FEHQ1Yy(Stream  , CheckBoxObject  )
        {
            if (! .HideIfUnchecked ||  .Checked)
            {
                RectangleF ef = new RectangleF(this.af12FKiuIva +  .AbsLeft, this.BSW2FaZtYZb +  .AbsTop,  .Width,  .Height);
                this.CRs2Fs03AAD( ,  );
                this.e6a2FRg9srF( ,  );
                if ( .Checked || ( .UncheckedSymbol != UncheckedSymbol.None))
                {
                    w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<Path Data=\"");
                    float num =  .Width / (Units.Millimeters * 5f);
                    ef.Inflate(-4f * num, -4f * num);
                    if (! .Checked)
                    {
                        switch ( .UncheckedSymbol)
                        {
                            case UncheckedSymbol.Cross:
                            {
                                string[] strArray5 = new string[] { "M ", ef.Left.ToString(this.kmM2Fhoh2CC), ",", ef.Top.ToString(this.kmM2Fhoh2CC), " L ", ef.Right.ToString(this.kmM2Fhoh2CC), ",", ef.Bottom.ToString(this.kmM2Fhoh2CC), " M " };
                                strArray5[9] = ef.Left.ToString(this.kmM2Fhoh2CC);
                                strArray5[10] = ",";
                                strArray5[11] = ef.Bottom.ToString(this.kmM2Fhoh2CC);
                                strArray5[12] = " L ";
                                strArray5[13] = ef.Right.ToString(this.kmM2Fhoh2CC);
                                strArray5[14] = ",";
                                strArray5[15] = ef.Top.ToString(this.kmM2Fhoh2CC);
                                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray5));
                                break;
                            }
                            case UncheckedSymbol.Minus:
                                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "M " + ef.Left.ToString(this.kmM2Fhoh2CC) + "," + (ef.Top + (ef.Height / 2f)).ToString(this.kmM2Fhoh2CC) + " L " + ef.Right.ToString(this.kmM2Fhoh2CC) + "," + (ef.Top + (ef.Height / 2f)).ToString(this.kmM2Fhoh2CC));
                                break;

                            default:
                                break;
                        }
                    }
                    else
                    {
                        switch ( .CheckedSymbol)
                        {
                            case CheckedSymbol.Check:
                            {
                                string[] strArray = new string[] { "M ", ef.Left.ToString(this.kmM2Fhoh2CC), ",", (ef.Top + ((ef.Height / 10f) * 5f)).ToString(this.kmM2Fhoh2CC), " L ", (ef.Left + ((ef.Width / 10f) * 4f)).ToString(this.kmM2Fhoh2CC), ",", (ef.Bottom - (ef.Height / 10f)).ToString(this.kmM2Fhoh2CC), " " };
                                strArray[9] = ef.Right.ToString(this.kmM2Fhoh2CC);
                                strArray[10] = ",";
                                strArray[11] = (ef.Top + (ef.Height / 10f)).ToString(this.kmM2Fhoh2CC);
                                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray));
                                break;
                            }
                            case CheckedSymbol.Cross:
                            {
                                string[] strArray2 = new string[] { "M ", ef.Left.ToString(this.kmM2Fhoh2CC), ",", ef.Top.ToString(this.kmM2Fhoh2CC), " L ", ef.Right.ToString(this.kmM2Fhoh2CC), ",", ef.Bottom.ToString(this.kmM2Fhoh2CC), " M " };
                                strArray2[9] = ef.Left.ToString(this.kmM2Fhoh2CC);
                                strArray2[10] = ",";
                                strArray2[11] = ef.Bottom.ToString(this.kmM2Fhoh2CC);
                                strArray2[12] = " L ";
                                strArray2[13] = ef.Right.ToString(this.kmM2Fhoh2CC);
                                strArray2[14] = ",";
                                strArray2[15] = ef.Top.ToString(this.kmM2Fhoh2CC);
                                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray2));
                                break;
                            }
                            case CheckedSymbol.Plus:
                            {
                                string[] strArray3 = new string[] { "M ", ef.Left.ToString(this.kmM2Fhoh2CC), ",", (ef.Top + (ef.Height / 2f)).ToString(this.kmM2Fhoh2CC), " L ", ef.Right.ToString(this.kmM2Fhoh2CC), ",", (ef.Top + (ef.Height / 2f)).ToString(this.kmM2Fhoh2CC), " M " };
                                strArray3[9] = (ef.Left + (ef.Width / 2f)).ToString(this.kmM2Fhoh2CC);
                                strArray3[10] = ",";
                                strArray3[11] = ef.Top.ToString(this.kmM2Fhoh2CC);
                                strArray3[12] = " L ";
                                strArray3[13] = (ef.Left + (ef.Width / 2f)).ToString(this.kmM2Fhoh2CC);
                                strArray3[14] = ",";
                                strArray3[15] = ef.Bottom.ToString(this.kmM2Fhoh2CC);
                                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray3));
                                break;
                            }
                            case CheckedSymbol.Fill:
                            {
                                string[] strArray4 = new string[] { "M ", ef.Left.ToString(this.kmM2Fhoh2CC), ",", ef.Top.ToString(this.kmM2Fhoh2CC), " L ", ef.Right.ToString(this.kmM2Fhoh2CC), ",", ef.Top.ToString(this.kmM2Fhoh2CC), " " };
                                strArray4[9] = ef.Right.ToString(this.kmM2Fhoh2CC);
                                strArray4[10] = ",";
                                strArray4[11] = ef.Bottom.ToString(this.kmM2Fhoh2CC);
                                strArray4[12] = " ";
                                strArray4[13] = ef.Left.ToString(this.kmM2Fhoh2CC);
                                strArray4[14] = ",";
                                strArray4[15] = ef.Bottom.ToString(this.kmM2Fhoh2CC);
                                strArray4[0x10] = " z ";
                                w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray4));
                                break;
                            }
                            default:
                                break;
                        }
                    }
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "\" Stroke=" + this.WAG2FOakExL( .CheckColor) + " StrokeThickness=" + base.aEp2FoK04NW( .Border.Width * 1.5f) + ">");
                    if ( .Checked && ( .CheckedSymbol == CheckedSymbol.Fill))
                    {
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<Path.Fill><SolidColorBrush Color=" + this.fcB2Fv6Nb3Z( .CheckColor) + "/></Path.Fill>");
                    }
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</Path>");
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tBr2F3lL9Rj(Stream  , BandBase  )
        {
            if ( .edP2orWUhn6())
            {
                this.e6a2FRg9srF( ,  );
            }
            if ( .u9D2oJZvhsp())
            {
                this.CRs2Fs03AAD( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string WAG2FOakExL(Color  )
        {
            string[] strArray = new string[] { "#",  .A.ToString("x2"),  .R.ToString("x2"),  .G.ToString("x2"),  .B.ToString("x2") };
            return base.s3O2Fgidygv(string.Concat(strArray));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void y2P2FUmXWbR(Stream  , object  , ReportComponentBase  , string  )
        {
            qtbWOsAVXyD6EvyDbhV hv = new qtbWOsAVXyD6EvyDbhV( );
            float num = this.af12FKiuIva +  .AbsLeft;
            float num2 = this.af12FKiuIva +  .AbsRight;
            float num3 = this.BSW2FaZtYZb +  .AbsTop;
            float num4 = this.BSW2FaZtYZb +  .AbsBottom;
            string str = hv.YNe2FMnCAFv(this.YZO2Fq1PaRR,  , true);
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<Path Data=\"");
            string[] strArray = new string[] { "M ", num.ToString(this.kmM2Fhoh2CC), ",", num3.ToString(this.kmM2Fhoh2CC), " L ", num2.ToString(this.kmM2Fhoh2CC), ",", num3.ToString(this.kmM2Fhoh2CC), " " };
            strArray[9] = num2.ToString(this.kmM2Fhoh2CC);
            strArray[10] = ",";
            strArray[11] = num4.ToString(this.kmM2Fhoh2CC);
            strArray[12] = " ";
            strArray[13] = num.ToString(this.kmM2Fhoh2CC);
            strArray[14] = ",";
            strArray[15] = num4.ToString(this.kmM2Fhoh2CC);
            strArray[0x10] = " z\">";
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , string.Concat(strArray));
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<Path.Fill>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<ImageBrush TileMode=\"None\" ViewboxUnits=\"Absolute\" ViewportUnits=\"Absolute\"");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , " ImageSource=" + base.s3O2Fgidygv(str));
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , " Viewbox=\"0,0," +  .Width.ToString(this.kmM2Fhoh2CC) + "," +  .Height.ToString(this.kmM2Fhoh2CC) + "\"");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , " Viewport=\"" + num.ToString(this.kmM2Fhoh2CC) + "," + num3.ToString(this.kmM2Fhoh2CC) + "," +  .Width.ToString(this.kmM2Fhoh2CC) + "," +  .Height.ToString(this.kmM2Fhoh2CC) + "\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</Path.Fill></Path>");
            this.e6a2FRg9srF( ,  );
            if (base.PGW2Flfh8Wk(this.DKe2FDS0XyB, hv))
            {
                this.DKe2FDS0XyB++;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void y522FbsN5kq(Stream  , ReportPage  )
        {
            TextObject obj2 =  .Watermark.PPA22dql5xh();
            if (obj2 != null)
            {
                RectangleF ef = new RectangleF(-this.af12FKiuIva, -this.BSW2FaZtYZb,  .PaperWidth * 3.776f,  .PaperHeight * 3.776f);
                obj2.Bounds = ef;
                int num = 0;
                switch ( .Watermark.TextRotation)
                {
                    case WatermarkTextRotation.Horizontal:
                        num = 0;
                        break;

                    case WatermarkTextRotation.Vertical:
                        num = 270;
                        break;

                    case WatermarkTextRotation.ForwardDiagonal:
                        num = 360 - ((int) (Math.Atan((double) (ef.Height / ef.Width)) * 57.295779513082323));
                        break;

                    case WatermarkTextRotation.BackwardDiagonal:
                        num = (int) (Math.Atan((double) (ef.Height / ef.Width)) * 57.295779513082323);
                        break;

                    default:
                        break;
                }
                obj2.Angle = num;
                this.ihp2FWB8auB( , obj2);
            }
        }

        public override string FileName =>
            "/Documents/1/Pages/" + this.LML2FFKxtBh + ".fpage";
    }
}

