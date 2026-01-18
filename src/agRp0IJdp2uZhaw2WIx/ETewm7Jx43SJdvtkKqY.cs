namespace agRp0IJdp2uZhaw2WIx
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Matrix;
    using FastReport.MSChart;
    using FastReport.Table;
    using FastReport.Utils;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.DataVisualization.Charting;
    using UA2dOfdyavFZr34oVbT;

    internal class ETewm7Jx43SJdvtkKqY : ExportPlugin
    {
        private StreamWriter aHJIiBTD5Ws;
        private ReportPage wWVIiyBreX6;
        private Base vHCIiuT6Ggg;
        private ReportComponentBase lLVIirCfg35;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ETewm7Jx43SJdvtkKqY()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ETewm7Jx43SJdvtkKqY(Designer  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void B44IiOY4BpI()
        {
            this.aHJIiBTD5Ws.WriteLine("  <PageHeight>" + LYx86YdGYF53unwpJGp.f7OWbiobpZ(this.wWVIiyBreX6.PaperHeight) + "</PageHeight>");
            this.aHJIiBTD5Ws.WriteLine("  <PageWidth>" + LYx86YdGYF53unwpJGp.f7OWbiobpZ(this.wWVIiyBreX6.PaperWidth) + "</PageWidth>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CJFIiL9yZaZ(Axis  )
        {
            this.aHJIiBTD5Ws.WriteLine("          <Axis>");
            this.aHJIiBTD5Ws.WriteLine("            <Visible>" + LYx86YdGYF53unwpJGp.ahEWcoErjF( .Enabled) + "</Visible>");
            this.aHJIiBTD5Ws.WriteLine("            <Title>");
            this.aHJIiBTD5Ws.WriteLine("              <Caption>" +  .Title + "</Caption>");
            this.aHJIiBTD5Ws.WriteLine("              <Style>");
            this.aHJIiBTD5Ws.WriteLine("                <FontStyle>" + LYx86YdGYF53unwpJGp.nbAWKfIAVQ( .TitleFont.Style) + "</FontStyle>");
            this.aHJIiBTD5Ws.WriteLine("                <FontFamily>" + LYx86YdGYF53unwpJGp.D8VWa7Wo3R( .TitleFont.FontFamily) + "</FontFamily>");
            this.aHJIiBTD5Ws.WriteLine("                <FontSize>" + LYx86YdGYF53unwpJGp.CrXWHettB7( .TitleFont.Size) + "</FontSize>");
            this.aHJIiBTD5Ws.WriteLine("                <TextAlign>" + LYx86YdGYF53unwpJGp.uf2WzuN0Op( .TitleAlignment) + "</TextAlign>");
            this.aHJIiBTD5Ws.WriteLine("                <Color>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j( .TitleForeColor) + "</Color>");
            this.aHJIiBTD5Ws.WriteLine("              </Style>");
            this.aHJIiBTD5Ws.WriteLine("            </Title>");
            this.aHJIiBTD5Ws.WriteLine("            <Margin>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD( .IsMarginVisible) + "</Margin>");
            this.aHJIiBTD5Ws.WriteLine("            <MajorTickMarks>" + LYx86YdGYF53unwpJGp.M3wWJAwf56( .MajorTickMark.TickMarkStyle) + "</MajorTickMarks>");
            this.aHJIiBTD5Ws.WriteLine("            <MinorTickMarks>" + LYx86YdGYF53unwpJGp.M3wWJAwf56( .MinorTickMark.TickMarkStyle) + "</MinorTickMarks>");
            this.aHJIiBTD5Ws.WriteLine("            <MajorGridLines>");
            this.Md9IiNTCJtU( .MajorGrid);
            this.aHJIiBTD5Ws.WriteLine("            </MajorGridLines>");
            this.aHJIiBTD5Ws.WriteLine("            <MinorGridLines>");
            this.Md9IiNTCJtU( .MinorGrid);
            this.aHJIiBTD5Ws.WriteLine("            </MinorGridLines>");
            this.aHJIiBTD5Ws.WriteLine("            <Reverse>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD( .IsReversed) + "</Reverse>");
            this.aHJIiBTD5Ws.WriteLine("            <Interlaced>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD( .IsInterlaced) + "</Interlaced>");
            this.aHJIiBTD5Ws.WriteLine("          </Axis>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cOxIieRxGYG()
        {
            MatrixObject obj2 = this.lLVIirCfg35 as MatrixObject;
            ReportComponentBase base2 = this.lLVIirCfg35;
            TableCell cell = obj2.tdK28bJWxMM(0, 0).Cell;
            this.aHJIiBTD5Ws.WriteLine("        <RowGroupings>");
            this.aHJIiBTD5Ws.WriteLine("          <RowGrouping>");
            this.aHJIiBTD5Ws.WriteLine("            <Width>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(obj2.Columns[0].Width) + "</Width>");
            this.aHJIiBTD5Ws.WriteLine("            <DynamicRows>");
            this.aHJIiBTD5Ws.WriteLine("              <Grouping Name=\"DynamicRowsGrouping1\">");
            this.aHJIiBTD5Ws.WriteLine("                <GroupExpressions>");
            this.aHJIiBTD5Ws.WriteLine("                  <GroupExpression></GroupExpression>");
            this.aHJIiBTD5Ws.WriteLine("                </GroupExpressions>");
            this.aHJIiBTD5Ws.WriteLine("              </Grouping>");
            this.aHJIiBTD5Ws.WriteLine("              <ReportItems>");
            cell = obj2.tdK28bJWxMM(0, 1).Cell;
            this.aHJIiBTD5Ws.WriteLine("                <Textbox Name=\"" + cell.Name + "\">");
            base2 = this.lLVIirCfg35;
            this.lLVIirCfg35 = cell;
            this.mFIIi7MPaPy("                  ");
            this.lLVIirCfg35 = base2;
            this.aHJIiBTD5Ws.WriteLine("                  <CanGrow>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(cell.CanGrow) + "</CanGrow>");
            this.aHJIiBTD5Ws.WriteLine("                  <CanShrink>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(cell.CanShrink) + "</CanShrink>");
            this.aHJIiBTD5Ws.WriteLine("                  <Value>" + cell.Text + "</Value>");
            this.aHJIiBTD5Ws.WriteLine("                </Textbox>");
            this.aHJIiBTD5Ws.WriteLine("              </ReportItems>");
            this.aHJIiBTD5Ws.WriteLine("              <Subtotal>");
            this.aHJIiBTD5Ws.WriteLine("                <ReportItems>");
            cell = obj2.tdK28bJWxMM(0, obj2.RowCount - 1).Cell;
            this.aHJIiBTD5Ws.WriteLine("                  <Textbox Name=\"" + cell.Name + "\">");
            base2 = this.lLVIirCfg35;
            this.lLVIirCfg35 = cell;
            this.mFIIi7MPaPy("                    ");
            this.lLVIirCfg35 = base2;
            this.aHJIiBTD5Ws.WriteLine("                    <CanGrow>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(cell.CanGrow) + "</CanGrow>");
            this.aHJIiBTD5Ws.WriteLine("                    <CanShrink>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(cell.CanShrink) + "</CanShrink>");
            this.aHJIiBTD5Ws.WriteLine("                    <Value>" + cell.Text + "</Value>");
            this.aHJIiBTD5Ws.WriteLine("                  </Textbox>");
            this.aHJIiBTD5Ws.WriteLine("                </ReportItems>");
            this.aHJIiBTD5Ws.WriteLine("              </Subtotal>");
            this.oEiIi1Lciea(cell.Visible, "              ");
            this.aHJIiBTD5Ws.WriteLine("            </DynamicRows>");
            this.aHJIiBTD5Ws.WriteLine("          </RowGrouping>");
            this.aHJIiBTD5Ws.WriteLine("        </RowGroupings>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void db2IiPawUQR(MatrixObject  )
        {
            this.aHJIiBTD5Ws.WriteLine("      <Matrix Name=\"" +  .Name + "\">");
            this.lLVIirCfg35 =  ;
            this.LiXIihRCdNc();
            this.u4eIiWdoyLK();
            this.cOxIieRxGYG();
            this.o0vIibWmwnX();
            this.KHVIiwZ97OW();
            this.aHJIiBTD5Ws.WriteLine("      </Matrix>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DjsIiTBKPwa()
        {
            this.aHJIiBTD5Ws.WriteLine("        <CategoryAxis>");
            this.CJFIiL9yZaZ((this.lLVIirCfg35 as MSChartObject).Chart.ChartAreas[0].AxisX);
            this.aHJIiBTD5Ws.WriteLine("        </CategoryAxis>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Dk5Iia0G9gy(SubreportObject  )
        {
            this.aHJIiBTD5Ws.WriteLine("      <Subreport Name=\"" +  .Name + "\">");
            this.lLVIirCfg35 =  ;
            this.LiXIihRCdNc();
            this.aHJIiBTD5Ws.WriteLine("        <ReportName>" +  .Name + "</ReportName>");
            this.aHJIiBTD5Ws.WriteLine("      </Subreport>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void E16IiFKFcO7(LineObject  )
        {
            this.aHJIiBTD5Ws.WriteLine("      <Line Name=\"" +  .Name + "\">");
            this.lLVIirCfg35 =  ;
            this.LiXIihRCdNc();
            this.aHJIiBTD5Ws.WriteLine("      </Line>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ehPIiv0bGWM()
        {
            Legend legend = (this.lLVIirCfg35 as MSChartObject).Chart.Legends[0];
            this.aHJIiBTD5Ws.WriteLine("        <Legend>");
            this.aHJIiBTD5Ws.WriteLine("          <Visible>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(legend.Enabled) + "</Visible>");
            this.aHJIiBTD5Ws.WriteLine("          <Position>" + LYx86YdGYF53unwpJGp.HmAWdaKsAx(legend.Docking, legend.Alignment) + "</Position>");
            this.aHJIiBTD5Ws.WriteLine("          <Layout>" + LYx86YdGYF53unwpJGp.i7nW6ZCiKn(legend.LegendStyle) + "</Layout>");
            this.aHJIiBTD5Ws.WriteLine("          <InsidePlotArea>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(legend.IsDockedInsideChartArea) + "</InsidePlotArea>");
            this.aHJIiBTD5Ws.WriteLine("        </Legend>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fw8IityTPhp()
        {
            Title title = (this.lLVIirCfg35 as MSChartObject).Chart.Titles[0];
            this.aHJIiBTD5Ws.WriteLine("        <Title>");
            this.aHJIiBTD5Ws.WriteLine("          <Caption>" + this.SkFIiXroH8R(title.Text) + "</Caption>");
            this.Lc5Ii4cw3vW(title, "          ");
            this.aHJIiBTD5Ws.WriteLine("        </Title>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override string GetFilter() => 
            new MyRes("FileFilters").Get("RdlFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Hg8Ii6xQbSE()
        {
            this.aHJIiBTD5Ws.WriteLine("  <Description>" + this.SkFIiXroH8R(base.Report.ReportInfo.Description) + "</Description>");
            this.aHJIiBTD5Ws.WriteLine("  <Author>" + base.Report.ReportInfo.Author + "</Author>");
            this.B44IiOY4BpI();
            this.XJsIixhRaPe();
            this.HQxIifagXXJ();
            this.NWkIiQAT3NV();
            this.aHJIiBTD5Ws.WriteLine("  <Width>" + LYx86YdGYF53unwpJGp.f7OWbiobpZ(this.wWVIiyBreX6.PaperWidth) + "</Width>");
            this.WpBIida3Ne6();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HQxIifagXXJ()
        {
            this.aHJIiBTD5Ws.WriteLine("  <Body>");
            if ((this.wWVIiyBreX6.Bands.Count == 0) || !(this.wWVIiyBreX6.Bands[0] is DataBand))
            {
                this.aHJIiBTD5Ws.WriteLine("    <Height>0.0pt</Height>");
            }
            else
            {
                this.aHJIiBTD5Ws.WriteLine("    <Height>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(this.wWVIiyBreX6.Bands[0].Height) + "</Height>");
                this.vHCIiuT6Ggg = this.wWVIiyBreX6.Bands[0] as DataBand;
                this.rjqIiHv16xt();
            }
            this.aHJIiBTD5Ws.WriteLine("  </Body>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void htLIijoOiXX()
        {
            this.aHJIiBTD5Ws.WriteLine("        <TableColumns>");
            foreach (TableColumn column in (this.lLVIirCfg35 as TableObject).Columns)
            {
                this.mG9IiC4oocO(column);
            }
            this.aHJIiBTD5Ws.WriteLine("        </TableColumns>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void J9sIiDmhvsD(ShapeObject  )
        {
            this.aHJIiBTD5Ws.WriteLine("      <Rectangle Name=\"" +  .Name + "\">");
            this.lLVIirCfg35 =  ;
            this.LiXIihRCdNc();
            this.aHJIiBTD5Ws.WriteLine("      </Rectangle>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jEUIiRBb8cB()
        {
            MSChartObject obj2 = this.lLVIirCfg35 as MSChartObject;
            this.aHJIiBTD5Ws.WriteLine("        <ThreeDProperties>");
            this.aHJIiBTD5Ws.WriteLine("          <Enabled>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(obj2.Chart.ChartAreas[0].Area3DStyle.Enable3D) + "</Enabled>");
            this.aHJIiBTD5Ws.WriteLine("          <Rotation>" + obj2.Chart.ChartAreas[0].Area3DStyle.Rotation.ToString() + "</Rotation>");
            this.aHJIiBTD5Ws.WriteLine("          <Inclination>" + obj2.Chart.ChartAreas[0].Area3DStyle.Inclination.ToString() + "</Inclination>");
            this.aHJIiBTD5Ws.WriteLine("          <Perspective>" + obj2.Chart.ChartAreas[0].Area3DStyle.Perspective.ToString() + "</Perspective>");
            this.aHJIiBTD5Ws.WriteLine("          <DepthRatio>" + obj2.Chart.ChartAreas[0].Area3DStyle.PointDepth.ToString() + "</DepthRatio>");
            this.aHJIiBTD5Ws.WriteLine("          <Shading>" + LYx86YdGYF53unwpJGp.ljpWBnoPLs(obj2.Chart.ChartAreas[0].Area3DStyle.LightStyle) + "</Shading>");
            this.aHJIiBTD5Ws.WriteLine("          <GapDepth>" + obj2.Chart.ChartAreas[0].Area3DStyle.PointGapDepth.ToString() + "</GapDepth>");
            this.aHJIiBTD5Ws.WriteLine("          <WallThickness>" + obj2.Chart.ChartAreas[0].Area3DStyle.WallWidth.ToString() + "</WallThickness>");
            this.aHJIiBTD5Ws.WriteLine("          <Clustered>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(obj2.Chart.ChartAreas[0].Area3DStyle.IsClustered) + "</Clustered>");
            this.aHJIiBTD5Ws.WriteLine("        </ThreeDProperties>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JGQIi9XFaTu()
        {
            this.aHJIiBTD5Ws.WriteLine("        <Header>");
            this.aHJIiBTD5Ws.WriteLine("          <TableRows>");
            this.wYfIiUlfmho((this.lLVIirCfg35 as TableObject).Rows[0], 0);
            this.aHJIiBTD5Ws.WriteLine("          </TableRows>");
            this.aHJIiBTD5Ws.WriteLine("        </Header>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jvCIi3PdSf5()
        {
            TableObject obj2 = this.lLVIirCfg35 as TableObject;
            if (obj2.Rows.Count > 2)
            {
                this.aHJIiBTD5Ws.WriteLine("        <Footer>");
                this.aHJIiBTD5Ws.WriteLine("          <TableRows>");
                this.wYfIiUlfmho(obj2.Rows[obj2.Rows.Count - 1], obj2.Rows.Count - 1);
                this.aHJIiBTD5Ws.WriteLine("          </TableRows>");
                this.aHJIiBTD5Ws.WriteLine("        </Footer>");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void K7rIiicl8sC(string  )
        {
            this.aHJIiBTD5Ws.WriteLine(  + "  <BorderColor>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Default>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j(this.lLVIirCfg35.Border.Color) + "</Default>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Left>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j(this.lLVIirCfg35.Border.LeftLine.Color) + "</Left>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Right>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j(this.lLVIirCfg35.Border.RightLine.Color) + "</Right>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Top>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j(this.lLVIirCfg35.Border.TopLine.Color) + "</Top>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Bottom>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j(this.lLVIirCfg35.Border.BottomLine.Color) + "</Bottom>");
            this.aHJIiBTD5Ws.WriteLine(  + "  </BorderColor>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kgqIiKfYLmI(PictureObject  )
        {
            this.aHJIiBTD5Ws.WriteLine("      <Image Name=\"" +  .Name + "\">");
            this.lLVIirCfg35 =  ;
            this.LiXIihRCdNc();
            this.aHJIiBTD5Ws.WriteLine("        <Source>External</Source>");
            this.aHJIiBTD5Ws.WriteLine("        <Value>" +  .ImageLocation + "</Value>");
            this.aHJIiBTD5Ws.WriteLine("        <Sizing>" + LYx86YdGYF53unwpJGp.YEMWxTbXbc( .SizeMode) + "</Sizing>");
            this.aHJIiBTD5Ws.WriteLine("      </Image>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KHVIiwZ97OW()
        {
            MatrixObject obj2 = this.lLVIirCfg35 as MatrixObject;
            this.aHJIiBTD5Ws.WriteLine("        <MatrixRows>");
            this.aHJIiBTD5Ws.WriteLine("          <MatrixRow>");
            this.aHJIiBTD5Ws.WriteLine("            <Height>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(obj2.Rows[1].Height) + "</Height>");
            this.aHJIiBTD5Ws.WriteLine("            <MatrixCells>");
            TableCell cell = obj2.tdK28bJWxMM(1, 1).Cell;
            this.aHJIiBTD5Ws.WriteLine("              <MatrixCell>");
            this.aHJIiBTD5Ws.WriteLine("                <ReportItems>");
            this.aHJIiBTD5Ws.WriteLine("                  <Textbox Name=\"" + cell.Name + "\">");
            ReportComponentBase base2 = this.lLVIirCfg35;
            this.lLVIirCfg35 = cell;
            this.mFIIi7MPaPy("                    ");
            this.lLVIirCfg35 = base2;
            this.aHJIiBTD5Ws.WriteLine("                    <CanGrow>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(cell.CanGrow) + "</CanGrow>");
            this.aHJIiBTD5Ws.WriteLine("                    <CanShrink>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(cell.CanShrink) + "</CanShrink>");
            this.aHJIiBTD5Ws.WriteLine("                    <Value>" + cell.Text + "</Value>");
            this.aHJIiBTD5Ws.WriteLine("                  </Textbox>");
            this.aHJIiBTD5Ws.WriteLine("                </ReportItems>");
            this.aHJIiBTD5Ws.WriteLine("              </MatrixCell>");
            this.aHJIiBTD5Ws.WriteLine("            </MatrixCells>");
            this.aHJIiBTD5Ws.WriteLine("          </MatrixRow>");
            this.aHJIiBTD5Ws.WriteLine("        </MatrixRows>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Lc5Ii4cw3vW(Title  , string  )
        {
            this.aHJIiBTD5Ws.WriteLine(  + "<Style>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <BorderColor>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Default>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j( .BorderColor) + "</Default>");
            this.aHJIiBTD5Ws.WriteLine(  + "  </BorderColor>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <BorderStyle>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Default>" + LYx86YdGYF53unwpJGp.aZWWyVdLDm( .BorderDashStyle) + "</Default>");
            this.aHJIiBTD5Ws.WriteLine(  + "  </BorderStyle>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <BorderWidth>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Default>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT((float)  .BorderWidth) + "</Default>");
            this.aHJIiBTD5Ws.WriteLine(  + "  </BorderWidth>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <BackgroundColor>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j( .BackColor) + "</BackgroundColor>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <BackgroundGradientType>" + LYx86YdGYF53unwpJGp.AGMWqqDrMx( .BackGradientStyle) + "</BackgroundGradientType>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <BackgroundGradientEndColor>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j( .BackSecondaryColor) + "</BackgroundGradientEndColor>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <FontStyle>" + LYx86YdGYF53unwpJGp.nbAWKfIAVQ( .Font.Style) + "</FontStyle>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <FontFamily>" + LYx86YdGYF53unwpJGp.D8VWa7Wo3R( .Font.FontFamily) + "</FontFamily>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <FontSize>" + LYx86YdGYF53unwpJGp.CrXWHettB7( .Font.Size) + "</FontSize>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <TextAlign>" + LYx86YdGYF53unwpJGp.plQWu8TtFv( .Alignment) + "</TextAlign>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <VerticalAlign>" + LYx86YdGYF53unwpJGp.Tf0WrhPs15( .Alignment) + "</VerticalAlign>");
            this.aHJIiBTD5Ws.WriteLine(  + "  <Color>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j( .ForeColor) + "</Color>");
            this.aHJIiBTD5Ws.WriteLine(  + "</Style>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LiXIihRCdNc()
        {
            this.aHJIiBTD5Ws.WriteLine("        <Top>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(this.lLVIirCfg35.Top) + "</Top>");
            this.aHJIiBTD5Ws.WriteLine("        <Left>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(this.lLVIirCfg35.Left) + "</Left>");
            this.aHJIiBTD5Ws.WriteLine("        <Height>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(this.lLVIirCfg35.Height) + "</Height>");
            this.aHJIiBTD5Ws.WriteLine("        <Width>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(this.lLVIirCfg35.Width) + "</Width>");
            this.mFIIi7MPaPy("        ");
            this.oEiIi1Lciea(this.lLVIirCfg35.Visible, "        ");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LT0IiqQUsig(TextObject  )
        {
            this.aHJIiBTD5Ws.WriteLine("      <Textbox Name=\"" +  .Name + "\">");
            this.lLVIirCfg35 =  ;
            this.LiXIihRCdNc();
            this.aHJIiBTD5Ws.WriteLine("        <CanGrow>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD( .CanGrow) + "</CanGrow>");
            this.aHJIiBTD5Ws.WriteLine("        <CanShrink>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD( .CanShrink) + "</CanShrink>");
            this.aHJIiBTD5Ws.WriteLine("        <Value>" + this.SkFIiXroH8R( .Text) + "</Value>");
            this.aHJIiBTD5Ws.WriteLine("      </Textbox>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Md9IiNTCJtU(Grid  )
        {
            this.aHJIiBTD5Ws.WriteLine("              <ShowGridLines>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD( .Enabled) + "</ShowGridLines>");
            this.aHJIiBTD5Ws.WriteLine("              <Style>");
            this.aHJIiBTD5Ws.WriteLine("                <BorderStyle>" + LYx86YdGYF53unwpJGp.aZWWyVdLDm( .LineDashStyle) + "</BorderStyle>");
            this.aHJIiBTD5Ws.WriteLine("                <BorderColor>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j( .LineColor) + "</BorderColor>");
            this.aHJIiBTD5Ws.WriteLine("                <BorderWidth>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT((float)  .LineWidth) + "</BorderWidth>");
            this.aHJIiBTD5Ws.WriteLine("              </Style>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mFIIi7MPaPy(string  )
        {
            this.aHJIiBTD5Ws.WriteLine(  + "<Style>");
            this.XtvIiMvc16Q( );
            this.K7rIiicl8sC( );
            this.zOhIiSekkCq( );
            switch (this.lLVIirCfg35)
            {
                case (TextObject _):
                {
                    TextObject obj2 = this.lLVIirCfg35 as TextObject;
                    this.aHJIiBTD5Ws.WriteLine(  + "  <FontStyle>" + LYx86YdGYF53unwpJGp.nbAWKfIAVQ(obj2.Font.Style) + "</FontStyle>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <FontFamily>" + LYx86YdGYF53unwpJGp.D8VWa7Wo3R(obj2.Font.FontFamily) + "</FontFamily>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <FontSize>" + LYx86YdGYF53unwpJGp.CrXWHettB7(obj2.Font.Size) + "</FontSize>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <TextAlign>" + LYx86YdGYF53unwpJGp.UyiWmZWx0h(obj2.HorzAlign) + "</TextAlign>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <VerticalAlign>" + LYx86YdGYF53unwpJGp.xiXW00Cdy0(obj2.VertAlign) + "</VerticalAlign>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <WritingMode>" + LYx86YdGYF53unwpJGp.qq1WP8rAbU(obj2.Angle) + "</WritingMode>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <Color>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j(obj2.TextColor) + "</Color>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingBottom>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj2.Padding.Bottom) + "</PaddingBottom>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingLeft>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj2.Padding.Left) + "</PaddingLeft>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingRight>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj2.Padding.Right) + "</PaddingRight>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingTop>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj2.Padding.Top) + "</PaddingTop>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <BackgroundColor>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j(obj2.FillColor) + "</BackgroundColor>");
                    break;
                }
                case (ShapeObject _):
                    this.aHJIiBTD5Ws.WriteLine(  + "  <BackgroundColor>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j((this.lLVIirCfg35 as ShapeObject).FillColor) + "</BackgroundColor>");
                    break;

                case (MSChartObject _):
                {
                    MSChartObject obj3 = this.lLVIirCfg35 as MSChartObject;
                    this.aHJIiBTD5Ws.WriteLine(  + "  <BackgroundColor>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j(obj3.Chart.BackColor) + "</BackgroundColor>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <BackgroundGradientType>" + LYx86YdGYF53unwpJGp.AGMWqqDrMx(obj3.Chart.BackGradientStyle) + "</BackgroundGradientType>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <BackgroundGradientEndColor>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j(obj3.Chart.BackSecondaryColor) + "</BackgroundGradientEndColor>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingBottom>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj3.Chart.Padding.Bottom) + "</PaddingBottom>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingLeft>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj3.Chart.Padding.Left) + "</PaddingLeft>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingRight>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj3.Chart.Padding.Right) + "</PaddingRight>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingTop>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj3.Chart.Padding.Top) + "</PaddingTop>");
                    break;
                }
                case (TableObject _):
                    this.aHJIiBTD5Ws.WriteLine(  + "  <BackgroundColor>" + LYx86YdGYF53unwpJGp.pNqWFwNA7j((this.lLVIirCfg35 as TableObject).FillColor) + "</BackgroundColor>");
                    break;

                case (PictureObject _):
                {
                    PictureObject obj4 = this.lLVIirCfg35 as PictureObject;
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingBottom>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj4.Padding.Bottom) + "</PaddingBottom>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingLeft>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj4.Padding.Left) + "</PaddingLeft>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingRight>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj4.Padding.Right) + "</PaddingRight>");
                    this.aHJIiBTD5Ws.WriteLine(  + "  <PaddingTop>" + LYx86YdGYF53unwpJGp.JP8WhFiOe2(obj4.Padding.Top) + "</PaddingTop>");
                    break;
                }
            }
            this.aHJIiBTD5Ws.WriteLine(  + "</Style>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mG9IiC4oocO(TableColumn  )
        {
            this.aHJIiBTD5Ws.WriteLine("          <TableColumn>");
            this.aHJIiBTD5Ws.WriteLine("            <Width>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT( .Width) + "</Width>");
            this.oEiIi1Lciea( .Visible, "            ");
            this.aHJIiBTD5Ws.WriteLine("          </TableColumn>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NWkIiQAT3NV()
        {
            this.aHJIiBTD5Ws.WriteLine("  <PageFooter>");
            PageFooterBand pageFooter = this.wWVIiyBreX6.PageFooter;
            if (pageFooter == null)
            {
                this.aHJIiBTD5Ws.WriteLine("    <Height>0.0pt</Height>");
                this.aHJIiBTD5Ws.WriteLine("    <PrintOnFirstPage>true</PrintOnFirstPage>");
                this.aHJIiBTD5Ws.WriteLine("    <PrintOnLastPage>true</PrintOnLastPage>");
            }
            else
            {
                this.aHJIiBTD5Ws.WriteLine("    <Height>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(pageFooter.Height) + "</Height>");
                string str = pageFooter.PrintOn.ToString();
                bool flag = str.Contains(PrintOn.FirstPage.ToString());
                bool flag2 = str.Contains(PrintOn.LastPage.ToString());
                this.aHJIiBTD5Ws.WriteLine("    <PrintOnFirstPage>" + flag.ToString().ToLower() + "</PrintOnFirstPage>");
                this.aHJIiBTD5Ws.WriteLine("    <PrintOnLastPage>" + flag2.ToString().ToLower() + "</PrintOnLastPage>");
                this.vHCIiuT6Ggg = pageFooter;
                this.rjqIiHv16xt();
            }
            this.aHJIiBTD5Ws.WriteLine("  </PageFooter>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void o0vIibWmwnX()
        {
            MatrixObject obj2 = this.lLVIirCfg35 as MatrixObject;
            this.aHJIiBTD5Ws.WriteLine("        <MatrixColumns>");
            this.aHJIiBTD5Ws.WriteLine("          <MatrixColumn>");
            this.aHJIiBTD5Ws.WriteLine("            <Width>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(obj2.Columns[0].Width) + "</Width>");
            this.aHJIiBTD5Ws.WriteLine("          </MatrixColumn>");
            this.aHJIiBTD5Ws.WriteLine("        </MatrixColumns>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oEiIi1Lciea(bool  , string  )
        {
            if (! )
            {
                this.aHJIiBTD5Ws.WriteLine(  + "<Visibility>");
                this.aHJIiBTD5Ws.WriteLine(  + "  <Hidden>=true</Hidden>");
                this.aHJIiBTD5Ws.WriteLine(  + "</Visibility>");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rifIi0pVodM(TableObject  )
        {
            this.aHJIiBTD5Ws.WriteLine("      <Table Name=\"" +  .Name + "\">");
            this.lLVIirCfg35 =  ;
            this.LiXIihRCdNc();
            this.htLIijoOiXX();
            this.JGQIi9XFaTu();
            this.YJnIiGx8y5L();
            this.jvCIi3PdSf5();
            this.aHJIiBTD5Ws.WriteLine("      </Table>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rjqIiHv16xt()
        {
            switch (this.vHCIiuT6Ggg.AllObjects.Count)
            {
                case (this.vHCIiuT6Ggg.AllObjects.Count == 0):
                    break;

                default:
                    this.aHJIiBTD5Ws.WriteLine("    <ReportItems>");
                    foreach (object obj2 in this.vHCIiuT6Ggg.AllObjects)
                    {
                        if (obj2 is LineObject)
                        {
                            this.E16IiFKFcO7(obj2 as LineObject);
                            continue;
                        }
                        if (obj2 is ShapeObject)
                        {
                            this.J9sIiDmhvsD(obj2 as ShapeObject);
                            continue;
                        }
                        if (obj2 is TextObject)
                        {
                            if (obj2 is TableCell)
                            {
                                continue;
                            }
                            this.LT0IiqQUsig(obj2 as TextObject);
                            continue;
                        }
                        if (obj2 is PictureObject)
                        {
                            this.kgqIiKfYLmI(obj2 as PictureObject);
                            continue;
                        }
                        if (obj2 is SubreportObject)
                        {
                            this.Dk5Iia0G9gy(obj2 as SubreportObject);
                            continue;
                        }
                        if (obj2 is MSChartObject)
                        {
                            this.W4BIimQyvRp(obj2 as MSChartObject);
                            continue;
                        }
                        if (obj2 is TableObject)
                        {
                            this.rifIi0pVodM(obj2 as TableObject);
                            continue;
                        }
                        if (obj2 is MatrixObject)
                        {
                            this.db2IiPawUQR(obj2 as MatrixObject);
                            continue;
                        }
                        TextObject obj3 = new TextObject();
                        ReportComponentBase base2 = obj2 as ReportComponentBase;
                        obj3.Name = base2.Name;
                        obj3.Text = base2.Name;
                        obj3.Top = base2.Top;
                        obj3.Left = base2.Left;
                        obj3.Width = base2.Width;
                        obj3.Height = base2.Height;
                        obj3.Visible = base2.Visible;
                        this.LT0IiqQUsig(obj3);
                    }
                    this.aHJIiBTD5Ws.WriteLine("    </ReportItems>");
                    break;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveReport(Report  , string  )
        {
            if (MessageBox.Show(new MyRes("Messages").Get("WarningSaveRDL"), new MyRes("Messages").Get("Attention"), MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                base.Report =  ;
                this.wWVIiyBreX6 = base.Report.Pages[0] as ReportPage;
                if (this.wWVIiyBreX6 != null)
                {
                    using (this.aHJIiBTD5Ws = new StreamWriter(new FileStream( , FileMode.Create)))
                    {
                        this.aHJIiBTD5Ws.WriteLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
                        this.aHJIiBTD5Ws.WriteLine("<Report xmlns:rd=\"http://schemas.microsoft.com/sqlserver/reporting/2005/01/reportdefinition\" xmlns=\"http://schemas.microsoft.com/sqlserver/reporting/2005/01/reportdefinition\">");
                        this.Hg8Ii6xQbSE();
                        this.aHJIiBTD5Ws.WriteLine("</Report>");
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string SkFIiXroH8R(string  )
        {
              =  .Replace(Environment.NewLine, "&#13;&#10;");
              =  .Replace("&", "&amp;");
              =  .Replace("'", "&apos;");
              =  .Replace("\"", "&quot;");
              =  .Replace("<", "&lt;");
              =  .Replace(">", "&gt;");
            return  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TuUIiEhTNQr(TableCell  )
        {
            this.aHJIiBTD5Ws.WriteLine("                <TableCell>");
            this.aHJIiBTD5Ws.WriteLine("                  <ReportItems>");
            this.aHJIiBTD5Ws.WriteLine("                    <Textbox Name=\"" +  .Name + "\">");
            ReportComponentBase base2 = this.lLVIirCfg35;
            this.lLVIirCfg35 =  ;
            this.mFIIi7MPaPy("                      ");
            this.lLVIirCfg35 = base2;
            this.aHJIiBTD5Ws.WriteLine("                      <CanGrow>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD( .CanGrow) + "</CanGrow>");
            this.aHJIiBTD5Ws.WriteLine("                      <CanShrink>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD( .CanShrink) + "</CanShrink>");
            this.aHJIiBTD5Ws.WriteLine("                      <Value>" + this.SkFIiXroH8R( .Text) + "</Value>");
            this.aHJIiBTD5Ws.WriteLine("                   </Textbox>");
            this.aHJIiBTD5Ws.WriteLine("                  </ReportItems>");
            this.aHJIiBTD5Ws.WriteLine("                  <ColSpan>" +  .ColSpan.ToString() + "</ColSpan>");
            this.aHJIiBTD5Ws.WriteLine("                </TableCell>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void u4eIiWdoyLK()
        {
            MatrixObject obj2 = this.lLVIirCfg35 as MatrixObject;
            ReportComponentBase base2 = this.lLVIirCfg35;
            TableCell cell = obj2.tdK28bJWxMM(0, 0).Cell;
            this.aHJIiBTD5Ws.WriteLine("        <ColumnGroupings>");
            this.aHJIiBTD5Ws.WriteLine("          <ColumnGrouping>");
            this.aHJIiBTD5Ws.WriteLine("            <Height>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(obj2.Rows[0].Height) + "</Height>");
            this.aHJIiBTD5Ws.WriteLine("            <DynamicColumns>");
            this.aHJIiBTD5Ws.WriteLine("              <Grouping Name=\"DynamicColumnsGrouping1\">");
            this.aHJIiBTD5Ws.WriteLine("                <GroupExpressions>");
            this.aHJIiBTD5Ws.WriteLine("                  <GroupExpression></GroupExpression>");
            this.aHJIiBTD5Ws.WriteLine("                </GroupExpressions>");
            this.aHJIiBTD5Ws.WriteLine("              </Grouping>");
            this.aHJIiBTD5Ws.WriteLine("              <ReportItems>");
            cell = obj2.tdK28bJWxMM(1, 0).Cell;
            this.aHJIiBTD5Ws.WriteLine("                <Textbox Name=\"" + cell.Name + "\">");
            base2 = this.lLVIirCfg35;
            this.lLVIirCfg35 = cell;
            this.mFIIi7MPaPy("                  ");
            this.lLVIirCfg35 = base2;
            this.aHJIiBTD5Ws.WriteLine("                  <CanGrow>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(cell.CanGrow) + "</CanGrow>");
            this.aHJIiBTD5Ws.WriteLine("                  <CanShrink>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(cell.CanShrink) + "</CanShrink>");
            this.aHJIiBTD5Ws.WriteLine("                  <Value>" + cell.Text + "</Value>");
            this.aHJIiBTD5Ws.WriteLine("                </Textbox>");
            this.aHJIiBTD5Ws.WriteLine("              </ReportItems>");
            this.aHJIiBTD5Ws.WriteLine("              <Subtotal>");
            this.aHJIiBTD5Ws.WriteLine("                <ReportItems>");
            cell = obj2.tdK28bJWxMM(obj2.ColumnCount - 1, 0).Cell;
            this.aHJIiBTD5Ws.WriteLine("                  <Textbox Name=\"" + cell.Name + "\">");
            base2 = this.lLVIirCfg35;
            this.lLVIirCfg35 = cell;
            this.mFIIi7MPaPy("                    ");
            this.lLVIirCfg35 = base2;
            this.aHJIiBTD5Ws.WriteLine("                    <CanGrow>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(cell.CanGrow) + "</CanGrow>");
            this.aHJIiBTD5Ws.WriteLine("                    <CanShrink>" + LYx86YdGYF53unwpJGp.mwNWw5TQJD(cell.CanShrink) + "</CanShrink>");
            this.aHJIiBTD5Ws.WriteLine("                    <Value>" + cell.Text + "</Value>");
            this.aHJIiBTD5Ws.WriteLine("                  </Textbox>");
            this.aHJIiBTD5Ws.WriteLine("                </ReportItems>");
            this.aHJIiBTD5Ws.WriteLine("              </Subtotal>");
            this.oEiIi1Lciea(cell.Visible, "              ");
            this.aHJIiBTD5Ws.WriteLine("            </DynamicColumns>");
            this.aHJIiBTD5Ws.WriteLine("          </ColumnGrouping>");
            this.aHJIiBTD5Ws.WriteLine("        </ColumnGroupings>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void uANIis8563E()
        {
            this.aHJIiBTD5Ws.WriteLine("        <ValueAxis>");
            this.CJFIiL9yZaZ((this.lLVIirCfg35 as MSChartObject).Chart.ChartAreas[0].AxisY);
            this.aHJIiBTD5Ws.WriteLine("        </ValueAxis>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void W4BIimQyvRp(MSChartObject  )
        {
            this.aHJIiBTD5Ws.WriteLine("      <Chart Name=\"" +  .Name + "\">");
            this.lLVIirCfg35 =  ;
            this.LiXIihRCdNc();
            this.aHJIiBTD5Ws.WriteLine("        <Type>" + LYx86YdGYF53unwpJGp.PMyWf9lVlo( .Series[0].SeriesSettings.ChartType) + "</Type>");
            this.ehPIiv0bGWM();
            this.DjsIiTBKPwa();
            this.uANIis8563E();
            this.fw8IityTPhp();
            this.aHJIiBTD5Ws.WriteLine("        <Palette>" + LYx86YdGYF53unwpJGp.pkRWQdkTtA( .Chart.Palette) + "</Palette>");
            this.jEUIiRBb8cB();
            this.aHJIiBTD5Ws.WriteLine("        <CategoryGroupings>");
            this.aHJIiBTD5Ws.WriteLine("          <CategoryGrouping>");
            this.aHJIiBTD5Ws.WriteLine("            <DynamicCategories>");
            this.aHJIiBTD5Ws.WriteLine("              <Grouping Name=\"DynamicCategoriesGroup1\">");
            this.aHJIiBTD5Ws.WriteLine("                <GroupExpressions>");
            this.aHJIiBTD5Ws.WriteLine("                  <GroupExpression></GroupExpression>");
            this.aHJIiBTD5Ws.WriteLine("                </GroupExpressions>");
            this.aHJIiBTD5Ws.WriteLine("              </Grouping>");
            this.aHJIiBTD5Ws.WriteLine("            </DynamicCategories>");
            this.aHJIiBTD5Ws.WriteLine("          </CategoryGrouping>");
            this.aHJIiBTD5Ws.WriteLine("        </CategoryGroupings>");
            this.aHJIiBTD5Ws.WriteLine("      </Chart>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void WpBIida3Ne6()
        {
            this.aHJIiBTD5Ws.WriteLine("  <BottomMargin>" + LYx86YdGYF53unwpJGp.f7OWbiobpZ(this.wWVIiyBreX6.BottomMargin) + "</BottomMargin>");
            this.aHJIiBTD5Ws.WriteLine("  <LeftMargin>" + LYx86YdGYF53unwpJGp.f7OWbiobpZ(this.wWVIiyBreX6.LeftMargin) + "</LeftMargin>");
            this.aHJIiBTD5Ws.WriteLine("  <RightMargin>" + LYx86YdGYF53unwpJGp.f7OWbiobpZ(this.wWVIiyBreX6.RightMargin) + "</RightMargin>");
            this.aHJIiBTD5Ws.WriteLine("  <TopMargin>" + LYx86YdGYF53unwpJGp.f7OWbiobpZ(this.wWVIiyBreX6.TopMargin) + "</TopMargin>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wYfIiUlfmho(TableRow  , int  )
        {
            this.aHJIiBTD5Ws.WriteLine("            <TableRow>");
            this.aHJIiBTD5Ws.WriteLine("              <TableCells>");
            for (int i = 0; i < (this.lLVIirCfg35 as TableObject).ColumnCount; i++)
            {
                this.TuUIiEhTNQr((this.lLVIirCfg35 as TableObject).tdK28bJWxMM(i,  ).Cell);
            }
            this.aHJIiBTD5Ws.WriteLine("              </TableCells>");
            this.aHJIiBTD5Ws.WriteLine("              <Height>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT( .Height) + "</Height>");
            this.oEiIi1Lciea( .Visible, "              ");
            this.aHJIiBTD5Ws.WriteLine("            </TableRow>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XJsIixhRaPe()
        {
            this.aHJIiBTD5Ws.WriteLine("  <PageHeader>");
            string str = "0.0pt";
            string str2 = "";
            if (this.wWVIiyBreX6.ReportTitle != null)
            {
                ReportTitleBand reportTitle = this.wWVIiyBreX6.ReportTitle;
                str = LYx86YdGYF53unwpJGp.FxvWeQR2gT(reportTitle.Height);
                str2 = reportTitle.PrintOn.ToString();
                this.vHCIiuT6Ggg = reportTitle;
                this.rjqIiHv16xt();
            }
            else if (this.wWVIiyBreX6.PageHeader != null)
            {
                PageHeaderBand pageHeader = this.wWVIiyBreX6.PageHeader;
                str = LYx86YdGYF53unwpJGp.FxvWeQR2gT(pageHeader.Height);
                str2 = pageHeader.PrintOn.ToString();
                this.vHCIiuT6Ggg = pageHeader;
                this.rjqIiHv16xt();
            }
            string str3 = str2.Contains(PrintOn.FirstPage.ToString()).ToString().ToLower();
            string str4 = str2.Contains(PrintOn.LastPage.ToString()).ToString().ToLower();
            this.aHJIiBTD5Ws.WriteLine("    <Height>" + str + "</Height>");
            this.aHJIiBTD5Ws.WriteLine("    <PrintOnFirstPage>" + str3 + "</PrintOnFirstPage>");
            this.aHJIiBTD5Ws.WriteLine("    <PrintOnLastPage>" + str4 + "</PrintOnLastPage>");
            this.aHJIiBTD5Ws.WriteLine("  </PageHeader>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XtvIiMvc16Q(string  )
        {
            if (this.lLVIirCfg35.Border.Lines != BorderLines.None)
            {
                bool flag = true;
                bool flag2 = true;
                bool flag3 = true;
                bool flag4 = true;
                bool flag5 = true;
                if (this.lLVIirCfg35.Border.Lines != BorderLines.All)
                {
                    flag = false;
                    string str = this.lLVIirCfg35.Border.Lines.ToString();
                    flag2 = str.Contains(BorderLines.Left.ToString());
                    flag3 = str.Contains(BorderLines.Right.ToString());
                    flag4 = str.Contains(BorderLines.Top.ToString());
                    flag5 = str.Contains(BorderLines.Bottom.ToString());
                }
                this.aHJIiBTD5Ws.WriteLine(  + "  <BorderStyle>");
                if (flag)
                {
                    this.aHJIiBTD5Ws.WriteLine(  + "    <Default>" + LYx86YdGYF53unwpJGp.PHZWDX3J8F(this.lLVIirCfg35.Border.Style) + "</Default>");
                }
                if (flag2)
                {
                    this.aHJIiBTD5Ws.WriteLine(  + "    <Left>" + LYx86YdGYF53unwpJGp.PHZWDX3J8F(this.lLVIirCfg35.Border.LeftLine.Style) + "</Left>");
                }
                if (flag3)
                {
                    this.aHJIiBTD5Ws.WriteLine(  + "    <Right>" + LYx86YdGYF53unwpJGp.PHZWDX3J8F(this.lLVIirCfg35.Border.RightLine.Style) + "</Right>");
                }
                if (flag4)
                {
                    this.aHJIiBTD5Ws.WriteLine(  + "    <Top>" + LYx86YdGYF53unwpJGp.PHZWDX3J8F(this.lLVIirCfg35.Border.TopLine.Style) + "</Top>");
                }
                if (flag5)
                {
                    this.aHJIiBTD5Ws.WriteLine(  + "    <Bottom>" + LYx86YdGYF53unwpJGp.PHZWDX3J8F(this.lLVIirCfg35.Border.BottomLine.Style) + "</Bottom>");
                }
                this.aHJIiBTD5Ws.WriteLine(  + "  </BorderStyle>");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void YJnIiGx8y5L()
        {
            TableObject obj2 = this.lLVIirCfg35 as TableObject;
            if (obj2.Rows.Count > 1)
            {
                this.aHJIiBTD5Ws.WriteLine("        <Details>");
                this.aHJIiBTD5Ws.WriteLine("          <TableRows>");
                this.wYfIiUlfmho(obj2.Rows[1], 1);
                this.aHJIiBTD5Ws.WriteLine("          </TableRows>");
                this.oEiIi1Lciea(obj2.Rows[1].Visible, "          ");
                this.aHJIiBTD5Ws.WriteLine("        </Details>");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zOhIiSekkCq(string  )
        {
            this.aHJIiBTD5Ws.WriteLine(  + "  <BorderWidth>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Default>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(this.lLVIirCfg35.Border.Width) + "</Default>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Left>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(this.lLVIirCfg35.Border.LeftLine.Width) + "</Left>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Right>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(this.lLVIirCfg35.Border.RightLine.Width) + "</Right>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Top>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(this.lLVIirCfg35.Border.TopLine.Width) + "</Top>");
            this.aHJIiBTD5Ws.WriteLine(  + "    <Bottom>" + LYx86YdGYF53unwpJGp.FxvWeQR2gT(this.lLVIirCfg35.Border.BottomLine.Width) + "</Bottom>");
            this.aHJIiBTD5Ws.WriteLine(  + "  </BorderWidth>");
        }
    }
}

