namespace CrRyL2fDVMMU3wOl8p5
{
    using FastReport;
    using FastReport.Barcode;
    using FastReport.Export.OoXML;
    using FastReport.MSChart;
    using FastReport.Table;
    using LZiA8HA591HYXOLRBMy;
    using System;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using UDVCqqf7l4GPQkmaFZk;

    internal class Vnb3VRfuqka3vF2HLhr : GZQpuwAmKu9xibXG3C2
    {
        private int j72IUfoplw0;
        private int a86IUQ9wg0w;
        private string n6YIUdN7GZF;
        private PowerPoint2007Export YYfIU6sJgqn;
        private ulong TqgIUBnJfn9;
        private ulong sjiIUyFc9vh;
        private ulong Bw9IUu8vw1M;
        private ulong mrsIUr2Jpxi;
        private bool cvNIUc54QPo;
        private bool xwCIUJexu3B;
        private StringBuilder fcFIUzQsuV7;
        private ReportComponentBase HwhI9Z2D0pG;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Vnb3VRfuqka3vF2HLhr(int  , int  , string  , ReportComponentBase  , PowerPoint2007Export  )
        {
            this.j72IUfoplw0 =  ;
            this.a86IUQ9wg0w =  ;
            this.n6YIUdN7GZF =  ;
            this.HwhI9Z2D0pG =  ;
            this.YYfIU6sJgqn =  ;
            this.TqgIUBnJfn9 = (ulong) (( .AbsLeft * 9523.81f) + this.YYfIU6sJgqn.LeftMargin);
            this.sjiIUyFc9vh = (ulong) (( .AbsTop * 9523.81f) + this.YYfIU6sJgqn.TopMargin);
            if ( .Height < 0f)
            {
                this.mrsIUr2Jpxi = (ulong) -( .Height * 9523.81f);
                this.xwCIUJexu3B = true;
            }
            else
            {
                this.mrsIUr2Jpxi = (ulong) ( .Height * 9523.81f);
                this.xwCIUJexu3B = false;
            }
            if ( .Width < 0f)
            {
                this.Bw9IUu8vw1M = (ulong) -( .Width * 9523.81f);
                this.cvNIUc54QPo = true;
            }
            else
            {
                this.Bw9IUu8vw1M = (ulong) ( .Width * 9523.81f);
                this.cvNIUc54QPo = false;
            }
            if (this.Bw9IUu8vw1M == 0L)
            {
                this.Bw9IUu8vw1M = 1UL;
            }
            if (this.mrsIUr2Jpxi == 0L)
            {
                this.mrsIUr2Jpxi = 0x634UL;
            }
            this.fcFIUzQsuV7 = new StringBuilder();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void aJGIUqgwbmC(Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:txBody>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:bodyPr vert=\"horz\" lIns=\"45720\" tIns=\"22860\" rIns=\"45720\" bIns=\"22860\" rtlCol=\"0\" anchor=" + this.qHgIUUyItNb() + ">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:normAutofit />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:bodyPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:lstStyle />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , this.fcFIUzQsuV7.ToString());
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:txBody>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void anSIUK91OCM()
        {
            this.fcFIUzQsuV7 = null;
            this.fcFIUzQsuV7 = new StringBuilder();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void C4wIUF20wGa(Font  , Color  , string  )
        {
            long num = (long) ( .Size * 100f);
            bool italic =  .Italic;
            bool underline =  .Underline;
            if (  != null)
            {
                this.fcFIUzQsuV7.AppendLine("<a:r>");
                string[] strArray = new string[] { "<a:rPr lang=\"en-US\" sz=", this.TT9IULatIt6(num), "b=" };
                strArray[3] = this.w98IUNMRZuB( .Bold ? "1" : "0");
                strArray[4] = "i=";
                strArray[5] = this.w98IUNMRZuB( .Italic ? "1" : "0");
                strArray[6] =  .Underline ? ("u=" + this.w98IUNMRZuB("sng")) : "";
                strArray[7] = " smtClean=\"0\" >";
                this.fcFIUzQsuV7.AppendLine(string.Concat(strArray));
                this.fcFIUzQsuV7.AppendLine("<a:solidFill><a:srgbClr val=" + this.OekIUs0ocux( ) + ">");
                if ( .A != 0xff)
                {
                    long num2 = (0x186a0 *  .A) / 0xff;
                    this.fcFIUzQsuV7.AppendLine("<a:alpha val=" + this.TT9IULatIt6(num2) + " />");
                }
                this.fcFIUzQsuV7.AppendLine("</a:srgbClr></a:solidFill>");
                this.fcFIUzQsuV7.AppendLine("<a:latin typeface=" + this.w98IUNMRZuB( .Name) + " />");
                this.fcFIUzQsuV7.AppendLine("</a:rPr>");
                this.fcFIUzQsuV7.AppendLine("<a:t>" + this.XTXIURVJDye( ) + "</a:t>");
                this.fcFIUzQsuV7.AppendLine("</a:r>");
            }
            this.fcFIUzQsuV7.AppendLine("<a:r><a:rPr lang=\"en-US\" sz=" + this.TT9IULatIt6(num) + "></a:rPr><a:t> </a:t></a:r>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void cdjIUWDPOjU(Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:nvSpPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:cNvPr id=" + this.w98IUNMRZuB(this.j72IUfoplw0.ToString()) + " name=" + this.w98IUNMRZuB(this.n6YIUdN7GZF) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:cNvSpPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:spLocks noGrp=" + this.w98IUNMRZuB("1") + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:cNvSpPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:nvPr>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<p:ph ");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "/>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:nvPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:nvSpPr>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void dB4IU0wuxFY(Stream  , int  )
        {
            ulong num = (ulong) (((this.Object.AbsLeft + this.Object.Border.ShadowWidth) * 9523.81f) + this.YYfIU6sJgqn.LeftMargin);
            this.hdTIUmBSNbE( , num, (ulong) (((this.Object.AbsBottom + (this.Object.Border.ShadowWidth / 2f)) * 9523.81f) + this.YYfIU6sJgqn.TopMargin), (ulong) (this.Object.Width * 9523.81f), 0UL, this.Object.Border.ShadowColor, this.Object.Border.ShadowWidth, LineStyle.Solid,  ++);
            num = (ulong) (((this.Object.AbsRight + (this.Object.Border.ShadowWidth / 2f)) * 9523.81f) + this.YYfIU6sJgqn.LeftMargin);
            ulong num4 = (ulong) (this.Object.Height * 9523.81f);
            this.hdTIUmBSNbE( , num, (ulong) (((this.Object.AbsTop + this.Object.Border.ShadowWidth) * 9523.81f) + this.YYfIU6sJgqn.TopMargin), 0UL, num4, this.Object.Border.ShadowColor, this.Object.Border.ShadowWidth, LineStyle.Solid,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool enaIUGU4RbC(Stream  , string  )
        {
            bool flag = false;
            if ((this.Bw9IUu8vw1M == 0L) || (this.mrsIUr2Jpxi == 0L))
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:spPr />");
            }
            else
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:spPr>");
                bool flag2 = this.pmuIU9uw2kO( , 'a');
                if (  != null)
                {
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:prstGeom prst=" + this.w98IUNMRZuB( ) + ">");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:avLst />");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:prstGeom>");
                }
                this.X0uIUEAW5m7( );
                flag = this.GUBIUCPjlFS( , flag2);
                if (flag)
                {
                    if ((this.HwhI9Z2D0pG.Border.Lines & BorderLines.Left) == BorderLines.Left)
                    {
                        float width = this.HwhI9Z2D0pG.Border.LeftLine.Width;
                    }
                    if ((this.HwhI9Z2D0pG.Border.Lines & BorderLines.Top) == BorderLines.Top)
                    {
                        float width = this.HwhI9Z2D0pG.Border.TopLine.Width;
                    }
                    if ((this.HwhI9Z2D0pG.Border.Lines & BorderLines.Right) == BorderLines.Right)
                    {
                        float width = this.HwhI9Z2D0pG.Border.RightLine.Width;
                    }
                    if ((this.HwhI9Z2D0pG.Border.Lines & BorderLines.Bottom) == BorderLines.Bottom)
                    {
                        float width = this.HwhI9Z2D0pG.Border.BottomLine.Width;
                    }
                }
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:spPr>");
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK()
        {
            throw new Exception();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool GUBIUCPjlFS(Stream  , bool  )
        {
            Border border = this.HwhI9Z2D0pG.Border;
            bool flag = ((border.Lines == BorderLines.All) && ((border.BottomLine.Color == border.LeftLine.Color) && ((border.BottomLine.Color == border.TopLine.Color) && ((border.BottomLine.Color == border.RightLine.Color) && ((border.BottomLine.fXuIcon9ktr() == border.LeftLine.fXuIcon9ktr()) && ((border.BottomLine.fXuIcon9ktr() == border.TopLine.fXuIcon9ktr()) && ((border.BottomLine.fXuIcon9ktr() == border.RightLine.fXuIcon9ktr()) && ((border.BottomLine.Width == border.LeftLine.Width) && (border.BottomLine.Width == border.TopLine.Width))))))))) && (border.BottomLine.Width == border.RightLine.Width);
            if ((this.HwhI9Z2D0pG is LineObject) || ((this.HwhI9Z2D0pG is ShapeObject) || (flag && ! )))
            {
                ulong num = (ulong) (12700f * this.HwhI9Z2D0pG.Border.Width);
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:ln w=" + this.j8LIUTstrd5(num) + ">");
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:solidFill>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srgbClr val=" + this.OekIUs0ocux(border.Color) + " />");
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:solidFill>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , this.STYIUtkpRap(border.Style));
                if (this.HwhI9Z2D0pG is LineObject)
                {
                    LineObject obj2 = this.HwhI9Z2D0pG as LineObject;
                    string str = null;
                    string str2 = null;
                    switch (obj2.StartCap.Style)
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
                    if (str != null)
                    {
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:tailEnd type=" + this.w98IUNMRZuB(str) + " />");
                    }
                    switch (obj2.EndCap.Style)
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
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:headEnd type=" + this.w98IUNMRZuB(str2) + " />");
                    }
                }
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:ln>");
            }
            return ((!flag ||  ) ? (this.HwhI9Z2D0pG.Border.Lines != BorderLines.None) : false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hdTIUmBSNbE(Stream  , ulong  , ulong  , ulong  , ulong  , Color  , float  , LineStyle  , int  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:cxnSp>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:nvCxnSpPr><p:cNvPr id=" + this.TT9IULatIt6((long)  ) + " name=\"Straight Connector 61\" /><p:cNvCxnSpPr />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:nvPr />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:nvCxnSpPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:spPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:xfrm><a:off x=" + this.w98IUNMRZuB( .ToString()) + " y=" + this.w98IUNMRZuB( .ToString()) + " /><a:ext cx=" + this.w98IUNMRZuB( .ToString()) + " cy=" + this.w98IUNMRZuB( .ToString()) + " /></a:xfrm>");
              *= 12700f;
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:prstGeom prst=\"line\"><a:avLst /> </a:prstGeom>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:ln w=" + this.w98IUNMRZuB( .ToString()) + "><a:solidFill>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srgbClr val=" + this.OekIUs0ocux( ) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:solidFill>" + this.STYIUtkpRap( ) + "</a:ln></p:spPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:style><a:lnRef idx=\"1\"><a:schemeClr val=\"accent1\" /></a:lnRef><a:fillRef idx=\"0\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:schemeClr val=\"accent1\" /></a:fillRef><a:effectRef idx=\"0\"><a:schemeClr val=\"accent1\" /></a:effectRef>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:fontRef idx=\"minor\"><a:schemeClr val=\"tx1\" /></a:fontRef></p:style></p:cxnSp>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void hZAIUDxpuYw()
        {
            this.fcFIUzQsuV7.AppendLine("</a:p>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string j8LIUTstrd5(ulong  ) => 
            "\"" +  .ToString() + "\" ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int K0GIUPEr0YX() => 
            this.a86IUQ9wg0w;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void l3VIUwWt4GX(Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:blipFill>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:blip r:embed=" + this.w98IUNMRZuB("rId" + this.K0GIUPEr0YX().ToString()) + " cstate=\"print\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:stretch>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:fillRect />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:stretch>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:blipFill>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void LoFIU3sWmVY(Stream  , int  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:nvPicPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:cNvPr id=" + this.w98IUNMRZuB(this.j72IUfoplw0.ToString()) + " name=" + this.w98IUNMRZuB("Picture" + this.j72IUfoplw0) + " descr=" + this.w98IUNMRZuB("image" +  .ToString() + ".png") + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:cNvPicPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:picLocks noChangeAspect=\"1\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:cNvPicPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:nvPr />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:nvPicPr>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ob9IUbd4wqN(Stream  )
        {
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:nvCxnSpPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:cNvPr id=" + this.w98IUNMRZuB(this.j72IUfoplw0.ToString()) + " name=" + this.w98IUNMRZuB(this.n6YIUdN7GZF) + " />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:cNvCxnSpPr />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:nvPr />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:nvCxnSpPr>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string OekIUs0ocux(Color  )
        {
            string[] strArray = new string[] { "\"", w263TxfTVOCeGs55XTA.OjjIEOU5Qip( .R), w263TxfTVOCeGs55XTA.OjjIEOU5Qip( .G), w263TxfTVOCeGs55XTA.OjjIEOU5Qip( .B), "\"" };
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void oN5IUhgarkx()
        {
            string str = "ctr";
            TextObject obj2 = (this.HwhI9Z2D0pG is TextObject) ? (this.HwhI9Z2D0pG as TextObject) : null;
            if (this.HwhI9Z2D0pG is TextObject)
            {
                switch (obj2.HorzAlign)
                {
                    case HorzAlign.Left:
                        str = "l";
                        break;

                    case HorzAlign.Center:
                        str = "ctr";
                        break;

                    case HorzAlign.Right:
                        str = "r";
                        break;

                    case HorzAlign.Justify:
                        str = "just";
                        break;

                    default:
                        break;
                }
            }
            this.fcFIUzQsuV7.AppendLine("<a:p><a:pPr algn=" + this.w98IUNMRZuB(str) + " />");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void pBSIUjEOTmO(Stream  , int  )
        {
            Border border = this.HwhI9Z2D0pG.Border;
            if ((border.Lines & BorderLines.Left) == BorderLines.Left)
            {
                this.hdTIUmBSNbE( , this.TqgIUBnJfn9, this.sjiIUyFc9vh, 0UL, this.mrsIUr2Jpxi, border.LeftLine.Color, border.LeftLine.Width, border.LeftLine.Style,  ++);
            }
            if ((border.Lines & BorderLines.Bottom) == BorderLines.Bottom)
            {
                this.hdTIUmBSNbE( , this.TqgIUBnJfn9, this.sjiIUyFc9vh + this.mrsIUr2Jpxi, this.Bw9IUu8vw1M, 0UL, border.BottomLine.Color, border.BottomLine.Width, border.BottomLine.Style,  ++);
            }
            if ((border.Lines & BorderLines.Right) == BorderLines.Right)
            {
                this.hdTIUmBSNbE( , this.TqgIUBnJfn9 + this.Bw9IUu8vw1M, this.sjiIUyFc9vh, 0UL, this.mrsIUr2Jpxi, border.RightLine.Color, border.RightLine.Width, border.RightLine.Style,  ++);
            }
            if ((border.Lines & BorderLines.Top) == BorderLines.Top)
            {
                this.hdTIUmBSNbE( , this.TqgIUBnJfn9, this.sjiIUyFc9vh, this.Bw9IUu8vw1M, 0UL, border.TopLine.Color, border.TopLine.Width, border.TopLine.Style,  ++);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool pmuIU9uw2kO(Stream  , char  )
        {
            string[] strArray;
            bool flag = false;
            bool flag2 = false;
            if (!(this.HwhI9Z2D0pG is LineObject) || !(this.HwhI9Z2D0pG as LineObject).Diagonal)
            {
                if (!(this.HwhI9Z2D0pG is TextObject))
                {
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<" +   + ":xfrm>");
                }
                else
                {
                    TextObject obj2 = this.HwhI9Z2D0pG as TextObject;
                    long num = (long) ((this.mrsIUr2Jpxi - this.Bw9IUu8vw1M) / ((ulong) 2L));
                    int angle = obj2.Angle;
                    if (angle > 90)
                    {
                        if (angle == 180)
                        {
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<" +   + ":xfrm rot=\"10800000\">");
                            goto TR_0003;
                        }
                        else if (angle == 270)
                        {
                            this.sjiIUyFc9vh += (ulong) num;
                            this.TqgIUBnJfn9 -= (ulong) num;
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<" +   + ":xfrm rot=\"16200000\">");
                            flag = true;
                            goto TR_0003;
                        }
                    }
                    else if (angle == 0)
                    {
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<" +   + ":xfrm>");
                        goto TR_0003;
                    }
                    else if (angle == 90)
                    {
                        this.sjiIUyFc9vh += (ulong) num;
                        this.TqgIUBnJfn9 -= (ulong) num;
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<" +   + ":xfrm rot=\"5400000\">");
                        flag = true;
                        goto TR_0003;
                    }
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , string.Concat(new object[] { "<",  , ":xfrm rot=\"", 0xea60 * obj2.Angle, "\">" }));
                    flag2 = true;
                }
            }
            else
            {
                if (this.xwCIUJexu3B)
                {
                    this.sjiIUyFc9vh -= this.mrsIUr2Jpxi;
                }
                if (this.cvNIUc54QPo)
                {
                    this.TqgIUBnJfn9 -= this.Bw9IUu8vw1M;
                }
                object[] objArray = new object[] { "<",  , ":xfrm flipH=" };
                objArray[3] = this.w98IUNMRZuB(this.cvNIUc54QPo ? "0" : "1");
                objArray[4] = " flipV=";
                objArray[5] = this.w98IUNMRZuB(this.xwCIUJexu3B ? "0" : "1");
                objArray[6] = " >";
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , string.Concat(objArray));
            }
        TR_0003:
            strArray = new string[] { "<a:off x=", this.j8LIUTstrd5(this.TqgIUBnJfn9), " y=", this.j8LIUTstrd5(this.sjiIUyFc9vh), " />" };
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , string.Concat(strArray));
            if (flag)
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:ext cx=" + this.j8LIUTstrd5(this.mrsIUr2Jpxi) + " cy=" + this.j8LIUTstrd5(this.Bw9IUu8vw1M) + " />");
            }
            else
            {
                w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:ext cx=" + this.j8LIUTstrd5(this.Bw9IUu8vw1M) + " cy=" + this.j8LIUTstrd5(this.mrsIUr2Jpxi) + " />");
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</" +   + ":xfrm>");
            return flag2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string qHgIUUyItNb()
        {
            if (this.HwhI9Z2D0pG is TextObject)
            {
                switch ((this.HwhI9Z2D0pG as TextObject).VertAlign)
                {
                    case VertAlign.Top:
                        return "\"t\"";

                    case VertAlign.Center:
                        return "\"ctr\"";

                    case VertAlign.Bottom:
                        return "\"b\"";

                    default:
                        break;
                }
            }
            if (!(this.HwhI9Z2D0pG is TableBase) && !(this.HwhI9Z2D0pG is ShapeObject))
            {
                throw new Exception("Bad vertical align");
            }
            return "\"ctr\"";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Qq3IUeUdG4u(Stream  )
        {
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<p:nvGraphicFramePr>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<p:cNvPr id=" + this.w98IUNMRZuB(this.j72IUfoplw0.ToString()) + " name=" + this.w98IUNMRZuB(this.n6YIUdN7GZF) + " />");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<p:cNvGraphicFramePr>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<a:graphicFrameLocks noGrp=\"1\" />");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "</p:cNvGraphicFramePr>");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "<p:nvPr />");
            w263TxfTVOCeGs55XTA.NogIEjc8Wcx( , "</p:nvGraphicFramePr>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string STYIUtkpRap(LineStyle  )
        {
            switch ( )
            {
                case LineStyle.Solid:
                    return "<a:prstDash val=\"solid\" />";

                case LineStyle.Dash:
                    return "<a:prstDash val=\"sysDash\" />";

                case LineStyle.Dot:
                    return "<a:prstDash val=\"sysDot\" />";

                case LineStyle.DashDot:
                    return "<a:prstDash val=\"sysDashDot\" />";

                case LineStyle.DashDotDot:
                    return "<a:prstDash val=\"sysDashDotDot\" />";

                case LineStyle.Double:
                    return "";
            }
            throw new Exception("Unsupported dash style");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string TT9IULatIt6(long  ) => 
            "\"" +  .ToString() + "\" ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string w98IUNMRZuB(string  ) => 
            "\"" +   + "\" ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY()
        {
            if (!(this.HwhI9Z2D0pG is PictureObject) && (!(this.HwhI9Z2D0pG is BarcodeObject) && (!(this.HwhI9Z2D0pG is CheckBoxObject) && (!(this.HwhI9Z2D0pG is ZipCodeObject) && (!(this.HwhI9Z2D0pG is MSChartObject) && (!(this.HwhI9Z2D0pG is RichObject) && !(this.HwhI9Z2D0pG is TextObject)))))))
            {
                throw new Exception();
            }
            return "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void X0uIUEAW5m7(Stream  )
        {
            switch (this.HwhI9Z2D0pG.Fill)
            {
                case (LinearGradientFill _):
                {
                    LinearGradientFill fill = this.HwhI9Z2D0pG.Fill as LinearGradientFill;
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:gradFill flip=\"none\" rotWithShape=\"1\">");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:gsLst>");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:gs pos=\"0\">");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srgbClr val=" + this.OekIUs0ocux(fill.StartColor) + " />");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:gs>");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:gs pos=\"100000\">");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srgbClr val=" + this.OekIUs0ocux(fill.EndColor) + " />");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:gs>");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:gsLst>");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:lin ang=" + this.w98IUNMRZuB((fill.Angle * 0xea60L).ToString()) + " scaled=\"1\" />");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:tileRect />");
                    w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:gradFill>");
                    break;
                }
                case (SolidFill _):
                {
                    SolidFill fill2 = this.HwhI9Z2D0pG.Fill as SolidFill;
                    if (fill2.Color.A == 0)
                    {
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:noFill />");
                    }
                    else
                    {
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:solidFill>");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srgbClr val=" + this.OekIUs0ocux(fill2.Color) + " />");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:solidFill>");
                    }
                    break;
                }
                default:
                    if (!(this.HwhI9Z2D0pG.Fill is GlassFill))
                    {
                        if (this.HwhI9Z2D0pG.Fill is HatchFill)
                        {
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:blipFill dpi=\"0\" rotWithShape=\"1\">");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:blip r:embed=" + this.w98IUNMRZuB(base.rId) + " cstate=\"print\" />");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srcRect />");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:stretch>");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:fillRect />");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:stretch>");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:blipFill>");
                        }
                        else
                        {
                            if (!(this.HwhI9Z2D0pG.Fill is PathGradientFill))
                            {
                                throw new Exception("Unknown fill");
                            }
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:blipFill dpi=\"0\" rotWithShape=\"1\">");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:blip r:embed=" + this.w98IUNMRZuB(base.rId) + " cstate=\"print\" />");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srcRect />");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:stretch>");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:fillRect />");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:stretch>");
                            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:blipFill>");
                        }
                    }
                    else
                    {
                        GlassFill fill3 = this.HwhI9Z2D0pG.Fill as GlassFill;
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:gradFill flip=\"none\" rotWithShape=\"1\">");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:gsLst>");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:gs pos=\"0\">");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srgbClr val=" + this.OekIUs0ocux(fill3.Color) + ">");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:alpha val=\"50000\" />");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:srgbClr>");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:gs>");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:gs pos=\"50000\">");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srgbClr val=" + this.OekIUs0ocux(fill3.Color) + ">");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:alpha val=\"50000\" />");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:srgbClr>");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:gs>");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:gs pos=\"50001\">");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srgbClr val=" + this.OekIUs0ocux(fill3.Color) + " />");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:gs>");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:gs pos=\"100000\">");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:srgbClr val=" + this.OekIUs0ocux(fill3.Color) + " />");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:gs>");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:gsLst>");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:lin ang=" + this.TT9IULatIt6(0x5265c0L) + " scaled=\"1\" />");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:tileRect />");
                        w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:gradFill>");
                    }
                    break;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void xhRIUadCLSU(ReportComponentBase  )
        {
            this.HwhI9Z2D0pG =  ;
            this.TqgIUBnJfn9 = (ulong) (( .AbsLeft * 9523.81f) + this.YYfIU6sJgqn.LeftMargin);
            this.sjiIUyFc9vh = (ulong) (( .AbsTop * 9523.81f) + this.YYfIU6sJgqn.TopMargin);
            this.Bw9IUu8vw1M = (ulong) ( .Width * 9523.81f);
            if ( .Height < 0f)
            {
                this.mrsIUr2Jpxi = (ulong) -( .Height * 9523.81f);
                this.xwCIUJexu3B = true;
            }
            else
            {
                this.mrsIUr2Jpxi = (ulong) ( .Height * 9523.81f);
                this.xwCIUJexu3B = false;
            }
            if ( .Width < 0f)
            {
                this.Bw9IUu8vw1M = (ulong) -( .Width * 9523.81f);
                this.cvNIUc54QPo = true;
            }
            else
            {
                this.Bw9IUu8vw1M = (ulong) ( .Width * 9523.81f);
                this.cvNIUc54QPo = false;
            }
            if (this.Bw9IUu8vw1M == 0L)
            {
                this.Bw9IUu8vw1M = 0x634UL;
            }
            if (this.mrsIUr2Jpxi == 0L)
            {
                this.mrsIUr2Jpxi = 0x634UL;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string XTXIURVJDye(string  )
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

        public override string FileName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (!(this.HwhI9Z2D0pG is PictureObject) && (!(this.HwhI9Z2D0pG is BarcodeObject) && (!(this.HwhI9Z2D0pG is CheckBoxObject) && (!(this.HwhI9Z2D0pG is ZipCodeObject) && (!(this.HwhI9Z2D0pG is MSChartObject) && (!(this.HwhI9Z2D0pG is RichObject) && !(this.HwhI9Z2D0pG is TextObject)))))))
                {
                    throw new Exception("Cannot store object as image");
                }
                return this.n6YIUdN7GZF;
            }
        }

        public ReportComponentBase Object =>
            this.HwhI9Z2D0pG;
    }
}

