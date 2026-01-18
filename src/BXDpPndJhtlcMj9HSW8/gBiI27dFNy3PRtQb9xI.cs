namespace BXDpPndJhtlcMj9HSW8
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Data;
    using FastReport.Map;
    using FastReport.Utils;
    using ktK7e7TFQotQlqUKpUM;
    using qkdOyJJYPpLZNacY7yi;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class gBiI27dFNy3PRtQb9xI : UserControl
    {
        private IContainer PQ8GMNk2vC;
        private PageControl gtFGiL9Qd3;
        private PageControlPage YMIGS0dsa1;
        private PageControlPage gkoG77s93Y;
        private Label oXwG4BSKZI;
        private Label phLG14NN4V;
        private TextBoxButton tlQGOe3way;
        private ComboBox KveGvuMZRA;
        private TextBoxButton u6BGNcjwSY;
        private TextBoxButton aqOGL1NPk1;
        private ComboBox aYuGTsBO3a;
        private ComboBox Ls4Gs5ujAe;
        private Label ODPGtYVLT8;
        private Label egkGRXqDAw;
        private Label iOeGCy6IR0;
        private Label FcDGjJborS;
        private LabelLine ryZGE6XpOM;
        private PageControlPage aBKGUmEbiA;
        private LabelLine HL9G9KCdib;
        private CheckBox C2FGGA5YSx;
        private PageControlPage e4KG33xZ2X;
        private ComboBox V7TGW1HEjE;
        private Label Oi5GeSUYqh;
        private Label JfwGbvtBhd;
        private ColorComboBox Fw4Gw8LMyD;
        private NumericUpDown I75GhZmOKN;
        private Label ISrGFstWOC;
        private Label iC2GDIXOQ0;
        private ColorComboBox GZoGqV15N6;
        private RadioButton PcKGKcZ0dX;
        private RadioButton A7RGa79A45;
        private RadioButton SHxGmAiLyN;
        private RadioButton rqlG0IhuCu;
        private LabelLine zPuGPAK8TX;
        private TextBox mL5GHBiiay;
        private ComboBox UoHGxVfKP4;
        private Label lYnGfrJv5h;
        private Label Jp0GQtGnKC;
        private Label OvBGd0oOqH;
        private Label LtdG6u3Q7j;
        private Label f9EGB3MwSV;
        private ColorComboBox a4eGy2DOWi;
        private ColorComboBox kJNGulUEMY;
        private ColorComboBox f30GrpNswJ;
        private CheckBox Ne9GcHrfyo;
        private Label PYbGJZHWcF;
        private Label CgsGzM9t35;
        private Label lro3ZrsxNN;
        private LabelLine SJB32i6KDc;
        private NumericUpDown QoC3Is6upf;
        private Label WX53gBAs6i;
        private LabelLine OTk3VHOHL2;
        private TextBoxButton SBn3ou2PiV;
        private Label IFs3p6wSvB;
        private Label iQi3YUqn8U;
        private ColorComboBox eco3AKj0dF;
        private LabelLine OY83l6N3ek;
        private Panel Bcg3koykZd;
        private Panel Exd38Q0C9A;
        private Panel tI735Fv2gx;
        private Panel acF3nerfg5;
        private Label alt3XQcgaF;
        private TextBoxButton T6y3Mdhiiy;
        private Label VZ13iWlunj;
        private TextBoxButton Qeq3Sgmvte;
        private Label Mt437plKoB;
        private TextBoxButton fto34UW5yj;
        private PageControlPage yXX31unXII;
        private Label MeV3O6xIAL;
        private Label hT43v0gxVb;
        private Label GM43N2rDQe;
        private NumericUpDown Akj3L6ncNE;
        private Label G5M3TwJ5iG;
        private NumericUpDown Av63s3wJAx;
        private Label IkM3t1WfWg;
        private NumericUpDown Tes3RqeDxJ;
        private Label vSR3CflKRy;
        private NumericUpDown xJ73jZlqJP;
        private Label psQ3ECi8hc;
        private ComboBox MgU3UIldB5;
        private Label LXT39UOEAy;
        private LabelLine t8q3GWRDZm;
        private TextBoxButton exi33VTOj7;
        private Label GVg3Wk01OF;
        private MapLayer Ggf3euQQ5V;
        private bool cv73boDCnn;
        private xkqSEvTaZQv0anUJnUB Wtu3wu9QsN;
        private m1h0tgJOUmjqg4WiGBw JDq3hXGD2i;
        private EventHandler v4y3F2ZGnq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public gBiI27dFNy3PRtQb9xI()
        {
            this.slS9Rn5dUI();
            this.vVY9GCGcRZ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a6V9eCt6Gr(object  , EventArgs  )
        {
            this.tlQGOe3way.Text = Editors.EditExpression(this.Layer.Report, this.tlQGOe3way.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aFM9bmj1Lh(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.SpatialColumn = (this.aYuGTsBO3a.SelectedItem == null) ? "" : ((string) this.aYuGTsBO3a.SelectedItem);
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aPR9afbZ3E(object  , EventArgs  )
        {
            this.Layer.LatitudeValue = this.T6y3Mdhiiy.Text;
            this.nPn9CwW9vV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BoF9jTUW9e(object  , EventArgs  )
        {
            this.nPn9CwW9vV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CcK9csoiid(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.ColorRanges.StartColor = this.f30GrpNswJ.Color;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CV69Wiasxf(object  , EventArgs  )
        {
            this.Layer.Filter = this.tlQGOe3way.Text;
            this.nPn9CwW9vV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dcMGVfA8ty(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                if (this.rqlG0IhuCu.Checked)
                {
                    this.Layer.LabelKind = MapLabelKind.None;
                }
                else if (this.SHxGmAiLyN.Checked)
                {
                    this.Layer.LabelKind = MapLabelKind.Name;
                }
                else if (this.A7RGa79A45.Checked)
                {
                    this.Layer.LabelKind = MapLabelKind.Value;
                }
                else if (this.PcKGKcZ0dX.Checked)
                {
                    this.Layer.LabelKind = MapLabelKind.NameAndValue;
                }
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.PQ8GMNk2vC != null))
            {
                this.PQ8GMNk2vC.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dkI9QdrKZd(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.Visible = this.C2FGGA5YSx.Checked;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DSl9dmjPeA(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.DefaultShapeStyle.BorderColor = this.Fw4Gw8LMyD.Color;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void epT9DVdfZv(object  , EventArgs  )
        {
            this.u6BGNcjwSY.Text = Editors.EditExpression(this.Layer.Report, this.u6BGNcjwSY.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fpvGl4trdd(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.DefaultShapeStyle.TextColor = this.eco3AKj0dF.Color;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GNKG2uyfvx(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.SizeRanges.StartSize = (float) this.Tes3RqeDxJ.Value;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gSx93CZuNo(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                DataSourceBase dataSource = this.Layer.Report.GetDataSource((string) this.KveGvuMZRA.Items[this.KveGvuMZRA.SelectedIndex]);
                this.Layer.DataSource = dataSource;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GWmGZYQRdy(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.ColorRanges.RangeCount = (int) this.QoC3Is6upf.Value;
                this.Qwq9U6D4XG();
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void H2g9BYu3TG(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.DefaultShapeStyle.BorderWidth = (float) this.I75GhZmOKN.Value;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hlXGYJGf8B(object  , EventArgs  )
        {
            this.Layer.LabelFormat = this.mL5GHBiiay.Text;
            this.nPn9CwW9vV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HuY9qDhmiM(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.Function = (TotalType) this.Ls4Gs5ujAe.SelectedIndex;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hWaGAv3C7l(object  , EventArgs  )
        {
            using (FontDialog dialog = new FontDialog())
            {
                dialog.Font = this.Layer.DefaultShapeStyle.Font;
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    this.Layer.DefaultShapeStyle.Font = dialog.Font;
                    this.SBn3ou2PiV.Text = Converter.ToString(dialog.Font);
                    this.nPn9CwW9vV();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ILA9mceTau(object  , EventArgs  )
        {
            this.Qeq3Sgmvte.Text = Editors.EditExpression(this.Layer.Report, this.Qeq3Sgmvte.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void k0u9JJ8QuC(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.ColorRanges.MiddleColor = this.kJNGulUEMY.Color;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KZu9ECKDH0()
        {
            bool flag;
            this.cv73boDCnn = true;
            this.KveGvuMZRA.Items.Clear();
            this.KveGvuMZRA.Items.Add(Res.Get("Misc,None"));
            this.KveGvuMZRA.SelectedIndex = 0;
            foreach (Base base2 in this.Layer.Report.Dictionary.AllObjects)
            {
                DataSourceBase objB = base2 as DataSourceBase;
                if ((objB != null) && objB.Enabled)
                {
                    this.KveGvuMZRA.Items.Add(objB.Alias);
                    if (ReferenceEquals(this.Layer.DataSource, objB))
                    {
                        this.KveGvuMZRA.SelectedIndex = this.KveGvuMZRA.Items.Count - 1;
                    }
                }
            }
            this.tlQGOe3way.Text = this.Layer.Filter;
            this.aYuGTsBO3a.Items.Clear();
            this.aYuGTsBO3a.Items.AddRange(this.Layer.n952TmOMMB9().ToArray());
            if (string.IsNullOrEmpty(this.Layer.SpatialColumn))
            {
                this.Layer.SpatialColumn = !this.Layer.n952TmOMMB9().Contains("NAME") ? this.Layer.n952TmOMMB9()[0] : "NAME";
            }
            this.aYuGTsBO3a.SelectedItem = this.Layer.SpatialColumn;
            this.aqOGL1NPk1.Text = this.Layer.SpatialValue;
            this.T6y3Mdhiiy.Text = this.Layer.LatitudeValue;
            this.Qeq3Sgmvte.Text = this.Layer.LongitudeValue;
            this.fto34UW5yj.Text = this.Layer.LabelValue;
            this.u6BGNcjwSY.Text = this.Layer.AnalyticalValue;
            this.Ls4Gs5ujAe.SelectedIndex = (int) this.Layer.Function;
            this.exi33VTOj7.Text = this.Layer.ZoomPolygon;
            this.Exd38Q0C9A.Visible = this.Layer.SpatialSource == SpatialSource.ShpFile;
            this.Bcg3koykZd.Visible = this.Layer.SpatialSource == SpatialSource.ApplicationData;
            this.exi33VTOj7.Visible = flag = this.Layer.Type == LayerType.Polygon;
            this.t8q3GWRDZm.Visible = this.GVg3Wk01OF.Visible = flag;
            this.C2FGGA5YSx.Checked = this.Layer.Visible;
            this.Fw4Gw8LMyD.Color = this.Layer.DefaultShapeStyle.BorderColor;
            this.V7TGW1HEjE.SelectedIndex = (int) this.Layer.DefaultShapeStyle.BorderStyle;
            this.I75GhZmOKN.Value = (decimal) this.Layer.DefaultShapeStyle.BorderWidth;
            this.GZoGqV15N6.Color = this.Layer.DefaultShapeStyle.FillColor;
            this.MgU3UIldB5.SelectedIndex = (int) this.Layer.Palette;
            this.Ne9GcHrfyo.Checked = this.Layer.ColorRanges.ShowInColorScale;
            this.f30GrpNswJ.Color = this.Layer.ColorRanges.StartColor;
            this.kJNGulUEMY.Color = this.Layer.ColorRanges.MiddleColor;
            this.a4eGy2DOWi.Color = this.Layer.ColorRanges.EndColor;
            this.QoC3Is6upf.Value = this.Layer.ColorRanges.RangeCount;
            this.Qwq9U6D4XG();
            this.Tes3RqeDxJ.Value = (decimal) this.Layer.SizeRanges.StartSize;
            this.Av63s3wJAx.Value = (decimal) this.Layer.SizeRanges.EndSize;
            this.Akj3L6ncNE.Value = this.Layer.SizeRanges.RangeCount;
            this.q2899jWPps();
            this.rqlG0IhuCu.Checked = this.Layer.LabelKind == MapLabelKind.None;
            this.SHxGmAiLyN.Checked = this.Layer.LabelKind == MapLabelKind.Name;
            this.A7RGa79A45.Checked = this.Layer.LabelKind == MapLabelKind.Value;
            this.PcKGKcZ0dX.Checked = this.Layer.LabelKind == MapLabelKind.NameAndValue;
            this.UoHGxVfKP4.Items.Clear();
            this.UoHGxVfKP4.Items.AddRange(this.Layer.n952TmOMMB9().ToArray());
            if (string.IsNullOrEmpty(this.Layer.LabelColumn))
            {
                this.Layer.LabelColumn = this.Layer.SpatialColumn;
            }
            this.UoHGxVfKP4.SelectedItem = this.Layer.LabelColumn;
            this.UoHGxVfKP4.Visible = this.lYnGfrJv5h.Visible = this.Layer.SpatialSource == SpatialSource.ShpFile;
            this.psQ3ECi8hc.Visible = this.xJ73jZlqJP.Visible = this.Layer.SpatialSource == SpatialSource.ApplicationData;
            this.xJ73jZlqJP.Value = (decimal) this.Layer.LabelsVisibleAtZoom;
            this.mL5GHBiiay.Text = this.Layer.LabelFormat;
            this.SBn3ou2PiV.Text = Converter.ToString(this.Layer.DefaultShapeStyle.Font);
            this.eco3AKj0dF.Color = this.Layer.DefaultShapeStyle.TextColor;
            this.cv73boDCnn = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void L8CGImFbyK(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.SizeRanges.EndSize = (float) this.Av63s3wJAx.Value;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MBu9xlU3h6(object  , EventArgs  )
        {
            this.exi33VTOj7.Text = Editors.EditExpression(this.Layer.Report, this.exi33VTOj7.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MRL96E6aPH(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.DefaultShapeStyle.BorderStyle = (DashStyle) this.V7TGW1HEjE.SelectedIndex;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nPn9CwW9vV()
        {
            if (this.v4y3F2ZGnq != null)
            {
                this.v4y3F2ZGnq(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OfP9yYyElT(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.DefaultShapeStyle.FillColor = this.GZoGqV15N6.Color;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q2899jWPps()
        {
            bool flag;
            this.JDq3hXGD2i.SizeRanges = this.Layer.SizeRanges;
            this.GM43N2rDQe.Visible = flag = this.Layer.SizeRanges.RangeCount > 0;
            this.hT43v0gxVb.Visible = this.MeV3O6xIAL.Visible = flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void q3J9FF98SR(object  , EventArgs  )
        {
            this.Layer.AnalyticalValue = this.u6BGNcjwSY.Text;
            this.nPn9CwW9vV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QMU9KweGk1(object  , EventArgs  )
        {
            this.T6y3Mdhiiy.Text = Editors.EditExpression(this.Layer.Report, this.T6y3Mdhiiy.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Qwq9U6D4XG()
        {
            bool flag;
            this.Wtu3wu9QsN.ColorRanges = this.Layer.ColorRanges;
            this.lro3ZrsxNN.Visible = flag = this.Layer.ColorRanges.RangeCount > 0;
            this.CgsGzM9t35.Visible = this.PYbGJZHWcF.Visible = flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void R679uwGVGY(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.Palette = (MapPalette) this.MgU3UIldB5.SelectedIndex;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Rak9h6VBXi(object  , EventArgs  )
        {
            this.aqOGL1NPk1.Text = Editors.EditExpression(this.Layer.Report, this.aqOGL1NPk1.Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RT39zEJ6HT(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.ColorRanges.EndColor = this.a4eGy2DOWi.Color;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void slS9Rn5dUI()
        {
            this.gtFGiL9Qd3 = new PageControl();
            this.YMIGS0dsa1 = new PageControlPage();
            this.acF3nerfg5 = new Panel();
            this.OY83l6N3ek = new LabelLine();
            this.u6BGNcjwSY = new TextBoxButton();
            this.Ls4Gs5ujAe = new ComboBox();
            this.FcDGjJborS = new Label();
            this.egkGRXqDAw = new Label();
            this.Bcg3koykZd = new Panel();
            this.alt3XQcgaF = new Label();
            this.T6y3Mdhiiy = new TextBoxButton();
            this.VZ13iWlunj = new Label();
            this.Qeq3Sgmvte = new TextBoxButton();
            this.Mt437plKoB = new Label();
            this.fto34UW5yj = new TextBoxButton();
            this.Exd38Q0C9A = new Panel();
            this.aYuGTsBO3a = new ComboBox();
            this.iOeGCy6IR0 = new Label();
            this.ODPGtYVLT8 = new Label();
            this.aqOGL1NPk1 = new TextBoxButton();
            this.tI735Fv2gx = new Panel();
            this.KveGvuMZRA = new ComboBox();
            this.phLG14NN4V = new Label();
            this.oXwG4BSKZI = new Label();
            this.ryZGE6XpOM = new LabelLine();
            this.tlQGOe3way = new TextBoxButton();
            this.gkoG77s93Y = new PageControlPage();
            this.I75GhZmOKN = new NumericUpDown();
            this.MgU3UIldB5 = new ComboBox();
            this.V7TGW1HEjE = new ComboBox();
            this.LXT39UOEAy = new Label();
            this.ISrGFstWOC = new Label();
            this.Oi5GeSUYqh = new Label();
            this.iC2GDIXOQ0 = new Label();
            this.JfwGbvtBhd = new Label();
            this.GZoGqV15N6 = new ColorComboBox();
            this.Fw4Gw8LMyD = new ColorComboBox();
            this.HL9G9KCdib = new LabelLine();
            this.C2FGGA5YSx = new CheckBox();
            this.aBKGUmEbiA = new PageControlPage();
            this.QoC3Is6upf = new NumericUpDown();
            this.WX53gBAs6i = new Label();
            this.OvBGd0oOqH = new Label();
            this.PYbGJZHWcF = new Label();
            this.LtdG6u3Q7j = new Label();
            this.CgsGzM9t35 = new Label();
            this.lro3ZrsxNN = new Label();
            this.f9EGB3MwSV = new Label();
            this.a4eGy2DOWi = new ColorComboBox();
            this.kJNGulUEMY = new ColorComboBox();
            this.f30GrpNswJ = new ColorComboBox();
            this.OTk3VHOHL2 = new LabelLine();
            this.SJB32i6KDc = new LabelLine();
            this.Ne9GcHrfyo = new CheckBox();
            this.yXX31unXII = new PageControlPage();
            this.MeV3O6xIAL = new Label();
            this.hT43v0gxVb = new Label();
            this.GM43N2rDQe = new Label();
            this.Akj3L6ncNE = new NumericUpDown();
            this.G5M3TwJ5iG = new Label();
            this.Av63s3wJAx = new NumericUpDown();
            this.IkM3t1WfWg = new Label();
            this.Tes3RqeDxJ = new NumericUpDown();
            this.vSR3CflKRy = new Label();
            this.e4KG33xZ2X = new PageControlPage();
            this.xJ73jZlqJP = new NumericUpDown();
            this.SBn3ou2PiV = new TextBoxButton();
            this.IFs3p6wSvB = new Label();
            this.iQi3YUqn8U = new Label();
            this.eco3AKj0dF = new ColorComboBox();
            this.PcKGKcZ0dX = new RadioButton();
            this.A7RGa79A45 = new RadioButton();
            this.SHxGmAiLyN = new RadioButton();
            this.rqlG0IhuCu = new RadioButton();
            this.zPuGPAK8TX = new LabelLine();
            this.mL5GHBiiay = new TextBox();
            this.UoHGxVfKP4 = new ComboBox();
            this.psQ3ECi8hc = new Label();
            this.lYnGfrJv5h = new Label();
            this.Jp0GQtGnKC = new Label();
            this.t8q3GWRDZm = new LabelLine();
            this.GVg3Wk01OF = new Label();
            this.exi33VTOj7 = new TextBoxButton();
            this.gtFGiL9Qd3.SuspendLayout();
            this.YMIGS0dsa1.SuspendLayout();
            this.acF3nerfg5.SuspendLayout();
            this.Bcg3koykZd.SuspendLayout();
            this.Exd38Q0C9A.SuspendLayout();
            this.tI735Fv2gx.SuspendLayout();
            this.gkoG77s93Y.SuspendLayout();
            this.I75GhZmOKN.BeginInit();
            this.aBKGUmEbiA.SuspendLayout();
            this.QoC3Is6upf.BeginInit();
            this.yXX31unXII.SuspendLayout();
            this.Akj3L6ncNE.BeginInit();
            this.Av63s3wJAx.BeginInit();
            this.Tes3RqeDxJ.BeginInit();
            this.e4KG33xZ2X.SuspendLayout();
            this.xJ73jZlqJP.BeginInit();
            base.SuspendLayout();
            this.gtFGiL9Qd3.Controls.Add(this.YMIGS0dsa1);
            this.gtFGiL9Qd3.Controls.Add(this.gkoG77s93Y);
            this.gtFGiL9Qd3.Controls.Add(this.aBKGUmEbiA);
            this.gtFGiL9Qd3.Controls.Add(this.yXX31unXII);
            this.gtFGiL9Qd3.Controls.Add(this.e4KG33xZ2X);
            this.gtFGiL9Qd3.Dock = DockStyle.Fill;
            this.gtFGiL9Qd3.HighlightPageIndex = -1;
            this.gtFGiL9Qd3.Location = new Point(0, 0);
            this.gtFGiL9Qd3.Name = "pcLayer";
            this.gtFGiL9Qd3.SelectorWidth = 120;
            this.gtFGiL9Qd3.Size = new Size(0x1b4, 0x1f8);
            this.gtFGiL9Qd3.TabIndex = 0;
            this.gtFGiL9Qd3.Text = "pageControl1";
            this.YMIGS0dsa1.BackColor = SystemColors.Window;
            this.YMIGS0dsa1.Controls.Add(this.acF3nerfg5);
            this.YMIGS0dsa1.Controls.Add(this.Bcg3koykZd);
            this.YMIGS0dsa1.Controls.Add(this.Exd38Q0C9A);
            this.YMIGS0dsa1.Controls.Add(this.tI735Fv2gx);
            this.YMIGS0dsa1.Dock = DockStyle.Fill;
            this.YMIGS0dsa1.Location = new Point(120, 1);
            this.YMIGS0dsa1.Name = "pgData";
            this.YMIGS0dsa1.Size = new Size(0x13b, 0x1f6);
            this.YMIGS0dsa1.TabIndex = 0;
            this.YMIGS0dsa1.Text = "Data";
            this.acF3nerfg5.Controls.Add(this.t8q3GWRDZm);
            this.acF3nerfg5.Controls.Add(this.OY83l6N3ek);
            this.acF3nerfg5.Controls.Add(this.exi33VTOj7);
            this.acF3nerfg5.Controls.Add(this.u6BGNcjwSY);
            this.acF3nerfg5.Controls.Add(this.Ls4Gs5ujAe);
            this.acF3nerfg5.Controls.Add(this.GVg3Wk01OF);
            this.acF3nerfg5.Controls.Add(this.FcDGjJborS);
            this.acF3nerfg5.Controls.Add(this.egkGRXqDAw);
            this.acF3nerfg5.Dock = DockStyle.Top;
            this.acF3nerfg5.Location = new Point(0, 0x110);
            this.acF3nerfg5.Name = "panel4";
            this.acF3nerfg5.Size = new Size(0x13b, 0x94);
            this.acF3nerfg5.TabIndex = 8;
            this.OY83l6N3ek.Location = new Point(0x10, 0);
            this.OY83l6N3ek.Name = "lblAnalyticalData";
            this.OY83l6N3ek.Size = new Size(0x11c, 0x10);
            this.OY83l6N3ek.TabIndex = 4;
            this.OY83l6N3ek.Text = "Analytical data:";
            this.u6BGNcjwSY.Image = null;
            this.u6BGNcjwSY.Location = new Point(0x80, 0x18);
            this.u6BGNcjwSY.Name = "tbAnalyticalValue";
            this.u6BGNcjwSY.Size = new Size(0xac, 0x15);
            this.u6BGNcjwSY.TabIndex = 3;
            this.u6BGNcjwSY.ButtonClick += new EventHandler(this.epT9DVdfZv);
            this.u6BGNcjwSY.Leave += new EventHandler(this.q3J9FF98SR);
            this.Ls4Gs5ujAe.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Ls4Gs5ujAe.FormattingEnabled = true;
            this.Ls4Gs5ujAe.Location = new Point(0x80, 0x34);
            this.Ls4Gs5ujAe.Name = "cbxFunction";
            this.Ls4Gs5ujAe.Size = new Size(0xac, 0x15);
            this.Ls4Gs5ujAe.TabIndex = 2;
            this.Ls4Gs5ujAe.SelectedIndexChanged += new EventHandler(this.HuY9qDhmiM);
            this.FcDGjJborS.AutoSize = true;
            this.FcDGjJborS.Location = new Point(0x10, 0x38);
            this.FcDGjJborS.Name = "lblFunction";
            this.FcDGjJborS.Size = new Size(0x33, 13);
            this.FcDGjJborS.TabIndex = 0;
            this.FcDGjJborS.Text = "Function:";
            this.egkGRXqDAw.AutoSize = true;
            this.egkGRXqDAw.Location = new Point(0x10, 0x1c);
            this.egkGRXqDAw.Name = "lblAnalyticalValue";
            this.egkGRXqDAw.Size = new Size(0x25, 13);
            this.egkGRXqDAw.TabIndex = 1;
            this.egkGRXqDAw.Text = "Value:";
            this.Bcg3koykZd.Controls.Add(this.alt3XQcgaF);
            this.Bcg3koykZd.Controls.Add(this.T6y3Mdhiiy);
            this.Bcg3koykZd.Controls.Add(this.VZ13iWlunj);
            this.Bcg3koykZd.Controls.Add(this.Qeq3Sgmvte);
            this.Bcg3koykZd.Controls.Add(this.Mt437plKoB);
            this.Bcg3koykZd.Controls.Add(this.fto34UW5yj);
            this.Bcg3koykZd.Dock = DockStyle.Top;
            this.Bcg3koykZd.Location = new Point(0, 0xb0);
            this.Bcg3koykZd.Name = "panAppDataLayer";
            this.Bcg3koykZd.Size = new Size(0x13b, 0x60);
            this.Bcg3koykZd.TabIndex = 7;
            this.alt3XQcgaF.AutoSize = true;
            this.alt3XQcgaF.Location = new Point(0x10, 60);
            this.alt3XQcgaF.Name = "lblLabelValue";
            this.alt3XQcgaF.Size = new Size(0x24, 13);
            this.alt3XQcgaF.TabIndex = 0;
            this.alt3XQcgaF.Text = "Label:";
            this.T6y3Mdhiiy.Image = null;
            this.T6y3Mdhiiy.Location = new Point(0x80, 0);
            this.T6y3Mdhiiy.Name = "tbLatitudeValue";
            this.T6y3Mdhiiy.Size = new Size(0xac, 0x15);
            this.T6y3Mdhiiy.TabIndex = 3;
            this.T6y3Mdhiiy.ButtonClick += new EventHandler(this.QMU9KweGk1);
            this.T6y3Mdhiiy.Leave += new EventHandler(this.aPR9afbZ3E);
            this.VZ13iWlunj.AutoSize = true;
            this.VZ13iWlunj.Location = new Point(0x10, 0x20);
            this.VZ13iWlunj.Name = "lblLongitudeValue";
            this.VZ13iWlunj.Size = new Size(0x39, 13);
            this.VZ13iWlunj.TabIndex = 0;
            this.VZ13iWlunj.Text = "Longitude:";
            this.Qeq3Sgmvte.Image = null;
            this.Qeq3Sgmvte.Location = new Point(0x80, 0x1c);
            this.Qeq3Sgmvte.Name = "tbLongitudeValue";
            this.Qeq3Sgmvte.Size = new Size(0xac, 0x15);
            this.Qeq3Sgmvte.TabIndex = 3;
            this.Qeq3Sgmvte.ButtonClick += new EventHandler(this.ILA9mceTau);
            this.Qeq3Sgmvte.Leave += new EventHandler(this.wTT90IkadZ);
            this.Mt437plKoB.AutoSize = true;
            this.Mt437plKoB.Location = new Point(0x10, 4);
            this.Mt437plKoB.Name = "lblLatitudeValue";
            this.Mt437plKoB.Size = new Size(0x30, 13);
            this.Mt437plKoB.TabIndex = 0;
            this.Mt437plKoB.Text = "Latitude:";
            this.fto34UW5yj.Image = null;
            this.fto34UW5yj.Location = new Point(0x80, 0x38);
            this.fto34UW5yj.Name = "tbLabelValue";
            this.fto34UW5yj.Size = new Size(0xac, 0x15);
            this.fto34UW5yj.TabIndex = 3;
            this.fto34UW5yj.ButtonClick += new EventHandler(this.zkB9PgBDcn);
            this.fto34UW5yj.Leave += new EventHandler(this.W0b9Hd6wW4);
            this.Exd38Q0C9A.Controls.Add(this.aYuGTsBO3a);
            this.Exd38Q0C9A.Controls.Add(this.iOeGCy6IR0);
            this.Exd38Q0C9A.Controls.Add(this.ODPGtYVLT8);
            this.Exd38Q0C9A.Controls.Add(this.aqOGL1NPk1);
            this.Exd38Q0C9A.Dock = DockStyle.Top;
            this.Exd38Q0C9A.Location = new Point(0, 0x6c);
            this.Exd38Q0C9A.Name = "panShpLayer";
            this.Exd38Q0C9A.Size = new Size(0x13b, 0x44);
            this.Exd38Q0C9A.TabIndex = 6;
            this.aYuGTsBO3a.DropDownStyle = ComboBoxStyle.DropDownList;
            this.aYuGTsBO3a.FormattingEnabled = true;
            this.aYuGTsBO3a.Location = new Point(0x80, 0);
            this.aYuGTsBO3a.Name = "cbxSpatialColumn";
            this.aYuGTsBO3a.Size = new Size(0xac, 0x15);
            this.aYuGTsBO3a.TabIndex = 2;
            this.aYuGTsBO3a.SelectedIndexChanged += new EventHandler(this.aFM9bmj1Lh);
            this.iOeGCy6IR0.AutoSize = true;
            this.iOeGCy6IR0.Location = new Point(0x10, 0x20);
            this.iOeGCy6IR0.Name = "lblSpatialValue";
            this.iOeGCy6IR0.Size = new Size(0x25, 13);
            this.iOeGCy6IR0.TabIndex = 1;
            this.iOeGCy6IR0.Text = "Value:";
            this.ODPGtYVLT8.AutoSize = true;
            this.ODPGtYVLT8.Location = new Point(0x10, 4);
            this.ODPGtYVLT8.Name = "lblSpatialColumn";
            this.ODPGtYVLT8.Size = new Size(0x2d, 13);
            this.ODPGtYVLT8.TabIndex = 0;
            this.ODPGtYVLT8.Text = "Column:";
            this.aqOGL1NPk1.Image = null;
            this.aqOGL1NPk1.Location = new Point(0x80, 0x1c);
            this.aqOGL1NPk1.Name = "tbSpatialValue";
            this.aqOGL1NPk1.Size = new Size(0xac, 0x15);
            this.aqOGL1NPk1.TabIndex = 3;
            this.aqOGL1NPk1.ButtonClick += new EventHandler(this.Rak9h6VBXi);
            this.aqOGL1NPk1.Leave += new EventHandler(this.Wnh9wyO5Hl);
            this.tI735Fv2gx.Controls.Add(this.KveGvuMZRA);
            this.tI735Fv2gx.Controls.Add(this.phLG14NN4V);
            this.tI735Fv2gx.Controls.Add(this.oXwG4BSKZI);
            this.tI735Fv2gx.Controls.Add(this.ryZGE6XpOM);
            this.tI735Fv2gx.Controls.Add(this.tlQGOe3way);
            this.tI735Fv2gx.Dock = DockStyle.Top;
            this.tI735Fv2gx.Location = new Point(0, 0);
            this.tI735Fv2gx.Name = "panel1";
            this.tI735Fv2gx.Size = new Size(0x13b, 0x6c);
            this.tI735Fv2gx.TabIndex = 5;
            this.KveGvuMZRA.DropDownStyle = ComboBoxStyle.DropDownList;
            this.KveGvuMZRA.FormattingEnabled = true;
            this.KveGvuMZRA.Location = new Point(0x80, 0x10);
            this.KveGvuMZRA.Name = "cbxDataSource";
            this.KveGvuMZRA.Size = new Size(0xac, 0x15);
            this.KveGvuMZRA.TabIndex = 2;
            this.KveGvuMZRA.SelectedIndexChanged += new EventHandler(this.gSx93CZuNo);
            this.phLG14NN4V.AutoSize = true;
            this.phLG14NN4V.Location = new Point(0x10, 20);
            this.phLG14NN4V.Name = "lblDataSource";
            this.phLG14NN4V.Size = new Size(0x44, 13);
            this.phLG14NN4V.TabIndex = 0;
            this.phLG14NN4V.Text = "Data source:";
            this.oXwG4BSKZI.AutoSize = true;
            this.oXwG4BSKZI.Location = new Point(0x10, 0x30);
            this.oXwG4BSKZI.Name = "lblFilter";
            this.oXwG4BSKZI.Size = new Size(0x20, 13);
            this.oXwG4BSKZI.TabIndex = 1;
            this.oXwG4BSKZI.Text = "Filter:";
            this.ryZGE6XpOM.Location = new Point(0x10, 0x54);
            this.ryZGE6XpOM.Name = "lblSpatialData";
            this.ryZGE6XpOM.Size = new Size(0x11c, 0x10);
            this.ryZGE6XpOM.TabIndex = 4;
            this.ryZGE6XpOM.Text = "Spatial data:";
            this.tlQGOe3way.Image = null;
            this.tlQGOe3way.Location = new Point(0x80, 0x2c);
            this.tlQGOe3way.Name = "tbFilter";
            this.tlQGOe3way.Size = new Size(0xac, 0x15);
            this.tlQGOe3way.TabIndex = 3;
            this.tlQGOe3way.ButtonClick += new EventHandler(this.a6V9eCt6Gr);
            this.tlQGOe3way.Leave += new EventHandler(this.CV69Wiasxf);
            this.gkoG77s93Y.BackColor = SystemColors.Window;
            this.gkoG77s93Y.Controls.Add(this.I75GhZmOKN);
            this.gkoG77s93Y.Controls.Add(this.MgU3UIldB5);
            this.gkoG77s93Y.Controls.Add(this.V7TGW1HEjE);
            this.gkoG77s93Y.Controls.Add(this.LXT39UOEAy);
            this.gkoG77s93Y.Controls.Add(this.ISrGFstWOC);
            this.gkoG77s93Y.Controls.Add(this.Oi5GeSUYqh);
            this.gkoG77s93Y.Controls.Add(this.iC2GDIXOQ0);
            this.gkoG77s93Y.Controls.Add(this.JfwGbvtBhd);
            this.gkoG77s93Y.Controls.Add(this.GZoGqV15N6);
            this.gkoG77s93Y.Controls.Add(this.Fw4Gw8LMyD);
            this.gkoG77s93Y.Controls.Add(this.HL9G9KCdib);
            this.gkoG77s93Y.Controls.Add(this.C2FGGA5YSx);
            this.gkoG77s93Y.Dock = DockStyle.Fill;
            this.gkoG77s93Y.Location = new Point(120, 1);
            this.gkoG77s93Y.Name = "pgAppearance";
            this.gkoG77s93Y.Size = new Size(0x13b, 0x1f6);
            this.gkoG77s93Y.TabIndex = 1;
            this.gkoG77s93Y.Text = "Appearance";
            this.I75GhZmOKN.DecimalPlaces = 2;
            this.I75GhZmOKN.Location = new Point(0x80, 0x7c);
            this.I75GhZmOKN.Name = "udBorderWidth";
            this.I75GhZmOKN.Size = new Size(0x40, 20);
            this.I75GhZmOKN.TabIndex = 12;
            this.I75GhZmOKN.ValueChanged += new EventHandler(this.H2g9BYu3TG);
            this.MgU3UIldB5.DropDownStyle = ComboBoxStyle.DropDownList;
            this.MgU3UIldB5.FormattingEnabled = true;
            this.MgU3UIldB5.Location = new Point(0x80, 180);
            this.MgU3UIldB5.Name = "cbxPalette";
            this.MgU3UIldB5.Size = new Size(0xac, 0x15);
            this.MgU3UIldB5.TabIndex = 11;
            this.MgU3UIldB5.SelectedIndexChanged += new EventHandler(this.R679uwGVGY);
            this.V7TGW1HEjE.DropDownStyle = ComboBoxStyle.DropDownList;
            this.V7TGW1HEjE.FormattingEnabled = true;
            this.V7TGW1HEjE.Location = new Point(0x80, 0x60);
            this.V7TGW1HEjE.Name = "cbxBorderStyle";
            this.V7TGW1HEjE.Size = new Size(0xac, 0x15);
            this.V7TGW1HEjE.TabIndex = 11;
            this.V7TGW1HEjE.SelectedIndexChanged += new EventHandler(this.MRL96E6aPH);
            this.LXT39UOEAy.AutoSize = true;
            this.LXT39UOEAy.Location = new Point(0x10, 0xb8);
            this.LXT39UOEAy.Name = "lblPalette";
            this.LXT39UOEAy.Size = new Size(0x2b, 13);
            this.LXT39UOEAy.TabIndex = 10;
            this.LXT39UOEAy.Text = "Palette:";
            this.ISrGFstWOC.AutoSize = true;
            this.ISrGFstWOC.Location = new Point(0x10, 0x80);
            this.ISrGFstWOC.Name = "lblBorderWidth";
            this.ISrGFstWOC.Size = new Size(0x45, 13);
            this.ISrGFstWOC.TabIndex = 10;
            this.ISrGFstWOC.Text = "Border width:";
            this.Oi5GeSUYqh.AutoSize = true;
            this.Oi5GeSUYqh.Location = new Point(0x10, 100);
            this.Oi5GeSUYqh.Name = "lblBorderStyle";
            this.Oi5GeSUYqh.Size = new Size(0x41, 13);
            this.Oi5GeSUYqh.TabIndex = 10;
            this.Oi5GeSUYqh.Text = "Border style:";
            this.iC2GDIXOQ0.AutoSize = true;
            this.iC2GDIXOQ0.Location = new Point(0x10, 0x9c);
            this.iC2GDIXOQ0.Name = "lblFillColor";
            this.iC2GDIXOQ0.Size = new Size(0x30, 13);
            this.iC2GDIXOQ0.TabIndex = 10;
            this.iC2GDIXOQ0.Text = "Fill color:";
            this.JfwGbvtBhd.AutoSize = true;
            this.JfwGbvtBhd.Location = new Point(0x10, 0x48);
            this.JfwGbvtBhd.Name = "lblBorderColor";
            this.JfwGbvtBhd.Size = new Size(0x43, 13);
            this.JfwGbvtBhd.TabIndex = 10;
            this.JfwGbvtBhd.Text = "Border color:";
            this.GZoGqV15N6.Color = Color.Transparent;
            this.GZoGqV15N6.Location = new Point(0x80, 0x98);
            this.GZoGqV15N6.Name = "cbxFillColor";
            this.GZoGqV15N6.ShowColorName = true;
            this.GZoGqV15N6.Size = new Size(0xac, 0x15);
            this.GZoGqV15N6.TabIndex = 9;
            this.GZoGqV15N6.ColorSelected += new EventHandler(this.OfP9yYyElT);
            this.Fw4Gw8LMyD.Color = Color.Transparent;
            this.Fw4Gw8LMyD.Location = new Point(0x80, 0x44);
            this.Fw4Gw8LMyD.Name = "cbxBorderColor";
            this.Fw4Gw8LMyD.ShowColorName = true;
            this.Fw4Gw8LMyD.Size = new Size(0xac, 0x15);
            this.Fw4Gw8LMyD.TabIndex = 9;
            this.Fw4Gw8LMyD.ColorSelected += new EventHandler(this.DSl9dmjPeA);
            this.HL9G9KCdib.Location = new Point(0x10, 0x2c);
            this.HL9G9KCdib.Name = "labelLine2";
            this.HL9G9KCdib.Size = new Size(0x11c, 12);
            this.HL9G9KCdib.TabIndex = 8;
            this.C2FGGA5YSx.AutoSize = true;
            this.C2FGGA5YSx.Location = new Point(0x10, 20);
            this.C2FGGA5YSx.Name = "cbVisible";
            this.C2FGGA5YSx.Size = new Size(0x38, 0x11);
            this.C2FGGA5YSx.TabIndex = 7;
            this.C2FGGA5YSx.Text = "Visible";
            this.C2FGGA5YSx.UseVisualStyleBackColor = true;
            this.C2FGGA5YSx.CheckedChanged += new EventHandler(this.dkI9QdrKZd);
            this.aBKGUmEbiA.BackColor = SystemColors.Window;
            this.aBKGUmEbiA.Controls.Add(this.QoC3Is6upf);
            this.aBKGUmEbiA.Controls.Add(this.WX53gBAs6i);
            this.aBKGUmEbiA.Controls.Add(this.OvBGd0oOqH);
            this.aBKGUmEbiA.Controls.Add(this.PYbGJZHWcF);
            this.aBKGUmEbiA.Controls.Add(this.LtdG6u3Q7j);
            this.aBKGUmEbiA.Controls.Add(this.CgsGzM9t35);
            this.aBKGUmEbiA.Controls.Add(this.lro3ZrsxNN);
            this.aBKGUmEbiA.Controls.Add(this.f9EGB3MwSV);
            this.aBKGUmEbiA.Controls.Add(this.a4eGy2DOWi);
            this.aBKGUmEbiA.Controls.Add(this.kJNGulUEMY);
            this.aBKGUmEbiA.Controls.Add(this.f30GrpNswJ);
            this.aBKGUmEbiA.Controls.Add(this.OTk3VHOHL2);
            this.aBKGUmEbiA.Controls.Add(this.SJB32i6KDc);
            this.aBKGUmEbiA.Controls.Add(this.Ne9GcHrfyo);
            this.aBKGUmEbiA.Dock = DockStyle.Fill;
            this.aBKGUmEbiA.Location = new Point(120, 1);
            this.aBKGUmEbiA.Name = "pgColorRanges";
            this.aBKGUmEbiA.Size = new Size(0x13b, 0x1f6);
            this.aBKGUmEbiA.TabIndex = 2;
            this.aBKGUmEbiA.Text = "Color ranges";
            this.QoC3Is6upf.Location = new Point(0x80, 180);
            this.QoC3Is6upf.Name = "udNumberOfRanges";
            this.QoC3Is6upf.Size = new Size(0x40, 20);
            this.QoC3Is6upf.TabIndex = 0x15;
            this.QoC3Is6upf.ValueChanged += new EventHandler(this.GWmGZYQRdy);
            this.WX53gBAs6i.AutoSize = true;
            this.WX53gBAs6i.Location = new Point(0x10, 0xb8);
            this.WX53gBAs6i.Name = "lblNumberOfRanges";
            this.WX53gBAs6i.Size = new Size(0x2f, 13);
            this.WX53gBAs6i.TabIndex = 20;
            this.WX53gBAs6i.Text = "Ranges:";
            this.OvBGd0oOqH.AutoSize = true;
            this.OvBGd0oOqH.Location = new Point(0x10, 0x80);
            this.OvBGd0oOqH.Name = "lblEndColor";
            this.OvBGd0oOqH.Size = new Size(0x37, 13);
            this.OvBGd0oOqH.TabIndex = 12;
            this.OvBGd0oOqH.Text = "End color:";
            this.PYbGJZHWcF.AutoSize = true;
            this.PYbGJZHWcF.Location = new Point(80, 220);
            this.PYbGJZHWcF.Name = "lblEnd";
            this.PYbGJZHWcF.Size = new Size(0x1d, 13);
            this.PYbGJZHWcF.TabIndex = 12;
            this.PYbGJZHWcF.Text = "End:";
            this.LtdG6u3Q7j.AutoSize = true;
            this.LtdG6u3Q7j.Location = new Point(0x10, 100);
            this.LtdG6u3Q7j.Name = "lblMiddleColor";
            this.LtdG6u3Q7j.Size = new Size(0x43, 13);
            this.LtdG6u3Q7j.TabIndex = 12;
            this.LtdG6u3Q7j.Text = "Middle color:";
            this.CgsGzM9t35.AutoSize = true;
            this.CgsGzM9t35.Location = new Point(0x10, 220);
            this.CgsGzM9t35.Name = "lblStart";
            this.CgsGzM9t35.Size = new Size(0x20, 13);
            this.CgsGzM9t35.TabIndex = 12;
            this.CgsGzM9t35.Text = "Start:";
            this.lro3ZrsxNN.AutoSize = true;
            this.lro3ZrsxNN.Location = new Point(0x90, 220);
            this.lro3ZrsxNN.Name = "lblColor";
            this.lro3ZrsxNN.Size = new Size(0x22, 13);
            this.lro3ZrsxNN.TabIndex = 12;
            this.lro3ZrsxNN.Text = "Color:";
            this.f9EGB3MwSV.AutoSize = true;
            this.f9EGB3MwSV.Location = new Point(0x10, 0x48);
            this.f9EGB3MwSV.Name = "lblStartColor";
            this.f9EGB3MwSV.Size = new Size(0x3a, 13);
            this.f9EGB3MwSV.TabIndex = 12;
            this.f9EGB3MwSV.Text = "Start color:";
            this.a4eGy2DOWi.Color = Color.Transparent;
            this.a4eGy2DOWi.Location = new Point(0x80, 0x7c);
            this.a4eGy2DOWi.Name = "cbxEndColor";
            this.a4eGy2DOWi.ShowColorName = true;
            this.a4eGy2DOWi.Size = new Size(0xac, 0x15);
            this.a4eGy2DOWi.TabIndex = 11;
            this.a4eGy2DOWi.ColorSelected += new EventHandler(this.RT39zEJ6HT);
            this.kJNGulUEMY.Color = Color.Transparent;
            this.kJNGulUEMY.Location = new Point(0x80, 0x60);
            this.kJNGulUEMY.Name = "cbxMiddleColor";
            this.kJNGulUEMY.ShowColorName = true;
            this.kJNGulUEMY.Size = new Size(0xac, 0x15);
            this.kJNGulUEMY.TabIndex = 11;
            this.kJNGulUEMY.ColorSelected += new EventHandler(this.k0u9JJ8QuC);
            this.f30GrpNswJ.Color = Color.Transparent;
            this.f30GrpNswJ.Location = new Point(0x80, 0x44);
            this.f30GrpNswJ.Name = "cbxStartColor";
            this.f30GrpNswJ.ShowColorName = true;
            this.f30GrpNswJ.Size = new Size(0xac, 0x15);
            this.f30GrpNswJ.TabIndex = 11;
            this.f30GrpNswJ.ColorSelected += new EventHandler(this.CcK9csoiid);
            this.OTk3VHOHL2.Location = new Point(0x10, 0x9c);
            this.OTk3VHOHL2.Name = "labelLine4";
            this.OTk3VHOHL2.Size = new Size(0x11c, 12);
            this.OTk3VHOHL2.TabIndex = 10;
            this.SJB32i6KDc.Location = new Point(0x10, 0x2c);
            this.SJB32i6KDc.Name = "labelLine5";
            this.SJB32i6KDc.Size = new Size(0x11c, 12);
            this.SJB32i6KDc.TabIndex = 10;
            this.Ne9GcHrfyo.AutoSize = true;
            this.Ne9GcHrfyo.Location = new Point(0x10, 20);
            this.Ne9GcHrfyo.Name = "cbShowInColorScale";
            this.Ne9GcHrfyo.Size = new Size(0x94, 0x11);
            this.Ne9GcHrfyo.TabIndex = 9;
            this.Ne9GcHrfyo.Text = "Show in map's color scale";
            this.Ne9GcHrfyo.UseVisualStyleBackColor = true;
            this.Ne9GcHrfyo.CheckedChanged += new EventHandler(this.Usl9rXKGpG);
            this.yXX31unXII.BackColor = SystemColors.Window;
            this.yXX31unXII.Controls.Add(this.MeV3O6xIAL);
            this.yXX31unXII.Controls.Add(this.hT43v0gxVb);
            this.yXX31unXII.Controls.Add(this.GM43N2rDQe);
            this.yXX31unXII.Controls.Add(this.Akj3L6ncNE);
            this.yXX31unXII.Controls.Add(this.G5M3TwJ5iG);
            this.yXX31unXII.Controls.Add(this.Av63s3wJAx);
            this.yXX31unXII.Controls.Add(this.IkM3t1WfWg);
            this.yXX31unXII.Controls.Add(this.Tes3RqeDxJ);
            this.yXX31unXII.Controls.Add(this.vSR3CflKRy);
            this.yXX31unXII.Dock = DockStyle.Fill;
            this.yXX31unXII.Location = new Point(120, 1);
            this.yXX31unXII.Name = "pgSizeRanges";
            this.yXX31unXII.Size = new Size(0x13b, 0x1f6);
            this.yXX31unXII.TabIndex = 4;
            this.yXX31unXII.Text = "Size ranges";
            this.MeV3O6xIAL.AutoSize = true;
            this.MeV3O6xIAL.Location = new Point(80, 0x70);
            this.MeV3O6xIAL.Name = "lblEnd1";
            this.MeV3O6xIAL.Size = new Size(0x1d, 13);
            this.MeV3O6xIAL.TabIndex = 15;
            this.MeV3O6xIAL.Text = "End:";
            this.hT43v0gxVb.AutoSize = true;
            this.hT43v0gxVb.Location = new Point(0x10, 0x70);
            this.hT43v0gxVb.Name = "lblStart1";
            this.hT43v0gxVb.Size = new Size(0x20, 13);
            this.hT43v0gxVb.TabIndex = 14;
            this.hT43v0gxVb.Text = "Start:";
            this.GM43N2rDQe.AutoSize = true;
            this.GM43N2rDQe.Location = new Point(0x90, 0x70);
            this.GM43N2rDQe.Name = "lblSize";
            this.GM43N2rDQe.Size = new Size(30, 13);
            this.GM43N2rDQe.TabIndex = 13;
            this.GM43N2rDQe.Text = "Size:";
            this.Akj3L6ncNE.Location = new Point(0x80, 0x48);
            this.Akj3L6ncNE.Name = "udSizeRanges";
            this.Akj3L6ncNE.Size = new Size(0x40, 20);
            this.Akj3L6ncNE.TabIndex = 1;
            this.Akj3L6ncNE.ValueChanged += new EventHandler(this.upnGg5y5Jt);
            this.G5M3TwJ5iG.AutoSize = true;
            this.G5M3TwJ5iG.Location = new Point(0x10, 0x4c);
            this.G5M3TwJ5iG.Name = "lblSizeRanges";
            this.G5M3TwJ5iG.Size = new Size(0x2f, 13);
            this.G5M3TwJ5iG.TabIndex = 0;
            this.G5M3TwJ5iG.Text = "Ranges:";
            this.Av63s3wJAx.Location = new Point(0x80, 0x2c);
            this.Av63s3wJAx.Name = "udEndSize";
            this.Av63s3wJAx.Size = new Size(0x40, 20);
            this.Av63s3wJAx.TabIndex = 1;
            this.Av63s3wJAx.ValueChanged += new EventHandler(this.L8CGImFbyK);
            this.IkM3t1WfWg.AutoSize = true;
            this.IkM3t1WfWg.Location = new Point(0x10, 0x30);
            this.IkM3t1WfWg.Name = "lblEndSize";
            this.IkM3t1WfWg.Size = new Size(50, 13);
            this.IkM3t1WfWg.TabIndex = 0;
            this.IkM3t1WfWg.Text = "End size:";
            this.Tes3RqeDxJ.Location = new Point(0x80, 0x10);
            this.Tes3RqeDxJ.Name = "udStartSize";
            this.Tes3RqeDxJ.Size = new Size(0x40, 20);
            this.Tes3RqeDxJ.TabIndex = 1;
            this.Tes3RqeDxJ.ValueChanged += new EventHandler(this.GNKG2uyfvx);
            this.vSR3CflKRy.AutoSize = true;
            this.vSR3CflKRy.Location = new Point(0x10, 20);
            this.vSR3CflKRy.Name = "lblStartSize";
            this.vSR3CflKRy.Size = new Size(0x35, 13);
            this.vSR3CflKRy.TabIndex = 0;
            this.vSR3CflKRy.Text = "Start size:";
            this.e4KG33xZ2X.BackColor = SystemColors.Window;
            this.e4KG33xZ2X.Controls.Add(this.xJ73jZlqJP);
            this.e4KG33xZ2X.Controls.Add(this.SBn3ou2PiV);
            this.e4KG33xZ2X.Controls.Add(this.IFs3p6wSvB);
            this.e4KG33xZ2X.Controls.Add(this.iQi3YUqn8U);
            this.e4KG33xZ2X.Controls.Add(this.eco3AKj0dF);
            this.e4KG33xZ2X.Controls.Add(this.PcKGKcZ0dX);
            this.e4KG33xZ2X.Controls.Add(this.A7RGa79A45);
            this.e4KG33xZ2X.Controls.Add(this.SHxGmAiLyN);
            this.e4KG33xZ2X.Controls.Add(this.rqlG0IhuCu);
            this.e4KG33xZ2X.Controls.Add(this.zPuGPAK8TX);
            this.e4KG33xZ2X.Controls.Add(this.mL5GHBiiay);
            this.e4KG33xZ2X.Controls.Add(this.UoHGxVfKP4);
            this.e4KG33xZ2X.Controls.Add(this.psQ3ECi8hc);
            this.e4KG33xZ2X.Controls.Add(this.lYnGfrJv5h);
            this.e4KG33xZ2X.Controls.Add(this.Jp0GQtGnKC);
            this.e4KG33xZ2X.Dock = DockStyle.Fill;
            this.e4KG33xZ2X.Location = new Point(120, 1);
            this.e4KG33xZ2X.Name = "pgLabels";
            this.e4KG33xZ2X.Size = new Size(0x13b, 0x1f6);
            this.e4KG33xZ2X.TabIndex = 3;
            this.e4KG33xZ2X.Text = "Labels";
            this.xJ73jZlqJP.Location = new Point(0xec, 0x88);
            this.xJ73jZlqJP.Name = "udVisibleAtZoom";
            this.xJ73jZlqJP.Size = new Size(0x40, 20);
            this.xJ73jZlqJP.TabIndex = 0x1b;
            this.xJ73jZlqJP.ValueChanged += new EventHandler(this.XMmGpJOpmD);
            this.SBn3ou2PiV.Image = null;
            this.SBn3ou2PiV.Location = new Point(0x80, 0xc0);
            this.SBn3ou2PiV.Name = "tbFont";
            this.SBn3ou2PiV.Size = new Size(0xac, 0x15);
            this.SBn3ou2PiV.TabIndex = 0x1a;
            this.SBn3ou2PiV.ButtonClick += new EventHandler(this.hWaGAv3C7l);
            this.IFs3p6wSvB.AutoSize = true;
            this.IFs3p6wSvB.Location = new Point(0x10, 0xe0);
            this.IFs3p6wSvB.Name = "lblTextColor";
            this.IFs3p6wSvB.Size = new Size(0x39, 13);
            this.IFs3p6wSvB.TabIndex = 0x19;
            this.IFs3p6wSvB.Text = "Text color:";
            this.iQi3YUqn8U.AutoSize = true;
            this.iQi3YUqn8U.Location = new Point(0x10, 0xc4);
            this.iQi3YUqn8U.Name = "lblFont";
            this.iQi3YUqn8U.Size = new Size(0x1f, 13);
            this.iQi3YUqn8U.TabIndex = 0x18;
            this.iQi3YUqn8U.Text = "Font:";
            this.eco3AKj0dF.Color = Color.Transparent;
            this.eco3AKj0dF.Location = new Point(0x80, 220);
            this.eco3AKj0dF.Name = "cbxTextColor";
            this.eco3AKj0dF.ShowColorName = true;
            this.eco3AKj0dF.Size = new Size(0xac, 0x15);
            this.eco3AKj0dF.TabIndex = 0x17;
            this.eco3AKj0dF.ColorSelected += new EventHandler(this.fpvGl4trdd);
            this.PcKGKcZ0dX.AutoSize = true;
            this.PcKGKcZ0dX.Location = new Point(0x80, 0x68);
            this.PcKGKcZ0dX.Name = "rbNameAndValue";
            this.PcKGKcZ0dX.Size = new Size(0x67, 0x11);
            this.PcKGKcZ0dX.TabIndex = 20;
            this.PcKGKcZ0dX.TabStop = true;
            this.PcKGKcZ0dX.Text = "Name and value";
            this.PcKGKcZ0dX.UseVisualStyleBackColor = true;
            this.PcKGKcZ0dX.CheckedChanged += new EventHandler(this.dcMGVfA8ty);
            this.A7RGa79A45.AutoSize = true;
            this.A7RGa79A45.Location = new Point(0x80, 0x54);
            this.A7RGa79A45.Name = "rbValue";
            this.A7RGa79A45.Size = new Size(0x34, 0x11);
            this.A7RGa79A45.TabIndex = 0x13;
            this.A7RGa79A45.TabStop = true;
            this.A7RGa79A45.Text = "Value";
            this.A7RGa79A45.UseVisualStyleBackColor = true;
            this.A7RGa79A45.CheckedChanged += new EventHandler(this.dcMGVfA8ty);
            this.SHxGmAiLyN.AutoSize = true;
            this.SHxGmAiLyN.Location = new Point(0x80, 0x40);
            this.SHxGmAiLyN.Name = "rbName";
            this.SHxGmAiLyN.Size = new Size(0x35, 0x11);
            this.SHxGmAiLyN.TabIndex = 0x16;
            this.SHxGmAiLyN.TabStop = true;
            this.SHxGmAiLyN.Text = "Name";
            this.SHxGmAiLyN.UseVisualStyleBackColor = true;
            this.SHxGmAiLyN.CheckedChanged += new EventHandler(this.dcMGVfA8ty);
            this.rqlG0IhuCu.AutoSize = true;
            this.rqlG0IhuCu.Location = new Point(0x80, 0x2c);
            this.rqlG0IhuCu.Name = "rbNone";
            this.rqlG0IhuCu.Size = new Size(0x33, 0x11);
            this.rqlG0IhuCu.TabIndex = 0x15;
            this.rqlG0IhuCu.TabStop = true;
            this.rqlG0IhuCu.Text = "None";
            this.rqlG0IhuCu.UseVisualStyleBackColor = true;
            this.rqlG0IhuCu.CheckedChanged += new EventHandler(this.dcMGVfA8ty);
            this.zPuGPAK8TX.Location = new Point(0x10, 20);
            this.zPuGPAK8TX.Name = "lblLabelKind";
            this.zPuGPAK8TX.Size = new Size(0x11c, 0x10);
            this.zPuGPAK8TX.TabIndex = 0x12;
            this.zPuGPAK8TX.Text = "Label kind:";
            this.mL5GHBiiay.Location = new Point(0x80, 0xa4);
            this.mL5GHBiiay.Name = "tbLabelFormat";
            this.mL5GHBiiay.Size = new Size(0xac, 20);
            this.mL5GHBiiay.TabIndex = 0x11;
            this.mL5GHBiiay.Leave += new EventHandler(this.hlXGYJGf8B);
            this.UoHGxVfKP4.DropDownStyle = ComboBoxStyle.DropDownList;
            this.UoHGxVfKP4.FormattingEnabled = true;
            this.UoHGxVfKP4.Location = new Point(0x80, 0x88);
            this.UoHGxVfKP4.Name = "cbxLabelColumn";
            this.UoHGxVfKP4.Size = new Size(0xac, 0x15);
            this.UoHGxVfKP4.TabIndex = 0x10;
            this.UoHGxVfKP4.SelectedIndexChanged += new EventHandler(this.xibGoZaTGi);
            this.psQ3ECi8hc.AutoSize = true;
            this.psQ3ECi8hc.Location = new Point(0x10, 140);
            this.psQ3ECi8hc.Name = "lblVisibleAtZoom";
            this.psQ3ECi8hc.Size = new Size(80, 13);
            this.psQ3ECi8hc.TabIndex = 14;
            this.psQ3ECi8hc.Text = "Visible at zoom:";
            this.lYnGfrJv5h.AutoSize = true;
            this.lYnGfrJv5h.Location = new Point(0x10, 140);
            this.lYnGfrJv5h.Name = "lblLabelColumn";
            this.lYnGfrJv5h.Size = new Size(0x49, 13);
            this.lYnGfrJv5h.TabIndex = 14;
            this.lYnGfrJv5h.Text = "Label column:";
            this.Jp0GQtGnKC.AutoSize = true;
            this.Jp0GQtGnKC.Location = new Point(0x10, 0xa8);
            this.Jp0GQtGnKC.Name = "lblLabelFormat";
            this.Jp0GQtGnKC.Size = new Size(0x44, 13);
            this.Jp0GQtGnKC.TabIndex = 15;
            this.Jp0GQtGnKC.Text = "Label format:";
            this.t8q3GWRDZm.Location = new Point(0x10, 0x5c);
            this.t8q3GWRDZm.Name = "lblZoomPolygon";
            this.t8q3GWRDZm.Size = new Size(0x11c, 0x10);
            this.t8q3GWRDZm.TabIndex = 4;
            this.t8q3GWRDZm.Text = "Zoom the polygon:";
            this.GVg3Wk01OF.AutoSize = true;
            this.GVg3Wk01OF.Location = new Point(0x10, 120);
            this.GVg3Wk01OF.Name = "lblZoomPolygonValue";
            this.GVg3Wk01OF.Size = new Size(0x25, 13);
            this.GVg3Wk01OF.TabIndex = 1;
            this.GVg3Wk01OF.Text = "Value:";
            this.exi33VTOj7.Image = null;
            this.exi33VTOj7.Location = new Point(0x80, 0x74);
            this.exi33VTOj7.Name = "tbZoomPolygon";
            this.exi33VTOj7.Size = new Size(0xac, 0x15);
            this.exi33VTOj7.TabIndex = 3;
            this.exi33VTOj7.ButtonClick += new EventHandler(this.MBu9xlU3h6);
            this.exi33VTOj7.Leave += new EventHandler(this.V6d9fSgZyy);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            this.BackColor = SystemColors.Control;
            base.Controls.Add(this.gtFGiL9Qd3);
            base.Name = "LayerEditorControl";
            base.Size = new Size(0x1b4, 0x1f8);
            this.gtFGiL9Qd3.ResumeLayout(false);
            this.YMIGS0dsa1.ResumeLayout(false);
            this.acF3nerfg5.ResumeLayout(false);
            this.acF3nerfg5.PerformLayout();
            this.Bcg3koykZd.ResumeLayout(false);
            this.Bcg3koykZd.PerformLayout();
            this.Exd38Q0C9A.ResumeLayout(false);
            this.Exd38Q0C9A.PerformLayout();
            this.tI735Fv2gx.ResumeLayout(false);
            this.tI735Fv2gx.PerformLayout();
            this.gkoG77s93Y.ResumeLayout(false);
            this.gkoG77s93Y.PerformLayout();
            this.I75GhZmOKN.EndInit();
            this.aBKGUmEbiA.ResumeLayout(false);
            this.aBKGUmEbiA.PerformLayout();
            this.QoC3Is6upf.EndInit();
            this.yXX31unXII.ResumeLayout(false);
            this.yXX31unXII.PerformLayout();
            this.Akj3L6ncNE.EndInit();
            this.Av63s3wJAx.EndInit();
            this.Tes3RqeDxJ.EndInit();
            this.e4KG33xZ2X.ResumeLayout(false);
            this.e4KG33xZ2X.PerformLayout();
            this.xJ73jZlqJP.EndInit();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void TdUGnXnSXh(EventHandler  )
        {
            EventHandler objA = this.v4y3F2ZGnq;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.v4y3F2ZGnq, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void upnGg5y5Jt(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.SizeRanges.RangeCount = (int) this.Akj3L6ncNE.Value;
                this.q2899jWPps();
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Usl9rXKGpG(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.ColorRanges.ShowInColorScale = this.Ne9GcHrfyo.Checked;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Ux6G5xDa9X(EventHandler  )
        {
            EventHandler objA = this.v4y3F2ZGnq;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.v4y3F2ZGnq, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void V6d9fSgZyy(object  , EventArgs  )
        {
            this.Layer.ZoomPolygon = this.exi33VTOj7.Text;
            this.nPn9CwW9vV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vVY9GCGcRZ()
        {
            MyRes res = null;
            MyRes res2 = new MyRes("Forms,MapEditor,Common");
            res = new MyRes("Forms,MapEditor,LayerEditorControl,Data");
            this.YMIGS0dsa1.Text = res.Get("");
            this.phLG14NN4V.Text = res.Get("DataSource");
            this.oXwG4BSKZI.Text = res.Get("Filter");
            this.ryZGE6XpOM.Text = res.Get("SpatialData");
            this.ODPGtYVLT8.Text = res.Get("Column");
            this.iOeGCy6IR0.Text = res.Get("Value");
            this.Mt437plKoB.Text = res.Get("Latitude");
            this.VZ13iWlunj.Text = res.Get("Longitude");
            this.alt3XQcgaF.Text = res.Get("Label");
            this.OY83l6N3ek.Text = res.Get("AnalyticalData");
            this.egkGRXqDAw.Text = res.Get("Value");
            this.FcDGjJborS.Text = res.Get("Function");
            this.t8q3GWRDZm.Text = res.Get("ZoomPolygon");
            this.GVg3Wk01OF.Text = res.Get("Value");
            this.aqOGL1NPk1.Image = Res.GetImage(0x34);
            this.u6BGNcjwSY.Image = Res.GetImage(0x34);
            this.tlQGOe3way.Image = Res.GetImage(0x34);
            this.T6y3Mdhiiy.Image = Res.GetImage(0x34);
            this.Qeq3Sgmvte.Image = Res.GetImage(0x34);
            this.fto34UW5yj.Image = Res.GetImage(0x34);
            this.exi33VTOj7.Image = Res.GetImage(0x34);
            res = new MyRes("Forms,TotalEditor");
            this.Ls4Gs5ujAe.Items.Clear();
            object[] items = new object[] { res.Get("Sum"), res.Get("Min"), res.Get("Max"), res.Get("Avg"), res.Get("Count") };
            this.Ls4Gs5ujAe.Items.AddRange(items);
            res = new MyRes("Forms,MapEditor,LayerEditorControl,Appearance");
            this.gkoG77s93Y.Text = res.Get("");
            this.C2FGGA5YSx.Text = res2.Get("Visible");
            this.JfwGbvtBhd.Text = res2.Get("BorderColor");
            this.Oi5GeSUYqh.Text = res2.Get("BorderStyle");
            this.ISrGFstWOC.Text = res2.Get("BorderWidth");
            this.iC2GDIXOQ0.Text = res2.Get("FillColor");
            this.LXT39UOEAy.Text = res.Get("Palette");
            this.V7TGW1HEjE.Items.Clear();
            this.V7TGW1HEjE.Items.AddRange(Enum.GetNames(typeof(DashStyle)));
            this.MgU3UIldB5.Items.Clear();
            this.MgU3UIldB5.Items.AddRange(Enum.GetNames(typeof(MapPalette)));
            res = new MyRes("Forms,MapEditor,LayerEditorControl,ColorScale");
            this.aBKGUmEbiA.Text = res.Get("");
            this.Ne9GcHrfyo.Text = res2.Get("Visible");
            this.f9EGB3MwSV.Text = res.Get("StartColor");
            this.LtdG6u3Q7j.Text = res.Get("MiddleColor");
            this.OvBGd0oOqH.Text = res.Get("EndColor");
            this.WX53gBAs6i.Text = res2.Get("NumberOfRanges");
            this.CgsGzM9t35.Text = res2.Get("Start");
            this.PYbGJZHWcF.Text = res2.Get("End");
            this.lro3ZrsxNN.Text = res.Get("Color");
            this.Wtu3wu9QsN = new xkqSEvTaZQv0anUJnUB();
            this.Wtu3wu9QsN.Location = new Point(this.CgsGzM9t35.Left, this.CgsGzM9t35.Bottom + 10);
            this.Wtu3wu9QsN.Size = new Size(this.aBKGUmEbiA.Width - (this.Wtu3wu9QsN.Left * 2), (this.aBKGUmEbiA.Height - this.Wtu3wu9QsN.Top) - this.Wtu3wu9QsN.Left);
            this.Wtu3wu9QsN.Parent = this.aBKGUmEbiA;
            this.Wtu3wu9QsN.yneg4vrDoEj(new EventHandler(this.BoF9jTUW9e));
            res = new MyRes("Forms,MapEditor,LayerEditorControl,SizeRanges");
            this.yXX31unXII.Text = res.Get("");
            this.vSR3CflKRy.Text = res.Get("StartSize");
            this.IkM3t1WfWg.Text = res.Get("EndSize");
            this.G5M3TwJ5iG.Text = res2.Get("NumberOfRanges");
            this.hT43v0gxVb.Text = res2.Get("Start");
            this.MeV3O6xIAL.Text = res2.Get("End");
            this.GM43N2rDQe.Text = res.Get("Size");
            this.JDq3hXGD2i = new m1h0tgJOUmjqg4WiGBw();
            this.JDq3hXGD2i.Location = new Point(this.hT43v0gxVb.Left, this.hT43v0gxVb.Bottom + 10);
            this.JDq3hXGD2i.Size = new Size(this.yXX31unXII.Width - (this.JDq3hXGD2i.Left * 2), (this.yXX31unXII.Height - this.JDq3hXGD2i.Top) - this.JDq3hXGD2i.Left);
            this.JDq3hXGD2i.Parent = this.yXX31unXII;
            this.JDq3hXGD2i.qqFITh9OBPs(new EventHandler(this.BoF9jTUW9e));
            res = new MyRes("Forms,MapEditor,LayerEditorControl,Labels");
            this.e4KG33xZ2X.Text = res.Get("");
            this.zPuGPAK8TX.Text = res.Get("LabelKind");
            this.rqlG0IhuCu.Text = res.Get("None");
            this.SHxGmAiLyN.Text = res.Get("Name");
            this.A7RGa79A45.Text = res.Get("Value");
            this.PcKGKcZ0dX.Text = res.Get("NameAndValue");
            this.lYnGfrJv5h.Text = res.Get("LabelColumn");
            this.psQ3ECi8hc.Text = res.Get("VisibleAtZoom");
            this.Jp0GQtGnKC.Text = res2.Get("Format");
            this.iQi3YUqn8U.Text = res2.Get("Font");
            this.IFs3p6wSvB.Text = res2.Get("TextColor");
            this.SBn3ou2PiV.Image = Res.GetImage(0x3b);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void W0b9Hd6wW4(object  , EventArgs  )
        {
            this.Layer.LabelValue = this.fto34UW5yj.Text;
            this.nPn9CwW9vV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Wnh9wyO5Hl(object  , EventArgs  )
        {
            this.Layer.SpatialValue = this.aqOGL1NPk1.Text;
            this.nPn9CwW9vV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wTT90IkadZ(object  , EventArgs  )
        {
            this.Layer.LongitudeValue = this.Qeq3Sgmvte.Text;
            this.nPn9CwW9vV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xibGoZaTGi(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.LabelColumn = (this.UoHGxVfKP4.SelectedItem == null) ? "" : ((string) this.UoHGxVfKP4.SelectedItem);
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XMmGpJOpmD(object  , EventArgs  )
        {
            if (!this.cv73boDCnn)
            {
                this.Layer.LabelsVisibleAtZoom = (float) this.xJ73jZlqJP.Value;
                this.nPn9CwW9vV();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zkB9PgBDcn(object  , EventArgs  )
        {
            this.fto34UW5yj.Text = Editors.EditExpression(this.Layer.Report, this.fto34UW5yj.Text);
        }

        public MapLayer Layer
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Ggf3euQQ5V;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Ggf3euQQ5V = value;
                this.KZu9ECKDH0();
            }
        }
    }
}

