namespace FastReport.Design.ImportPlugins.ListAndLabel
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Design.ImportPlugins;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ListAndLabelImportPlugin : ImportPlugin
    {
        private ReportPage Jtu2HhsF1GQ;
        private string PhK2HFchD3L;
        private Font jRA2HDQsLND;
        private Color KYP2HqdK4MA;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ListAndLabelImportPlugin()
        {
            this.PhK2HFchD3L = "";
            this.jRA2HDQsLND = new Font("Arial", 10f, FontStyle.Regular);
            this.KYP2HqdK4MA = Color.Black;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ListAndLabelImportPlugin(Designer designer) : base(designer)
        {
            this.PhK2HFchD3L = "";
            this.jRA2HDQsLND = new Font("Arial", 10f, FontStyle.Regular);
            this.KYP2HqdK4MA = Color.Black;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BqX2HCW3KQ1(int  , ComponentBase  )
        {
             .Name = this.WQ72HNDSDuQ("Identifier",  );
            if (string.IsNullOrEmpty( .Name))
            {
                 .CreateUniqueName();
            }
             .Left = UnitsConverter.LLUnitsToPixels(this.WQ72HNDSDuQ("Position/Left",  ));
             .Top = UnitsConverter.LLUnitsToPixels(this.WQ72HNDSDuQ("Position/Top",  ));
             .Width = UnitsConverter.LLUnitsToPixels(this.WQ72HNDSDuQ("Position/Width",  ));
             .Height = UnitsConverter.LLUnitsToPixels(this.WQ72HNDSDuQ("Position/Height",  ));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cv22He2HdJ7(int  , PictureObject  )
        {
            this.BqX2HCW3KQ1( ,  );
            if (UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("OriginalSize",  )))
            {
                 .SizeMode = PictureBoxSizeMode.Normal;
            }
            if (Convert.ToInt32(this.WQ72HNDSDuQ("Alignment",  )) == 0)
            {
                 .SizeMode = PictureBoxSizeMode.CenterImage;
            }
             .SizeMode = !UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("bIsotropic",  )) ? PictureBoxSizeMode.StretchImage : PictureBoxSizeMode.AutoSize;
            string str = this.WQ72HNDSDuQ("Filename",  );
            if (!string.IsNullOrEmpty(str))
            {
                 .ImageLocation = str;
            }
            this.UoR2HEdwKGH( ,  .Border);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFilter() => 
            new MyRes("FileFilters").Get("ListAndLabelFiles");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gt92H3mvGfD(int  , ShapeObject  )
        {
            this.RlJ2HGlMIEr( ,  );
            float num = UnitsConverter.ConvertRounding(this.WQ72HNDSDuQ("Rounding",  ));
            if (num == 0f)
            {
                 .Shape = ShapeKind.Rectangle;
            }
            else
            {
                 .Shape = ShapeKind.RoundRectangle;
                 .Curve = num;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HBX2HsZXikv()
        {
            float num;
            float num2;
            this.Jtu2HhsF1GQ.PaperWidth = UnitsConverter.LLUnitsToMillimeters(this.Jac2HvZ9pAf("PaperFormat.cx"));
            this.Jtu2HhsF1GQ.PaperHeight = UnitsConverter.LLUnitsToMillimeters(this.Jac2HvZ9pAf("PaperFormat.cy"));
            this.Jtu2HhsF1GQ.Landscape = UnitsConverter.ConvertPaperOrientation(this.Jac2HvZ9pAf("PaperFormat.Orientation"));
            this.Jtu2HhsF1GQ.BottomMargin = num = 0f;
            this.Jtu2HhsF1GQ.RightMargin = num2 = num;
            this.Jtu2HhsF1GQ.TopMargin = this.Jtu2HhsF1GQ.LeftMargin = num2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string Jac2HvZ9pAf(string  )
        {
            int startIndex = (this.PhK2HFchD3L.IndexOf( ) +  .Length) + 1;
            return this.PhK2HFchD3L.Substring(startIndex, this.PhK2HFchD3L.IndexOf("\r\n", startIndex) - startIndex);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jtQ2HtJF6Wm()
        {
            if (UnitsConverter.ConvertBool(this.Jac2HvZ9pAf("DefaultFont/Default")))
            {
                string familyName = this.Jac2HvZ9pAf("DefaultFont/FaceName");
                float emSize = Convert.ToSingle(this.Jac2HvZ9pAf("DefaultFont/Size"));
                FontStyle regular = FontStyle.Regular;
                if (UnitsConverter.ConvertBool(this.Jac2HvZ9pAf("DefaultFont/Bold")))
                {
                    regular |= FontStyle.Bold;
                }
                if (UnitsConverter.ConvertBool(this.Jac2HvZ9pAf("DefaultFont/Italic")))
                {
                    regular |= FontStyle.Italic;
                }
                if (UnitsConverter.ConvertBool(this.Jac2HvZ9pAf("DefaultFont/Underline")))
                {
                    regular |= FontStyle.Underline;
                }
                if (UnitsConverter.ConvertBool(this.Jac2HvZ9pAf("DefaultFont/Strikeout")))
                {
                    regular |= FontStyle.Strikeout;
                }
                this.jRA2HDQsLND = new Font(familyName, emSize, regular);
                this.KYP2HqdK4MA = Color.FromName(this.Jac2HvZ9pAf("DefaultFont/Color=LL.Color"));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void LoadReport(Report report, string filename)
        {
            base.Report = report;
            base.Report.Clear();
            this.PhK2HFchD3L = File.ReadAllText(filename);
            this.uJC2Hwb5sHI();
            this.Jtu2HhsF1GQ = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string MYv2HL0PgQm(string  ) => 
             .Replace("\"", "");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qDh2H9eoxki(int  , LineObject  )
        {
            this.BqX2HCW3KQ1( ,  );
            int index = this.PhK2HFchD3L.IndexOf("FgColor",  );
             .Border.Color = Color.FromName(this.WQ72HNDSDuQ("FgColor=LL.Color", index));
             .Border.Style = UnitsConverter.ConvertLineType(this.WQ72HNDSDuQ("LineType", index));
             .Border.Width = UnitsConverter.LLUnitsToPixels(this.WQ72HNDSDuQ("Width", index));
            if (( .Width > 0f) || ( .Height > 0f))
            {
                 .Diagonal = true;
            }
            this.UoR2HEdwKGH( ,  .Border);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RlJ2HGlMIEr(int  , ShapeObject  )
        {
            this.BqX2HCW3KQ1( ,  );
            int index = this.PhK2HFchD3L.IndexOf("FgColor",  );
             .Border.Color = Color.FromName(this.WQ72HNDSDuQ("FgColor=LL.Color", index));
             .Border.Width = UnitsConverter.LLUnitsToPixels(this.WQ72HNDSDuQ("Width", index));
             .Border.Style = UnitsConverter.ConvertLineType(this.WQ72HNDSDuQ("LineType", index));
             .FillColor = Color.FromName(this.WQ72HNDSDuQ("BkColor=LL.Color", index));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rOk2HTEk7kB()
        {
            int startIndex = this.PhK2HFchD3L.IndexOf("Text=", this.PhK2HFchD3L.IndexOf("[Description]")) + 5;
            base.Report.ReportInfo.Description = this.PhK2HFchD3L.Substring(startIndex, this.PhK2HFchD3L.IndexOf("\r\n", startIndex) - startIndex);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void t7D2HWFCCpQ(int  , ShapeObject  )
        {
            this.RlJ2HGlMIEr( ,  );
             .Shape = ShapeKind.Ellipse;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Font tAe2HjPhOQj(int  )
        {
            int index = this.PhK2HFchD3L.IndexOf("[Font]",  );
            if (UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("Default", index)))
            {
                return this.jRA2HDQsLND;
            }
            string familyName = this.MYv2HL0PgQm(this.WQ72HNDSDuQ("FaceName", index));
            float emSize = Convert.ToSingle(this.WQ72HNDSDuQ("Size", index));
            FontStyle regular = FontStyle.Regular;
            if (UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("Bold", index)))
            {
                regular |= FontStyle.Bold;
            }
            if (UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("Italic", index)))
            {
                regular |= FontStyle.Italic;
            }
            if (UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("Underline", index)))
            {
                regular |= FontStyle.Underline;
            }
            if (UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("Strikeout", index)))
            {
                regular |= FontStyle.Strikeout;
            }
            return new Font(familyName, emSize, regular);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TLX2HUU8Uq1(int  , TextObject  )
        {
            this.BqX2HCW3KQ1( ,  );
             .Font = this.tAe2HjPhOQj( );
             .TextColor = this.KYP2HqdK4MA;
            int index = this.PhK2HFchD3L.IndexOf("[Font]",  );
            if (!UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("Default", index)))
            {
                 .TextColor = Color.FromName(this.WQ72HNDSDuQ("Color=LL.Color", index));
            }
             .HorzAlign = UnitsConverter.ConvertTextAlign(this.WQ72HNDSDuQ("Align", index));
             .Text = this.MYv2HL0PgQm(this.WQ72HNDSDuQ("Text", index));
            this.UoR2HEdwKGH( ,  .Border);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uJC2Hwb5sHI()
        {
            this.Jtu2HhsF1GQ = ComponentsFactory.CreateReportPage(base.Report);
            this.rOk2HTEk7kB();
            this.HBX2HsZXikv();
            this.jtQ2HtJF6Wm();
            this.z6Y2Hb9XSDX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UoR2HEdwKGH(int  , Border  )
        {
            if (UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("Frame/Left/Line",  )))
            {
                 .Lines |= BorderLines.Left;
                 .LeftLine.Color = Color.FromName(this.WQ72HNDSDuQ("Frame/Left/Line/Color=LL.Color",  ));
                 .LeftLine.Style = UnitsConverter.ConvertLineType(this.WQ72HNDSDuQ("Frame/Left/Line/LineType",  ));
                 .LeftLine.Width = UnitsConverter.LLUnitsToPixels(this.WQ72HNDSDuQ("Frame/Left/LineWidth",  ));
            }
            if (UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("Frame/Top/Line",  )))
            {
                 .Lines |= BorderLines.Top;
                 .TopLine.Color = Color.FromName(this.WQ72HNDSDuQ("Frame/Top/Line/Color=LL.Color",  ));
                 .TopLine.Style = UnitsConverter.ConvertLineType(this.WQ72HNDSDuQ("Frame/Top/Line/LineType",  ));
                 .TopLine.Width = UnitsConverter.LLUnitsToPixels(this.WQ72HNDSDuQ("Frame/Top/LineWidth",  ));
            }
            if (UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("Frame/Right/Line",  )))
            {
                 .Lines |= BorderLines.Right;
                 .RightLine.Color = Color.FromName(this.WQ72HNDSDuQ("Frame/Right/Line/Color=LL.Color",  ));
                 .RightLine.Style = UnitsConverter.ConvertLineType(this.WQ72HNDSDuQ("Frame/Right/Line/LineType",  ));
                 .RightLine.Width = UnitsConverter.LLUnitsToPixels(this.WQ72HNDSDuQ("Frame/Right/LineWidth",  ));
            }
            if (UnitsConverter.ConvertBool(this.WQ72HNDSDuQ("Frame/Bottom/Line",  )))
            {
                 .Lines |= BorderLines.Bottom;
                 .BottomLine.Color = Color.FromName(this.WQ72HNDSDuQ("Frame/Bottom/Line/Color=LL.Color",  ));
                 .BottomLine.Style = UnitsConverter.ConvertLineType(this.WQ72HNDSDuQ("Frame/Bottom/Line/LineType",  ));
                 .BottomLine.Width = UnitsConverter.LLUnitsToPixels(this.WQ72HNDSDuQ("Frame/Bottom/LineWidth",  ));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<int> USK2HRVAvmQ()
        {
            List<int> list = new List<int>();
            int index = this.PhK2HFchD3L.IndexOf("[Object]");
            int item = this.PhK2HFchD3L.LastIndexOf("[Object]");
            int num3 = index;
            if (num3 >= 0)
            {
                do
                {
                    list.Add(num3);
                    num3 = this.PhK2HFchD3L.IndexOf("[Object]", (int) (num3 + 1));
                }
                while (num3 < item);
            }
            if (index != item)
            {
                list.Add(item);
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string WQ72HNDSDuQ(string  , int  )
        {
            int startIndex = (this.PhK2HFchD3L.IndexOf( ,  ) +  .Length) + 1;
            return this.PhK2HFchD3L.Substring(startIndex, this.PhK2HFchD3L.IndexOf("\r\n", startIndex) - startIndex);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void z6Y2Hb9XSDX()
        {
            DataBand parent = ComponentsFactory.CreateDataBand(this.Jtu2HhsF1GQ);
            parent.Height = this.Jtu2HhsF1GQ.PaperHeight * Units.Millimeters;
            foreach (int num in this.USK2HRVAvmQ())
            {
                string str2 = this.WQ72HNDSDuQ("ObjectName", num);
                if (str2 != null)
                {
                    if (str2 == "Text")
                    {
                        this.TLX2HUU8Uq1(num, ComponentsFactory.CreateTextObject("", parent));
                        continue;
                    }
                    if (str2 == "Line")
                    {
                        this.qDh2H9eoxki(num, ComponentsFactory.CreateLineObject("", parent));
                        continue;
                    }
                    if (str2 == "Rectangle")
                    {
                        this.gt92H3mvGfD(num, ComponentsFactory.CreateShapeObject("", parent));
                        continue;
                    }
                    if (str2 == "Ellipse")
                    {
                        this.t7D2HWFCCpQ(num, ComponentsFactory.CreateShapeObject("", parent));
                        continue;
                    }
                    if (str2 == "Picture")
                    {
                        this.cv22He2HdJ7(num, ComponentsFactory.CreatePictureObject("", parent));
                    }
                }
            }
        }
    }
}

