namespace OfuXoHfZyQQaX8ySa2V
{
    using CrRyL2fDVMMU3wOl8p5;
    using FastReport;
    using FastReport.Barcode;
    using FastReport.Export.OoXML;
    using FastReport.MSChart;
    using FastReport.Table;
    using FastReport.Utils;
    using i6tCcVfKwXPRYdKnMQ0;
    using kVrw81JMLqt8pm2Fxkd;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using UDVCqqf7l4GPQkmaFZk;
    using viLCXVfi7Egr2O9i2Q8;

    internal class ABr7t5fNM3EsP2JQ0vw : swB4ykfUqhy6IahUpgD
    {
        public Dictionary<string, Vnb3VRfuqka3vF2HLhr> yXrI966vATx;
        private int LKtI9BpErko;
        private int VnSI9yluXDs;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ABr7t5fNM3EsP2JQ0vw(PowerPoint2007Export  ) : base( )
        {
            int num;
            int num2;
            this.yXrI966vATx = new Dictionary<string, Vnb3VRfuqka3vF2HLhr>();
            base.BXhI9sGF5qE.csjIGOX6x9j(num = base.BXhI9sGF5qE.QcgIG1JYZo1() + 1);
            this.LKtI9BpErko = num;
            base.BXhI9sGF5qE.aswIGLsTtlI(num2 = base.BXhI9sGF5qE.ATiIGNAtaES() + 1);
            this.VnSI9yluXDs = num2;
            this.id = 1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void BRBI9aZdV8x(PowerPoint2007Export  , ReportPage  )
        {
            int num = 0;
            foreach (pFGqQKfE4v6KcT6HkRA kra1 in  .AO4IG8Rd5rp())
            {
                base.PGW2Flfh8Wk(++num,  .AO4IG8Rd5rp()[0] as pFGqQKfE4v6KcT6HkRA);
            }
            MemoryStream stream = new MemoryStream();
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:sld xmlns:a=\"http://schemas.openxmlformats.org/drawingml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\" xmlns:p=\"http://schemas.openxmlformats.org/presentationml/2006/main\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:cSld>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:spTree>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:nvGrpSpPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:cNvPr id=\"1\" name=\"\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:cNvGrpSpPr />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:nvPr />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:nvGrpSpPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<p:grpSpPr>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<a:xfrm>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<a:off x=\"0\" y=\"0\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<a:ext cx=\"0\" cy=\"0\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<a:chOff x=\"0\" y=\"0\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<a:chExt cx=\"0\" cy=\"0\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</a:xfrm>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:grpSpPr>");
            if ( .Watermark.Enabled && ! .Watermark.ShowTextOnTop)
            {
                this.FMRI9mcQAWj(stream,  );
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
                            this.wnrI9KV6CYf(stream, base3 as TableBase);
                        }
                        else if (base3 is TextObject)
                        {
                            this.uBKI9b8n7J7(stream, ++num, base3 as TextObject);
                        }
                        else if (base3 is BandBase)
                        {
                            this.cNFI9WVW8Pa(stream, base3 as BandBase);
                        }
                        else if (base3 is LineObject)
                        {
                            this.EHaI9wLvrt6(stream, base3 as LineObject);
                        }
                        else if (base3 is ShapeObject)
                        {
                            this.qwLI9e9Y7iu(stream, base3 as ShapeObject);
                        }
                        else if (base3 is PictureObject)
                        {
                            this.yvlI9qywuKp(stream, ++num, base3 as PictureObject, "ppt/media/image");
                        }
                        else if (base3 is BarcodeObject)
                        {
                            this.yvlI9qywuKp(stream, ++num, base3, "ppt/media/BarcodeImage");
                        }
                        else if (base3 is ZipCodeObject)
                        {
                            this.yvlI9qywuKp(stream, ++num, base3, "ppt/media/ZipCodeImage");
                        }
                        else if (base3 is MSChartObject)
                        {
                            this.yvlI9qywuKp(stream, ++num, base3, "ppt/media/MSChartImage");
                        }
                        else if (base3 is RichObject)
                        {
                            this.yvlI9qywuKp(stream, ++num, base3, "ppt/media/RichTextImage");
                        }
                        else if (base3 is CheckBoxObject)
                        {
                            this.LiSI9DVnCF5(stream, num, base3 as CheckBoxObject, out num);
                        }
                        else if (base3 != null)
                        {
                            this.yvlI9qywuKp(stream, ++num, base3, "ppt/media/FixMeImage");
                        }
                    }
                }
            }
            if ( .Watermark.Enabled &&  .Watermark.ShowTextOnTop)
            {
                this.FMRI9mcQAWj(stream,  );
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:spTree>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:cSld>");
            base.Po1I9O9HJpi(stream);
            w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</p:sld>");
            stream.Position = 0L;
             .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J(this.FileName), stream);
            base.L4B2FAxiUB0( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cNFI9WVW8Pa(Stream  , BandBase  )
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
                    this.uBKI9b8n7J7( , 0, obj2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EHaI9wLvrt6(Stream  , LineObject  )
        {
            Vnb3VRfuqka3vF2HLhr lhr = new Vnb3VRfuqka3vF2HLhr(this.id + 1, 0, "LineObject " + this.id,  , base.BXhI9sGF5qE);
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:cxnSp>");
            lhr.ob9IUbd4wqN( );
            if ( .Diagonal)
            {
                lhr.enaIUGU4RbC( , "line");
            }
            else
            {
                lhr.enaIUGU4RbC( , "straightConnector1");
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:style>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:lnRef idx=\"1\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:schemeClr val=\"accent1\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:lnRef>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:fillRef idx=\"0\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:schemeClr val=\"accent1\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:fillRef>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:effectRef idx=\"0\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:schemeClr val=\"accent1\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:effectRef>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:fontRef idx=\"minor\">");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<a:schemeClr val=\"tx1\" />");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</a:fontRef>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:style>");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:cxnSp>");
            this.id++;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ulong EN8I99ybTxf(float  ) => 
            (ulong) (  * 9523.81f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK() => 
            "application/vnd.openxmlformats-officedocument.presentationml.slide+xml";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FMRI9mcQAWj(Stream  , ReportPage  )
        {
            TextObject obj2 =  .Watermark.PPA22dql5xh();
            if (obj2 != null)
            {
                RectangleF ef = new RectangleF( .LeftMargin * 3f,  .TopMargin * 3f,  .PaperWidth * 3f,  .PaperHeight * 3f);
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
                this.uBKI9b8n7J7( , 0, obj2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void hreI9QqceEu(int  )
        {
            base.BXhI9sGF5qE.qLVIGY3Jurd( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void i7vI93xUWT3()
        {
            int num;
            base.BXhI9sGF5qE.csjIGOX6x9j(1);
            this.LKtI9BpErko = 1;
            base.BXhI9sGF5qE.aswIGLsTtlI(num = 0x100);
            this.VnSI9yluXDs = num;
            base.BXhI9sGF5qE.tXZIGmykaJs = 0x80000000;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LiSI9DVnCF5(Stream  , int  , CheckBoxObject  , out int  )
        {
            Vnb3VRfuqka3vF2HLhr lhr;
            string key =  .Name +  .Checked.ToString();
            if (this.yXrI966vATx.ContainsKey(key))
            {
                lhr = this.yXrI966vATx[key];
                lhr.xhRIUadCLSU( );
            }
            else
            {
                 ++;
                lhr = this.S6XI9htpgKE( ,  , "ppt/media/Checkbox", false);
                base.PGW2Flfh8Wk( , lhr);
                this.yXrI966vATx.Add(key, lhr);
            }
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:pic>");
            lhr.LoFIU3sWmVY( , this.id);
            lhr.l3VIUwWt4GX( );
            lhr.enaIUGU4RbC( , "rect");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:pic>");
              =  ;
            this.id++;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qwLI9e9Y7iu(Stream  , ShapeObject  )
        {
            string str;
            Vnb3VRfuqka3vF2HLhr lhr = new Vnb3VRfuqka3vF2HLhr(this.id + 1, 0,  .ToString() + " " + this.id,  , base.BXhI9sGF5qE);
            switch ( .Shape)
            {
                case ShapeKind.Rectangle:
                    str = "rect";
                    break;

                case ShapeKind.RoundRectangle:
                    str = "roundRect";
                    break;

                case ShapeKind.Ellipse:
                    str = "ellipse";
                    break;

                case ShapeKind.Triangle:
                    str = "triangle";
                    break;

                case ShapeKind.Diamond:
                    str = "diamond";
                    break;

                default:
                    throw new Exception("Unsupported shape kind");
            }
            using (Font font = new Font("system", 8f))
            {
                lhr.oN5IUhgarkx();
                lhr.C4wIUF20wGa(font,  .FillColor, null);
                lhr.hZAIUDxpuYw();
            }
            base.uepI91LmkD0( , lhr, str, this.id);
            this.id += 8;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Vnb3VRfuqka3vF2HLhr rq6I9FLIh1C(ReportComponentBase  , int  , string  , bool  , float  )
        {
            base.BXhI9sGF5qE.qLVIGY3Jurd(base.BXhI9sGF5qE.JGPIGpY4YRM() + 1);
            string str = "png";
            ImageFormat png = ImageFormat.Png;
            if (base.BXhI9sGF5qE.ImageFormat == PptImageFormat.Jpeg)
            {
                str = "jpg";
                png = ImageFormat.Jpeg;
            }
            string fileName =   + base.BXhI9sGF5qE.JGPIGpY4YRM().ToString() + "." + str;
            using (Image image = new Bitmap((int) Math.Round((double) ( .Width *  )), (int) Math.Round((double) ( .Height *  ))))
            {
                using (Graphics graphics = Graphics.FromImage(image))
                {
                    using (GraphicCache cache = new GraphicCache())
                    {
                        graphics.TranslateTransform(- .AbsLeft *  , - .AbsTop *  );
                        if ( )
                        {
                            graphics.Clear(Color.White);
                        }
                         .Draw(new FRPaintEventArgs(graphics,  ,  , cache));
                        MemoryStream stream = new MemoryStream();
                        image.Save(stream, png);
                        stream.Position = 0L;
                        base.BXhI9sGF5qE.dr12FfqwiY9().AddStream(fileName, stream);
                    }
                }
            }
            return new Vnb3VRfuqka3vF2HLhr(this.id + 1,  , fileName,  , base.BXhI9sGF5qE);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Vnb3VRfuqka3vF2HLhr S6XI9htpgKE(ReportComponentBase  , int  , string  , bool  ) => 
            this.rq6I9FLIh1C( ,  ,  ,  , 1f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int sqMI9HiyL7t() => 
            this.VnSI9yluXDs;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uBKI9b8n7J7(Stream  , int  , TextObject  )
        {
            Vnb3VRfuqka3vF2HLhr lhr;
            if (( .Fill is HatchFill) || ( .Fill is PathGradientFill))
            {
                string text =  .Text;
                 .Text = "";
                lhr = this.S6XI9htpgKE( ,  , "ppt/media/HatchFill", false);
                base.PGW2Flfh8Wk( , lhr);
                 .Text = text;
            }
            else
            {
                lhr = new Vnb3VRfuqka3vF2HLhr(this.id + 1, 0, "TextBox " + this.id,  , base.BXhI9sGF5qE);
            }
            float num = 96f / ((float) FNF0rwJJ4ldsuMELpeu.zb3ISUQC81X());
            using (Graphics graphics = Graphics.FromHwnd(IntPtr.Zero))
            {
                using (Font font = new Font( .Font.Name,  .Font.Size * num,  .Font.Style))
                {
                    using (GraphicCache cache = new GraphicCache())
                    {
                        RectangleF ef = new RectangleF( .AbsLeft +  .Padding.Left,  .AbsTop +  .Padding.Top,  .Width -  .Padding.Horizontal,  .Height -  .Padding.Vertical);
                        WVkqXOJp4YCsooDZ2vT vt = new WVkqXOJp4YCsooDZ2vT( .Text, graphics, font, cache.GetBrush( .TextColor), null, ef,  .AaB2ZuNyGyK(cache, 0),  .HorzAlign,  .VertAlign,  .LineHeight,  .Angle,  .FontWidthRatio,  .ForceJustify,  .Wysiwyg,  .HtmlTags, true);
                        int height = font.Height;
                        if (vt.t1UIOWMdg0m().Count == 0)
                        {
                            lhr.oN5IUhgarkx();
                            lhr.C4wIUF20wGa(font,  .TextColor, null);
                            lhr.hZAIUDxpuYw();
                        }
                        else
                        {
                            foreach (WVkqXOJp4YCsooDZ2vT.dtkchDJUM11tCf3B7rl cfbrl in vt.t1UIOWMdg0m())
                            {
                                lhr.oN5IUhgarkx();
                                foreach (WVkqXOJp4YCsooDZ2vT.KNkMvwJimxeAYxX9FAE xxfae in cfbrl.CGoIvUVYxv1())
                                {
                                    foreach (WVkqXOJp4YCsooDZ2vT.HaRnGyJXiC35KvvhNjd njd in xxfae.Fo8IvPBmYi0())
                                    {
                                        if (!vt.HtmlTags)
                                        {
                                            lhr.C4wIUF20wGa(font,  .TextColor, njd.Text);
                                            continue;
                                        }
                                        foreach (WVkqXOJp4YCsooDZ2vT.zlXyTUJE5d6ThKkfWU4 fwu in njd.KcPINNNQDNd())
                                        {
                                            using (Font font2 = fwu.HQmINFYrFeM())
                                            {
                                                lhr.C4wIUF20wGa(font2, fwu.Style.Color, fwu.Text);
                                            }
                                        }
                                    }
                                }
                                lhr.hZAIUDxpuYw();
                            }
                        }
                    }
                }
            }
            base.uepI91LmkD0( , lhr, "rect", this.id);
            this.id += 6;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int VtjI9fBSRV6() => 
            base.BXhI9sGF5qE.JGPIGpY4YRM();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY() => 
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/slide";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wnrI9KV6CYf(Stream  , TableBase  )
        {
            using (TextObject obj2 = new TextObject())
            {
                obj2.Left =  .AbsLeft;
                obj2.Top =  .AbsTop;
                float num = 0f;
                int num2 = 0;
                while (true)
                {
                    if (num2 >=  .ColumnCount)
                    {
                        obj2.Width = (num <  .Width) ? num :  .Width;
                        obj2.Height =  .Height;
                        obj2.Fill =  .Fill;
                        obj2.Text = "";
                        this.uBKI9b8n7J7( , 0, obj2);
                        float num3 = 0f;
                        int num4 = 0;
                        while (true)
                        {
                            if (num4 >=  .Columns.Count)
                            {
                                obj2.Fill = new SolidFill();
                                obj2.Border =  .Border;
                                this.uBKI9b8n7J7( , 0, obj2);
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
                                    this.uBKI9b8n7J7( , 0, cell);
                                }
                                num5 +=  .Rows[num6].Height;
                                num6++;
                            }
                        }
                        break;
                    }
                    num +=  [num2, 0].Width;
                    num2++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ulong XHEI9GO4soA(float  ) => 
            (ulong) (  * 9523.81f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yvlI9qywuKp(Stream  , int  , ReportComponentBase  , string  )
        {
            Vnb3VRfuqka3vF2HLhr lhr = this.rq6I9FLIh1C( ,  ,  , !(  is PictureObject), 3f);
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "<p:pic>");
            lhr.LoFIU3sWmVY( , base.BXhI9sGF5qE.JGPIGpY4YRM());
            lhr.l3VIUwWt4GX( );
            lhr.enaIUGU4RbC( , "rect");
            w263TxfTVOCeGs55XTA.U70IEEOthpL( , "</p:pic>");
            base.PGW2Flfh8Wk( , lhr);
            this.id++;
        }

        public override string FileName =>
            "ppt/slides/slide" + this.LKtI9BpErko + ".xml";

        private int id
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.BXhI9sGF5qE.UBUIGagq0DV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.BXhI9sGF5qE.UBUIGagq0DV = value;
        }
    }
}

