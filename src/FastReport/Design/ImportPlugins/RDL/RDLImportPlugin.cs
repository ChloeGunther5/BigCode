namespace FastReport.Design.ImportPlugins.RDL
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Design.ImportPlugins;
    using FastReport.Matrix;
    using FastReport.MSChart;
    using FastReport.Table;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.DataVisualization.Charting;
    using System.Xml;

    public class RDLImportPlugin : ImportPlugin
    {
        private ReportPage kl92H4hmGHB;
        private ComponentBase hYA2H1dAcTc;
        private Base fnM2HOt9qsX;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RDLImportPlugin()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RDLImportPlugin(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a1r2PzxhtrW(XmlNode  , MatrixCellDescriptor  , int  )
        {
            int rowCount = (this.hYA2H1dAcTc as MatrixObject).RowCount;
            foreach (XmlNode node in  .ChildNodes)
            {
                bool flag1 = node.Name == "ReportItems";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AD72HAsWRO8(XmlNode  )
        {
            this.hYA2H1dAcTc = ComponentsFactory.CreateTextObject( .Attributes["Name"].Value, this.fnM2HOt9qsX);
            XmlNodeList childNodes =  .ChildNodes;
            this.AHl2HoRxnKk(childNodes);
            foreach (XmlNode node in childNodes)
            {
                if (node.Name == "CanGrow")
                {
                    (this.hYA2H1dAcTc as TextObject).CanGrow = UnitsConverter.BooleanToBool(node.InnerText);
                    continue;
                }
                if (node.Name == "CanShrink")
                {
                    (this.hYA2H1dAcTc as TextObject).CanShrink = UnitsConverter.BooleanToBool(node.InnerText);
                    continue;
                }
                if (node.Name == "HideDuplicates")
                {
                    (this.hYA2H1dAcTc as TextObject).Duplicates = Duplicates.Hide;
                    continue;
                }
                if (node.Name == "Value")
                {
                    (this.hYA2H1dAcTc as TextObject).Text = node.InnerText;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AHl2HoRxnKk(XmlNodeList  )
        {
            foreach (XmlNode node in  )
            {
                if (node.Name == "Top")
                {
                    this.hYA2H1dAcTc.Top = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "Left")
                {
                    this.hYA2H1dAcTc.Left = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "Height")
                {
                    this.hYA2H1dAcTc.Height = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "Width")
                {
                    this.hYA2H1dAcTc.Width = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "Visibility")
                {
                    this.hAL2PL2QHaU(node);
                    continue;
                }
                if (node.Name == "Style")
                {
                    this.I6J2P4lxA4O(node);
                }
            }
            if (this.fnM2HOt9qsX is TableCell)
            {
                this.hYA2H1dAcTc.Width = (this.fnM2HOt9qsX as TableCell).Width;
                this.hYA2H1dAcTc.Height = (this.fnM2HOt9qsX as TableCell).Height;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float aog2PJq0RjQ(XmlNode  , List<XmlNode> cxP93SqOCmXuNHOH4YR, List<XmlNode> RiYHofqYTZLlIuYfd4m)
        {
            float num = 2.5f * Units.Centimeters;
            if (  != null)
            {
                foreach (XmlNode node in  .ChildNodes)
                {
                    if ((node.Name == "RowGrouping") && (this.hYA2H1dAcTc is MatrixObject))
                    {
                        num = this.wCn2PcncZdg(node, cxP93SqOCmXuNHOH4YR, RiYHofqYTZLlIuYfd4m);
                    }
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void arE2PF2Tj3P(XmlNode  )
        {
            int num = 0;
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "TableCell")
                {
                    this.iRl2PhmWusN(node, ref num);
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void axT2HXDamu6(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Line")
                {
                    this.KeM2Hp9Nf1K(node);
                    continue;
                }
                if (node.Name == "Rectangle")
                {
                    this.J5p2HYtAjX8(node);
                    continue;
                }
                if (node.Name == "Textbox")
                {
                    this.AD72HAsWRO8(node);
                    continue;
                }
                if (node.Name == "Image")
                {
                    this.ciP2HlBPSfx(node);
                    continue;
                }
                if (node.Name == "Subreport")
                {
                    this.G2T2HkKFcw7(node);
                    continue;
                }
                if (node.Name == "Chart")
                {
                    this.fKK2H8DMUIh(node);
                    continue;
                }
                if (node.Name == "Table")
                {
                    this.nhM2H5TMW7N(node);
                    continue;
                }
                if (node.Name == "Matrix")
                {
                    this.suo2HnWeMen(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void B3d2PmZfK31(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "TableGroup")
                {
                    this.hmS2PakSvfS(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BIp2PtKDyRw(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "DataPoints")
                {
                    this.nAd2PsH9HeW(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private XmlNode cBj2PusZ77u(XmlNode  )
        {
            XmlNode node = null;
            foreach (XmlNode node2 in  .ChildNodes)
            {
                if (node2.Name == "ReportItems")
                {
                    node = node2.Clone();
                }
            }
            return node;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CdS2H7Y9ql1(XmlNode  )
        {
            bool flag = false;
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Description")
                {
                    base.Report.ReportInfo.Description = node.InnerText;
                    continue;
                }
                if (node.Name == "Author")
                {
                    base.Report.ReportInfo.Author = node.InnerText;
                    continue;
                }
                if (node.Name == "Body")
                {
                    this.zLA2HMCqmo2(node);
                    continue;
                }
                if (node.Name == "Page")
                {
                    flag = true;
                    this.kl92H4hmGHB = ComponentsFactory.CreateReportPage(base.Report);
                    this.JRm2HSN9LYY(node);
                }
            }
            if (!flag)
            {
                this.kl92H4hmGHB ??= ComponentsFactory.CreateReportPage(base.Report);
                this.JRm2HSN9LYY( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cdv2HiAxKE3(XmlNode  )
        {
            if ( .Name == "PageHeader")
            {
                this.kl92H4hmGHB.PageHeader = new PageHeaderBand();
                this.kl92H4hmGHB.PageHeader.CreateUniqueName();
                this.kl92H4hmGHB.PageHeader.PrintOn = PrintOn.RepeatedBand | PrintOn.EvenPages | PrintOn.OddPages;
                foreach (XmlNode node in  .ChildNodes)
                {
                    if (node.Name == "Height")
                    {
                        this.kl92H4hmGHB.PageHeader.Height = UnitsConverter.SizeToPixels(node.InnerText);
                        continue;
                    }
                    if (node.Name == "PrintOnFirstPage")
                    {
                        if (node.InnerText != "true")
                        {
                            continue;
                        }
                        PageHeaderBand pageHeader = this.kl92H4hmGHB.PageHeader;
                        pageHeader.PrintOn |= PrintOn.FirstPage;
                        continue;
                    }
                    if (node.Name == "PrintOnLastPage")
                    {
                        if (node.InnerText != "true")
                        {
                            continue;
                        }
                        PageHeaderBand pageHeader = this.kl92H4hmGHB.PageHeader;
                        pageHeader.PrintOn |= PrintOn.LastPage;
                        continue;
                    }
                    if (node.Name == "ReportItems")
                    {
                        this.fnM2HOt9qsX = this.kl92H4hmGHB.PageHeader;
                        this.axT2HXDamu6(node);
                    }
                }
            }
            else if ( .Name == "PageFooter")
            {
                this.kl92H4hmGHB.PageFooter = new PageFooterBand();
                this.kl92H4hmGHB.PageFooter.CreateUniqueName();
                this.kl92H4hmGHB.PageFooter.PrintOn = PrintOn.RepeatedBand | PrintOn.EvenPages | PrintOn.OddPages;
                foreach (XmlNode node2 in  .ChildNodes)
                {
                    if (node2.Name == "Height")
                    {
                        this.kl92H4hmGHB.PageFooter.Height = UnitsConverter.SizeToPixels(node2.InnerText);
                        continue;
                    }
                    if (node2.Name == "PrintOnFirstPage")
                    {
                        if (node2.InnerText != "true")
                        {
                            continue;
                        }
                        PageFooterBand pageFooter = this.kl92H4hmGHB.PageFooter;
                        pageFooter.PrintOn |= PrintOn.FirstPage;
                        continue;
                    }
                    if (node2.Name == "PrintOnLastPage")
                    {
                        if (node2.InnerText != "true")
                        {
                            continue;
                        }
                        PageFooterBand pageFooter = this.kl92H4hmGHB.PageFooter;
                        pageFooter.PrintOn |= PrintOn.LastPage;
                        continue;
                    }
                    if (node2.Name == "ReportItems")
                    {
                        this.fnM2HOt9qsX = this.kl92H4hmGHB.PageFooter;
                        this.axT2HXDamu6(node2);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ciP2HlBPSfx(XmlNode  )
        {
            this.hYA2H1dAcTc = ComponentsFactory.CreatePictureObject( .Attributes["Name"].Value, this.fnM2HOt9qsX);
            XmlNodeList childNodes =  .ChildNodes;
            this.AHl2HoRxnKk(childNodes);
            foreach (XmlNode node in childNodes)
            {
                if (node.Name == "Value")
                {
                    if (!File.Exists(node.InnerText))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as PictureObject).ImageLocation = node.InnerText;
                    continue;
                }
                if (node.Name == "Sizing")
                {
                    (this.hYA2H1dAcTc as PictureObject).SizeMode = UnitsConverter.ConvertSizing(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float CRO2HVDp363(XmlNode  )
        {
            float num = 2.5f * Units.Centimeters;
            if (  != null)
            {
                foreach (XmlNode node in  .ChildNodes)
                {
                    if ((node.Name == "MatrixColumn") && (this.hYA2H1dAcTc is MatrixObject))
                    {
                        MatrixHeaderDescriptor descriptor = new MatrixHeaderDescriptor();
                        (this.hYA2H1dAcTc as MatrixObject).Data.Columns.Add(descriptor);
                        num = this.nTM2HgZuuEh(node, descriptor);
                    }
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Dd82P0MwhdZ(XmlNode  )
        {
            if (  != null)
            {
                foreach (XmlNode node in  .ChildNodes)
                {
                    if (node.Name == "TableRows")
                    {
                        this.Spr2PqyOagB(node);
                        continue;
                    }
                    if (node.Name == "Visibility")
                    {
                        this.hAL2PL2QHaU(node);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DfM2PKrTiSy(XmlNode  )
        {
            if (  != null)
            {
                foreach (XmlNode node in  .ChildNodes)
                {
                    if (node.Name == "TableRows")
                    {
                        this.Spr2PqyOagB(node);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DxS2PC8Lf3R(XmlNode  )
        {
            Legend legend = (this.hYA2H1dAcTc as MSChartObject).Chart.Legends[0];
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Visible")
                {
                    legend.Enabled = UnitsConverter.BooleanToBool(node.InnerText);
                    continue;
                }
                if (node.Name == "Style")
                {
                    this.I6J2P4lxA4O(node);
                    continue;
                }
                if (node.Name == "Position")
                {
                    UnitsConverter.ConvertChartLegendPosition(node.InnerText, legend);
                    continue;
                }
                if (node.Name == "Layout")
                {
                    legend.LegendStyle = UnitsConverter.ConvertChartLegendLayout(node.InnerText);
                    continue;
                }
                if (node.Name == "InsidePlotArea")
                {
                    legend.IsDockedInsideChartArea = UnitsConverter.BooleanToBool(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fKK2H8DMUIh(XmlNode  )
        {
            this.hYA2H1dAcTc = ComponentsFactory.CreateMSChartObject( .Attributes["Name"].Value, this.fnM2HOt9qsX);
            MSChartObject obj2 = this.hYA2H1dAcTc as MSChartObject;
            obj2.Series.Clear();
            MSChartSeries series = new MSChartSeries();
            obj2.Series.Add(series);
            series.CreateUniqueName();
            obj2.Chart.Series.Add(new Series());
            Legend item = new Legend();
            obj2.Chart.Legends.Add(item);
            item.Enabled = false;
            item.BackColor = Color.Transparent;
            Title title = new Title();
            obj2.Chart.Titles.Add(title);
            title.Visible = true;
            ChartArea area = new ChartArea("Default");
            obj2.Chart.ChartAreas.Add(area);
            area.BackColor = Color.Transparent;
            area.AxisX = new Axis();
            area.AxisX.IsMarginVisible = false;
            area.AxisY = new Axis();
            area.AxisY.IsMarginVisible = false;
            area.Area3DStyle.LightStyle = LightStyle.None;
            XmlNodeList childNodes =  .ChildNodes;
            this.AHl2HoRxnKk(childNodes);
            foreach (XmlNode node in childNodes)
            {
                if (node.Name == "Type")
                {
                    series.SeriesSettings.ChartType = UnitsConverter.ConvertChartType(node.InnerText);
                    continue;
                }
                if (node.Name == "Legend")
                {
                    this.DxS2PC8Lf3R(node);
                    continue;
                }
                if (node.Name == "CategoryAxis")
                {
                    this.yxr2P9TimDZ(node);
                    continue;
                }
                if (node.Name == "ValueAxis")
                {
                    this.Vyx2PGftqGy(node);
                    continue;
                }
                if (node.Name == "Title")
                {
                    this.k032P398qex(node);
                    continue;
                }
                if (node.Name == "Palette")
                {
                    obj2.Chart.Palette = UnitsConverter.ConvertChartPalette(node.InnerText);
                    continue;
                }
                if (node.Name == "ThreeDProperties")
                {
                    this.ppS2PWW6NuZ(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FQE2PR86ErS(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "ChartSeries")
                {
                    this.BIp2PtKDyRw(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void G2T2HkKFcw7(XmlNode  )
        {
            this.hYA2H1dAcTc = ComponentsFactory.CreateSubreportObject( .Attributes["Name"].Value, this.fnM2HOt9qsX);
            ReportPage page = ComponentsFactory.CreateReportPage(base.Report);
            ComponentsFactory.CreateDataBand(page).Height = 2f * Units.Centimeters;
            (this.hYA2H1dAcTc as SubreportObject).ReportPage = page;
            XmlNodeList childNodes =  .ChildNodes;
            this.AHl2HoRxnKk(childNodes);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFilter() => 
            new MyRes("FileFilters").Get("RdlFiles");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GTf2PB9XydY(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if ((node.Name != "ReportItems") && (node.Name == "Style"))
                {
                    this.I6J2P4lxA4O(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hAL2PL2QHaU(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Hidden")
                {
                    this.hYA2H1dAcTc.Visible = !UnitsConverter.BooleanToBool(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HK52Per3Pyy(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Style")
                {
                    this.I6J2P4lxA4O(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hmS2PakSvfS(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Header")
                {
                    this.DfM2PKrTiSy(node);
                    continue;
                }
                if (node.Name == "Footer")
                {
                    this.lEt2PPMbN1H(node);
                    continue;
                }
                if (node.Name == "Visibility")
                {
                    this.hAL2PL2QHaU(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float hNK2P69tvRX(XmlNode  , List<XmlNode> FuZXh9q87xJbcjYqTHa, List<XmlNode> kj008Gq4j3ZkNxIM94W)
        {
            float num = 0.8f * Units.Centimeters;
            if (  != null)
            {
                foreach (XmlNode node in  .ChildNodes)
                {
                    if ((node.Name == "ColumnGrouping") && (this.hYA2H1dAcTc is MatrixObject))
                    {
                        num = this.V792PdrjgP9(node, FuZXh9q87xJbcjYqTHa, kj008Gq4j3ZkNxIM94W);
                    }
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float i4Z2H2pfSFL(XmlNode  , MatrixHeaderDescriptor  )
        {
            float num = 0.8f * Units.Centimeters;
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Height")
                {
                    num = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "MatrixCells")
                {
                    this.m4L2HZGcYgx(node);
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void I6J2P4lxA4O(XmlNode  )
        {
            FontStyle regular = FontStyle.Regular;
            string familyName = "Arial";
            float emSize = 10f;
            int top = 0;
            int left = 2;
            int right = 2;
            int bottom = 0;
            foreach (XmlNode node in  .ChildNodes)
            {
                switch (node.Name)
                {
                    case (node.Name == "BorderColor"):
                        this.uJE2PithiYO(node);
                        continue;
                        break;
                }
                if (node.Name == "BorderStyle")
                {
                    this.VGI2PSWtoPC(node);
                    continue;
                }
                if (node.Name == "BorderWidth")
                {
                    this.Tv62P7CbRWj(node);
                    continue;
                }
                if (node.Name == "BackgroundColor")
                {
                    if (this.hYA2H1dAcTc is ShapeObject)
                    {
                        (this.hYA2H1dAcTc as ShapeObject).FillColor = UnitsConverter.ConvertColor(node.InnerText);
                        continue;
                    }
                    if (this.hYA2H1dAcTc is MSChartObject)
                    {
                        (this.hYA2H1dAcTc as MSChartObject).Chart.BackColor = UnitsConverter.ConvertColor(node.InnerText);
                        continue;
                    }
                    if (!(this.hYA2H1dAcTc is TableObject))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as TableObject).FillColor = UnitsConverter.ConvertColor(node.InnerText);
                    continue;
                }
                if (node.Name == "BackgroundGradientType")
                {
                    if (!(this.hYA2H1dAcTc is MSChartObject))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as MSChartObject).Chart.BackGradientStyle = UnitsConverter.ConvertGradientType(node.InnerText);
                    continue;
                }
                if (node.Name == "BackgroundGradientEndColor")
                {
                    if (!(this.hYA2H1dAcTc is MSChartObject))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as MSChartObject).Chart.BackSecondaryColor = UnitsConverter.ConvertColor(node.InnerText);
                    continue;
                }
                if (node.Name == "FontStyle")
                {
                    regular = UnitsConverter.ConvertFontStyle(node.InnerText);
                    continue;
                }
                if (node.Name == "FontFamily")
                {
                    familyName = node.InnerText;
                    continue;
                }
                if (node.Name == "FontSize")
                {
                    emSize = Convert.ToSingle(UnitsConverter.ConvertFontSize(node.InnerText));
                    continue;
                }
                if (node.Name == "TextAlign")
                {
                    if (!(this.hYA2H1dAcTc is TextObject))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as TextObject).HorzAlign = UnitsConverter.ConvertTextAlign(node.InnerText);
                    continue;
                }
                if (node.Name == "VerticalAlign")
                {
                    if (!(this.hYA2H1dAcTc is TextObject))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as TextObject).VertAlign = UnitsConverter.ConvertVerticalAlign(node.InnerText);
                    continue;
                }
                if (node.Name == "WritingMode")
                {
                    if (!(this.hYA2H1dAcTc is TextObject))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as TextObject).Angle = UnitsConverter.ConvertWritingMode(node.InnerText);
                    continue;
                }
                if (node.Name == "Color")
                {
                    if (!(this.hYA2H1dAcTc is TextObject))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as TextObject).TextColor = UnitsConverter.ConvertColor(node.InnerText);
                    continue;
                }
                if (node.Name == "PaddingLeft")
                {
                    left = UnitsConverter.SizeToInt(node.InnerText, "pt");
                    continue;
                }
                if (node.Name == "PaddingRight")
                {
                    right = UnitsConverter.SizeToInt(node.InnerText, "pt");
                    continue;
                }
                if (node.Name == "PaddingTop")
                {
                    top = UnitsConverter.SizeToInt(node.InnerText, "pt");
                    continue;
                }
                if (node.Name == "PaddingBottom")
                {
                    bottom = UnitsConverter.SizeToInt(node.InnerText, "pt");
                }
            }
            if (this.hYA2H1dAcTc is TextObject)
            {
                (this.hYA2H1dAcTc as TextObject).Font = new Font(familyName, emSize, regular);
                (this.hYA2H1dAcTc as TextObject).Padding = new Padding(left, top, right, bottom);
            }
            else if (this.hYA2H1dAcTc is PictureObject)
            {
                (this.hYA2H1dAcTc as PictureObject).Padding = new Padding(left, top, right, bottom);
            }
            else if (this.hYA2H1dAcTc is MSChartObject)
            {
                (this.hYA2H1dAcTc as MSChartObject).Chart.Padding = new Padding(left, top, right, bottom);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void I9I2PEeDYx6(XmlNode  , Grid  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "ShowGridLines")
                {
                     .Enabled = UnitsConverter.BooleanToBool(node.InnerText);
                    continue;
                }
                if (node.Name == "Style")
                {
                    foreach (XmlNode node2 in node.ChildNodes)
                    {
                        if (node2.Name == "BorderStyle")
                        {
                             .LineDashStyle = UnitsConverter.ConvertBorderStyleToChartDashStyle(node2.FirstChild.InnerText);
                            continue;
                        }
                        if (node2.Name == "BorderColor")
                        {
                             .LineColor = UnitsConverter.ConvertColor(node2.FirstChild.InnerText);
                            continue;
                        }
                        if (node2.Name == "BorderWidth")
                        {
                             .LineWidth = (int) UnitsConverter.SizeToPixels(node2.FirstChild.InnerText);
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ICS2PDck7y9(XmlNode  , TableRow  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "TableCells")
                {
                    this.arE2PF2Tj3P(node);
                    continue;
                }
                if (node.Name == "Height")
                {
                     .Height = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "Visibility")
                {
                    this.hAL2PL2QHaU(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void IIw2POJV2ke(XmlNode  , Title  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Default")
                {
                     .BorderDashStyle = UnitsConverter.ConvertBorderStyleToChartDashStyle(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ijS2PTMVHhQ(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Style")
                {
                    this.I6J2P4lxA4O(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iRl2PhmWusN(XmlNode  , ref int  )
        {
            int num = (this.hYA2H1dAcTc as TableObject).RowCount - 1;
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "ReportItems")
                {
                    Base base2 = this.fnM2HOt9qsX;
                    ComponentBase base3 = this.hYA2H1dAcTc;
                    this.fnM2HOt9qsX = (this.hYA2H1dAcTc as TableObject).tdK28bJWxMM( , num).Cell;
                    this.axT2HXDamu6(node);
                    this.hYA2H1dAcTc = base3;
                    this.fnM2HOt9qsX = base2;
                    continue;
                }
                if (node.Name == "ColSpan")
                {
                    int num2 = Convert.ToInt32(node.InnerText);
                    (this.hYA2H1dAcTc as TableObject).tdK28bJWxMM( , num).Cell.ColSpan = num2;
                      += num2 - 1;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iV42Pwro94a(XmlNode  )
        {
            if (  != null)
            {
                foreach (XmlNode node in  .ChildNodes)
                {
                    if ((node.Name == "TableColumn") && (this.hYA2H1dAcTc is TableObject))
                    {
                        TableColumn column = new TableColumn();
                        (this.hYA2H1dAcTc as TableObject).Columns.Add(column);
                        this.q152Pb8JR1Y(node, column);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void J5p2HYtAjX8(XmlNode  )
        {
            this.hYA2H1dAcTc = ComponentsFactory.CreateShapeObject( .Attributes["Name"].Value, this.fnM2HOt9qsX);
            (this.hYA2H1dAcTc as ShapeObject).Shape = ShapeKind.Rectangle;
            XmlNodeList childNodes =  .ChildNodes;
            this.AHl2HoRxnKk(childNodes);
            foreach (XmlNode node in childNodes)
            {
                if (node.Name == "ReportItems")
                {
                    this.axT2HXDamu6(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JRm2HSN9LYY(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "PageHeader")
                {
                    this.cdv2HiAxKE3(node);
                    continue;
                }
                if (node.Name == "PageFooter")
                {
                    this.cdv2HiAxKE3(node);
                    continue;
                }
                if (node.Name == "PageHeight")
                {
                    this.kl92H4hmGHB.PaperHeight = UnitsConverter.SizeToMillimeters(node.InnerText);
                    continue;
                }
                if (node.Name == "PageWidth")
                {
                    this.kl92H4hmGHB.PaperWidth = UnitsConverter.SizeToMillimeters(node.InnerText);
                    continue;
                }
                if (node.Name == "LeftMargin")
                {
                    this.kl92H4hmGHB.LeftMargin = UnitsConverter.SizeToMillimeters(node.InnerText);
                    continue;
                }
                if (node.Name == "RightMargin")
                {
                    this.kl92H4hmGHB.RightMargin = UnitsConverter.SizeToMillimeters(node.InnerText);
                    continue;
                }
                if (node.Name == "TopMargin")
                {
                    this.kl92H4hmGHB.TopMargin = UnitsConverter.SizeToMillimeters(node.InnerText);
                    continue;
                }
                if (node.Name == "BottomMargin")
                {
                    this.kl92H4hmGHB.BottomMargin = UnitsConverter.SizeToMillimeters(node.InnerText);
                    continue;
                }
                if (node.Name == "Style")
                {
                    this.I6J2P4lxA4O(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void k032P398qex(XmlNode  )
        {
            Title title = (this.hYA2H1dAcTc as MSChartObject).Chart.Titles[0];
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Caption")
                {
                    title.Text = node.InnerText;
                    continue;
                }
                if (node.Name == "Style")
                {
                    this.LoV2PN4aJex(node, title);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KeM2Hp9Nf1K(XmlNode  )
        {
            this.hYA2H1dAcTc = ComponentsFactory.CreateLineObject( .Attributes["Name"].Value, this.fnM2HOt9qsX);
            XmlNodeList childNodes =  .ChildNodes;
            this.AHl2HoRxnKk(childNodes);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Kqw2Pv3XLF0(XmlNode  , Title  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Default")
                {
                     .BorderWidth = (int) UnitsConverter.SizeToPixels(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lEt2PPMbN1H(XmlNode  )
        {
            if (  != null)
            {
                foreach (XmlNode node in  .ChildNodes)
                {
                    if (node.Name == "TableRows")
                    {
                        this.Spr2PqyOagB(node);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void LoadReport(Report report, string filename)
        {
            base.Report = report;
            base.Report.Clear();
            XmlDocument document = new XmlDocument();
            document.Load(filename);
            XmlNode lastChild = document.LastChild;
            this.CdS2H7Y9ql1(lastChild);
            this.kl92H4hmGHB = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LoV2PN4aJex(XmlNode  , Title  )
        {
            FontStyle regular = FontStyle.Regular;
            string familyName = "Arial";
            float emSize = 10f;
            string textAlign = "";
            string vertAlign = "";
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "BorderColor")
                {
                    this.xmR2P1gCgph(node,  );
                    continue;
                }
                if (node.Name == "BorderStyle")
                {
                    this.IIw2POJV2ke(node,  );
                    continue;
                }
                if (node.Name == "BorderWidth")
                {
                    this.Kqw2Pv3XLF0(node,  );
                    continue;
                }
                if (node.Name == "BackgroundColor")
                {
                     .BackColor = UnitsConverter.ConvertColor(node.InnerText);
                    continue;
                }
                if (node.Name == "BackgroundGradientType")
                {
                     .BackGradientStyle = UnitsConverter.ConvertGradientType(node.InnerText);
                    continue;
                }
                if (node.Name == "BackgroundGradientEndColor")
                {
                     .BackSecondaryColor = UnitsConverter.ConvertColor(node.InnerText);
                    continue;
                }
                if (node.Name == "FontStyle")
                {
                    regular = UnitsConverter.ConvertFontStyle(node.InnerText);
                    continue;
                }
                if (node.Name == "FontFamily")
                {
                    familyName = node.InnerText;
                    continue;
                }
                if (node.Name == "FontSize")
                {
                    emSize = Convert.ToSingle(UnitsConverter.ConvertFontSize(node.InnerText));
                    continue;
                }
                if (node.Name == "TextAlign")
                {
                    textAlign = node.InnerText;
                    continue;
                }
                if (node.Name == "VerticalAlign")
                {
                    vertAlign = node.InnerText;
                    continue;
                }
                if (node.Name == "Color")
                {
                     .ForeColor = UnitsConverter.ConvertColor(node.InnerText);
                }
            }
             .Font = new Font(familyName, emSize, regular);
             .Alignment = UnitsConverter.ConvertTextAndVerticalAlign(textAlign, vertAlign);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LRB2PHv16pe(XmlNode  )
        {
            if (  != null)
            {
                foreach (XmlNode node in  .ChildNodes)
                {
                    bool flag1 = node.Name == "ReportItems";
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private XmlNode lRl2Pfg6Bru(XmlNode  )
        {
            XmlNode node = null;
            foreach (XmlNode node2 in  .ChildNodes)
            {
                if (node2.Name == "ReportItems")
                {
                    node = node2.Clone();
                }
            }
            return node;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lUF2PQDmLw8(XmlNode  , List<XmlNode> EFmOwKqnGiEDeQ0lAaG)
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "StaticColumn")
                {
                    EFmOwKqnGiEDeQ0lAaG.Add(this.lRl2Pfg6Bru(node));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void m4L2HZGcYgx(XmlNode  )
        {
            int num = 0;
            foreach (XmlNode node in  .ChildNodes)
            {
                if ((node.Name == "MatrixCell") && (this.hYA2H1dAcTc is MatrixObject))
                {
                    MatrixCellDescriptor descriptor = new MatrixCellDescriptor();
                    (this.hYA2H1dAcTc as MatrixObject).Data.Cells.Add(descriptor);
                    this.a1r2PzxhtrW(node, descriptor, num);
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void N0b2PrB5XHZ(XmlNode  , List<XmlNode> MKK2Clqc45uuHN6hsZS)
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "StaticRow")
                {
                    MKK2Clqc45uuHN6hsZS.Add(this.cBj2PusZ77u(node));
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nAd2PsH9HeW(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "DataPoint")
                {
                    this.ijS2PTMVHhQ(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nhM2H5TMW7N(XmlNode  )
        {
            this.hYA2H1dAcTc = ComponentsFactory.CreateTableObject( .Attributes["Name"].Value, this.fnM2HOt9qsX);
            XmlNodeList childNodes =  .ChildNodes;
            this.AHl2HoRxnKk(childNodes);
            XmlNode node = null;
            XmlNode node2 = null;
            XmlNode node3 = null;
            XmlNode node4 = null;
            foreach (XmlNode node5 in childNodes)
            {
                if (node5.Name == "TableColumns")
                {
                    node = node5.Clone();
                    continue;
                }
                if (node5.Name == "Header")
                {
                    node2 = node5.Clone();
                    continue;
                }
                if (node5.Name == "Details")
                {
                    node3 = node5.Clone();
                    continue;
                }
                if (node5.Name == "Footer")
                {
                    node4 = node5.Clone();
                }
            }
            this.iV42Pwro94a(node);
            this.DfM2PKrTiSy(node2);
            this.Dd82P0MwhdZ(node3);
            this.lEt2PPMbN1H(node4);
            (this.hYA2H1dAcTc as TableObject).CreateUniqueNames();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float nTM2HgZuuEh(XmlNode  , MatrixHeaderDescriptor  )
        {
            float num = 2.5f * Units.Centimeters;
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Width")
                {
                    num = UnitsConverter.SizeToPixels(node.InnerText);
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void p6b2PxEkbxy(XmlNode  , List<XmlNode> IDZRT7qSKRP8vl6gJiO)
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name != "Subtotal")
                {
                    if (node.Name == "ReportItems")
                    {
                        IDZRT7qSKRP8vl6gJiO.Add(node.Clone());
                        continue;
                    }
                    if (node.Name != "Visibility")
                    {
                        continue;
                    }
                    this.hAL2PL2QHaU(node);
                    continue;
                }
                foreach (XmlNode node2 in node.ChildNodes)
                {
                    if (node2.Name == "ReportItems")
                    {
                        IDZRT7qSKRP8vl6gJiO.Add(node2.Clone());
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ppS2PWW6NuZ(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Enabled")
                {
                    (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].Area3DStyle.Enable3D = UnitsConverter.BooleanToBool(node.InnerText);
                    continue;
                }
                if (node.Name == "Rotation")
                {
                    int num = Convert.ToInt32(node.InnerText);
                    (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].Area3DStyle.Rotation = ((num < -180) || (num > 180)) ? 30 : num;
                    continue;
                }
                if (node.Name == "Inclination")
                {
                    int num2 = Convert.ToInt32(node.InnerText);
                    (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].Area3DStyle.Inclination = ((num2 < -90) || (num2 > 90)) ? 30 : num2;
                    continue;
                }
                if (node.Name == "Perspective")
                {
                    int num3 = Convert.ToInt32(node.InnerText);
                    (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].Area3DStyle.Perspective = ((num3 < 0) || (num3 > 60)) ? 0 : num3;
                    continue;
                }
                if (node.Name == "DepthRatio")
                {
                    (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].Area3DStyle.PointDepth = Convert.ToInt32(node.InnerText);
                    continue;
                }
                if (node.Name == "Shading")
                {
                    (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].Area3DStyle.LightStyle = UnitsConverter.ConvertShading(node.InnerText);
                    continue;
                }
                if (node.Name == "GapDepth")
                {
                    (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].Area3DStyle.PointGapDepth = Convert.ToInt32(node.InnerText);
                    continue;
                }
                if (node.Name == "WallThickness")
                {
                    int num4 = Convert.ToInt32(node.InnerText);
                    (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].Area3DStyle.WallWidth = (num4 >= 0) ? ((num4 <= 30) ? num4 : 30) : 0;
                    continue;
                }
                if (node.Name == "Clustered")
                {
                    (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].Area3DStyle.IsClustered = UnitsConverter.BooleanToBool(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PQY2PyMEY3t(XmlNode  , List<XmlNode> EJqXbWqkJtmyUFP5u2c)
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name != "Subtotal")
                {
                    if (node.Name == "ReportItems")
                    {
                        EJqXbWqkJtmyUFP5u2c.Add(node.Clone());
                        continue;
                    }
                    if (node.Name != "Visibility")
                    {
                        continue;
                    }
                    this.hAL2PL2QHaU(node);
                    continue;
                }
                foreach (XmlNode node2 in node.ChildNodes)
                {
                    if (node2.Name == "ReportItems")
                    {
                        EJqXbWqkJtmyUFP5u2c.Add(node2.Clone());
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q152Pb8JR1Y(XmlNode  , TableColumn  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Width")
                {
                     .Width = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "Visibility")
                {
                    this.hAL2PL2QHaU(node);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rEs2PUwwPsJ(XmlNode  , Axis  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Visible")
                {
                     .Enabled = UnitsConverter.ConvertAxisVisibleToAxisEnabled(node.InnerText);
                    continue;
                }
                if (node.Name == "Title")
                {
                    this.Uy12PjCWLOm(node,  );
                    continue;
                }
                if (node.Name == "Margin")
                {
                     .IsMarginVisible = UnitsConverter.BooleanToBool(node.InnerText);
                    continue;
                }
                if (node.Name == "MajorTickMarks")
                {
                     .MajorTickMark.TickMarkStyle = UnitsConverter.ConvertTickMarkStyle(node.InnerText);
                    continue;
                }
                if (node.Name == "MinorTickMarks")
                {
                     .MinorTickMark.TickMarkStyle = UnitsConverter.ConvertTickMarkStyle(node.InnerText);
                    continue;
                }
                if (node.Name == "MajorGridLines")
                {
                    this.I9I2PEeDYx6(node,  .MajorGrid);
                    continue;
                }
                if (node.Name == "MinorGridLines")
                {
                    this.I9I2PEeDYx6(node,  .MinorGrid);
                    continue;
                }
                if (node.Name == "Reverse")
                {
                     .IsReversed = UnitsConverter.BooleanToBool(node.InnerText);
                    continue;
                }
                if (node.Name == "Interlaced")
                {
                     .IsInterlaced = UnitsConverter.BooleanToBool(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Spr2PqyOagB(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if ((node.Name == "TableRow") && (this.hYA2H1dAcTc is TableObject))
                {
                    TableRow row = new TableRow();
                    (this.hYA2H1dAcTc as TableObject).Rows.Add(row);
                    this.ICS2PDck7y9(node, row);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void suo2HnWeMen(XmlNode  )
        {
            this.hYA2H1dAcTc = ComponentsFactory.CreateMatrixObject( .Attributes["Name"].Value, this.fnM2HOt9qsX);
            MatrixObject obj2 = this.hYA2H1dAcTc as MatrixObject;
            obj2.AutoSize = false;
            XmlNodeList childNodes =  .ChildNodes;
            this.AHl2HoRxnKk(childNodes);
            XmlNode node = null;
            XmlNode node2 = null;
            XmlNode node3 = null;
            XmlNode node4 = null;
            foreach (XmlNode node5 in childNodes)
            {
                if (node5.Name == "ColumnGroupings")
                {
                    node = node5.Clone();
                    continue;
                }
                if (node5.Name == "RowGroupings")
                {
                    node2 = node5.Clone();
                    continue;
                }
                if (node5.Name == "MatrixColumns")
                {
                    node4 = node5.Clone();
                    continue;
                }
                if (node5.Name == "MatrixRows")
                {
                    node3 = node5.Clone();
                }
            }
            List<XmlNode> list2 = new List<XmlNode>();
            this.hNK2P69tvRX(node, list2, new List<XmlNode>());
            List<XmlNode> list4 = new List<XmlNode>();
            this.aog2PJq0RjQ(node2, list4, new List<XmlNode>());
            float num = this.CRO2HVDp363(node4);
            float num2 = this.UZn2HIVZ61n(node3);
            obj2.CreateUniqueNames();
            obj2.BuildTemplate();
            for (int i = 1; i < obj2.Columns.Count; i++)
            {
                obj2.Columns[i].Width = num;
            }
            for (int j = 1; j < obj2.Rows.Count; j++)
            {
                obj2.Rows[j].Height = num2;
            }
            int num5 = 0;
            while (num5 < obj2.Columns.Count)
            {
                int num6 = 0;
                while (true)
                {
                    if (num6 >= obj2.Rows.Count)
                    {
                        num5++;
                        break;
                    }
                    obj2.tdK28bJWxMM(num5, num6).Cell.Text = "";
                    num6++;
                }
            }
            for (int k = 0; k < list2.Count; k++)
            {
                Base base2 = this.fnM2HOt9qsX;
                ComponentBase base3 = this.hYA2H1dAcTc;
                this.fnM2HOt9qsX = obj2.tdK28bJWxMM(k + 1, 0).Cell;
                this.axT2HXDamu6(list2[k]);
                this.hYA2H1dAcTc = base3;
                this.fnM2HOt9qsX = base2;
            }
            for (int m = 0; m < list4.Count; m++)
            {
                Base base4 = this.fnM2HOt9qsX;
                ComponentBase base5 = this.hYA2H1dAcTc;
                this.fnM2HOt9qsX = obj2.tdK28bJWxMM(0, m + 1).Cell;
                this.axT2HXDamu6(list4[m]);
                this.hYA2H1dAcTc = base5;
                this.fnM2HOt9qsX = base4;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Tv62P7CbRWj(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                switch (node.Name)
                {
                    case (node.Name == "Default"):
                        if (this.hYA2H1dAcTc is MSChartObject)
                        {
                            (this.hYA2H1dAcTc as MSChartObject).Chart.BorderlineWidth = (int) UnitsConverter.SizeToPixels(node.InnerText);
                            continue;
                        }
                        if (!(this.hYA2H1dAcTc is ReportComponentBase))
                        {
                            continue;
                        }
                        (this.hYA2H1dAcTc as ReportComponentBase).Border.Width = UnitsConverter.SizeToPixels(node.InnerText);
                        continue;
                        break;
                }
                if (node.Name == "Top")
                {
                    if (!(this.hYA2H1dAcTc is ReportComponentBase))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.TopLine.Width = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "Left")
                {
                    if (!(this.hYA2H1dAcTc is ReportComponentBase))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.LeftLine.Width = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "Right")
                {
                    if (!(this.hYA2H1dAcTc is ReportComponentBase))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.RightLine.Width = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if ((node.Name == "Bottom") && (this.hYA2H1dAcTc is ReportComponentBase))
                {
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.BottomLine.Width = UnitsConverter.SizeToPixels(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uJE2PithiYO(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                switch (node.Name)
                {
                    case (node.Name == "Default"):
                        if (this.hYA2H1dAcTc is MSChartObject)
                        {
                            (this.hYA2H1dAcTc as MSChartObject).Chart.BorderlineColor = UnitsConverter.ConvertColor(node.InnerText);
                            continue;
                        }
                        if (!(this.hYA2H1dAcTc is ReportComponentBase))
                        {
                            continue;
                        }
                        (this.hYA2H1dAcTc as ReportComponentBase).Border.Color = UnitsConverter.ConvertColor(node.InnerText);
                        continue;
                        break;
                }
                if (node.Name == "Top")
                {
                    if (!(this.hYA2H1dAcTc is ReportComponentBase))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.TopLine.Color = UnitsConverter.ConvertColor(node.InnerText);
                    continue;
                }
                if (node.Name == "Left")
                {
                    if (!(this.hYA2H1dAcTc is ReportComponentBase))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.LeftLine.Color = UnitsConverter.ConvertColor(node.InnerText);
                    continue;
                }
                if (node.Name == "Right")
                {
                    if (!(this.hYA2H1dAcTc is ReportComponentBase))
                    {
                        continue;
                    }
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.RightLine.Color = UnitsConverter.ConvertColor(node.InnerText);
                    continue;
                }
                if ((node.Name == "Bottom") && (this.hYA2H1dAcTc is ReportComponentBase))
                {
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.BottomLine.Color = UnitsConverter.ConvertColor(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Uy12PjCWLOm(XmlNode  , Axis  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Caption")
                {
                     .Title = node.InnerText;
                    continue;
                }
                if (node.Name == "Style")
                {
                    string familyName = "Arial";
                    float emSize = 10f;
                    FontStyle regular = FontStyle.Regular;
                    foreach (XmlNode node2 in node.ChildNodes)
                    {
                        if (node2.Name == "FontStyle")
                        {
                            regular = UnitsConverter.ConvertFontStyle(node2.InnerText);
                            continue;
                        }
                        if (node2.Name == "FontFamily")
                        {
                            familyName = node2.InnerText;
                            continue;
                        }
                        if (node2.Name == "FontSize")
                        {
                            emSize = Convert.ToSingle(UnitsConverter.ConvertFontSize(node2.InnerText));
                            continue;
                        }
                        if (node2.Name == "TextAlign")
                        {
                             .TitleAlignment = UnitsConverter.ConvertTextAlignToStringAlignment(node2.InnerText);
                            continue;
                        }
                        if (node2.Name == "Color")
                        {
                             .TitleForeColor = UnitsConverter.ConvertColor(node2.InnerText);
                        }
                    }
                     .TitleFont = new Font(familyName, emSize, regular);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float UZn2HIVZ61n(XmlNode  )
        {
            float num = 0.8f * Units.Centimeters;
            if (  != null)
            {
                foreach (XmlNode node in  .ChildNodes)
                {
                    if ((node.Name == "MatrixRow") && (this.hYA2H1dAcTc is MatrixObject))
                    {
                        MatrixHeaderDescriptor descriptor = new MatrixHeaderDescriptor();
                        (this.hYA2H1dAcTc as MatrixObject).Data.Rows.Add(descriptor);
                        num = this.i4Z2H2pfSFL(node, descriptor);
                    }
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float V792PdrjgP9(XmlNode  , List<XmlNode> UbjrK3q12BaVFC4xbGN, List<XmlNode> u2XTmOqg1QgmUI9YhX3)
        {
            float num = 0.8f * Units.Centimeters;
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Height")
                {
                    num = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "DynamicColumns")
                {
                    this.p6b2PxEkbxy(node, UbjrK3q12BaVFC4xbGN);
                    continue;
                }
                if (node.Name == "StaticColumns")
                {
                    this.lUF2PQDmLw8(node, u2XTmOqg1QgmUI9YhX3);
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VGI2PSWtoPC(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                switch (node.Name)
                {
                    case (node.Name == "Default"):
                        if (this.hYA2H1dAcTc is MSChartObject)
                        {
                            (this.hYA2H1dAcTc as MSChartObject).Chart.BorderlineDashStyle = UnitsConverter.ConvertBorderStyleToChartDashStyle(node.InnerText);
                            continue;
                        }
                        if (!(this.hYA2H1dAcTc is ReportComponentBase))
                        {
                            continue;
                        }
                        (this.hYA2H1dAcTc as ReportComponentBase).Border.Lines = BorderLines.All;
                        (this.hYA2H1dAcTc as ReportComponentBase).Border.Style = UnitsConverter.ConvertBorderStyle(node.InnerText);
                        continue;
                        break;
                }
                if (node.Name == "Top")
                {
                    if (!(this.hYA2H1dAcTc is ReportComponentBase))
                    {
                        continue;
                    }
                    Border border = (this.hYA2H1dAcTc as ReportComponentBase).Border;
                    border.Lines |= BorderLines.Top;
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.TopLine.Style = UnitsConverter.ConvertBorderStyle(node.InnerText);
                    continue;
                }
                if (node.Name == "Left")
                {
                    if (!(this.hYA2H1dAcTc is ReportComponentBase))
                    {
                        continue;
                    }
                    Border border = (this.hYA2H1dAcTc as ReportComponentBase).Border;
                    border.Lines |= BorderLines.Left;
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.LeftLine.Style = UnitsConverter.ConvertBorderStyle(node.InnerText);
                    continue;
                }
                if (node.Name == "Right")
                {
                    if (!(this.hYA2H1dAcTc is ReportComponentBase))
                    {
                        continue;
                    }
                    Border border = (this.hYA2H1dAcTc as ReportComponentBase).Border;
                    border.Lines |= BorderLines.Right;
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.RightLine.Style = UnitsConverter.ConvertBorderStyle(node.InnerText);
                    continue;
                }
                if ((node.Name == "Bottom") && (this.hYA2H1dAcTc is ReportComponentBase))
                {
                    Border border = (this.hYA2H1dAcTc as ReportComponentBase).Border;
                    border.Lines |= BorderLines.Bottom;
                    (this.hYA2H1dAcTc as ReportComponentBase).Border.BottomLine.Style = UnitsConverter.ConvertBorderStyle(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Vyx2PGftqGy(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Axis")
                {
                    this.rEs2PUwwPsJ(node, (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].AxisY);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float wCn2PcncZdg(XmlNode  , List<XmlNode> tG7RfOqCu83EtTCKtUs, List<XmlNode> HCayjDqtoKdbaCwUpN6)
        {
            float num = 2.5f * Units.Centimeters;
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Width")
                {
                    num = UnitsConverter.SizeToPixels(node.InnerText);
                    continue;
                }
                if (node.Name == "DynamicRows")
                {
                    this.PQY2PyMEY3t(node, tG7RfOqCu83EtTCKtUs);
                    continue;
                }
                if (node.Name == "StaticRows")
                {
                    this.N0b2PrB5XHZ(node, HCayjDqtoKdbaCwUpN6);
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xmR2P1gCgph(XmlNode  , Title  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Default")
                {
                     .BorderColor = UnitsConverter.ConvertColor(node.InnerText);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yxr2P9TimDZ(XmlNode  )
        {
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "Axis")
                {
                    this.rEs2PUwwPsJ(node, (this.hYA2H1dAcTc as MSChartObject).Chart.ChartAreas[0].AxisX);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zLA2HMCqmo2(XmlNode  )
        {
            this.kl92H4hmGHB ??= ComponentsFactory.CreateReportPage(base.Report);
            this.fnM2HOt9qsX = ComponentsFactory.CreateDataBand(this.kl92H4hmGHB);
            foreach (XmlNode node in  .ChildNodes)
            {
                if (node.Name == "ReportItems")
                {
                    this.axT2HXDamu6(node);
                    continue;
                }
                if (node.Name == "Height")
                {
                    (this.fnM2HOt9qsX as DataBand).Height = UnitsConverter.SizeToPixels(node.InnerText);
                }
            }
        }
    }
}

