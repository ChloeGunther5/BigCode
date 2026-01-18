namespace FastReport.Export.Odf
{
    using BvhK1nP5wGFNfbTyi6x;
    using FastReport;
    using FastReport.Export;
    using FastReport.Utils;
    using kEUBsQGmxeV7HQxOXVZ;
    using ksPGAQdAwU01Arm0xUb;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;
    using UdOTIHPDru74eGci0d8;
    using UDVCqqf7l4GPQkmaFZk;

    public class ODFExport : ExportBase
    {
        private bool fNO2WFWgGwK = true;
        private IMwb4VdPQMPdd1XvOR1 lvE2WD6YmXg;
        private bool lhH2WqaQHD1 = true;
        private string QYy2WKStxaV = "FastReport";
        private int o4k2WaJIsBc = 0;
        private float uX72Wm24MO6;
        private float xWb2W004DL8;
        private float ExP2WPUcMlx;
        private float tmP2WHUbW1S;
        private bool JaI2WxnKbIG;
        private float FDR2WfVTWp8;
        private float c7u2WQgPy7d;
        private bool w0p2WdZ8axP;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string Bjp2Wj9qZO5() => 
            " xmlns:office=\"urn:oasis:names:tc:opendocument:xmlns:office:1.0\" xmlns:style=\"urn:oasis:names:tc:opendocument:xmlns:style:1.0\" xmlns:text=\"urn:oasis:names:tc:opendocument:xmlns:text:1.0\" xmlns:table=\"urn:oasis:names:tc:opendocument:xmlns:table:1.0\" xmlns:draw=\"urn:oasis:names:tc:opendocument:xmlns:drawing:1.0\" xmlns:fo=\"urn:oasis:names:tc:opendocument:xmlns:xsl-fo-compatible:1.0\" xmlns:xlink=\"http://www.w3.org/1999/xlink\" xmlns:dc=\"http://purl.org/dc/elements/1.1/\" xmlns:meta=\"urn:oasis:names:tc:opendocument:xmlns:meta:1.0\" xmlns:number=\"urn:oasis:names:tc:opendocument:xmlns:datastyle:1.0\" xmlns:svg=\"urn:oasis:names:tc:opendocument:xmlns:svg-compatible:1.0\" xmlns:chart=\"urn:oasis:names:tc:opendocument:xmlns:chart:1.0\" xmlns:dr3d=\"urn:oasis:names:tc:opendocument:xmlns:dr3d:1.0\" xmlns:math=\"http://www.w3.org/1998/Math/MathML\" xmlns:form=\"urn:oasis:names:tc:opendocument:xmlns:form:1.0\" xmlns:script=\"urn:oasis:names:tc:opendocument:xmlns:script:1.0\" xmlns:dom=\"http://www.w3.org/2001/xml-events\" xmlns:xforms=\"http://www.w3.org/2002/xforms\" xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cLb2WWKXXqc(Stream  )
        {
            C418fcGle5B61VhHYFl fl;
            ZipArchive archive = new ZipArchive();
            int num5 = 0;
            string str2 = (this.o4k2WaJIsBc == 0) ? "spreadsheet" : "text";
            this.jDf2WtxOeXU(archive, "mimetype", str2);
            this.gAL2WETjKHC(archive, "styles.xml");
            MemoryStream stream = new MemoryStream();
            this.rCl2WTKVABp(stream, "<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            this.YSg2WLv6nVl(stream, "<office:document-content ");
            this.YSg2WLv6nVl(stream, this.Bjp2Wj9qZO5());
            this.rCl2WTKVABp(stream, ">");
            this.rCl2WTKVABp(stream, "<office:scripts/>");
            this.PXx2W9T1eaQ(stream);
            this.rCl2WTKVABp(stream, "<office:automatic-styles>");
            this.gOI2WGSNWIm(stream);
            this.cpj2W3Wi2yk(stream);
            for (int i = 0; i < this.lvE2WD6YmXg.fT4EYtH1cq(); i++)
            {
                fl = this.lvE2WD6YmXg.fkECuOZTD5(i);
                this.rCl2WTKVABp(stream, "<style:style style:name=\"ce" + i.ToString() + "\" style:family=\"table-cell\" style:parent-style-name=\"Default\">");
                if (this.o4k2WaJIsBc == 0)
                {
                    this.YSg2WLv6nVl(stream, "<style:paragraph-properties ");
                    if (fl.PQBg2HKPXQ5() == HorzAlign.Left)
                    {
                        this.YSg2WLv6nVl(stream, "fo:text-align=\"start\" ");
                    }
                    if (fl.PQBg2HKPXQ5() == HorzAlign.Center)
                    {
                        this.YSg2WLv6nVl(stream, "fo:text-align=\"center\" ");
                    }
                    if (fl.PQBg2HKPXQ5() == HorzAlign.Right)
                    {
                        this.YSg2WLv6nVl(stream, "fo:text-align=\"end\" ");
                    }
                    if (fl.Padding.Left > 0)
                    {
                        this.YSg2WLv6nVl(stream, "fo:margin-left=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (((float) fl.Padding.Left) / 37.82f)) + "cm\" ");
                    }
                    if (fl.Padding.Right > 0)
                    {
                        this.YSg2WLv6nVl(stream, "fo:margin-right=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (((float) fl.Padding.Right) / 37.82f)) + "cm\" ");
                    }
                    if (fl.Padding.Top > 0)
                    {
                        this.YSg2WLv6nVl(stream, "fo:margin-top=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (((float) fl.Padding.Top) / 37.82f)) + "cm\" ");
                    }
                    if (fl.Padding.Bottom > 0)
                    {
                        this.YSg2WLv6nVl(stream, "fo:margin-bottom=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (((float) fl.Padding.Bottom) / 37.82f)) + "cm\" ");
                    }
                    this.rCl2WTKVABp(stream, "/>");
                    this.YSg2WLv6nVl(stream, "<style:text-properties style:font-name=\"" + fl.Font.Name + "\" fo:font-size=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) fl.Font.Size) + "pt\" ");
                    if ((fl.Font.Style & FontStyle.Underline) > FontStyle.Regular)
                    {
                        this.YSg2WLv6nVl(stream, "style:text-underline-style=\"solid\" style:text-underline-width=\"auto\" style:text-underline-color=\"font-color\" ");
                    }
                    if ((fl.Font.Style & FontStyle.Italic) > FontStyle.Regular)
                    {
                        this.YSg2WLv6nVl(stream, "fo:font-style=\"italic\" ");
                    }
                    if ((fl.Font.Style & FontStyle.Bold) > FontStyle.Regular)
                    {
                        this.YSg2WLv6nVl(stream, "fo:font-weight=\"bold\" ");
                    }
                    this.YSg2WLv6nVl(stream, "fo:color=\"" + w263TxfTVOCeGs55XTA.iaXIE1yRMo4(fl.TextColor) + "\"");
                    this.rCl2WTKVABp(stream, "/>");
                }
                this.HEU2WUI4yT0(fl, stream);
            }
            if (this.o4k2WaJIsBc == 1)
            {
                this.rCl2WTKVABp(stream, "<style:style style:name=\"pb\" style:family=\"paragraph\" />");
                for (int k = 0; k < this.lvE2WD6YmXg.fT4EYtH1cq(); k++)
                {
                    fl = this.lvE2WD6YmXg.fkECuOZTD5(k);
                    this.rCl2WTKVABp(stream, "<style:style style:name=\"p" + k.ToString() + "\" style:family=\"paragraph\" style:parent-style-name=\"Default\">");
                    this.YSg2WLv6nVl(stream, "<style:text-properties style:font-name=\"" + fl.Font.Name + "\" fo:font-size=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) fl.Font.Size) + "pt\" ");
                    if ((fl.Font.Style & FontStyle.Underline) > FontStyle.Regular)
                    {
                        this.YSg2WLv6nVl(stream, " style:text-underline-style=\"solid\" style:text-underline-width=\"auto\" style:text-underline-color=\"font-color\" ");
                    }
                    if ((fl.Font.Style & FontStyle.Italic) > FontStyle.Regular)
                    {
                        this.YSg2WLv6nVl(stream, " style:font-style=\"italic\" ");
                    }
                    if ((fl.Font.Style & FontStyle.Bold) > FontStyle.Regular)
                    {
                        this.YSg2WLv6nVl(stream, " style:font-weight=\"bold\" ");
                    }
                    this.rCl2WTKVABp(stream, " fo:color=\"" + w263TxfTVOCeGs55XTA.iaXIE1yRMo4(fl.TextColor) + "\"/>");
                    this.YSg2WLv6nVl(stream, "<style:paragraph-properties ");
                    if (fl.PQBg2HKPXQ5() == HorzAlign.Left)
                    {
                        this.YSg2WLv6nVl(stream, "fo:text-align=\"start\" ");
                    }
                    if (fl.PQBg2HKPXQ5() == HorzAlign.Center)
                    {
                        this.YSg2WLv6nVl(stream, "fo:text-align=\"center\" ");
                    }
                    if (fl.PQBg2HKPXQ5() == HorzAlign.Right)
                    {
                        this.YSg2WLv6nVl(stream, "fo:text-align=\"end\" ");
                    }
                    if (fl.Padding.Left > 0)
                    {
                        this.YSg2WLv6nVl(stream, "fo:margin-left=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (((float) fl.Padding.Left) / 37.82f)) + "cm\" ");
                    }
                    if (fl.Padding.Right > 0)
                    {
                        this.YSg2WLv6nVl(stream, "fo:margin-right=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (((float) fl.Padding.Right) / 37.82f)) + "cm\" ");
                    }
                    if (fl.Padding.Top > 0)
                    {
                        this.YSg2WLv6nVl(stream, "fo:margin-top=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (((float) fl.Padding.Top) / 37.82f)) + "cm\" ");
                    }
                    if (fl.Padding.Bottom > 0)
                    {
                        this.YSg2WLv6nVl(stream, "fo:margin-bottom=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (((float) fl.Padding.Bottom) / 37.82f)) + "cm\" ");
                    }
                    this.rCl2WTKVABp(stream, "/>");
                    this.rCl2WTKVABp(stream, "</style:style>");
                }
            }
            this.rCl2WTKVABp(stream, "<style:style style:name=\"gr1\" style:family=\"graphic\">");
            this.rCl2WTKVABp(stream, "<style:graphic-properties draw:stroke=\"none\" draw:fill=\"none\" draw:textarea-horizontal-align=\"left\" draw:textarea-vertical-align=\"top\" draw:color-mode=\"standard\" draw:luminance=\"0%\" draw:contrast=\"0%\" draw:gamma=\"100%\" draw:red=\"0%\" draw:green=\"0%\" draw:blue=\"0%\" fo:clip=\"rect(0cm 0cm 0cm 0cm)\" draw:image-opacity=\"100%\" style:mirror=\"none\"/>");
            this.rCl2WTKVABp(stream, "</style:style>");
            this.rCl2WTKVABp(stream, "</office:automatic-styles>");
            this.rCl2WTKVABp(stream, "<office:body>");
            this.rCl2WTKVABp(stream, "<office:spreadsheet>");
            this.rCl2WTKVABp(stream, "<table:table table:name=\"Table\" table:style-name=\"ta1\" table:print=\"false\">");
            for (int j = 1; j < this.lvE2WD6YmXg.Width; j++)
            {
                this.rCl2WTKVABp(stream, "<table:table-column table:style-name=\"co" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ((this.lvE2WD6YmXg.I5FCJIribH(j) - this.lvE2WD6YmXg.I5FCJIribH(j - 1)) / 37.82f)) + "\"/>");
            }
            int num9 = 0;
            while (num9 < (this.lvE2WD6YmXg.Height - 1))
            {
                this.rCl2WTKVABp(stream, "<table:table-row table:style-name=\"ro" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ((this.lvE2WD6YmXg.SAhCzPVACK(num9 + 1) - this.lvE2WD6YmXg.SAhCzPVACK(num9)) / 37.82f)) + "\">");
                int num10 = 0;
                while (true)
                {
                    if (num10 >= this.lvE2WD6YmXg.Width)
                    {
                        this.rCl2WTKVABp(stream, "</table:table-row>");
                        num9++;
                        break;
                    }
                    int num11 = this.lvE2WD6YmXg.kjCCrGAU8g(num10, num9);
                    if (num11 == -1)
                    {
                        this.YSg2WLv6nVl(stream, "<table:table-cell");
                        if (this.o4k2WaJIsBc == 1)
                        {
                            this.rCl2WTKVABp(stream, "><text:p text:style-name=\"pb\"/></table:table-cell>");
                        }
                        else
                        {
                            this.rCl2WTKVABp(stream, "/>");
                        }
                    }
                    else
                    {
                        F2sCl6Pmk3QkymV57UT mvut = this.lvE2WD6YmXg.Ua7Cc2bBei(num11);
                        if (mvut.iZX2Cu65Zlv() != 0)
                        {
                            this.YSg2WLv6nVl(stream, "<table:covered-table-cell table:style-name=\"ceb\"");
                            if (this.o4k2WaJIsBc == 1)
                            {
                                this.rCl2WTKVABp(stream, "><text:p text:style-name=\"pb\"/></table:covered-table-cell>");
                            }
                            else
                            {
                                this.rCl2WTKVABp(stream, "/>");
                            }
                        }
                        else
                        {
                            string str;
                            int num;
                            int num2;
                            int num3;
                            int num4;
                            mvut.WQq2CrFNC9i(1);
                            this.lvE2WD6YmXg.PXWjSlHW1M(num11, out num, out num2, out num3, out num4);
                            this.YSg2WLv6nVl(stream, "<table:table-cell table:style-name=\"ce" + mvut.H8C2CWsRuQF().ToString() + "\" ");
                            if (num3 > 1)
                            {
                                this.YSg2WLv6nVl(stream, "table:number-columns-spanned=\"" + num3.ToString() + "\" ");
                            }
                            if (num4 > 1)
                            {
                                this.YSg2WLv6nVl(stream, "table:number-rows-spanned=\"" + num4.ToString() + "\" ");
                            }
                            this.rCl2WTKVABp(stream, ">");
                            if (mvut.KKD2Cwmfk3E())
                            {
                                str = w263TxfTVOCeGs55XTA.exqIERoYeuq(mvut.Text, mvut.HtmlTags);
                                this.YSg2WLv6nVl(stream, "<text:p");
                                if (this.o4k2WaJIsBc == 1)
                                {
                                    this.YSg2WLv6nVl(stream, " text:style-name=\"p" + mvut.H8C2CWsRuQF().ToString() + "\"");
                                }
                                this.rCl2WTKVABp(stream, ">" + str + "</text:p>");
                            }
                            else if (mvut.Width > 0f)
                            {
                                num5++;
                                str = Config.FullTrust ? ".emf" : ".png";
                                archive.AddStream("Pictures/Pic" + num5.ToString() + str, mvut.mYu2jZYknf1());
                                if (this.o4k2WaJIsBc == 1)
                                {
                                    this.rCl2WTKVABp(stream, "<text:p>");
                                }
                                this.rCl2WTKVABp(stream, "<draw:frame draw:z-index=\"" + (num5 - 1).ToString() + "\" draw:name=\"Pictures" + num5.ToString() + "\" draw:style-name=\"gr1\" draw:text-style-name=\"P1\" svg:width=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (mvut.Width / 37.82f)) + "cm\" svg:height=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (mvut.Height / 37.82f)) + "cm\" svg:x=\"0cm\" svg:y=\"0cm\">");
                                this.rCl2WTKVABp(stream, "<draw:image xlink:href=\"Pictures/Pic" + num5.ToString() + str + "\" text:anchor-type=\"frame\" xlink:type=\"simple\" xlink:show=\"embed\" xlink:actuate=\"onLoad\"/>");
                                this.rCl2WTKVABp(stream, "</draw:frame>");
                                if (this.o4k2WaJIsBc == 1)
                                {
                                    this.rCl2WTKVABp(stream, "</text:p>");
                                }
                            }
                            this.rCl2WTKVABp(stream, "</table:table-cell>");
                        }
                    }
                    num10++;
                }
            }
            this.rCl2WTKVABp(stream, "</table:table>");
            this.rCl2WTKVABp(stream, "</office:spreadsheet>");
            this.rCl2WTKVABp(stream, "</office:body>");
            this.rCl2WTKVABp(stream, "</office:document-content>");
            archive.AddStream("content.xml", stream);
            this.rWK2WRn8FrL(archive, "META-INF/manifest.xml", num5, str2);
            this.LGb2WsD7ycZ(archive, "meta.xml", this.Creator);
            archive.SaveToStream(base.Stream);
            archive.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cpj2W3Wi2yk(Stream  )
        {
            List<string> list = new List<string>();
            for (int i = 0; i < (this.lvE2WD6YmXg.Height - 1); i++)
            {
                string item = w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ((this.lvE2WD6YmXg.SAhCzPVACK(i + 1) - this.lvE2WD6YmXg.SAhCzPVACK(i)) / 37.82f));
                if (list.IndexOf(item) == -1)
                {
                    list.Add(item);
                }
            }
            list.Sort();
            for (int j = 0; j < list.Count; j++)
            {
                this.rCl2WTKVABp( , "<style:style style:name=\"ro" + list[j] + "\" style:family=\"table-row\">");
                this.rCl2WTKVABp( , "<style:table-row-properties fo:break-before=\"auto\" style:row-height=\"" + list[j] + "cm\"/>");
                this.rCl2WTKVABp( , "</style:style>");
            }
            this.rCl2WTKVABp( , "<style:style style:name=\"ro_breaked\" style:family=\"table-row\">");
            this.rCl2WTKVABp( , "<style:table-row-properties fo:break-before=\"page\" style:row-height=\"0.001cm\"/>");
            this.rCl2WTKVABp( , "</style:style>");
            this.rCl2WTKVABp( , "<style:style style:name=\"ta1\" style:family=\"table\" style:master-page-name=\"PageDef\">");
            this.rCl2WTKVABp( , "<style:table-properties table:display=\"true\" style:writing-mode=\"lr-tb\"/>");
            this.rCl2WTKVABp( , "</style:style>");
            this.rCl2WTKVABp( , "<style:style style:name=\"ceb\" style:family=\"table-cell\" />");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            using (ReportPage page = base.GetPage(pageNo))
            {
                this.lvE2WD6YmXg.OyQjntXh2l(page);
                if (this.w0p2WdZ8axP)
                {
                    this.ExP2WPUcMlx = page.BottomMargin;
                    this.uX72Wm24MO6 = page.LeftMargin;
                    this.tmP2WHUbW1S = page.RightMargin;
                    this.xWb2W004DL8 = page.TopMargin;
                    this.FDR2WfVTWp8 = page.PaperWidth;
                    this.c7u2WQgPy7d = page.PaperHeight;
                    this.JaI2WxnKbIG = page.Landscape;
                    this.w0p2WdZ8axP = false;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            this.lvE2WD6YmXg.LAJjiqjpD5();
            this.cLb2WWKXXqc(base.Stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gAL2WETjKHC(ZipArchive  , string  )
        {
            MemoryStream stream = new MemoryStream();
            this.rCl2WTKVABp(stream, "<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            this.YSg2WLv6nVl(stream, "<office:document-styles ");
            this.YSg2WLv6nVl(stream, this.Bjp2Wj9qZO5());
            this.rCl2WTKVABp(stream, ">");
            this.rCl2WTKVABp(stream, "<office:automatic-styles>");
            this.rCl2WTKVABp(stream, "<style:page-layout style:name=\"pm1\">");
            string[] strArray = new string[] { "<style:page-layout-properties fo:page-width=\"", w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (this.FDR2WfVTWp8 / 10f)), "cm\" fo:page-height=\"", w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (this.c7u2WQgPy7d / 10f)), "cm\" fo:margin-top=\"", w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (this.xWb2W004DL8 / 10f)), "cm\" fo:margin-bottom=\"", w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (this.ExP2WPUcMlx / 10f)), "cm\" fo:margin-left=\"" };
            strArray[9] = w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (this.uX72Wm24MO6 / 10f));
            strArray[10] = "cm\" fo:margin-right=\"";
            strArray[11] = w263TxfTVOCeGs55XTA.u4RIEiciERA((double) (this.tmP2WHUbW1S / 10f));
            strArray[12] = "cm\"/>";
            this.rCl2WTKVABp(stream, string.Concat(strArray));
            this.rCl2WTKVABp(stream, "</style:page-layout>");
            this.rCl2WTKVABp(stream, "</office:automatic-styles>");
            this.rCl2WTKVABp(stream, "<office:master-styles>");
            this.rCl2WTKVABp(stream, "<style:master-page style:name=\"PageDef\" style:page-layout-name=\"pm1\">");
            this.rCl2WTKVABp(stream, "<style:header style:display=\"false\"/>");
            this.rCl2WTKVABp(stream, "<style:footer style:display=\"false\"/>");
            this.rCl2WTKVABp(stream, "</style:master-page>");
            this.rCl2WTKVABp(stream, "</office:master-styles>");
            this.rCl2WTKVABp(stream, "</office:document-styles>");
             .AddStream( , stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gOI2WGSNWIm(Stream  )
        {
            List<string> list = new List<string>();
            for (int i = 1; i < this.lvE2WD6YmXg.Width; i++)
            {
                string item = w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ((this.lvE2WD6YmXg.I5FCJIribH(i) - this.lvE2WD6YmXg.I5FCJIribH(i - 1)) / 37.82f));
                if (list.IndexOf(item) == -1)
                {
                    list.Add(item);
                }
            }
            list.Sort();
            for (int j = 0; j < list.Count; j++)
            {
                this.rCl2WTKVABp( , "<style:style style:name=\"co" + list[j] + "\" style:family=\"table-column\">");
                this.rCl2WTKVABp( , "<style:table-column-properties fo:break-before=\"auto\" style:column-width=\"" + list[j] + "cm\"/>");
                this.rCl2WTKVABp( , "</style:style>");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HEU2WUI4yT0(C418fcGle5B61VhHYFl  , Stream  )
        {
            this.YSg2WLv6nVl( , "<style:table-cell-properties fo:background-color=\"" + w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .FillColor) + "\" style:repeat-content=\"false\" fo:wrap-option=\"wrap\" ");
            if ( .Angle > 0)
            {
                this.YSg2WLv6nVl( , "style:rotation-angle=\"" + (360 -  .Angle).ToString() + "\" style:rotation-align=\"none\" ");
            }
            if ( .sGPg2mRUEF0() == VertAlign.Center)
            {
                this.YSg2WLv6nVl( , "style:vertical-align=\"middle\" ");
            }
            if ( .sGPg2mRUEF0() == VertAlign.Top)
            {
                this.YSg2WLv6nVl( , "style:vertical-align=\"top\" ");
            }
            if ( .sGPg2mRUEF0() == VertAlign.Bottom)
            {
                this.YSg2WLv6nVl( , "style:vertical-align=\"bottom\" ");
            }
            if (( .Border.Lines & BorderLines.Left) > BorderLines.None)
            {
                this.YSg2WLv6nVl( , "fo:border-left=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ( .Border.Width / 37.82f)) + "cm " + this.lQW2WCi4h4c( .Border.Style) + " " + w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .Border.Color) + "\" ");
            }
            if (( .Border.Lines & BorderLines.Right) > BorderLines.None)
            {
                this.YSg2WLv6nVl( , "fo:border-right=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ( .Border.Width / 37.82f)) + "cm " + this.lQW2WCi4h4c( .Border.Style) + " " + w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .Border.Color) + "\" ");
            }
            if (( .Border.Lines & BorderLines.Top) > BorderLines.None)
            {
                this.YSg2WLv6nVl( , "fo:border-top=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ( .Border.Width / 37.82f)) + "cm " + this.lQW2WCi4h4c( .Border.Style) + " " + w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .Border.Color) + "\" ");
            }
            if (( .Border.Lines & BorderLines.Bottom) > BorderLines.None)
            {
                this.YSg2WLv6nVl( , "fo:border-bottom=\"" + w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ( .Border.Width / 37.82f)) + "cm " + this.lQW2WCi4h4c( .Border.Style) + " " + w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .Border.Color) + "\" ");
            }
            this.rCl2WTKVABp( , "/>");
            this.rCl2WTKVABp( , "</style:style>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string hUI2WeI1hAX(int  , int  ) => 
            ((char) (  + 0x41)) + (  + 1).ToString();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jDf2WtxOeXU(ZipArchive  , string  , string  )
        {
            MemoryStream stream = new MemoryStream();
            this.YSg2WLv6nVl(stream, "application/vnd.oasis.opendocument." +  );
             .AddStream( , stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LGb2WsD7ycZ(ZipArchive  , string  , string  )
        {
            StringBuilder builder = new StringBuilder(570);
            builder.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            builder.Append("<office:document-meta xmlns:office=\"urn:oasis:names:tc:opendocument:xmlns:office:1.0\" ").Append("xmlns:xlink=\"http://www.w3.org/1999/xlink\" ").Append("xmlns:dc=\"http://purl.org/dc/elements/1.1/\" ").AppendLine("xmlns:meta=\"urn:oasis:names:tc:opendocument:xmlns:meta:1.0\">");
            builder.AppendLine("  <office:meta>");
            builder.Append("    <meta:generator>fast-report.com/Fast Report.NET/build:").Append(Config.Version).AppendLine("</meta:generator>");
            builder.Append("    <meta:initial-creator>").Append(w263TxfTVOCeGs55XTA.kE0IEtOARbc( , false)).AppendLine("</meta:initial-creator>");
            builder.Append("    <meta:creation-date>").Append(DateTime.Now.Date.ToShortDateString()).Append("T").Append(DateTime.Now.TimeOfDay.ToString()).AppendLine("</meta:creation-date>");
            builder.AppendLine("  </office:meta>");
            builder.AppendLine("</office:document-meta>");
            MemoryStream stream = new MemoryStream();
            this.YSg2WLv6nVl(stream, builder.ToString());
             .AddStream( , stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int LJJ2Wboq3aH() => 
            this.o4k2WaJIsBc;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string lQW2WCi4h4c(LineStyle  ) => 
            (  != LineStyle.Double) ? "solid" : "double";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PXx2W9T1eaQ(Stream  )
        {
            List<string> list = new List<string>();
            for (int i = 0; i < this.lvE2WD6YmXg.fT4EYtH1cq(); i++)
            {
                C418fcGle5B61VhHYFl fl = this.lvE2WD6YmXg.fkECuOZTD5(i);
                if ((fl.Font != null) && (list.IndexOf(fl.Font.Name) == -1))
                {
                    list.Add(fl.Font.Name);
                }
            }
            this.rCl2WTKVABp( , "<office:font-face-decls>");
            list.Sort();
            for (int j = 0; j < list.Count; j++)
            {
                this.rCl2WTKVABp( , "<style:font-face style:name=\"" + list[j] + "\" svg:font-family=\"&apos;" + list[j] + "&apos;\" style:font-pitch=\"variable\"/>");
            }
            this.rCl2WTKVABp( , "</office:font-face-decls>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rCl2WTKVABp(Stream  , string  )
        {
            byte[] bytes = Encoding.UTF8.GetBytes( );
             .Write(bytes, 0, bytes.Length);
             .WriteByte(13);
             .WriteByte(10);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rWK2WRn8FrL(ZipArchive  , string  , int  , string  )
        {
            MemoryStream stream = new MemoryStream();
            this.rCl2WTKVABp(stream, "<?xml version=\"1.0\" encoding=\"utf-8\"?>");
            this.rCl2WTKVABp(stream, "<manifest:manifest xmlns:manifest=\"urn:oasis:names:tc:opendocument:xmlns:manifest:1.0\">");
            this.rCl2WTKVABp(stream, "  <manifest:file-entry manifest:media-type=\"application/vnd.oasis.opendocument." +   + "\" manifest:full-path=\"/\"/>");
            this.rCl2WTKVABp(stream, "  <manifest:file-entry manifest:media-type=\"text/xml\" manifest:full-path=\"content.xml\"/>");
            this.rCl2WTKVABp(stream, "  <manifest:file-entry manifest:media-type=\"text/xml\" manifest:full-path=\"content.xml\"/>");
            this.rCl2WTKVABp(stream, "  <manifest:file-entry manifest:media-type=\"text/xml\" manifest:full-path=\"styles.xml\"/>");
            this.rCl2WTKVABp(stream, "  <manifest:file-entry manifest:media-type=\"text/xml\" manifest:full-path=\"meta.xml\"/>");
            string str = Config.FullTrust ? ".emf" : ".png";
            for (int i = 1; i <=  ; i++)
            {
                this.rCl2WTKVABp(stream, "  <manifest:file-entry  manifest:media-type=\"image\" manifest:full-path=\"Pictures/Pic" + i.ToString() + str + "\"/>");
            }
            this.rCl2WTKVABp(stream, "</manifest:manifest>");
             .AddStream( , stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteBool("Wysiwyg", this.Wysiwyg);
            writer.WriteBool("PageBreaks", this.PageBreaks);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (B1GHAbPusCmH7fY06pG pg = new B1GHAbPusCmH7fY06pG())
            {
                pg.Init(this);
                return (pg.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            this.lvE2WD6YmXg = new IMwb4VdPQMPdd1XvOR1();
            if (this.lhH2WqaQHD1)
            {
                this.lvE2WD6YmXg.Dn5E5wQpQW(0.5f);
            }
            else
            {
                this.lvE2WD6YmXg.Dn5E5wQpQW(10f);
            }
            this.lvE2WD6YmXg.u7vEMDljGI(true);
            this.lvE2WD6YmXg.Nf7E7QlLaI(true);
            this.lvE2WD6YmXg.jvmEOeK7D5(true);
            this.lvE2WD6YmXg.Report = base.Report;
            this.lvE2WD6YmXg.nrpEZO2i7v(400f);
            this.lvE2WD6YmXg.HkME9FpnIx(true);
            this.lvE2WD6YmXg.KX4jc6U37C(base.ShowProgress);
            this.w0p2WdZ8axP = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void t952WwpPd76(int value)
        {
            this.o4k2WaJIsBc = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YSg2WLv6nVl(Stream  , string  )
        {
            byte[] bytes = Encoding.UTF8.GetBytes( );
             .Write(bytes, 0, bytes.Length);
        }

        public bool PageBreaks
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fNO2WFWgGwK;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fNO2WFWgGwK = value;
        }

        public bool Wysiwyg
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lhH2WqaQHD1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lhH2WqaQHD1 = value;
        }

        public string Creator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.QYy2WKStxaV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.QYy2WKStxaV = value;
        }
    }
}

