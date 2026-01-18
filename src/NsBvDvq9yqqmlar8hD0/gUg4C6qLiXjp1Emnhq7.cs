namespace NsBvDvq9yqqmlar8hD0
{
    using axx0cWaAHM4cH2g3eLf;
    using FastReport;
    using FastReport.Data;
    using FastReport.Design;
    using FastReport.Design.ToolWindows;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using HnPHPTFBk6M5FDeE0yb;
    using m9xXa7P79g5nUncPwEZ;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using v9Kctq0q5Qc4cX0kov5;

    internal class gUg4C6qLiXjp1Emnhq7 : UserControl
    {
        private k90lmsFeeEX6VpLmpu7 ceg2KOAvRMI;
        private FastReport.Design.Designer qwT2KvJ3WYg;
        private WorkspaceMode1 yWe2KNAPl8N;
        private WorkspaceMode2 k5W2KLxxUly;
        private bool zJG2KTYqpMF;
        private bool kBA2KsbeWtr;
        private PointF Kku2KtgP5hu;
        private RectangleF qbY2KRYSufs;
        private FRMouseEventArgs emI2KCjYwVh;
        private uPQ4GLaP2IhnpGCMkDD oij2Kj6DIWQ;
        private ToolTip AHy2KEhfOSv;
        private r9d0ocqp3Pr9wIolJyk tPX2KUWSPBn;
        private InsertFrom auw2K9cKseD;
        private static Cursor O9H2KGEd13Y = ResourceLoader.GetCursor("Format.cur");
        private SelectedObjectCollection exC2K3GwZwn;
        public static SaOZxM0AgLrdun7HiqD TQe2KWCr49r = new SaOZxM0AgLrdun7HiqD();
        public static bool doP2Kehajyr;
        public static bool SBA2KbOi1Tm;
        public static bool npk2KwJpjKg;
        public static float S7O2KhZ3uqx;
        public static MarkerStyle vhr2KF8YKOj;
        public static bool H0l2KDC1dJV;
        public static bool IWt2KqcobaM;
        public static bool lr52KKwGX83;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static gUg4C6qLiXjp1Emnhq7()
        {
            XmlItem item = Config.Root.FindItem("Designer").FindItem("Report");
            string prop = item.GetProp("Units");
            if (prop != null)
            {
                if (prop == "Millimeters")
                {
                    TQe2KWCr49r.VYt2fIR7EeG(PageUnits.Millimeters);
                }
                else if (prop == "Centimeters")
                {
                    TQe2KWCr49r.VYt2fIR7EeG(PageUnits.Centimeters);
                }
                else if (prop == "Inches")
                {
                    TQe2KWCr49r.VYt2fIR7EeG(PageUnits.Inches);
                }
                else if (prop == "HundrethsOfInch")
                {
                    TQe2KWCr49r.VYt2fIR7EeG(PageUnits.HundrethsOfInch);
                }
            }
            string str2 = item.GetProp("SnapSizeMillimeters");
            if (str2 != "")
            {
                TQe2KWCr49r.SnapSizeMillimeters = Converter.StringToFloat(str2);
            }
            str2 = item.GetProp("SnapSizeCentimeters");
            if (str2 != "")
            {
                TQe2KWCr49r.SnapSizeCentimeters = Converter.StringToFloat(str2);
            }
            str2 = item.GetProp("SnapSizeInches");
            if (str2 != "")
            {
                TQe2KWCr49r.SnapSizeInches = Converter.StringToFloat(str2);
            }
            str2 = item.GetProp("SnapSizeHundrethsOfInch");
            if (str2 != "")
            {
                TQe2KWCr49r.SnapSizeHundrethsOfInch = Converter.StringToFloat(str2);
            }
            TQe2KWCr49r.Dotted = item.GetProp("DottedGrid") != "0";
            doP2Kehajyr = item.GetProp("ShowGrid") != "0";
            SBA2KbOi1Tm = item.GetProp("SnapToGrid") != "0";
            vhr2KF8YKOj = (item.GetProp("MarkerStyle") == "Rectangle") ? MarkerStyle.Rectangle : MarkerStyle.Corners;
            string str3 = item.GetProp("Scale");
            S7O2KhZ3uqx = (str3 == "") ? 1f : Converter.StringToFloat(str3);
            H0l2KDC1dJV = item.GetProp("AutoGuides") == "1";
            IWt2KqcobaM = item.GetProp("ClassicView") == "1";
            lr52KKwGX83 = item.GetProp("EditAfterInsert") == "1";
            npk2KwJpjKg = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal gUg4C6qLiXjp1Emnhq7(k90lmsFeeEX6VpLmpu7  )
        {
            this.ceg2KOAvRMI =  ;
            this.qwT2KvJ3WYg =  .Designer;
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.AllowDrop = true;
            this.emI2KCjYwVh = new FRMouseEventArgs();
            this.oij2Kj6DIWQ = new uPQ4GLaP2IhnpGCMkDD(this.ceg2KOAvRMI);
            this.exC2K3GwZwn = new SelectedObjectCollection();
            this.tPX2KUWSPBn = new r9d0ocqp3Pr9wIolJyk(this);
            base.Controls.Add(this.tPX2KUWSPBn);
            base.Size = new Size(1, 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a3G2qrOo5KY(string  , int  , int  )
        {
            this.AHy2KEhfOSv ??= new ToolTip();
            if (this.AHy2KEhfOSv != null)
            {
                this.AHy2KEhfOSv.Show( , this,  ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void alh2KYobJMq()
        {
            float num = S7O2KhZ3uqx + 0.25f;
            if (num > 8f)
            {
                num = 8f;
            }
            this.Vy62Kpe60IT(num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Bmm2Kk0sChw()
        {
            float num = ((float) base.Width) / S7O2KhZ3uqx;
            float num2 = ((float) base.Height) / S7O2KhZ3uqx;
            float num3 = ((float) (base.Parent.Width - 10)) / num;
            float num4 = ((float) (base.Parent.Height - 10)) / num2;
            this.Vy62Kpe60IT((num3 < num4) ? num3 : num4);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void BNR2qy0dHPL(int  , int  , bool  )
        {
            foreach (Base base2 in this.Designer.SelectedObjects)
            {
                if ((base2 is ComponentBase) && !(base2 is PageBase))
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    base3.Width +=   ? ((float)  ) : (  * TQe2KWCr49r.SnapSize);
                    base3.Height +=   ? ((float)  ) : (  * TQe2KWCr49r.SnapSize);
                    base3.CheckNegativeSize(this.emI2KCjYwVh);
                }
            }
            this.Refresh();
            this.qwT2KvJ3WYg.SetModified(this.ceg2KOAvRMI, "Size");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ctu2qcvB77J()
        {
            if (this.AHy2KEhfOSv != null)
            {
                this.AHy2KEhfOSv.Hide(this);
                this.AHy2KEhfOSv.Dispose();
                this.AHy2KEhfOSv = null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private RectangleF d3J2qaor8JB()
        {
            RectangleF ef = new RectangleF(100000f, 100000f, -100000f, -100000f);
            foreach (Base base2 in this.Designer.SelectedObjects)
            {
                if (base2 is ComponentBase)
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    if (base3.Left < ef.Left)
                    {
                        ef.X = base3.Left;
                    }
                    if (base3.Right > ef.Right)
                    {
                        ef.Width = base3.Right - ef.Left;
                    }
                    float num = (base3 is BandBase) ? 0f : base3.Top;
                    if (num < ef.Top)
                    {
                        ef.Y = num;
                    }
                    float num2 = (base3 is BandBase) ? base3.Height : base3.Bottom;
                    if (num2 > ef.Bottom)
                    {
                        ef.Height = num2 - ef.Top;
                    }
                }
            }
            if (ef.Top == 100000f)
            {
                ef = new RectangleF();
            }
            return ef;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private GraphicCache D9b2K4wfPIW() => 
            this.Report.GraphicCache;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DHv2KoXqeXf()
        {
            this.Page.Guides.Clear();
            this.Refresh();
            this.ceg2KOAvRMI.uhrIlwWTHwG().t9kwqsrBc5().Refresh();
            this.qwT2KvJ3WYg.SetModified(this.ceg2KOAvRMI, "DeleteVGuides");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            this.Jf82KIXBrhX();
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void dvS2KV7sxdH()
        {
            foreach (Base base2 in this.Designer.Objects)
            {
                if (base2 is BandBase)
                {
                    (base2 as BandBase).Guides.Clear();
                }
            }
            this.Refresh();
            this.ceg2KOAvRMI.uhrIlwWTHwG().wAbwa5yo0C().Refresh();
            this.qwT2KvJ3WYg.SetModified(this.ceg2KOAvRMI, "DeleteHGuides");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Base eth2K5wSlxr()
        {
            BandCollection bands = new BandCollection();
            this.Fct2qx1Uw8t(bands);
            return bands[0];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Fct2qx1Uw8t(BandCollection  )
        {
            if (this.Page.TitleBeforeHeader)
            {
                this.tmd2qmQfskx(this.Page.ReportTitle,  );
                this.tmd2qmQfskx(this.Page.PageHeader,  );
            }
            else
            {
                this.tmd2qmQfskx(this.Page.PageHeader,  );
                this.tmd2qmQfskx(this.Page.ReportTitle,  );
            }
            this.tmd2qmQfskx(this.Page.ColumnHeader,  );
            foreach (BandBase base2 in this.Page.Bands)
            {
                this.Lay2qHkEju3(base2,  );
            }
            this.tmd2qmQfskx(this.Page.ColumnFooter,  );
            this.tmd2qmQfskx(this.Page.ReportSummary,  );
            this.tmd2qmQfskx(this.Page.PageFooter,  );
            this.tmd2qmQfskx(this.Page.Overlay,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Fr62qf4iXjB()
        {
            BandCollection bands = new BandCollection();
            this.Fct2qx1Uw8t(bands);
            float num = IWt2KqcobaM ? ((float) BandBase.Pyp2pDaJI5O) : ((float) 0);
            float num2 = ((this.Page.PaperWidth - this.Page.LeftMargin) - this.Page.RightMargin) * Units.Millimeters;
            float num3 = this.Page.Columns.Width * Units.Millimeters;
            foreach (BandBase base2 in bands)
            {
                base2.Left = 0f;
                base2.Width = ((this.Page.Columns.Count <= 1) || !base2.aVO2p41I2pr()) ? num2 : num3;
                base2.Top = num;
                num += base2.Height + (IWt2KqcobaM ? ((float) BandBase.Pyp2pDaJI5O) : (4f / S7O2KhZ3uqx));
            }
            int width = ((int) Math.Round((double) (num2 * S7O2KhZ3uqx))) + 1;
            if (this.Page.ExtraDesignWidth)
            {
                width *= 5;
            }
            int height = (int) Math.Round((double) (num * S7O2KhZ3uqx));
            if (IWt2KqcobaM)
            {
                height -= BandBase.Pyp2pDaJI5O - 4;
            }
            if (this.zJG2KTYqpMF && ((height <= base.Height) && (base.Top != 0)))
            {
                base.Width = width;
            }
            else
            {
                base.Size = new Size(width, height);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fXC2qu63AiP(bool  )
        {
            int index = 0;
            if (this.Designer.SelectedObjects.Count != 0)
            {
                index = this.Designer.Objects.IndexOf(this.Designer.SelectedObjects[0]);
            }
            index +=   ? 1 : -1;
            if (index < 0)
            {
                index = this.Designer.Objects.Count - 1;
            }
            if (index > (this.Designer.Objects.Count - 1))
            {
                index = 0;
            }
            this.Designer.SelectedObjects.Clear();
            this.Designer.SelectedObjects.Add(this.Designer.Objects[index]);
            this.qwT2KvJ3WYg.SelectionChanged(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gHF2q69Cchh()
        {
            if ((this.Designer.SelectedObjects.Count == 1) && (this.Designer.SelectedObjects[0] is ComponentBase))
            {
                (this.Designer.SelectedObjects[0] as ComponentBase).HandleDoubleClick();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GyK2qJUkFjx()
        {
            RectangleF ef = this.d3J2qaor8JB();
            bool flag = (this.Designer.SelectedObjects.IsPageSelected || this.Designer.SelectedObjects.IsReportSelected) || ((ef.Width == 0f) && (ef.Height == 0f));
            string location = flag ? "" : (Converter.ToString(ef.Left, typeof(UnitsConverter)) + "; " + Converter.ToString(ef.Top, typeof(UnitsConverter)));
            string size = flag ? "" : (Converter.ToString(ef.Width, typeof(UnitsConverter)) + "; " + Converter.ToString(ef.Height, typeof(UnitsConverter)));
            string text = "";
            if (this.Designer.SelectedObjects.Count == 1)
            {
                Base base2 = this.Designer.SelectedObjects[0];
                if (base2 is TextObject)
                {
                    text = (base2 as TextObject).Text;
                }
                else if (base2 is BandBase)
                {
                    text = (base2 as BandBase).GetInfoText();
                }
            }
            this.Designer.ShowStatus(location, size, text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void hG02K8Iri0W()
        {
            Base page = null;
            switch (this.Designer.SelectedObjects.Count)
            {
                case (this.Designer.SelectedObjects.Count == 0):
                    break;

                case ((FastReport.Report _) || ((PageBase _) || (null))):
                    page = this.Page;
                    break;

                case (BandBase _):
                    page = this.Designer.SelectedObjects[0];
                    break;

                default:
                    page = this.Designer.SelectedObjects[0];
                    while ((page != null) && !(page is BandBase))
                    {
                        page = page.Parent;
                    }
                    break;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void iaJ2qdvq2nc()
        {
            ObjectCollection objects = new ObjectCollection();
            foreach (Base base2 in this.Designer.Objects)
            {
                if ((this.Designer.SelectedObjects.IndexOf(base2) != -1) && base2.HasFlag(Flags.CanCopy))
                {
                    objects.Add(base2);
                }
            }
            FastNameCreator creator = new FastNameCreator(this.Report.Y1wgM6VIkH9());
            this.Designer.SelectedObjects.Clear();
            foreach (Base base3 in objects)
            {
                Base base4 = Activator.CreateInstance(base3.GetType()) as Base;
                base4.AssignAll(base3);
                base4.Name = "";
                base4.Parent = base3.Parent;
                creator.CreateUniqueName(base4);
                foreach (Base base5 in base4.AllObjects)
                {
                    creator.CreateUniqueName(base5);
                }
                this.Designer.Objects.Add(base4);
                this.Designer.SelectedObjects.Add(base4);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool IsInputKey(Keys  ) => 
            ((  & Keys.Up) != Keys.None) || (((  & Keys.Down) != Keys.None) || (((  & Keys.Left) != Keys.None) || (((  & Keys.Right) != Keys.None) || ((  & Keys.Tab) != Keys.None))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void IUD2K2fd8Co(ObjectCollection  , InsertFrom  )
        {
            this.auw2K9cKseD =  ;
            float left = 100000f;
            float top = 100000f;
            foreach (Base base2 in  )
            {
                if (base2 is ComponentBase)
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    if (base3.Left < left)
                    {
                        left = base3.Left;
                    }
                    if (base3.Top < top)
                    {
                        top = base3.Top;
                    }
                }
            }
            foreach (Base base4 in  )
            {
                if (!(base4 is ComponentBase))
                {
                    continue;
                }
                ComponentBase base5 = base4 as ComponentBase;
                base5.Left -= left + (TQe2KWCr49r.SnapSize * 1000f);
                base5.Top -= top + (TQe2KWCr49r.SnapSize * 1000f);
                if ((base5.Width == 0f) && (base5.Height == 0f))
                {
                    SizeF preferredSize = base5.GetPreferredSize();
                    base5.Width = preferredSize.Width;
                    base5.Height = preferredSize.Height;
                    if (SBA2KbOi1Tm)
                    {
                        base5.Width = ((int) Math.Round((double) (base5.Width / TQe2KWCr49r.SnapSize))) * TQe2KWCr49r.SnapSize;
                        base5.Height = ((int) Math.Round((double) (base5.Height / TQe2KWCr49r.SnapSize))) * TQe2KWCr49r.SnapSize;
                    }
                }
            }
            this.yWe2KNAPl8N = WorkspaceMode1.Insert;
            this.k5W2KLxxUly = WorkspaceMode2.Move;
            this.emI2KCjYwVh.ActiveObject = null;
            int num3 = 0;
            if (IWt2KqcobaM)
            {
                num3 = BandBase.Pyp2pDaJI5O;
            }
            this.OnMouseDown(new MouseEventArgs(MouseButtons.Left, 0, 10 - ((int) ((TQe2KWCr49r.SnapSize * 1000f) * S7O2KhZ3uqx)), (10 + num3) - ((int) ((TQe2KWCr49r.SnapSize * 1000f) * S7O2KhZ3uqx)), 0));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Jf82KIXBrhX()
        {
            if (this.yWe2KNAPl8N != WorkspaceMode1.Select)
            {
                while (true)
                {
                    if (this.Designer.SelectedObjects.Count <= 0)
                    {
                        this.yWe2KNAPl8N = WorkspaceMode1.Select;
                        this.k5W2KLxxUly = WorkspaceMode2.None;
                        this.OnMouseUp(new MouseEventArgs(MouseButtons.None, 0, 0, 0, 0));
                        break;
                    }
                    Base base2 = this.Designer.SelectedObjects[0];
                    this.Designer.SelectedObjects.Remove(base2);
                    this.Designer.Objects.Remove(base2);
                    base2.Dispose();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Lay2qHkEju3(BandBase  , BandCollection  )
        {
            if (  is DataBand)
            {
                this.zAS2q0AYure(  as DataBand,  );
            }
            else if (  is GroupHeaderBand)
            {
                this.PdR2qPWT5tA(  as GroupHeaderBand,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void lPE2Kl4ZYIE()
        {
            float num = ((float) base.Width) / S7O2KhZ3uqx;
            this.Vy62Kpe60IT(((float) (base.Parent.Width - 10)) / num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDragDrop(DragEventArgs  )
        {
            base.OnDragDrop( );
            DictionaryWindow.DraggedItem data = (DictionaryWindow.DraggedItem)  .Data.GetData(typeof(DictionaryWindow.DraggedItem));
            Point point = base.PointToClient(new Point( .X,  .Y));
            this.OnMouseUp(new MouseEventArgs(MouseButtons.Left, 0, point.X, point.Y, 0));
            if (this.emI2KCjYwVh.DragSource != null)
            {
                this.zyl2KZTFmbG(data.Text, data.Obj as Column);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDragLeave(EventArgs  )
        {
            base.OnDragLeave( );
            this.Jf82KIXBrhX();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDragOver(DragEventArgs  )
        {
            base.OnDragOver( );
            if (!this.Designer.cmdInsert.Enabled)
            {
                 .Effect = DragDropEffects.None;
            }
            else
            {
                if (this.yWe2KNAPl8N != WorkspaceMode1.DragDrop)
                {
                    DictionaryWindow.DraggedItem data = (DictionaryWindow.DraggedItem)  .Data.GetData(typeof(DictionaryWindow.DraggedItem));
                    Type type = typeof(TextObject);
                    if (data.Obj is Column)
                    {
                        type = (data.Obj as Column).aEMhYfuBQM();
                    }
                    ObjectInfo info = RegisteredObjects.FindObject(type);
                    this.Designer.SMT2ScEYpxl(info, InsertFrom.Dictionary);
                    ComponentBase base2 = this.Designer.SelectedObjects[0] as ComponentBase;
                    if (base2 is TextObject)
                    {
                        TextObject obj2 = base2 as TextObject;
                        obj2.Text = obj2.E5ARXkOoSF(data.Text);
                        if (data.Obj is Column)
                        {
                            Column column2 = data.Obj as Column;
                            if ((column2.DataType == typeof(float)) || ((column2.DataType == typeof(double)) || (column2.DataType == typeof(decimal))))
                            {
                                obj2.HorzAlign = HorzAlign.Right;
                                obj2.WordWrap = false;
                                obj2.Trimming = StringTrimming.EllipsisCharacter;
                            }
                            obj2.Format = column2.v23hl8aRpo();
                        }
                    }
                    else if (base2 is PictureObject)
                    {
                        (base2 as PictureObject).DataColumn = data.Text;
                    }
                    else if (base2 is CheckBoxObject)
                    {
                        (base2 as CheckBoxObject).DataColumn = data.Text;
                    }
                    this.emI2KCjYwVh.DragSource = base2;
                }
                this.yWe2KNAPl8N = WorkspaceMode1.DragDrop;
                Point point = base.PointToClient(new Point( .X,  .Y));
                this.OnMouseMove(new MouseEventArgs(MouseButtons.Left, 0, point.X, point.Y, 0));
                 .Effect =  .AllowedEffect;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnKeyDown(KeyEventArgs  )
        {
            base.OnKeyDown( );
            using (IEnumerator enumerator = this.Designer.Objects.GetEnumerator())
            {
                while (true)
                {
                    if (!enumerator.MoveNext())
                    {
                        break;
                    }
                    Base current = (Base) enumerator.Current;
                    if (current is ComponentBase)
                    {
                        (current as ComponentBase).HandleKeyDown(this,  );
                        if ( .Handled)
                        {
                            return;
                        }
                    }
                }
            }
            int num = 0;
            int num2 = 0;
            Keys keyCode =  .KeyCode;
            if (keyCode <= Keys.Enter)
            {
                if (keyCode == Keys.Tab)
                {
                    this.fXC2qu63AiP(( .Modifiers & Keys.Shift) == Keys.None);
                }
                else if (keyCode == Keys.Enter)
                {
                    this.gHF2q69Cchh();
                }
            }
            else if (keyCode == Keys.Escape)
            {
                this.Designer.xou2SJApITH(true);
                this.Jf82KIXBrhX();
                this.Designer.SelectedObjects.Clear();
                this.Designer.SelectedObjects.Add(this.Page);
                this.Designer.SelectionChanged(null);
            }
            else
            {
                switch (keyCode)
                {
                    case Keys.Left:
                        num = -1;
                        break;

                    case Keys.Up:
                        num2 = -1;
                        break;

                    case Keys.Right:
                        num = 1;
                        break;

                    case Keys.Down:
                        num2 = 1;
                        break;

                    case Keys.Select:
                    case Keys.Print:
                    case Keys.Execute:
                    case Keys.PrintScreen:
                        break;

                    case Keys.Insert:
                        if (( .Modifiers & Keys.Control) != Keys.None)
                        {
                            this.Designer.cmdCopy.Invoke();
                        }
                        else if (( .Modifiers & Keys.Shift) != Keys.None)
                        {
                            this.Designer.cmdPaste.Invoke();
                        }
                        break;

                    case Keys.Delete:
                        this.Jf82KIXBrhX();
                        if (( .Modifiers & Keys.Shift) == Keys.None)
                        {
                            this.Designer.cmdDelete.Invoke();
                        }
                        else
                        {
                            this.Designer.cmdCut.Invoke();
                        }
                        break;

                    default:
                        switch (keyCode)
                        {
                            case Keys.Add:
                                this.alh2KYobJMq();
                                break;

                            case Keys.Subtract:
                                this.pbY2KApMUJf();
                                break;

                            default:
                                break;
                        }
                        break;
                }
            }
            if (( .Modifiers & Keys.Control) != Keys.None)
            {
                Keys keys2 =  .KeyCode;
                switch (keys2)
                {
                    case Keys.A:
                        this.Designer.cmdSelectAll.Invoke();
                        break;

                    case Keys.B:
                        if (this.Designer.SelectedTextObjects.Count > 0)
                        {
                            this.Designer.SelectedTextObjects.ToggleFontStyle(FontStyle.Bold, !this.Designer.SelectedTextObjects.First.Font.Bold);
                        }
                        break;

                    case Keys.C:
                        this.Designer.cmdCopy.Invoke();
                        break;

                    default:
                        if (keys2 == Keys.I)
                        {
                            if (this.Designer.SelectedTextObjects.Count > 0)
                            {
                                this.Designer.SelectedTextObjects.ToggleFontStyle(FontStyle.Italic, !this.Designer.SelectedTextObjects.First.Font.Italic);
                            }
                        }
                        else
                        {
                            switch (keys2)
                            {
                                case Keys.U:
                                    if (this.Designer.SelectedTextObjects.Count > 0)
                                    {
                                        this.Designer.SelectedTextObjects.ToggleFontStyle(FontStyle.Underline, !this.Designer.SelectedTextObjects.First.Font.Underline);
                                    }
                                    break;

                                case Keys.V:
                                    this.Designer.cmdPaste.Invoke();
                                    break;

                                case Keys.X:
                                    this.Designer.cmdCut.Invoke();
                                    break;

                                default:
                                    break;
                            }
                        }
                        break;
                }
            }
            if ((num != 0) || (num2 != 0))
            {
                bool flag = ( .Modifiers & Keys.Control) != Keys.None;
                if (( .Modifiers & Keys.Shift) != Keys.None)
                {
                    this.BNR2qy0dHPL(num, num2, flag);
                }
                else
                {
                    this.Y2S2qBN2DJ8(num, num2, flag);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseDoubleClick(MouseEventArgs  )
        {
            base.OnMouseDoubleClick( );
            if ( .Button == MouseButtons.Left)
            {
                this.gHF2q69Cchh();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseDown(MouseEventArgs  )
        {
            base.OnMouseDown( );
            if (!this.WYQ2KiXKFTu())
            {
                this.Designer.SelectedObjects.CopyTo(this.exC2K3GwZwn);
                this.zJG2KTYqpMF = true;
                this.kBA2KsbeWtr = false;
                this.emI2KCjYwVh.X = ((float)  .X) / S7O2KhZ3uqx;
                this.emI2KCjYwVh.Y = ((float)  .Y) / S7O2KhZ3uqx;
                this.emI2KCjYwVh.Button =  .Button;
                this.emI2KCjYwVh.ModifierKeys = Control.ModifierKeys;
                this.emI2KCjYwVh.Handled = false;
                if (this.k5W2KLxxUly != WorkspaceMode2.None)
                {
                    if (this.emI2KCjYwVh.ActiveObject != null)
                    {
                        this.emI2KCjYwVh.ActiveObject.HandleMouseDown(this.emI2KCjYwVh);
                    }
                }
                else
                {
                    for (int i = this.Designer.Objects.Count - 1; i >= 0; i--)
                    {
                        ComponentBase base2 = this.Designer.Objects[i] as ComponentBase;
                        if (base2 != null)
                        {
                            base2.HandleMouseDown(this.emI2KCjYwVh);
                            if (this.emI2KCjYwVh.Handled)
                            {
                                this.k5W2KLxxUly = this.emI2KCjYwVh.Mode;
                                break;
                            }
                        }
                    }
                }
                if (!this.exC2K3GwZwn.Equals(this.Designer.SelectedObjects))
                {
                    this.Designer.SelectionChanged(this.ceg2KOAvRMI);
                    this.Designer.SelectedObjects.CopyTo(this.exC2K3GwZwn);
                }
                this.Kku2KtgP5hu.X = this.emI2KCjYwVh.X;
                this.Kku2KtgP5hu.Y = this.emI2KCjYwVh.Y;
                this.qbY2KRYSufs = new RectangleF(this.emI2KCjYwVh.X, this.emI2KCjYwVh.Y, 0f, 0f);
                this.oij2Kj6DIWQ.sLF2JSH3YEv();
                this.tPX2KUWSPBn.Hide();
                this.Refresh();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override unsafe void OnMouseMove(MouseEventArgs  )
        {
            base.OnMouseMove( );
            if (!this.WYQ2KiXKFTu() && ReferenceEquals(this.Designer.ActiveReport, this.Report))
            {
                this.emI2KCjYwVh.X = ((float)  .X) / S7O2KhZ3uqx;
                this.emI2KCjYwVh.Y = ((float)  .Y) / S7O2KhZ3uqx;
                this.emI2KCjYwVh.Button = (this.yWe2KNAPl8N == WorkspaceMode1.Insert) ? MouseButtons.Left :  .Button;
                if ((this.yWe2KNAPl8N == WorkspaceMode1.Insert) && (this.k5W2KLxxUly == WorkspaceMode2.Move))
                {
                    this.Cursor = Cursors.Default;
                }
                this.emI2KCjYwVh.Delta = new PointF(this.emI2KCjYwVh.X - this.Kku2KtgP5hu.X, this.emI2KCjYwVh.Y - this.Kku2KtgP5hu.Y);
                if (( .Button != MouseButtons.None) || (this.yWe2KNAPl8N != WorkspaceMode1.Select))
                {
                    if ((this.k5W2KLxxUly == WorkspaceMode2.Move) || (this.k5W2KLxxUly == WorkspaceMode2.Size))
                    {
                        bool flag = false;
                        if (this.yWe2KNAPl8N == WorkspaceMode1.DragDrop)
                        {
                            this.emI2KCjYwVh.DragTarget = null;
                            this.emI2KCjYwVh.Handled = false;
                            this.emI2KCjYwVh.DragMessage = "";
                            int num3 = this.Designer.Objects.Count - 1;
                            while (true)
                            {
                                if (num3 < 0)
                                {
                                    if (flag)
                                    {
                                        this.emI2KCjYwVh.X = -this.emI2KCjYwVh.X;
                                        this.emI2KCjYwVh.Y = -this.emI2KCjYwVh.Y;
                                    }
                                    this.emI2KCjYwVh.DragSource.SetFlags(Flags.CanDraw, !flag);
                                    break;
                                }
                                ComponentBase objA = this.Designer.Objects[num3] as ComponentBase;
                                if ((objA != null) && (!ReferenceEquals(objA, this.emI2KCjYwVh.DragSource) && !objA.HasRestriction(Restrictions.DontModify)))
                                {
                                    objA.HandleDragOver(this.emI2KCjYwVh);
                                }
                                if (this.emI2KCjYwVh.Handled)
                                {
                                    this.emI2KCjYwVh.DragTarget = objA;
                                    flag = true;
                                    this.emI2KCjYwVh.Handled = false;
                                    this.emI2KCjYwVh.X = -this.emI2KCjYwVh.X;
                                    this.emI2KCjYwVh.Y = -this.emI2KCjYwVh.Y;
                                }
                                num3--;
                            }
                        }
                        if (flag || this.zvj2qQ4pLRv())
                        {
                            if ((this.yWe2KNAPl8N == WorkspaceMode1.Insert) && (( .Button == MouseButtons.Left) && !this.kBA2KsbeWtr))
                            {
                                this.k5W2KLxxUly = WorkspaceMode2.Size;
                                foreach (Base base5 in this.Designer.SelectedObjects)
                                {
                                    if (base5 is ComponentBase)
                                    {
                                        (base5 as ComponentBase).Width = 0f;
                                        (base5 as ComponentBase).Height = 0f;
                                    }
                                }
                                this.emI2KCjYwVh.SizingPoint = SizingPoint.RightBottom;
                            }
                            if ((this.yWe2KNAPl8N == WorkspaceMode1.Select) && ((Control.ModifierKeys == Keys.Control) && !this.kBA2KsbeWtr))
                            {
                                this.iaJ2qdvq2nc();
                            }
                            this.kBA2KsbeWtr = true;
                            this.emI2KCjYwVh.Mode = this.k5W2KLxxUly;
                            this.emI2KCjYwVh.Handled = false;
                            if (this.emI2KCjYwVh.ActiveObject != null)
                            {
                                this.emI2KCjYwVh.ActiveObject.HandleMouseMove(this.emI2KCjYwVh);
                            }
                            if (!this.emI2KCjYwVh.Handled)
                            {
                                foreach (Base base6 in this.Designer.Objects)
                                {
                                    if ((base6 is ComponentBase) && !ReferenceEquals(base6, this.emI2KCjYwVh.ActiveObject))
                                    {
                                        (base6 as ComponentBase).HandleMouseMove(this.emI2KCjYwVh);
                                    }
                                }
                            }
                            PointF* tfPtr1 = &this.Kku2KtgP5hu;
                            tfPtr1.X += this.emI2KCjYwVh.Delta.X;
                            PointF* tfPtr2 = &this.Kku2KtgP5hu;
                            tfPtr2.Y += this.emI2KCjYwVh.Delta.Y;
                            if ((this.yWe2KNAPl8N == WorkspaceMode1.DragDrop) && !flag)
                            {
                                this.emI2KCjYwVh.DragSource.Left = ((int) Math.Round((double) (this.emI2KCjYwVh.DragSource.Left / TQe2KWCr49r.SnapSize))) * TQe2KWCr49r.SnapSize;
                                this.emI2KCjYwVh.DragSource.Top = ((int) Math.Round((double) (this.emI2KCjYwVh.DragSource.Top / TQe2KWCr49r.SnapSize))) * TQe2KWCr49r.SnapSize;
                            }
                            if ((this.yWe2KNAPl8N == WorkspaceMode1.DragDrop) && flag)
                            {
                                this.oij2Kj6DIWQ.Vv62J4Xqt9w();
                                if (string.IsNullOrEmpty(this.emI2KCjYwVh.DragMessage))
                                {
                                    this.ctu2qcvB77J();
                                }
                                else
                                {
                                    this.a3G2qrOo5KY(this.emI2KCjYwVh.DragMessage,  .X + 20,  .Y + 20);
                                }
                            }
                            else
                            {
                                this.oij2Kj6DIWQ.DeC2J7cSleL();
                                string str = "";
                                RectangleF ef = this.d3J2qaor8JB();
                                if (this.emI2KCjYwVh.ActiveObject is BandBase)
                                {
                                    ef = new RectangleF(0f, 0f, this.emI2KCjYwVh.ActiveObject.Width, this.emI2KCjYwVh.ActiveObject.Height);
                                }
                                if (this.k5W2KLxxUly == WorkspaceMode2.Move)
                                {
                                    str = Converter.ToString(ef.Left, typeof(UnitsConverter)) + "; " + Converter.ToString(ef.Top, typeof(UnitsConverter));
                                }
                                else if (this.k5W2KLxxUly == WorkspaceMode2.Size)
                                {
                                    str = Converter.ToString(ef.Width, typeof(UnitsConverter)) + "; " + Converter.ToString(ef.Height, typeof(UnitsConverter));
                                }
                                this.a3G2qrOo5KY(str,  .X + 20,  .Y + 20);
                            }
                            if (this.emI2KCjYwVh.ActiveObject is BandBase)
                            {
                                this.y3L2KgnHOGV();
                                return;
                            }
                            this.Refresh();
                        }
                        return;
                    }
                    if (this.k5W2KLxxUly == WorkspaceMode2.SelectionRect)
                    {
                        this.qbY2KRYSufs = new RectangleF(this.qbY2KRYSufs.Left, this.qbY2KRYSufs.Top, this.emI2KCjYwVh.X - this.qbY2KRYSufs.Left, this.emI2KCjYwVh.Y - this.qbY2KRYSufs.Top);
                        this.Refresh();
                        return;
                    }
                    if (this.k5W2KLxxUly == WorkspaceMode2.Custom)
                    {
                        if (!this.zvj2qQ4pLRv())
                        {
                            return;
                        }
                        this.kBA2KsbeWtr = true;
                        this.emI2KCjYwVh.Mode = this.k5W2KLxxUly;
                        if (this.emI2KCjYwVh.ActiveObject != null)
                        {
                            this.emI2KCjYwVh.ActiveObject.HandleMouseMove(this.emI2KCjYwVh);
                        }
                        PointF* tfPtr3 = &this.Kku2KtgP5hu;
                        tfPtr3.X += this.emI2KCjYwVh.Delta.X;
                        PointF* tfPtr4 = &this.Kku2KtgP5hu;
                        tfPtr4.Y += this.emI2KCjYwVh.Delta.Y;
                        this.Refresh();
                    }
                    return;
                }
                else
                {
                    this.Cursor = Cursors.Default;
                    this.k5W2KLxxUly = WorkspaceMode2.None;
                    this.emI2KCjYwVh.Cursor = this.Cursor;
                    this.emI2KCjYwVh.Mode = this.k5W2KLxxUly;
                    this.emI2KCjYwVh.ActiveObject = null;
                    this.emI2KCjYwVh.Handled = false;
                    for (int i = this.Designer.Objects.Count - 1; i >= 0; i--)
                    {
                        ComponentBase base2 = this.Designer.Objects[i] as ComponentBase;
                        if (base2 != null)
                        {
                            base2.HandleMouseMove(this.emI2KCjYwVh);
                            if (this.emI2KCjYwVh.Handled)
                            {
                                this.Cursor = this.emI2KCjYwVh.Cursor;
                                this.k5W2KLxxUly = this.emI2KCjYwVh.Mode;
                                this.emI2KCjYwVh.ActiveObject = base2;
                                break;
                            }
                        }
                    }
                }
                if (!this.emI2KCjYwVh.Handled)
                {
                    for (int i = this.Designer.Objects.Count - 1; i >= 0; i--)
                    {
                        ComponentBase base3 = this.Designer.Objects[i] as ComponentBase;
                        if (base3 != null)
                        {
                            base3.HandleMouseHover(this.emI2KCjYwVh);
                            if (this.emI2KCjYwVh.Handled)
                            {
                                this.Cursor = this.Designer.FormatPainter ? O9H2KGEd13Y : this.emI2KCjYwVh.Cursor;
                                this.emI2KCjYwVh.ActiveObject = base3;
                                if (base3.HasFlag(Flags.HasSmartTag) && !base3.HasRestriction(Restrictions.DontEdit))
                                {
                                    this.tPX2KUWSPBn.dY92KaP5pUx(base3);
                                }
                                break;
                            }
                        }
                    }
                }
                if ((this.emI2KCjYwVh.ActiveObject == null) || !this.emI2KCjYwVh.ActiveObject.HasFlag(Flags.HasSmartTag))
                {
                    this.tPX2KUWSPBn.Hide();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseUp(MouseEventArgs  )
        {
            base.OnMouseUp( );
            if (!this.WYQ2KiXKFTu())
            {
                this.ctu2qcvB77J();
                this.emI2KCjYwVh.X = ((float)  .X) / S7O2KhZ3uqx;
                this.emI2KCjYwVh.Y = ((float)  .Y) / S7O2KhZ3uqx;
                this.emI2KCjYwVh.Button =  .Button;
                this.emI2KCjYwVh.Mode = this.k5W2KLxxUly;
                this.emI2KCjYwVh.Handled = false;
                if ((this.k5W2KLxxUly != WorkspaceMode2.Move) && (this.k5W2KLxxUly != WorkspaceMode2.Size))
                {
                    if (this.k5W2KLxxUly != WorkspaceMode2.SelectionRect)
                    {
                        if ((this.k5W2KLxxUly == WorkspaceMode2.Custom) && (this.emI2KCjYwVh.ActiveObject != null))
                        {
                            this.emI2KCjYwVh.ActiveObject.HandleMouseUp(this.emI2KCjYwVh);
                        }
                    }
                    else
                    {
                        this.emI2KCjYwVh.SelectionRect = this.R4V2qKZFRIV();
                        if (this.emI2KCjYwVh.ActiveObject != null)
                        {
                            this.emI2KCjYwVh.ActiveObject.HandleMouseUp(this.emI2KCjYwVh);
                        }
                    }
                }
                else
                {
                    bool flag = false;
                    if ((this.yWe2KNAPl8N == WorkspaceMode1.DragDrop) && (this.emI2KCjYwVh.DragTarget != null))
                    {
                        flag = true;
                        this.emI2KCjYwVh.DragTarget.HandleDragDrop(this.emI2KCjYwVh);
                        this.Designer.Objects.Remove(this.emI2KCjYwVh.DragSource);
                        this.emI2KCjYwVh.DragSource.Dispose();
                        this.emI2KCjYwVh.DragSource = null;
                        this.Designer.SelectedObjects.Clear();
                        this.Designer.SelectedObjects.Add(this.emI2KCjYwVh.DragTarget);
                    }
                    int num = 0;
                    while (true)
                    {
                        if (num >= this.Designer.Objects.Count)
                        {
                            if (this.yWe2KNAPl8N == WorkspaceMode1.Insert)
                            {
                                for (int i = 0; i < this.Designer.SelectedObjects.Count; i++)
                                {
                                    ComponentBase base3 = this.Designer.SelectedObjects[i] as ComponentBase;
                                    if ((base3 != null) && ((base3.Width == 0f) && (base3.Height == 0f)))
                                    {
                                        this.Designer.Objects.Remove(base3);
                                        this.Designer.SelectedObjects.Remove(base3);
                                        base3.Dispose();
                                        i--;
                                    }
                                }
                            }
                            if ((this.yWe2KNAPl8N != WorkspaceMode1.Select) && !flag)
                            {
                                WorkspaceMode1 mode = this.yWe2KNAPl8N;
                                this.yWe2KNAPl8N = WorkspaceMode1.Select;
                                ObjectCollection list = new ObjectCollection();
                                this.Designer.SelectedObjects.CopyTo(list);
                                foreach (Base base4 in list)
                                {
                                    base4.OnAfterInsert(this.auw2K9cKseD);
                                }
                                this.yWe2KNAPl8N = mode;
                            }
                            string action = (this.yWe2KNAPl8N != WorkspaceMode1.Select) ? "Insert" : ((this.k5W2KLxxUly == WorkspaceMode2.Move) ? "Move" : "Size");
                            if (flag)
                            {
                                action = "Change";
                            }
                            if (this.kBA2KsbeWtr || (this.yWe2KNAPl8N != WorkspaceMode1.Select))
                            {
                                this.Designer.SetModified(this.ceg2KOAvRMI, action);
                            }
                            break;
                        }
                        ComponentBase base2 = this.Designer.Objects[num] as ComponentBase;
                        if (base2 != null)
                        {
                            base2.HandleMouseUp(this.emI2KCjYwVh);
                        }
                        num++;
                    }
                }
                bool flag2 = this.yWe2KNAPl8N != WorkspaceMode1.Select;
                if (!this.exC2K3GwZwn.Equals(this.Designer.SelectedObjects) || flag2)
                {
                    this.Designer.SelectionChanged(this.ceg2KOAvRMI);
                }
                this.zJG2KTYqpMF = false;
                this.yWe2KNAPl8N = WorkspaceMode1.Select;
                this.k5W2KLxxUly = WorkspaceMode2.None;
                this.oij2Kj6DIWQ.Vv62J4Xqt9w();
                this.y3L2KgnHOGV();
                if (flag2)
                {
                    this.Designer.xou2SJApITH(false);
                }
                if (( .Button == MouseButtons.Right) && (this.Designer.SelectedObjects.Count > 0))
                {
                    ContextMenuBar contextMenu = this.Designer.SelectedObjects[0].GetContextMenu();
                    if (contextMenu != null)
                    {
                        (contextMenu.get_Items().get_Item(0) as PopupItem).PopupMenu(base.PointToScreen( .Location));
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnMouseWheel(MouseEventArgs  )
        {
            base.OnMouseWheel( );
            if (!this.WYQ2KiXKFTu())
            {
                if ((Control.ModifierKeys & Keys.Control) == Keys.None)
                {
                    this.emI2KCjYwVh.WheelDelta =  .Delta;
                    this.emI2KCjYwVh.Handled = false;
                    using (IEnumerator enumerator = this.Designer.Objects.GetEnumerator())
                    {
                        while (true)
                        {
                            if (!enumerator.MoveNext())
                            {
                                break;
                            }
                            Base current = (Base) enumerator.Current;
                            if (current is ComponentBase)
                            {
                                (current as ComponentBase).HandleMouseWheel(this.emI2KCjYwVh);
                                if (this.emI2KCjYwVh.Handled)
                                {
                                    this.Refresh();
                                    return;
                                }
                            }
                        }
                    }
                    (base.Parent as PanelX).DoMouseWheel( );
                }
                else if ( .Delta > 0)
                {
                    this.alh2KYobJMq();
                }
                else if ( .Delta < 0)
                {
                    this.pbY2KApMUJf();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnPaint(PaintEventArgs  )
        {
            if (!this.WYQ2KiXKFTu())
            {
                Graphics g =  .Graphics;
                FRPaintEventArgs e = new FRPaintEventArgs(g, S7O2KhZ3uqx, S7O2KhZ3uqx, this.D9b2K4wfPIW());
                ObjectCollection allObjects = this.Designer.Objects;
                if (!ReferenceEquals(this.Designer.ActiveReport, this.Report))
                {
                    allObjects = this.Page.AllObjects;
                    allObjects.Add(this.Page);
                }
                foreach (Base base2 in allObjects)
                {
                    base2.DM5nZXCln(true);
                    if (base2 is BandBase)
                    {
                        (base2 as BandBase).Draw(e);
                    }
                }
                foreach (Base base3 in allObjects)
                {
                    if ((base3 is ComponentBase) && (!(base3 is BandBase) && base3.HasFlag(Flags.CanDraw)))
                    {
                        (base3 as ComponentBase).Draw(e);
                    }
                }
                if (!this.zJG2KTYqpMF && ReferenceEquals(this.Designer.ActiveReport, this.Report))
                {
                    foreach (Base base4 in this.Designer.SelectedObjects)
                    {
                        if ((base4 is ComponentBase) && base4.HasFlag(Flags.CanDraw))
                        {
                            (base4 as ComponentBase).DrawSelection(e);
                        }
                    }
                }
                if (this.Page.ExtraDesignWidth)
                {
                    float num = (((this.Page.PaperWidth - this.Page.LeftMargin) - this.Page.RightMargin) * Units.Millimeters) * S7O2KhZ3uqx;
                    Pen pen = this.D9b2K4wfPIW().GetPen(Color.Red, 1f, DashStyle.Dot);
                    for (float i = num; i < base.Width; i += num)
                    {
                        g.DrawLine(pen, i, 0f, i, (float) base.Height);
                    }
                }
                if (npk2KwJpjKg)
                {
                    this.oij2Kj6DIWQ.Tkt2Ji80kVa(g);
                }
                if (this.k5W2KLxxUly == WorkspaceMode2.SelectionRect)
                {
                    this.SvO2qq8mNsZ(g);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void pbY2KApMUJf()
        {
            float num = S7O2KhZ3uqx - 0.25f;
            if (num < 0.25f)
            {
                num = 0.25f;
            }
            this.Vy62Kpe60IT(num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PdR2qPWT5tA(GroupHeaderBand  , BandCollection  )
        {
            if (  != null)
            {
                this.tmd2qmQfskx( .Header,  );
                this.tmd2qmQfskx( ,  );
                this.PdR2qPWT5tA( .NestedGroup,  );
                this.zAS2q0AYure( .Data,  );
                this.tmd2qmQfskx( .GroupFooter,  );
                this.tmd2qmQfskx( .Footer,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private RectangleF R4V2qKZFRIV()
        {
            RectangleF ef = this.qbY2KRYSufs;
            if (this.qbY2KRYSufs.Left > this.qbY2KRYSufs.Right)
            {
                ef.X = this.qbY2KRYSufs.Right;
                ef.Width = -this.qbY2KRYSufs.Width;
            }
            if (this.qbY2KRYSufs.Top > this.qbY2KRYSufs.Bottom)
            {
                ef.Y = this.qbY2KRYSufs.Bottom;
                ef.Height = -this.qbY2KRYSufs.Height;
            }
            return ef;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void R6o2qzBRbD7()
        {
            if (H0l2KDC1dJV)
            {
                this.Page.Guides.Clear();
                foreach (Base base2 in this.Designer.Objects)
                {
                    if (base2 is BandBase)
                    {
                        (base2 as BandBase).Guides.Clear();
                    }
                }
                foreach (Base base3 in this.Designer.Objects)
                {
                    if ((base3 is ReportComponentBase) && !(base3 is BandBase))
                    {
                        ReportComponentBase base4 = base3 as ReportComponentBase;
                        if (!this.Page.Guides.Contains(base4.AbsLeft))
                        {
                            this.Page.Guides.Add(base4.AbsLeft);
                        }
                        if (!this.Page.Guides.Contains(base4.AbsRight))
                        {
                            this.Page.Guides.Add(base4.AbsRight);
                        }
                        BandBase band = base4.Band;
                        if (band != null)
                        {
                            if (!band.Guides.Contains(base4.Top))
                            {
                                band.Guides.Add(base4.Top);
                            }
                            if (!band.Guides.Contains(base4.Bottom))
                            {
                                band.Guides.Add(base4.Bottom);
                            }
                        }
                    }
                }
                this.ceg2KOAvRMI.uhrIlwWTHwG().t9kwqsrBc5().Refresh();
                this.ceg2KOAvRMI.uhrIlwWTHwG().wAbwa5yo0C().Refresh();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Refresh()
        {
            this.Fr62qf4iXjB();
            this.GyK2qJUkFjx();
            this.R6o2qzBRbD7();
            base.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SvO2qq8mNsZ(Graphics  )
        {
            RectangleF ef = this.R4V2qKZFRIV();
            Brush brush = this.D9b2K4wfPIW().GetBrush(Color.FromArgb(80, SystemColors.Highlight));
             .FillRectangle(brush, (float) (ef.Left * S7O2KhZ3uqx), (float) (ef.Top * S7O2KhZ3uqx), (float) (ef.Width * S7O2KhZ3uqx), (float) (ef.Height * S7O2KhZ3uqx));
            Pen pen = this.D9b2K4wfPIW().GetPen(SystemColors.Highlight, 1f, DashStyle.Dash);
             .DrawRectangle(pen, (float) (ef.Left * S7O2KhZ3uqx), (float) (ef.Top * S7O2KhZ3uqx), (float) (ef.Width * S7O2KhZ3uqx), (float) (ef.Height * S7O2KhZ3uqx));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tmd2qmQfskx(BandBase  , BandCollection  )
        {
            if (  != null)
            {
                if (( .Child != null) &&  .Child.FillUnusedSpace)
                {
                    this.tmd2qmQfskx( .Child,  );
                     .Add( );
                }
                else
                {
                     .Add( );
                    this.tmd2qmQfskx( .Child,  );
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Vy62Kpe60IT(float  )
        {
            S7O2KhZ3uqx =  ;
            this.Designer.UpdatePlugins(null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool WYQ2KiXKFTu() => 
            this.ceg2KOAvRMI.JEw2oejS3TK();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Y2S2qBN2DJ8(int  , int  , bool  )
        {
            foreach (Base base2 in this.Designer.SelectedObjects)
            {
                if ((base2 is ComponentBase) && !(base2 is PageBase))
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    base3.Left +=   ? ((float)  ) : (  * TQe2KWCr49r.SnapSize);
                    base3.Top +=   ? ((float)  ) : (  * TQe2KWCr49r.SnapSize);
                    base3.CheckParent(true);
                }
            }
            this.Refresh();
            this.qwT2KvJ3WYg.SetModified(this.ceg2KOAvRMI, "Move");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void y3L2KgnHOGV()
        {
            this.Refresh();
            this.ceg2KOAvRMI.uhrIlwWTHwG().wAbwa5yo0C().Refresh();
            this.ceg2KOAvRMI.uhrIlwWTHwG().Structure.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zAS2q0AYure(DataBand  , BandCollection  )
        {
            if (  != null)
            {
                this.tmd2qmQfskx( .Header,  );
                this.tmd2qmQfskx( ,  );
                foreach (BandBase base2 in  .Bands)
                {
                    this.Lay2qHkEju3(base2,  );
                }
                this.tmd2qmQfskx( .Footer,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool zvj2qQ4pLRv()
        {
            bool flag = SBA2KbOi1Tm;
            if (((Control.ModifierKeys & Keys.Alt) > Keys.None) || ((Control.ModifierKeys & Keys.Shift) > Keys.None))
            {
                flag = !flag;
            }
            bool flag2 = true;
            float x = this.emI2KCjYwVh.Delta.X;
            float y = this.emI2KCjYwVh.Delta.Y;
            if (!flag)
            {
                flag2 = (x != 0f) || !(y == 0f);
            }
            else
            {
                flag2 = ((x >= TQe2KWCr49r.SnapSize) || ((x <= -TQe2KWCr49r.SnapSize) || (y >= TQe2KWCr49r.SnapSize))) || (y <= -TQe2KWCr49r.SnapSize);
                if (flag2)
                {
                    x = ((int) (x / TQe2KWCr49r.SnapSize)) * TQe2KWCr49r.SnapSize;
                    y = ((int) (y / TQe2KWCr49r.SnapSize)) * TQe2KWCr49r.SnapSize;
                }
            }
            if (npk2KwJpjKg && !H0l2KDC1dJV)
            {
                this.oij2Kj6DIWQ.nyo2J1eaRd2(ref x, ref y);
            }
            this.emI2KCjYwVh.Delta.X = x;
            this.emI2KCjYwVh.Delta.Y = y;
            return flag2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zyl2KZTFmbG(string  , Column  )
        {
            bool flag = false;
            ComponentBase base2 = this.Designer.SelectedObjects[0] as ComponentBase;
            if (base2.Parent is DataBand)
            {
                DataBand parent = base2.Parent as DataBand;
                if ((parent.DataSource == null) && (  != null))
                {
                    parent.DataSource = waqwZJPTj7IgHv4T2gk.ctv2NQQHT7t(this.Report.Dictionary,  );
                    flag = true;
                }
                BandBase header = parent.Header;
                header ??= (parent.Page as ReportPage).PageHeader;
                header ??= (parent.Page as ReportPage).ColumnHeader;
                if (header != null)
                {
                    RectangleF bounds = base2.Bounds;
                    bounds.Inflate(-1f, -1f);
                    bounds.Y = 0f;
                    bool flag2 = true;
                    foreach (ReportComponentBase base4 in header.Objects)
                    {
                        RectangleF ef2 = base4.Bounds;
                        if (ef2.IntersectsWith(bounds))
                        {
                            flag2 = false;
                            break;
                        }
                    }
                    if (flag2)
                    {
                        TextObject obj2 = new TextObject {
                            Bounds = base2.Bounds,
                            Top = 0f,
                            Parent = header
                        };
                        obj2.CreateUniqueName();
                        if (  != null)
                        {
                              =  .Alias;
                        }
                        obj2.Text =  ;
                        this.Designer.Objects.Add(obj2);
                        this.Designer.Agl277TEhOC().xlHIipcQrTA(obj2);
                        flag = true;
                    }
                }
            }
            if (flag)
            {
                this.Designer.SetModified(null, "Change");
            }
        }

        public FastReport.Design.Designer Designer =>
            this.qwT2KvJ3WYg;

        public ReportPage Page =>
            this.ceg2KOAvRMI.Page as ReportPage;

        internal uPQ4GLaP2IhnpGCMkDD Guides =>
            this.oij2Kj6DIWQ;

        public FastReport.Report Report =>
            this.Page.Report;

        private class r9d0ocqp3Pr9wIolJyk : Button
        {
            private gUg4C6qLiXjp1Emnhq7 oPs2KmEgadw;
            private ComponentBase OYH2K0pn922;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public r9d0ocqp3Pr9wIolJyk(gUg4C6qLiXjp1Emnhq7  )
            {
                this.oPs2KmEgadw =  ;
                base.Size = new Size(10, 10);
                base.Visible = false;
                this.Cursor = Cursors.Hand;
                this.BackColor = Color.White;
                base.FlatStyle = FlatStyle.Flat;
                base.FlatAppearance.BorderSize = 0;
                base.Image = Res.GetImage(0x4d);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void dY92KaP5pUx(ComponentBase  )
            {
                Point point = new Point(((int) Math.Round((double) ( .AbsRight * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx))) - 14, ((int) Math.Round((double) ( .AbsTop * gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx))) - 5);
                if (point.Y < 0)
                {
                    point.Y = 0;
                }
                base.Location = point;
                base.Visible = true;
                this.OYH2K0pn922 =  ;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            protected override bool IsInputKey(Keys  ) => 
                ((  & Keys.Up) != Keys.None) || (((  & Keys.Down) != Keys.None) || (((  & Keys.Left) != Keys.None) || (((  & Keys.Right) != Keys.None) || ((  & Keys.Tab) != Keys.None))));

            [MethodImpl(MethodImplOptions.NoInlining)]
            protected override void OnClick(EventArgs  )
            {
                base.OnClick( );
                Point pt = base.PointToScreen(new Point(10, 0));
                SmartTagBase smartTag = this.OYH2K0pn922.GetSmartTag();
                if (smartTag != null)
                {
                    smartTag.Show(pt);
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            protected override void OnKeyDown(KeyEventArgs  )
            {
                this.oPs2KmEgadw.OnKeyDown( );
            }
        }
    }
}

