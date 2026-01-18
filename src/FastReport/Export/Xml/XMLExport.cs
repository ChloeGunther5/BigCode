namespace FastReport.Export.Xml
{
    using BvhK1nP5wGFNfbTyi6x;
    using F9gr7jALgApCmISdlKS;
    using FastReport;
    using FastReport.Export;
    using FastReport.Format;
    using FastReport.Utils;
    using kEUBsQGmxeV7HQxOXVZ;
    using ksPGAQdAwU01Arm0xUb;
    using System;
    using System.Drawing;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Windows.Forms;
    using UDVCqqf7l4GPQkmaFZk;

    public class XMLExport : ExportBase
    {
        private float cWMIgckJEnd = 1.376f;
        private float dxPIgJaIowb = 1.376f;
        private float gtoIgzgceFe = 25.4f;
        private int Wi6IVZh2sSx = 0x199;
        private bool tjSIV2D9INP = true;
        private IMwb4VdPQMPdd1XvOR1 s2FIVIQnVl5;
        private bool sGIIVgQNG2y = true;
        private string QchIVVJl4df = "FastReport";
        private bool YIBIVoKFdbT;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BXeIgfnU8JA(Stream  , StringBuilder  )
        {
            byte[] bytes = Encoding.UTF8.GetBytes( .ToString());
             .Write(bytes, 0, bytes.Length);
             .Length = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string cQYIgyiFUeu(C418fcGle5B61VhHYFl  )
        {
            StringBuilder builder = new StringBuilder(0x80);
            builder.Append("<Font ss:FontName=\"").Append( .Font.Name).Append("\" ss:Size=\"").Append(w263TxfTVOCeGs55XTA.u4RIEiciERA((double)  .Font.Size)).Append("\" ss:Color=\"").Append(w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .TextColor)).Append("\" ").Append((( .Font.Style & FontStyle.Bold) > FontStyle.Regular) ? "ss:Bold=\"1\" " : string.Empty).Append((( .Font.Style & FontStyle.Italic) > FontStyle.Regular) ? "ss:Italic=\"1\" " : string.Empty).Append((( .Font.Style & FontStyle.Underline) > FontStyle.Regular) ? "ss:Underline=\"Single\" " : string.Empty).Append("/>");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string crdIgQ6qpQ1(C418fcGle5B61VhHYFl  )
        {
            StringBuilder builder = new StringBuilder(0x80);
            builder.AppendLine("<Borders>");
            if (( .Border.Lines & BorderLines.Left) > BorderLines.None)
            {
                builder.Append("<Border ss:Position=\"Left\" ").Append("ss:LineStyle=\"").AppendFormat(this.FRuIgdZy5IQ( .Border.LeftLine.Style), new object[0]).Append("\" ").Append("ss:Weight=\"").Append(this.gj6IguBc6Ls( .Border.LeftLine.Width)).Append("\" ").Append("ss:Color=\"").Append(w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .Border.LeftLine.Color)).AppendLine("\"/>");
            }
            if (( .Border.Lines & BorderLines.Top) > BorderLines.None)
            {
                builder.Append("<Border ss:Position=\"Top\" ").Append("ss:LineStyle=\"").AppendFormat(this.FRuIgdZy5IQ( .Border.TopLine.Style), new object[0]).Append("\" ").Append("ss:Weight=\"").Append(this.gj6IguBc6Ls( .Border.TopLine.Width)).Append("\" ").Append("ss:Color=\"").Append(w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .Border.TopLine.Color)).AppendLine("\"/>");
            }
            if (( .Border.Lines & BorderLines.Bottom) > BorderLines.None)
            {
                builder.AppendLine("<Border ss:Position=\"Bottom\" ").Append("ss:LineStyle=\"").AppendFormat(this.FRuIgdZy5IQ( .Border.BottomLine.Style), new object[0]).Append("\" ").Append("ss:Weight=\"").Append(this.gj6IguBc6Ls( .Border.BottomLine.Width)).Append("\" ").Append("ss:Color=\"").Append(w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .Border.BottomLine.Color)).AppendLine("\"/>");
            }
            if (( .Border.Lines & BorderLines.Right) > BorderLines.None)
            {
                builder.AppendLine("<Border ss:Position=\"Right\" ").Append("ss:LineStyle=\"").AppendFormat(this.FRuIgdZy5IQ( .Border.RightLine.Style), new object[0]).Append("\" ").Append("ss:Weight=\"").Append(this.gj6IguBc6Ls( .Border.RightLine.Width)).Append("\" ").Append("ss:Color=\"").Append(w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .Border.RightLine.Color)).AppendLine("\"/>");
            }
            builder.Append("</Borders>");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ExportPage(int pageNo)
        {
            using (ReportPage page = base.GetPage(pageNo))
            {
                this.s2FIVIQnVl5.OyQjntXh2l(page);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Finish()
        {
            this.s2FIVIQnVl5.LAJjiqjpD5();
            MyRes res = new MyRes("Export,Misc");
            if (base.ShowProgress)
            {
                Config.ReportSettings.s4q23deTZ5J(base.Report, res.Get("SaveFile"));
            }
            this.PXWIgxvKiOQ(base.Stream);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string FRuIgdZy5IQ(LineStyle  )
        {
            switch ( )
            {
                case LineStyle.Dash:
                    return "Dash";

                case LineStyle.Dot:
                    return "Dot";

                case LineStyle.DashDot:
                    return "DashDot";

                case LineStyle.DashDotDot:
                    return "DashDotDot";

                case LineStyle.Double:
                    return "Double";
            }
            return "Continuous";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFileFilter() => 
            new MyRes("FileFilters").Get("XlsFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string gj6IguBc6Ls(float  )
        {
            float num =   * this.cWMIgckJEnd;
            return ((int) Math.Round((num > 3f) ? ((double) 3f) : ((double) num))).ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string h9AIg6sEFjQ(C418fcGle5B61VhHYFl  )
        {
            StringBuilder builder = new StringBuilder(0x40);
            builder.Append("<Alignment ").Append(this.XJjIgHsklYv( .PQBg2HKPXQ5(),  .sGPg2mRUEF0(),  .Angle)).Append(" ss:WrapText=\"1\" ").Append((( .Angle <= 0) || ( .Angle > 90)) ? string.Empty : ("ss:Rotate=\"" + - .Angle.ToString() + "\"")).Append((( .Angle <= 90) || ( .Angle > 180)) ? string.Empty : ("ss:Rotate=\"" + (180 -  .Angle).ToString() + "\"")).Append((( .Angle <= 180) || ( .Angle >= 270)) ? string.Empty : ("ss:Rotate=\"" + (270 -  .Angle).ToString() + "\"")).Append((( .Angle < 270) || ( .Angle >= 360)) ? string.Empty : ("ss:Rotate=\"" + (360 -  .Angle).ToString() + "\"")).Append("/>");
            return builder.ToString();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string KDiIgBv2rUc(C418fcGle5B61VhHYFl  ) => 
            !( .FillColor != Color.Transparent) ? string.Empty : ("<Interior ss:Color=\"" + w263TxfTVOCeGs55XTA.iaXIE1yRMo4( .FillColor) + "\" ss:Pattern=\"Solid\"/>");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PXWIgxvKiOQ(Stream  )
        {
            int num;
            int num2;
            StringBuilder builder = new StringBuilder(0x2100);
            builder.AppendLine("<?xml version=\"1.0\"?>");
            builder.AppendLine("<?mso-application progid=\"Excel.Sheet\"?>");
            builder.Append("<?fr-application created=\"").Append(this.QchIVVJl4df).AppendLine("\"?>");
            builder.AppendLine("<?fr-application homesite=\"http://www.fast-report.com\"?>");
            builder.Append("<Workbook xmlns=\"urn:schemas-microsoft-com:office:spreadsheet\"");
            builder.Append(" xmlns:o=\"urn:schemas-microsoft-com:office:office\"");
            builder.Append(" xmlns:x=\"urn:schemas-microsoft-com:office:excel\"");
            builder.Append(" xmlns:ss=\"urn:schemas-microsoft-com:office:spreadsheet\"");
            builder.AppendLine(" xmlns:html=\"http://www.w3.org/TR/REC-html40\">");
            builder.AppendLine("<DocumentProperties xmlns=\"urn:schemas-microsoft-com:office:office\">");
            builder.Append("<Title>").Append(base.Report.ReportInfo.Name).AppendLine("</Title>");
            builder.Append("<Author>").Append(base.Report.ReportInfo.Author).AppendLine("</Author>");
            builder.Append("<Created>").Append(DateTime.Now.Date.ToString()).Append("T").Append(DateTime.Now.TimeOfDay.ToString()).AppendLine("Z</Created>");
            builder.Append("<Version>").Append(base.Report.ReportInfo.Version).AppendLine("</Version>");
            builder.AppendLine("</DocumentProperties>");
            builder.AppendLine("<ExcelWorkbook xmlns=\"urn:schemas-microsoft-com:office:excel\">");
            builder.AppendLine("<ProtectStructure>False</ProtectStructure>");
            builder.AppendLine("<ProtectWindows>False</ProtectWindows>");
            builder.AppendLine("</ExcelWorkbook>");
            builder.AppendLine("<Styles>");
            for (num2 = 0; num2 < this.s2FIVIQnVl5.fT4EYtH1cq(); num2++)
            {
                C418fcGle5B61VhHYFl fl = this.s2FIVIQnVl5.fkECuOZTD5(num2);
                builder.Append("<Style ss:ID=\"s").Append(num2.ToString()).AppendLine("\">");
                builder.AppendLine(this.cQYIgyiFUeu(fl));
                builder.AppendLine(this.KDiIgBv2rUc(fl));
                builder.AppendLine(this.h9AIg6sEFjQ(fl));
                builder.AppendLine(this.crdIgQ6qpQ1(fl));
                builder.Append(this.RjAIgrodMTS(fl));
                builder.AppendLine("</Style>");
            }
            builder.AppendLine("</Styles>");
            builder.AppendLine("<Worksheet ss:Name=\"Page 1\">");
            builder.Append("<Table ss:ExpandedColumnCount=\"").Append(this.s2FIVIQnVl5.Width.ToString()).Append("\"").Append(" ss:ExpandedRowCount=\"").Append(this.s2FIVIQnVl5.Height.ToString()).AppendLine("\" x:FullColumns=\"1\" x:FullRows=\"1\">");
            num2 = 1;
            while (num2 < this.s2FIVIQnVl5.Width)
            {
                builder.Append("<Column ss:AutoFitWidth=\"0\" ss:Width=\"").Append(w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ((this.s2FIVIQnVl5.I5FCJIribH(num2) - this.s2FIVIQnVl5.I5FCJIribH(num2 - 1)) / this.cWMIgckJEnd))).AppendLine("\"/>");
                num2++;
            }
            this.BXeIgfnU8JA( , builder);
            int num3 = 0;
            while (num3 < (this.s2FIVIQnVl5.Height - 1))
            {
                builder.Append("<Row ss:Height=\"").Append(w263TxfTVOCeGs55XTA.u4RIEiciERA((double) ((this.s2FIVIQnVl5.SAhCzPVACK(num3 + 1) - this.s2FIVIQnVl5.SAhCzPVACK(num3)) / this.dxPIgJaIowb))).AppendLine("\">");
                num2 = 0;
                while (true)
                {
                    if (num2 >= this.s2FIVIQnVl5.Width)
                    {
                        builder.AppendLine("</Row>");
                        if (builder.Length > 0x2000)
                        {
                            this.BXeIgfnU8JA( , builder);
                        }
                        num3++;
                        break;
                    }
                    num = this.s2FIVIQnVl5.kjCCrGAU8g(num2, num3);
                    if (num == -1)
                    {
                        builder.Append("<Cell ss:Index=\"").Append(Convert.ToString((int) (num2 + 1))).Append("\"/>");
                    }
                    else
                    {
                        F2sCl6Pmk3QkymV57UT mvut = this.s2FIVIQnVl5.Ua7Cc2bBei(num);
                        if (mvut.iZX2Cu65Zlv() == 0)
                        {
                            int num4;
                            int num5;
                            int num6;
                            int num7;
                            builder.Append("<Cell ss:Index=\"").Append(Convert.ToString((int) (num2 + 1)) + "\" ");
                            this.s2FIVIQnVl5.PXWjSlHW1M(num, out num4, out num5, out num6, out num7);
                            mvut.WQq2CrFNC9i(1);
                            if (mvut.KKD2Cwmfk3E())
                            {
                                if (num6 > 1)
                                {
                                    builder.Append("ss:MergeAcross=\"").Append(Convert.ToString((int) (num6++ - 1))).Append("\" ");
                                }
                                if (num7 > 1)
                                {
                                    builder.Append("ss:MergeDown=\"").Append(Convert.ToString((int) (num7++ - 1))).Append("\" ");
                                }
                                builder.Append("ss:StyleID=\"s").Append(mvut.H8C2CWsRuQF().ToString()).AppendLine("\">");
                                decimal num8 = 0M;
                                bool flag = w263TxfTVOCeGs55XTA.VJCIESUOhVd(mvut.Text, mvut.Style.Format, out num8);
                                string str = flag ? "ss:Type=\"Number\"" : "ss:Type=\"String\"";
                                string str2 = mvut.HtmlTags ? "ss:Data" : "Data";
                                string str3 = mvut.HtmlTags ? " xmlns=\"http://www.w3.org/TR/REC-html40\"" : string.Empty;
                                string str4 = flag ? Convert.ToString(num8, CultureInfo.InvariantCulture.NumberFormat) : w263TxfTVOCeGs55XTA.kE0IEtOARbc(mvut.Text, mvut.HtmlTags);
                                builder.Append("<").Append(str2).Append(" ").Append(str).Append(str3).Append(">").Append(str4).Append("</").Append(str2).Append("></Cell>");
                            }
                        }
                    }
                    num2++;
                }
            }
            builder.AppendLine("</Table>");
            builder.AppendLine("<WorksheetOptions xmlns=\"urn:schemas-microsoft-com:office:excel\">");
            if (this.s2FIVIQnVl5.dspEoEZIk2() > 0)
            {
                builder.AppendLine("<PageSetup>");
                if (this.s2FIVIQnVl5.UWLjsOGxxV(0))
                {
                    builder.AppendLine("<Layout x:Orientation=\"Landscape\"/>");
                }
                object[] args = new object[] { this.s2FIVIQnVl5.AAAjTeV9yl(0) / this.gtoIgzgceFe, this.s2FIVIQnVl5.pHpjvybLni(0) / this.gtoIgzgceFe, this.s2FIVIQnVl5.U6djLU8vtV(0) / this.gtoIgzgceFe, this.s2FIVIQnVl5.HwXjN3GqYN(0) / this.gtoIgzgceFe };
                builder.AppendLine(string.Format(CultureInfo.InvariantCulture, "<PageMargins x:Bottom=\"{0:F2}\" x:Left=\"{1:F2}\" x:Right=\"{2:F2}\" x:Top=\"{3:F2}\"/>", args));
                builder.AppendLine("</PageSetup>");
                builder.AppendLine("<Print>");
                builder.AppendLine("<ValidPrinterInfo/>");
                builder.AppendLine("<PaperSizeIndex>" + this.s2FIVIQnVl5.IkXjOd8lmV(0).ToString() + "</PaperSizeIndex>");
                builder.AppendLine("</Print>");
            }
            builder.AppendLine("</WorksheetOptions>");
            if (this.tjSIV2D9INP)
            {
                builder.AppendLine("<PageBreaks xmlns=\"urn:schemas-microsoft-com:office:excel\">");
                builder.AppendLine("<RowBreaks>");
                int num9 = 0;
                num = 0;
                while (true)
                {
                    if (num > (this.s2FIVIQnVl5.Height - 1))
                    {
                        builder.AppendLine("</RowBreaks>");
                        builder.AppendLine("</PageBreaks>");
                        break;
                    }
                    if (this.s2FIVIQnVl5.SAhCzPVACK(num) >= this.s2FIVIQnVl5.Q98j7SuLZV(num9))
                    {
                        builder.AppendLine("<RowBreak>");
                        builder.AppendLine($"<Row>{num}</Row>");
                        builder.AppendLine("</RowBreak>");
                        num9++;
                    }
                    num++;
                }
            }
            builder.AppendLine("</Worksheet>");
            builder.AppendLine("</Workbook>");
            this.BXeIgfnU8JA( , builder);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string RjAIgrodMTS(C418fcGle5B61VhHYFl  ) => 
            (( .Format is NumberFormat) || ( .Format is CurrencyFormat)) ? ("<NumberFormat ss:Format=\"" + w263TxfTVOCeGs55XTA.TdXIE4JytlO( .Format) + "\"/>\r\n") : string.Empty;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            base.Serialize(writer);
            writer.WriteBool("Wysiwyg", this.Wysiwyg);
            writer.WriteBool("PageBreaks", this.PageBreaks);
            writer.WriteBool("DataOnly", this.DataOnly);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShowDialog()
        {
            using (VgT2PxAwaug3B8q560E awaugbqe = new VgT2PxAwaug3B8q560E())
            {
                awaugbqe.Init(this);
                return (awaugbqe.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Start()
        {
            this.s2FIVIQnVl5 = new IMwb4VdPQMPdd1XvOR1();
            if (this.sGIIVgQNG2y)
            {
                this.s2FIVIQnVl5.Dn5E5wQpQW(0.5f);
            }
            else
            {
                this.s2FIVIQnVl5.Dn5E5wQpQW(10f);
            }
            this.s2FIVIQnVl5.u7vEMDljGI(false);
            this.s2FIVIQnVl5.Nf7E7QlLaI(true);
            this.s2FIVIQnVl5.jvmEOeK7D5(true);
            this.s2FIVIQnVl5.E8XELO11wh(true);
            this.s2FIVIQnVl5.Report = base.Report;
            this.s2FIVIQnVl5.HkME9FpnIx(false);
            this.s2FIVIQnVl5.DataOnly = this.DataOnly;
            this.s2FIVIQnVl5.KX4jc6U37C(base.ShowProgress);
            this.s2FIVIQnVl5.nrpEZO2i7v(this.dxPIgJaIowb * this.Wi6IVZh2sSx);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string XJjIgHsklYv(HorzAlign  , VertAlign  , int  )
        {
            string str = "Left";
            string str2 = "Top";
            if ((  == 0) || (  == 180))
            {
                if (  == HorzAlign.Left)
                {
                    str = "Left";
                }
                else if (  == HorzAlign.Right)
                {
                    str = "Right";
                }
                else if (  == HorzAlign.Center)
                {
                    str = "Center";
                }
                else if (  == HorzAlign.Justify)
                {
                    str = "Justify";
                }
                if (  == VertAlign.Top)
                {
                    str2 = "Top";
                }
                else if (  == VertAlign.Bottom)
                {
                    str2 = "Bottom";
                }
                else if (  == VertAlign.Center)
                {
                    str2 = "Center";
                }
            }
            else if (  == 90)
            {
                if (  == HorzAlign.Left)
                {
                    str2 = "Top";
                }
                else if (  == HorzAlign.Right)
                {
                    str2 = "Bottom";
                }
                else if (  == HorzAlign.Center)
                {
                    str2 = "Center";
                }
                if (  == VertAlign.Top)
                {
                    str = "Right";
                }
                else if (  == VertAlign.Bottom)
                {
                    str = "Left";
                }
                else if (  == VertAlign.Center)
                {
                    str = "Center";
                }
            }
            else
            {
                if (  == HorzAlign.Left)
                {
                    str2 = "Bottom";
                }
                else if (  == HorzAlign.Right)
                {
                    str2 = "Top";
                }
                else if (  == HorzAlign.Center)
                {
                    str2 = "Center";
                }
                if (  == VertAlign.Top)
                {
                    str = "Right";
                }
                else if (  == VertAlign.Bottom)
                {
                    str = "Left";
                }
                else if (  == VertAlign.Center)
                {
                    str = "Center";
                }
            }
            string[] strArray = new string[] { "ss:Horizontal=\"", str, "\" ss:Vertical=\"", str2, "\"" };
            return string.Concat(strArray);
        }

        public bool PageBreaks
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tjSIV2D9INP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tjSIV2D9INP = value;
        }

        public bool Wysiwyg
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sGIIVgQNG2y;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sGIIVgQNG2y = value;
        }

        public string Creator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.QchIVVJl4df;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.QchIVVJl4df = value;
        }

        public bool DataOnly
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.YIBIVoKFdbT;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.YIBIVoKFdbT = value;
        }
    }
}

