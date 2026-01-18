namespace FastReport.Map
{
    using AufrBAx0UUA8wSXtw8Q;
    using FastReport;
    using FastReport.Utils;
    using lThp04T078tWYKvSJrb;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using VYSSrIa1SoSUbFCsDC9;

    public class MapObject : ReportComponentBase, IHasEditor, IParent
    {
        private float d9oIBk90xJG;
        private float UwPIB8VYveD;
        private float thrIB5V0I56;
        private float iBUIBnbOt9c;
        private float R9ZIBXPJvl8;
        private float MTGIBMCGDKI;
        private LayerCollection sY0IBiBkdmJ;
        private FastReport.Map.ColorScale urqIBSfDTJh;
        private bool KrgIB7t9wZ5;
        private bool FZPIB42e8gU;
        private System.Windows.Forms.Padding WSAIB16hfKB;
        private bool KNUIBOE2xid;
        private Point HikIBvSPY3k;
        private bool CbKIBNoYOji;
        private bool YkRIBLmcNkA;
        private ShapeBase sJMIBTbwXh6;
        private int jITIBsfQpdJ;
        private PointF hdpIBt5d5BM;
        public static string ShapefileFolder;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MapObject()
        {
            this.sY0IBiBkdmJ = new LayerCollection(this);
            this.UwPIB8VYveD = 1f;
            this.thrIB5V0I56 = 1f;
            this.iBUIBnbOt9c = 50f;
            this.WSAIB16hfKB = new System.Windows.Forms.Padding();
            this.urqIBSfDTJh = new FastReport.Map.ColorScale();
            this.urqIBSfDTJh.Dock = ScaleDock.BottomLeft;
            this.KNUIBOE2xid = true;
            this.Fill = new SolidFill(Color.Gainsboro);
            base.SetFlags(Flags.InterceptsPreviewMouseEvents, true);
            base.FlagProvidesHyperlinkValue = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base child)
        {
            if (child is MapLayer)
            {
                this.sY0IBiBkdmJ.Add(child as MapLayer);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AlTI66ZyBfw(FRPaintEventArgs  )
        {
            SmoothingMode smoothingMode =  .Graphics.SmoothingMode;
             .Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            if (this.Layers.Count == 0)
            {
                if (base.IsDesigning)
                {
                    string s = Res.Get("ComponentsMisc,Map,Hint");
                     .Graphics.DrawString(s, FNF0rwJJ4ldsuMELpeu.Xn2ISWyvYbI(), Brushes.Black, new RectangleF(this.AbsLeft *  .ScaleX, this.AbsTop *  .ScaleY, this.Width *  .ScaleX, this.Height *  .ScaleY),  .Cache.GetStringFormat(StringAlignment.Center, StringAlignment.Center, StringTrimming.None, StringFormatFlags.NoClip, 0f, 0f));
                }
            }
            else
            {
                MapLayer layer = this.Layers[0];
                double num = layer.Box.MaxX - layer.Box.MinX;
                double num2 = this.MercatorProjection ? (XfakwaTqm70Ks1FO1Bg.wdTg4MxYCBI(layer.Box.MaxY) - XfakwaTqm70Ks1FO1Bg.wdTg4MxYCBI(layer.Box.MinY)) : (layer.Box.MaxY - layer.Box.MinY);
                float num3 = (this.Width - this.Padding.Horizontal) / ((float) num);
                float num4 = (this.Height - this.Padding.Vertical) / ((float) num2);
                this.d9oIBk90xJG = (num3 < num4) ? num3 : num4;
                if (base.IsDesigning)
                {
                    this.SaveState();
                    this.D1sI6BXHMlX();
                }
                try
                {
                    this.TSnI6QoTa3g( );
                     .Graphics.SmoothingMode = smoothingMode;
                    this.JE0I6dhTeut( );
                }
                finally
                {
                    if (base.IsDesigning)
                    {
                        this.RestoreState();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            MapObject obj2 = source as MapObject;
            this.MinZoom = obj2.MinZoom;
            this.MaxZoom = obj2.MaxZoom;
            this.Zoom = obj2.Zoom;
            this.OffsetX = obj2.OffsetX;
            this.OffsetY = obj2.OffsetY;
            this.Padding = obj2.Padding;
            this.MercatorProjection = obj2.MercatorProjection;
            this.ColorScale.Assign(obj2.ColorScale);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float c7HIB2PIxKp() => 
            -(((this.Height * this.Zoom) - this.Height) / 2f) + (this.MTGIBMCGDKI * this.Zoom);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CanContain(Base child) => 
            child is MapLayer;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CreateUniqueNames()
        {
            if (base.Report != null)
            {
                FastNameCreator creator = new FastNameCreator(base.Report.Y1wgM6VIkH9());
                foreach (MapLayer layer in this.sY0IBiBkdmJ)
                {
                    if (string.IsNullOrEmpty(layer.Name))
                    {
                        creator.CreateUniqueName(layer);
                    }
                    layer.CreateUniqueNames();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void D1sI6BXHMlX()
        {
            if (!this.ywcIBA3isoj())
            {
                foreach (MapLayer layer in this.Layers)
                {
                    layer.sjJ2TKLQioE();
                    if (string.IsNullOrEmpty(layer.SpatialColumn))
                    {
                        layer.AddValue("1", 0.0);
                        layer.AddValue("2", 1000.0);
                    }
                    else
                    {
                        double analyticalValue = 0.0;
                        foreach (ShapeBase base2 in layer.Shapes)
                        {
                            layer.AddValue(base2.SpatialValue, analyticalValue);
                            analyticalValue += 50.0;
                        }
                    }
                    layer.Pmo2TasxIii();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            this.AlTI66ZyBfw(e);
            base.DrawMarkers(e);
            this.Border.Draw(e, new RectangleF(this.AbsLeft, this.AbsTop, this.Width, this.Height));
            if (base.IsDesigning && this.IsSelected)
            {
                e.Graphics.DrawImage(Res.GetImage(0x4b), (int) ((this.AbsLeft * e.ScaleX) + 8f), (int) ((this.AbsTop * e.ScaleY) - 8f));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ShapeBase dZPIBgBpJr6() => 
            this.sJMIBTbwXh6;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Base E89I6rhTjEj(PointF  )
        {
            for (int i = this.Layers.Count - 1; i >= 0; i--)
            {
                ShapeBase base2 = this.Layers[i].HitTest( );
                if (base2 != null)
                {
                    return base2;
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void FinalizeComponent()
        {
            base.FinalizeComponent();
            foreach (MapLayer layer in this.Layers)
            {
                layer.coZ2TD3AFe6();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FS9I6uCSVkb()
        {
            this.Zoom /= 1.2f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GetChildObjects(ObjectCollection list)
        {
            foreach (MapLayer layer in this.sY0IBiBkdmJ)
            {
                list.Add(layer);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child) => 
            !(child is MapLayer) ? 0 : this.sY0IBiBkdmJ.IndexOf(child as MapLayer);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void GetData()
        {
            base.GetData();
            foreach (MapLayer layer in this.Layers)
            {
                layer.eLg2TqKaSE4();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override SizeF GetPreferredSize() => 
            !(base.Page as ReportPage).IsImperialUnitsUsed ? new SizeF(Units.Millimeters * 80f, Units.Millimeters * 80f) : new SizeF(Units.Inches * 4f, Units.Inches * 4f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseDown(FRMouseEventArgs e)
        {
            bool flag = ((Environment.TickCount - this.jITIBsfQpdJ) < SystemInformation.DoubleClickTime) && new PointF(e.X, e.Y).Equals(this.hdpIBt5d5BM);
            this.jITIBsfQpdJ = Environment.TickCount;
            this.hdpIBt5d5BM = new PointF(e.X, e.Y);
            if (e.Mode == WorkspaceMode2.None)
            {
                this.HandleMouseHover(e);
                if (e.Handled)
                {
                    base.HandleMouseDown(e);
                    e.Handled = true;
                    e.Mode = WorkspaceMode2.Move;
                }
                else if (this.PointInObject(new PointF(e.X, e.Y)))
                {
                    e.Handled = true;
                    Base base2 = this.E89I6rhTjEj(new PointF(e.X, e.Y));
                    if ((base2 == null) || (flag || (e.Button == MouseButtons.Right)))
                    {
                        base2 = this;
                    }
                    SelectedObjectCollection selectedObjects = base.Report.Designer.SelectedObjects;
                    if (e.ModifierKeys != Keys.Shift)
                    {
                        if (selectedObjects.IndexOf(base2) == -1)
                        {
                            selectedObjects.Clear();
                            selectedObjects.Add(base2);
                        }
                    }
                    else if (selectedObjects.IndexOf(base2) == -1)
                    {
                        selectedObjects.Add(base2);
                    }
                    else if (selectedObjects.Count > 1)
                    {
                        selectedObjects.Remove(base2);
                    }
                    e.Mode = WorkspaceMode2.Custom;
                    e.ActiveObject = this;
                    this.KrgIB7t9wZ5 = true;
                    this.FZPIB42e8gU = false;
                    e.Delta = new PointF(0f, 0f);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseHover(FRMouseEventArgs e)
        {
            if (this.IsSelected && new RectangleF(this.AbsLeft + 8f, this.AbsTop - 8f, 16f, 16f).Contains(new PointF(e.X, e.Y)))
            {
                e.Handled = true;
                e.Cursor = Cursors.SizeAll;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseMove(FRMouseEventArgs e)
        {
            base.HandleMouseMove(e);
            if (!e.Handled && (e.Button == MouseButtons.None))
            {
                this.HandleMouseHover(e);
                if (e.Handled)
                {
                    e.Handled = false;
                    return;
                }
                if (this.PointInObject(new PointF(e.X, e.Y)))
                {
                    e.Handled = true;
                }
                else if (this.CbKIBNoYOji)
                {
                    base.Report.Designer.SetModified(this, "Change", this.Name);
                    this.CbKIBNoYOji = false;
                }
            }
            if (this.KrgIB7t9wZ5 && !this.ywcIBA3isoj())
            {
                this.OffsetX += e.Delta.X / this.Zoom;
                this.OffsetY += e.Delta.Y / this.Zoom;
                this.FZPIB42e8gU = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseUp(FRMouseEventArgs e)
        {
            base.HandleMouseUp(e);
            if (this.KrgIB7t9wZ5 && this.FZPIB42e8gU)
            {
                this.CbKIBNoYOji = true;
            }
            this.KrgIB7t9wZ5 = false;
            this.FZPIB42e8gU = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseWheel(FRMouseEventArgs e)
        {
            if (this.IsSelected && !this.ywcIBA3isoj())
            {
                if (e.WheelDelta < 0)
                {
                    this.FS9I6uCSVkb();
                }
                else
                {
                    this.xy5I6yJ7XcE();
                }
                this.CbKIBNoYOji = true;
                e.Handled = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void InitializeComponent()
        {
            base.InitializeComponent();
            foreach (MapLayer layer in this.Layers)
            {
                layer.qIO2TFjFCop();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool InvokeEditor()
        {
            using (JM8riNanDHpUZKrKBFF rkbff = new JM8riNanDHpUZKrKBFF())
            {
                rkbff.tCqIVEnAleL(this);
                return (rkbff.ShowDialog() == DialogResult.OK);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float iwBI6zDOGhQ() => 
            -(((this.Width * this.Zoom) - this.Width) / 2f) + (this.R9ZIBXPJvl8 * this.Zoom);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JE0I6dhTeut(FRPaintEventArgs  )
        {
            this.ColorScale.Data = null;
            foreach (MapLayer layer in this.Layers)
            {
                if (layer.ColorRanges.ShowInColorScale)
                {
                    this.ColorScale.Data = layer.ColorRanges;
                    break;
                }
            }
            if (this.ColorScale.Visible)
            {
                this.ColorScale.Draw( , this);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal float L8sI6cHXWHj() => 
            this.d9oIBk90xJG * this.Zoom;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Load(string filename)
        {
            if (Path.GetExtension(filename).ToLower() == ".shp")
            {
                using (Nx6d5QxqphAq3XqyEjk ejk = new Nx6d5QxqphAq3XqyEjk())
                {
                    ejk.ImportMap(this, null, filename);
                    if (this.Layers.Count > 0)
                    {
                        this.Layers[this.Layers.Count - 1].Simplify(0.03);
                    }
                    this.CreateUniqueNames();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int flags)
        {
            base.OnBeforeInsert(flags);
            this.Fill = new SolidFill(Color.Gainsboro);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            this.HikIBvSPY3k = e.Location;
            this.KrgIB7t9wZ5 = true;
            this.FZPIB42e8gU = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            this.YkRIBLmcNkA = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            this.yoTIBVZ59um(null);
            if (this.YkRIBLmcNkA)
            {
                base.Page.Modify();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (!this.ywcIBA3isoj())
            {
                if (!this.KrgIB7t9wZ5)
                {
                    if ((base.Hyperlink.Kind == HyperlinkKind.DetailPage) || (base.Hyperlink.Kind == HyperlinkKind.DetailReport))
                    {
                        using (IEnumerator enumerator = this.Layers.GetEnumerator())
                        {
                            while (true)
                            {
                                if (!enumerator.MoveNext())
                                {
                                    break;
                                }
                                ShapeBase base2 = ((MapLayer) enumerator.Current).HitTest(new PointF(e.X + this.AbsLeft, e.Y + this.AbsTop));
                                if ((base2 != null) && !base2.C8X2P2Igcy0())
                                {
                                    this.yoTIBVZ59um(base2);
                                    base.Hyperlink.Value = this.dZPIBgBpJr6().SpatialValue;
                                    base.Cursor = Cursors.Hand;
                                    return;
                                }
                            }
                        }
                        this.yoTIBVZ59um(null);
                        base.Hyperlink.Value = "";
                        base.Cursor = Cursors.Default;
                    }
                }
                else
                {
                    int num = e.X - this.HikIBvSPY3k.X;
                    int num2 = e.Y - this.HikIBvSPY3k.Y;
                    if ((Math.Abs(num) > 3) || (Math.Abs(num2) > 3))
                    {
                        this.OffsetX += ((float) num) / this.Zoom;
                        this.OffsetY += ((float) num2) / this.Zoom;
                        this.FZPIB42e8gU = true;
                        this.HikIBvSPY3k = e.Location;
                        this.YkRIBLmcNkA = true;
                        base.Page.Refresh();
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (this.FZPIB42e8gU)
            {
                base.Hyperlink.Value = "";
            }
            this.KrgIB7t9wZ5 = false;
            this.FZPIB42e8gU = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if (e.Delta < 0)
            {
                this.FS9I6uCSVkb();
            }
            else
            {
                this.xy5I6yJ7XcE();
            }
            this.YkRIBLmcNkA = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base child)
        {
            if (child is MapLayer)
            {
                this.sY0IBiBkdmJ.Remove(child as MapLayer);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            base.RestoreState();
            foreach (MapLayer layer in this.Layers)
            {
                layer.QB42ThNHVxp();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            base.SaveState();
            foreach (MapLayer layer in this.Layers)
            {
                layer.Pon2TwdT2NC();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            MapObject diffObject = writer.DiffObject as MapObject;
            base.Serialize(writer);
            if (this.MinZoom != diffObject.MinZoom)
            {
                writer.WriteFloat("MinZoom", this.MinZoom);
            }
            if (this.MaxZoom != diffObject.MaxZoom)
            {
                writer.WriteFloat("MaxZoom", this.MaxZoom);
            }
            if (this.Zoom != diffObject.Zoom)
            {
                writer.WriteFloat("Zoom", this.Zoom);
            }
            if (this.OffsetX != diffObject.OffsetX)
            {
                writer.WriteFloat("OffsetX", this.OffsetX);
            }
            if (this.OffsetY != diffObject.OffsetY)
            {
                writer.WriteFloat("OffsetY", this.OffsetY);
            }
            if (this.Padding != diffObject.Padding)
            {
                writer.WriteValue("Padding", this.Padding);
            }
            if (this.MercatorProjection != diffObject.MercatorProjection)
            {
                writer.WriteBool("MercatorProjection", this.MercatorProjection);
            }
            this.ColorScale.Serialize(writer, "ColorScale", diffObject.ColorScale);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order)
        {
            int zOrder = child.ZOrder;
            if ((zOrder != -1) && ((order != -1) && ((order != zOrder) && (child is MapLayer))))
            {
                if (order > this.sY0IBiBkdmJ.Count)
                {
                    order = this.sY0IBiBkdmJ.Count;
                }
                if (order >= zOrder)
                {
                    order--;
                }
                this.sY0IBiBkdmJ.Remove(child as MapLayer);
                this.sY0IBiBkdmJ.Insert(order, child as MapLayer);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TSnI6QoTa3g(FRPaintEventArgs  )
        {
            Graphics graphics =  .Graphics;
            RectangleF rect = new RectangleF((this.AbsLeft + this.Padding.Left) *  .ScaleX, (this.AbsTop + this.Padding.Top) *  .ScaleY, (this.Width - this.Padding.Horizontal) *  .ScaleX, (this.Height - this.Padding.Vertical) *  .ScaleY);
            GraphicsState gstate = graphics.Save();
            try
            {
                graphics.SetClip(rect);
                foreach (MapLayer layer in this.sY0IBiBkdmJ)
                {
                    layer.Iv3XF2xKH(base.IsPrinting);
                    layer.Draw( );
                }
            }
            finally
            {
                graphics.Restore(gstate);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLayout(float dx, float dy)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool vEDIBpnEcgt()
        {
            if (base.Report == null)
            {
                return false;
            }
            SelectedObjectCollection selectedObjects = base.Report.Designer.SelectedObjects;
            return ((selectedObjects.Count > 0) && ((!(selectedObjects[0] is MapLayer) || !ReferenceEquals((selectedObjects[0] as MapLayer).Map, this)) ? ((selectedObjects[0] is ShapeBase) && ReferenceEquals((selectedObjects[0] as ShapeBase).Map, this)) : true));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xy5I6yJ7XcE()
        {
            this.Zoom *= 1.2f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void yoTIBVZ59um(ShapeBase value)
        {
            if (!ReferenceEquals(this.sJMIBTbwXh6, value))
            {
                base.Page.Refresh();
            }
            this.sJMIBTbwXh6 = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool ywcIBA3isoj() => 
            this.Layers.Count == 0;

        [DefaultValue((float) 1f), Category("Appearance")]
        public float Zoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.UwPIB8VYveD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value < this.MinZoom)
                {
                    value = this.MinZoom;
                }
                if (value > this.MaxZoom)
                {
                    value = this.MaxZoom;
                }
                this.UwPIB8VYveD = value;
            }
        }

        [DefaultValue((float) 1f), Category("Appearance")]
        public float MinZoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.thrIB5V0I56;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.thrIB5V0I56 = value;
        }

        [Category("Appearance"), DefaultValue((float) 50f)]
        public float MaxZoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.iBUIBnbOt9c;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.iBUIBnbOt9c = value;
        }

        [Category("Layout"), DefaultValue((float) 0f)]
        public float OffsetX
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.R9ZIBXPJvl8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.R9ZIBXPJvl8 = value;
        }

        [DefaultValue((float) 0f), Category("Layout")]
        public float OffsetY
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MTGIBMCGDKI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MTGIBMCGDKI = value;
        }

        [Category("Appearance"), DefaultValue(true)]
        public bool MercatorProjection
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KNUIBOE2xid;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KNUIBOE2xid = value;
        }

        [Category("Appearance")]
        public FastReport.Map.ColorScale ColorScale =>
            this.urqIBSfDTJh;

        [Browsable(false)]
        public LayerCollection Layers
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.sY0IBiBkdmJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.sY0IBiBkdmJ = value;
        }

        [Category("Layout")]
        public System.Windows.Forms.Padding Padding
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.WSAIB16hfKB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.WSAIB16hfKB = value;
        }

        [Browsable(false)]
        public bool CanGrow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.CanGrow;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.CanGrow = value;
        }

        [Browsable(false)]
        public bool CanShrink
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.CanShrink;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.CanShrink = value;
        }

        [Browsable(false)]
        public string Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Style;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Style = value;
        }

        [Browsable(false)]
        public string EvenStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.EvenStyle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.EvenStyle = value;
        }

        [Browsable(false)]
        public StylePriority EvenStylePriority
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.EvenStylePriority;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.EvenStylePriority = value;
        }

        [Browsable(false)]
        public string HoverStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.HoverStyle;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.HoverStyle = value;
        }

        public override bool IsSelected =>
            (base.Report != null) ? ((base.Report.Designer.SelectedObjects.IndexOf(this) != -1) || this.vEDIBpnEcgt()) : false;
    }
}

