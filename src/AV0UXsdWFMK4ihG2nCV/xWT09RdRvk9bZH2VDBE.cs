namespace AV0UXsdWFMK4ihG2nCV
{
    using FastReport;
    using FastReport.Barcode;
    using FastReport.Design;
    using FastReport.Design.ImportPlugins;
    using FastReport.Design.ImportPlugins.DevExpress;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;

    internal class xWT09RdRvk9bZH2VDBE : ImportPlugin
    {
        private ReportPage ItuW33366Q;
        private string OAlWWtTlij;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public xWT09RdRvk9bZH2VDBE()
        {
            this.OAlWWtTlij = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public xWT09RdRvk9bZH2VDBE(Designer  ) : base( )
        {
            this.OAlWWtTlij = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void B5MWTekuZD(string  , Base  )
        {
            string str = this.uIYWnJsNeM( );
            ShapeObject obj2 = ComponentsFactory.CreateShapeObject( ,  );
            this.ccXW7mHjU7(str, obj2);
            this.LlDW10w5W4(str, obj2);
            obj2.Border.Color = UnitsConverter.ConvertColor(this.KWGWXY978C("ForeColor", str));
            obj2.FillColor = UnitsConverter.ConvertBackColor(this.KWGWXY978C("FillColor", str));
            obj2.Shape = UnitsConverter.ConvertShape(this.KWGWXY978C("Shape", str));
            string str2 = this.KWGWXY978C("LineWidth", str);
            if (!string.IsNullOrEmpty(str2))
            {
                obj2.Border.Width = Convert.ToSingle(str2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ccXW7mHjU7(string  , ComponentBase  )
        {
             .Name = this.KWGWXY978C("Name",  ).Replace("\"", "");
            string str = this.KWGWXY978C("LocationFloat",  );
            if (!string.IsNullOrEmpty(str))
            {
                int index = str.IndexOf("(");
                int num2 = str.IndexOf(",", index);
                int num3 = str.IndexOf(")");
                 .Left = UnitsConverter.SizeFToPixels(str.Substring(index + 1, num2 - index));
                 .Top = UnitsConverter.SizeFToPixels(str.Substring(num2 + 2, (num3 - num2) - 1));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dFhWRL6brb(string  , Base  )
        {
            foreach (string str in this.o6rWibnKRi( ))
            {
                string str3;
                string str2 = this.xKpWSBng2R(str);
                if (!string.IsNullOrEmpty(str2) && ((str3 = str2) != null))
                {
                    int num;
                    if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6000a38-1 == null)
                    {
                        Dictionary<string, int> dictionary1 = new Dictionary<string, int>(7);
                        dictionary1.Add("DevExpress.XtraReports.UI.XRLabel", 0);
                        dictionary1.Add("DevExpress.XtraReports.UI.XRPageInfo", 1);
                        dictionary1.Add("DevExpress.XtraReports.UI.XRLine", 2);
                        dictionary1.Add("DevExpress.XtraReports.UI.XRPictureBox", 3);
                        dictionary1.Add("DevExpress.XtraReports.UI.XRShape", 4);
                        dictionary1.Add("DevExpress.XtraReports.UI.XRZipCode", 5);
                        dictionary1.Add("DevExpress.XtraReports.UI.XRBarCode", 6);
                        <PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6000a38-1 = dictionary1;
                    }
                    if (<PrivateImplementationDetails>{792A91B2-E52E-4492-8E10-33D0A107F455}.$$method0x6000a38-1.TryGetValue(str3, out num))
                    {
                        switch (num)
                        {
                            case 0:
                                this.mxqWvR31ss(str,  );
                                break;

                            case 1:
                                this.mxqWvR31ss(str,  );
                                break;

                            case 2:
                                this.xZIWNXnQ5h(str,  );
                                break;

                            case 3:
                                this.kHaWL7dOJC(str,  );
                                break;

                            case 4:
                                this.B5MWTekuZD(str,  );
                                break;

                            case 5:
                                this.IcMWsYwG9Y(str,  );
                                break;

                            case 6:
                                this.e5qWtgheg6(str,  );
                                break;

                            default:
                                break;
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void e5qWtgheg6(string  , Base  )
        {
            string str = this.uIYWnJsNeM( );
            BarcodeObject obj2 = ComponentsFactory.CreateBarcodeObject( ,  );
            this.ccXW7mHjU7(str, obj2);
            this.LlDW10w5W4(str, obj2);
            this.wMWW4kleWS(str, obj2.Border);
            obj2.FillColor = UnitsConverter.ConvertBackColor(this.KWGWXY978C("BackColor", str));
            UnitsConverter.ConvertBarcodeSymbology(this.KWGWXY978C("Symbology", str), obj2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EMYWjDFlZP()
        {
            string str = this.wVIW5WAL7H("DevExpress.XtraReports.UI.BottomMarginBand");
            if (!string.IsNullOrEmpty(str))
            {
                PageFooterBand band = ComponentsFactory.CreatePageFooterBand(this.ItuW33366Q);
                string str2 = this.uIYWnJsNeM(str);
                this.SVHWMJOUNF(band, str2);
                this.dFhWRL6brb(str2, band);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void f14WU1maRk()
        {
            string str = this.wVIW5WAL7H("DevExpress.XtraReports.UI.ReportFooterBand");
            if (!string.IsNullOrEmpty(str))
            {
                ReportSummaryBand band = ComponentsFactory.CreateReportSummaryBand(this.ItuW33366Q);
                string str2 = this.uIYWnJsNeM(str);
                this.SVHWMJOUNF(band, str2);
                this.dFhWRL6brb(str2, band);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FO9WE4LrV5()
        {
            string str = this.wVIW5WAL7H("DevExpress.XtraReports.UI.ReportHeaderBand");
            if (!string.IsNullOrEmpty(str))
            {
                ReportTitleBand band = ComponentsFactory.CreateReportTitleBand(this.ItuW33366Q);
                string str2 = this.uIYWnJsNeM(str);
                this.SVHWMJOUNF(band, str2);
                this.dFhWRL6brb(str2, band);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFilter() => 
            new MyRes("FileFilters").Get("DevExpressFiles");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IcMWsYwG9Y(string  , Base  )
        {
            string str = this.uIYWnJsNeM( );
            ZipCodeObject obj2 = ComponentsFactory.CreateZipCodeObject( ,  );
            this.ccXW7mHjU7(str, obj2);
            this.LlDW10w5W4(str, obj2);
            obj2.FillColor = UnitsConverter.ConvertBackColor(this.KWGWXY978C("BackColor", str));
            obj2.Border.Color = UnitsConverter.ConvertColor(this.KWGWXY978C("ForeColor", str));
            obj2.Text = this.KWGWXY978C("Text", str).Replace("\"", "");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void keEWCTd2ki()
        {
            string str = this.wVIW5WAL7H("DevExpress.XtraReports.UI.TopMarginBand");
            if (!string.IsNullOrEmpty(str))
            {
                PageHeaderBand band = ComponentsFactory.CreatePageHeaderBand(this.ItuW33366Q);
                string str2 = this.uIYWnJsNeM(str);
                this.SVHWMJOUNF(band, str2);
                this.dFhWRL6brb(str2, band);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kHaWL7dOJC(string  , Base  )
        {
            string str = this.uIYWnJsNeM( );
            PictureObject obj2 = ComponentsFactory.CreatePictureObject( ,  );
            this.ccXW7mHjU7(str, obj2);
            this.LlDW10w5W4(str, obj2);
            obj2.SizeMode = UnitsConverter.ConvertImageSizeMode(this.KWGWXY978C("Sizing", str));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string KWGWXY978C(string  , string  )
        {
            string str = "";
            int index =  .IndexOf("." +   + " ");
            if (index > -1)
            {
                index +=  .Length + 3;
                str =  .Substring(index,  .IndexOf(";", index) - index).Trim();
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LlDW10w5W4(string  , ComponentBase  )
        {
            string str = this.KWGWXY978C("SizeF",  );
            if (!string.IsNullOrEmpty(str))
            {
                int index = str.IndexOf("(");
                int num2 = str.IndexOf(",", index);
                int num3 = str.IndexOf(")");
                 .Width = UnitsConverter.SizeFToPixels(str.Substring(index + 1, num2 - index));
                 .Height = UnitsConverter.SizeFToPixels(str.Substring(num2 + 2, (num3 - num2) - 1));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void LoadReport(Report  , string  )
        {
            base.Report =  ;
            base.Report.Clear();
            this.OAlWWtTlij = File.ReadAllText( );
            this.OAlWWtTlij = this.OAlWWtTlij.Remove(0, this.OAlWWtTlij.IndexOf("namespace")).Replace("http://", "       ");
            this.sdRWG1qTCR();
            this.ItuW33366Q = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mxqWvR31ss(string  , Base  )
        {
            string str = this.uIYWnJsNeM( );
            TextObject obj2 = ComponentsFactory.CreateTextObject( ,  );
            this.ccXW7mHjU7(str, obj2);
            this.LlDW10w5W4(str, obj2);
            this.wMWW4kleWS(str, obj2.Border);
            obj2.FillColor = UnitsConverter.ConvertBackColor(this.KWGWXY978C("BackColor", str));
            obj2.TextColor = UnitsConverter.ConvertColor(this.KWGWXY978C("ForeColor", str));
            obj2.Text = this.KWGWXY978C("Text", str).Replace("\"", "");
            obj2.HorzAlign = UnitsConverter.ConvertTextAlignmentToHorzAlign(this.KWGWXY978C("TextAlignment", str));
            obj2.VertAlign = UnitsConverter.ConvertTextAlignmentToVertAlign(this.KWGWXY978C("TextAlignment", str));
            obj2.Font = this.sRVWOSDfZ5(str);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<string> o6rWibnKRi(string  )
        {
            List<string> list = new List<string>();
            int index =  .IndexOf("new DevExpress.XtraReports.UI.XRControl[]");
            if (index > -1)
            {
                index += "new DevExpress.XtraReports.UI.XRControl[]".Length;
                int num2 =  .IndexOf("});", index);
                string str =  .Substring(index, (num2 - index) + 1).Replace("}", ",");
                for (int i = 0; i < num2; i += 5)
                {
                    i = str.IndexOf("this.", i);
                    if (i < 0)
                    {
                        break;
                    }
                    list.Add(str.Substring(i + 5, (str.IndexOf(",", i) - i) - 5));
                }
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sdRWG1qTCR()
        {
            this.ItuW33366Q = ComponentsFactory.CreateReportPage(base.Report);
            this.keEWCTd2ki();
            this.EMYWjDFlZP();
            this.FO9WE4LrV5();
            this.f14WU1maRk();
            this.u7aW9GwQUO();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Font sRVWOSDfZ5(string  )
        {
            string str = this.KWGWXY978C("Font",  );
            if (!string.IsNullOrEmpty(str))
            {
                int index = str.IndexOf("(");
                int num2 = str.IndexOf(",", index);
                int num3 = str.IndexOf(",", (int) (num2 + 1));
                string familyName = str.Substring(index + 2, (num2 - index) - 3);
                float emSize = 10f;
                if (num3 > -1)
                {
                    str.Substring(num2 + 2, (num3 - num2) - 2);
                    emSize = UnitsConverter.SizeFToPixels(str.Substring(num2 + 2, (num3 - num2) - 2));
                    FontStyle regular = FontStyle.Regular;
                    if (str.Contains("Bold"))
                    {
                        regular |= FontStyle.Bold;
                    }
                    if (str.Contains("Italic"))
                    {
                        regular |= FontStyle.Italic;
                    }
                    if (str.Contains("Underline"))
                    {
                        regular |= FontStyle.Underline;
                    }
                    if (str.Contains("Strikeout"))
                    {
                        regular |= FontStyle.Strikeout;
                    }
                    return new Font(familyName, emSize, regular);
                }
                str.Substring(num2 + 2, (str.IndexOf(")") - num2) - 2);
                emSize = UnitsConverter.SizeFToPixels(str.Substring(num2 + 2, (str.IndexOf(")") - num2) - 2));
            }
            return new Font("Arial", 10f, FontStyle.Regular);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SVHWMJOUNF(BandBase  , string  )
        {
             .Height = UnitsConverter.SizeFToPixels(this.KWGWXY978C("HeightF",  ));
             .FillColor = UnitsConverter.ConvertBackColor(this.KWGWXY978C("BackColor",  ));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void u7aW9GwQUO()
        {
            string str = this.wVIW5WAL7H("DevExpress.XtraReports.UI.DetailBand");
            if (!string.IsNullOrEmpty(str))
            {
                DataBand band = ComponentsFactory.CreateDataBand(this.ItuW33366Q);
                string str2 = this.uIYWnJsNeM(str);
                this.SVHWMJOUNF(band, str2);
                this.dFhWRL6brb(str2, band);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string uIYWnJsNeM(string  )
        {
            string str = "";
            int index = this.OAlWWtTlij.IndexOf("// " +  );
            if (index > -1)
            {
                index = this.OAlWWtTlij.IndexOf("//", (int) (index + 2));
                str = this.OAlWWtTlij.Substring(index, (this.OAlWWtTlij.IndexOf("//", (int) (index + 2)) - index) + 2);
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wMWW4kleWS(string  , Border  )
        {
            string str = this.KWGWXY978C("Borders",  );
            if (!string.IsNullOrEmpty(str))
            {
                if (str.IndexOf("Left") > -1)
                {
                     .Lines |= BorderLines.Left;
                }
                if (str.IndexOf("Top") > -1)
                {
                     .Lines |= BorderLines.Top;
                }
                if (str.IndexOf("Right") > -1)
                {
                     .Lines |= BorderLines.Right;
                }
                if (str.IndexOf("Bottom") > -1)
                {
                     .Lines |= BorderLines.Bottom;
                }
            }
            string str2 = this.KWGWXY978C("BorderColor",  );
            if (!string.IsNullOrEmpty(str2))
            {
                 .Color = UnitsConverter.ConvertColor(str2);
            }
            string str3 = this.KWGWXY978C("BorderDashStyle",  );
            if (!string.IsNullOrEmpty(str3))
            {
                 .Style = UnitsConverter.ConvertBorderDashStyle(str3);
            }
            string str4 = this.KWGWXY978C("BorderWidth",  );
            if (!string.IsNullOrEmpty(str4))
            {
                 .Width = UnitsConverter.SizeFToPixels(str4);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string wVIW5WAL7H(string  )
        {
            string str = "";
            int index = this.OAlWWtTlij.IndexOf( );
            if (index > -1)
            {
                index +=  .Length;
                str = this.OAlWWtTlij.Substring(index, this.OAlWWtTlij.IndexOf(";", index) - index).Trim();
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string xKpWSBng2R(string  )
        {
            string str = "this." +   + " = new ";
            int startIndex = this.OAlWWtTlij.IndexOf(str) + str.Length;
            return this.OAlWWtTlij.Substring(startIndex, this.OAlWWtTlij.IndexOf("();", startIndex) - startIndex);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xZIWNXnQ5h(string  , Base  )
        {
            string str = this.uIYWnJsNeM( );
            LineObject obj2 = ComponentsFactory.CreateLineObject( ,  );
            this.ccXW7mHjU7(str, obj2);
            this.LlDW10w5W4(str, obj2);
            obj2.Border.Color = UnitsConverter.ConvertColor(this.KWGWXY978C("ForeColor", str));
            obj2.Border.Style = UnitsConverter.ConvertLineStyle(this.KWGWXY978C("LineStyle", str));
            string str2 = this.KWGWXY978C("LineWidth", str);
            if (!string.IsNullOrEmpty(str2))
            {
                obj2.Border.Width = Convert.ToSingle(str2);
            }
        }
    }
}

