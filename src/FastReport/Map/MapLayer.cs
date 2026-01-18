namespace FastReport.Map
{
    using AufrBAx0UUA8wSXtw8Q;
    using FastReport;
    using FastReport.Data;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using GPBoJPFl8JvZvNTrpJm;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Design;
    using System.Globalization;
    using System.IO;
    using System.Runtime.CompilerServices;
    using yqbxW4ybt2jR0JQ8inO;

    public class MapLayer : Base, IParent, ICustomTypeDescriptor
    {
        private LayerType P4A2TxJsV8K;
        private FastReport.Map.SpatialSource x2H2TfQv4Zw;
        private string FJb2TQmfgLc = "";
        private bool JlP2TdybjI2 = true;
        private BoundingBox jbt2T6NKSAF;
        private ShapeCollection EDn2TBtZnOX;
        private ShapeStyle ngQ2TypU71j;
        private MapPalette w7f2Tub638w;
        private DataSourceBase hOG2TrEelRe;
        private string uxk2TcurO8q;
        private string KK82TJG2j38;
        private string som2TzXpVnW;
        private string jfk2sZVraV2;
        private string G5Q2s2gMvbq;
        private string M2X2sI8174F;
        private string EGf2sgfkSxx;
        private string vTJ2sVC1p9x;
        private MapLabelKind zA42soXj80X;
        private string cZy2spcEVt9;
        private TotalType meM2sYB6XxO;
        private FastReport.Map.ColorRanges x522sAaybv6;
        private FastReport.Map.SizeRanges WTS2slRxbXZ;
        private float zvr2skVUjFV;
        private float oh02s8DBhRu;
        private string vQh2s5ObLH1;
        private SortedList<string, double> wfQ2snGwEJN;
        private SortedList<string, int> xrB2sXYZmG3;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MapLayer()
        {
            this.EDn2TBtZnOX = new ShapeCollection(this);
            this.jbt2T6NKSAF = new BoundingBox();
            this.wfQ2snGwEJN = new SortedList<string, double>();
            this.xrB2sXYZmG3 = new SortedList<string, int>();
            this.meM2sYB6XxO = TotalType.Sum;
            this.uxk2TcurO8q = "";
            this.KK82TJG2j38 = "";
            this.som2TzXpVnW = "";
            this.jfk2sZVraV2 = "";
            this.G5Q2s2gMvbq = "";
            this.M2X2sI8174F = "";
            this.EGf2sgfkSxx = "";
            this.vTJ2sVC1p9x = "";
            this.cZy2spcEVt9 = "";
            this.ngQ2TypU71j = new ShapeStyle();
            this.x522sAaybv6 = new FastReport.Map.ColorRanges();
            this.WTS2slRxbXZ = new FastReport.Map.SizeRanges();
            this.zA42soXj80X = MapLabelKind.Name;
            this.zvr2skVUjFV = 2f;
            this.oh02s8DBhRu = 1f;
            this.vQh2s5ObLH1 = "";
            base.BaseName = "Layer";
            base.SetFlags(Flags.CanShowChildrenInReportTree, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddChild(Base child)
        {
            this.Shapes.Add(child as ShapeBase);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddValue(string spatialValue, double analyticalValue)
        {
            if (!this.wfQ2snGwEJN.ContainsKey(spatialValue))
            {
                if (this.Function == TotalType.Count)
                {
                    analyticalValue = 1.0;
                }
                this.wfQ2snGwEJN.Add(spatialValue, analyticalValue);
                this.xrB2sXYZmG3.Add(spatialValue, 1);
            }
            else
            {
                SortedList<string, int> list;
                string str;
                double num = this.wfQ2snGwEJN[spatialValue];
                switch (this.Function)
                {
                    case TotalType.Sum:
                    case TotalType.Avg:
                        num += analyticalValue;
                        break;

                    case TotalType.Min:
                        if (analyticalValue < num)
                        {
                            num = analyticalValue;
                        }
                        break;

                    case TotalType.Max:
                        if (analyticalValue > num)
                        {
                            num = analyticalValue;
                        }
                        break;

                    case TotalType.Count:
                        num++;
                        break;

                    default:
                        break;
                }
                this.wfQ2snGwEJN[spatialValue] = num;
                (list = this.xrB2sXYZmG3)[str = spatialValue] = list[str] + 1;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddValue(double latitude, double longitude, string name, double analyticalValue)
        {
            string key = latitude.ToString(CultureInfo.InvariantCulture.NumberFormat) + "," + longitude.ToString(CultureInfo.InvariantCulture.NumberFormat);
            if (!this.wfQ2snGwEJN.ContainsKey(key))
            {
                ShapePoint point = new ShapePoint {
                    X = longitude,
                    Y = latitude
                };
                point.SpatialData.SetValue("NAME", name);
                point.SpatialData.SetValue("LOCATION", key);
                this.Shapes.Add(point);
            }
            this.AddValue(key, analyticalValue);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            MapLayer layer = source as MapLayer;
            this.Shapefile = layer.Shapefile;
            this.Type = layer.Type;
            this.SpatialSource = layer.SpatialSource;
            this.DataSource = layer.DataSource;
            this.Filter = layer.Filter;
            this.SpatialColumn = layer.SpatialColumn;
            this.SpatialValue = layer.SpatialValue;
            this.Function = layer.Function;
            this.LatitudeValue = layer.LatitudeValue;
            this.LongitudeValue = layer.LongitudeValue;
            this.LabelValue = layer.LabelValue;
            this.AnalyticalValue = layer.AnalyticalValue;
            this.LabelColumn = layer.LabelColumn;
            this.LabelKind = layer.LabelKind;
            this.LabelFormat = layer.LabelFormat;
            this.Accuracy = layer.Accuracy;
            this.LabelsVisibleAtZoom = layer.LabelsVisibleAtZoom;
            this.Visible = layer.Visible;
            this.ZoomPolygon = layer.ZoomPolygon;
            this.Box.Assign(layer.Box);
            this.DefaultShapeStyle.Assign(layer.DefaultShapeStyle);
            this.Palette = layer.Palette;
            this.ColorRanges.Assign(layer.ColorRanges);
            this.SizeRanges.Assign(layer.SizeRanges);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool CanContain(Base child) => 
            child is ShapeBase;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void coZ2TD3AFe6()
        {
            foreach (ShapeBase base2 in this.Shapes)
            {
                base2.FinalizeComponent();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CreateUniqueNames()
        {
            if (base.Report != null)
            {
                FastNameCreator creator = new FastNameCreator(base.Report.Y1wgM6VIkH9());
                if (string.IsNullOrEmpty(this.Name))
                {
                    creator.CreateUniqueName(this);
                }
                foreach (ShapeBase base2 in this.Shapes)
                {
                    if (string.IsNullOrEmpty(base2.Name))
                    {
                        creator.CreateUniqueName(base2);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Draw(FRPaintEventArgs e)
        {
            if (this.Visible)
            {
                int num = 0;
                while (true)
                {
                    if (num >= this.Shapes.Count)
                    {
                        if ((this.LabelKind != MapLabelKind.None) && (this.Map.Zoom >= this.LabelsVisibleAtZoom))
                        {
                            foreach (ShapeBase base3 in this.Shapes)
                            {
                                if (this.Map.IsDesigning || base3.Visible)
                                {
                                    base3.DrawLabel(e);
                                }
                            }
                        }
                        break;
                    }
                    ShapeBase base2 = this.Shapes[num];
                    base2.mfY20zOQYTw(num);
                    base2.Iv3XF2xKH(base.IsPrinting);
                    if (this.Map.IsDesigning || base2.Visible)
                    {
                        base2.Draw(e);
                    }
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void eLg2TqKaSE4()
        {
            this.sjJ2TKLQioE();
            if (this.DataSource != null)
            {
                this.DataSource.Init(this.Filter);
                this.DataSource.First();
                while (this.DataSource.HasMoreRows)
                {
                    if (this.SpatialSource == FastReport.Map.SpatialSource.ShpFile)
                    {
                        if (!string.IsNullOrEmpty(this.SpatialValue) && !string.IsNullOrEmpty(this.AnalyticalValue))
                        {
                            object obj2 = base.Report.Calc(this.SpatialValue);
                            object obj3 = base.Report.Calc(this.AnalyticalValue);
                            if ((obj2 != null) && (!(obj2 is DBNull) && ((obj3 != null) && !(obj3 is DBNull))))
                            {
                                this.AddValue(obj2.ToString(), Convert.ToDouble(obj3));
                            }
                        }
                    }
                    else if (!string.IsNullOrEmpty(this.LatitudeValue) && (!string.IsNullOrEmpty(this.LongitudeValue) && (!string.IsNullOrEmpty(this.LabelValue) && !string.IsNullOrEmpty(this.AnalyticalValue))))
                    {
                        object obj4 = base.Report.Calc(this.LatitudeValue);
                        object obj5 = base.Report.Calc(this.LongitudeValue);
                        object obj6 = base.Report.Calc(this.LabelValue);
                        object obj7 = base.Report.Calc(this.AnalyticalValue);
                        if ((obj4 != null) && (!(obj4 is DBNull) && ((obj5 != null) && (!(obj5 is DBNull) && ((obj6 != null) && (!(obj6 is DBNull) && ((obj7 != null) && !(obj7 is DBNull))))))))
                        {
                            this.AddValue(Convert.ToDouble(obj4), Convert.ToDouble(obj5), obj6.ToString(), Convert.ToDouble(obj7));
                        }
                    }
                    this.DataSource.Next();
                }
            }
            this.Pmo2TasxIii();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public AttributeCollection GetAttributes() => 
            TypeDescriptor.GetAttributes(this, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void GetChildObjects(ObjectCollection list)
        {
            if (this.iIa2TP0u2Y5())
            {
                foreach (ShapeBase base2 in this.Shapes)
                {
                    list.Add(base2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int GetChildOrder(Base child) => 
            this.Shapes.IndexOf(child as ShapeBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetClassName() => 
            TypeDescriptor.GetClassName(this, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string GetComponentName() => 
            TypeDescriptor.GetComponentName(this, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TypeConverter GetConverter() => 
            TypeDescriptor.GetConverter(this, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EventDescriptor GetDefaultEvent() => 
            TypeDescriptor.GetDefaultEvent(this, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PropertyDescriptor GetDefaultProperty() => 
            TypeDescriptor.GetDefaultProperty(this, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object GetEditor(System.Type editorBaseType) => 
            TypeDescriptor.GetEditor(this, editorBaseType, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EventDescriptorCollection GetEvents() => 
            TypeDescriptor.GetEvents(this, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EventDescriptorCollection GetEvents(Attribute[] attributes) => 
            TypeDescriptor.GetEvents(this, attributes, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions()
        {
            List<string> list = new List<string>();
            if (!string.IsNullOrEmpty(this.Filter))
            {
                list.Add(this.Filter);
            }
            if (!string.IsNullOrEmpty(this.SpatialValue))
            {
                list.Add(this.SpatialValue);
            }
            if (!string.IsNullOrEmpty(this.LatitudeValue))
            {
                list.Add(this.LatitudeValue);
            }
            if (!string.IsNullOrEmpty(this.LongitudeValue))
            {
                list.Add(this.LongitudeValue);
            }
            if (!string.IsNullOrEmpty(this.LabelValue))
            {
                list.Add(this.LabelValue);
            }
            if (!string.IsNullOrEmpty(this.AnalyticalValue))
            {
                list.Add(this.AnalyticalValue);
            }
            if (!string.IsNullOrEmpty(this.ZoomPolygon))
            {
                list.Add(this.ZoomPolygon);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PropertyDescriptorCollection GetProperties() => 
            this.GetProperties(null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PropertyDescriptorCollection GetProperties(Attribute[] attr)
        {
            PropertyDescriptorCollection descriptors2 = new PropertyDescriptorCollection(null);
            foreach (PropertyDescriptor descriptor in TypeDescriptor.GetProperties(base.GetType(), attr))
            {
                bool flag = false;
                if (this.SpatialSource == FastReport.Map.SpatialSource.ShpFile)
                {
                    flag = ((descriptor.Name == "LatitudeValue") || ((descriptor.Name == "LongitudeValue") || (descriptor.Name == "LabelValue"))) || (descriptor.Name == "LabelsVisibleAtZoom");
                }
                else if (this.SpatialSource == FastReport.Map.SpatialSource.ApplicationData)
                {
                    flag = ((descriptor.Name == "SpatialColumn") || ((descriptor.Name == "SpatialValue") || (descriptor.Name == "LabelColumn"))) || (descriptor.Name == "Accuracy");
                }
                if (!flag)
                {
                    descriptors2.Add(descriptor);
                }
            }
            return descriptors2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object GetPropertyOwner(PropertyDescriptor pd) => 
            this;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ShapeBase HitTest(PointF point)
        {
            if (this.Visible)
            {
                using (IEnumerator enumerator = this.Shapes.GetEnumerator())
                {
                    while (true)
                    {
                        if (!enumerator.MoveNext())
                        {
                            break;
                        }
                        ShapeBase current = (ShapeBase) enumerator.Current;
                        if (current.HitTest(point))
                        {
                            return current;
                        }
                    }
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool iIa2TP0u2Y5() => 
            string.IsNullOrEmpty(this.Shapefile);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LoadShapefile(string fileName)
        {
            using (Nx6d5QxqphAq3XqyEjk ejk = new Nx6d5QxqphAq3XqyEjk())
            {
                ejk.ImportMap(this.Map, this, fileName);
                this.Simplify(0.03);
                this.CreateUniqueNames();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal List<string> n952TmOMMB9() => 
            (this.Shapes.Count <= 0) ? new List<string>() : this.Shapes[0].SpatialData.GetKeys();

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnAfterLoad()
        {
            if (!string.IsNullOrEmpty(this.Shapefile))
            {
                if (!Path.IsPathRooted(this.Shapefile) && ((base.Report != null) && !string.IsNullOrEmpty(base.Report.FileName)))
                {
                    this.Shapefile = Path.GetDirectoryName(base.Report.FileName) + @"\" + this.Shapefile;
                }
                this.LoadShapefile(this.Shapefile);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Pmo2TasxIii()
        {
            double num = 10000000000;
            double num2 = -10000000000;
            IList<string> keys = this.wfQ2snGwEJN.Keys;
            for (int i = 0; i < keys.Count; i++)
            {
                string str = keys[i];
                double num4 = this.wfQ2snGwEJN[str];
                if (this.Function == TotalType.Avg)
                {
                    num4 /= (double) this.xrB2sXYZmG3[str];
                    this.wfQ2snGwEJN[str] = num4;
                }
                if (num4 < num)
                {
                    num = num4;
                }
                if (num4 > num2)
                {
                    num2 = num4;
                }
            }
            if (keys.Count > 0)
            {
                this.ColorRanges.hvG9V2pwdA(num, num2);
                this.SizeRanges.PsaI6vaXO3B(num, num2);
            }
            foreach (ShapeBase base2 in this.Shapes)
            {
                string spatialValue = base2.SpatialValue;
                if (this.wfQ2snGwEJN.ContainsKey(spatialValue))
                {
                    base2.Value = this.wfQ2snGwEJN[spatialValue];
                }
            }
            if (!string.IsNullOrEmpty(this.ZoomPolygon))
            {
                object obj2 = base.Report.Calc(this.ZoomPolygon);
                if ((obj2 != null) && !(obj2 is DBNull))
                {
                    this.v1y2Tb9BsT7(obj2.ToString());
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Pon2TwdT2NC()
        {
            this.ColorRanges.LUA9ojpWW4();
            this.SizeRanges.x8NI6NiRiSF();
            foreach (ShapeBase base2 in this.Shapes)
            {
                base2.SaveState();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void QB42ThNHVxp()
        {
            this.ColorRanges.vjt9p4c15E();
            this.SizeRanges.kNZI6LAV0HU();
            foreach (ShapeBase base2 in this.Shapes)
            {
                base2.RestoreState();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void qIO2TFjFCop()
        {
            foreach (ShapeBase base2 in this.Shapes)
            {
                base2.InitializeComponent();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RemoveChild(Base child)
        {
            this.Shapes.Remove(child as ShapeBase);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            MapLayer diffObject = writer.DiffObject as MapLayer;
            base.Serialize(writer);
            if (this.Shapefile != diffObject.Shapefile)
            {
                string shapefile = this.Shapefile;
                if ((writer.SerializeTo == SerializeTo.Report) && ((base.Report != null) && !string.IsNullOrEmpty(base.Report.FileName)))
                {
                    shapefile = ebIR3hyjugDTFI8C12p.cj0gMMQpA3n(this.Shapefile, Path.GetDirectoryName(base.Report.FileName));
                }
                writer.WriteStr("Shapefile", shapefile);
            }
            if (this.Type != diffObject.Type)
            {
                writer.WriteValue("Type", this.Type);
            }
            if (this.SpatialSource != diffObject.SpatialSource)
            {
                writer.WriteValue("SpatialSource", this.SpatialSource);
            }
            if (this.DataSource != null)
            {
                writer.WriteRef("DataSource", this.DataSource);
            }
            if (this.Filter != diffObject.Filter)
            {
                writer.WriteStr("Filter", this.Filter);
            }
            if (this.SpatialColumn != diffObject.SpatialColumn)
            {
                writer.WriteStr("SpatialColumn", this.SpatialColumn);
            }
            if (this.SpatialValue != diffObject.SpatialValue)
            {
                writer.WriteStr("SpatialValue", this.SpatialValue);
            }
            if (this.Function != diffObject.Function)
            {
                writer.WriteValue("Function", this.Function);
            }
            if (this.LatitudeValue != diffObject.LatitudeValue)
            {
                writer.WriteStr("LatitudeValue", this.LatitudeValue);
            }
            if (this.LongitudeValue != diffObject.LongitudeValue)
            {
                writer.WriteStr("LongitudeValue", this.LongitudeValue);
            }
            if (this.LabelValue != diffObject.LabelValue)
            {
                writer.WriteStr("LabelValue", this.LabelValue);
            }
            if (this.AnalyticalValue != diffObject.AnalyticalValue)
            {
                writer.WriteStr("AnalyticalValue", this.AnalyticalValue);
            }
            if (this.LabelColumn != diffObject.LabelColumn)
            {
                writer.WriteStr("LabelColumn", this.LabelColumn);
            }
            if (this.LabelKind != diffObject.LabelKind)
            {
                writer.WriteValue("LabelKind", this.LabelKind);
            }
            if (this.LabelFormat != diffObject.LabelFormat)
            {
                writer.WriteStr("LabelFormat", this.LabelFormat);
            }
            if (this.Accuracy != diffObject.Accuracy)
            {
                writer.WriteFloat("Accuracy", this.Accuracy);
            }
            if (this.LabelsVisibleAtZoom != diffObject.LabelsVisibleAtZoom)
            {
                writer.WriteFloat("LabelsVisibleAtZoom", this.LabelsVisibleAtZoom);
            }
            if (this.Visible != diffObject.Visible)
            {
                writer.WriteBool("Visible", this.Visible);
            }
            if (this.ZoomPolygon != diffObject.ZoomPolygon)
            {
                writer.WriteStr("ZoomPolygon", this.ZoomPolygon);
            }
            if (this.BoxAsString != diffObject.BoxAsString)
            {
                writer.WriteStr("BoxAsString", this.BoxAsString);
            }
            this.DefaultShapeStyle.XrrI6KaYcWx(writer, "DefaultShapeStyle", diffObject.DefaultShapeStyle);
            if (this.Palette != diffObject.Palette)
            {
                writer.WriteValue("Palette", this.Palette);
            }
            this.ColorRanges.aJ69YFf8tP(writer, "ColorRanges");
            this.SizeRanges.cv9I6TaaChS(writer, "SizeRanges");
            if ((writer.SerializeTo == SerializeTo.Preview) && !this.iIa2TP0u2Y5())
            {
                foreach (ShapeBase base2 in this.Shapes)
                {
                    writer.Write(base2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SetChildOrder(Base child, int order)
        {
            int zOrder = child.ZOrder;
            if ((zOrder != -1) && ((order != -1) && (zOrder != order)))
            {
                if (order > this.Shapes.Count)
                {
                    order = this.Shapes.Count;
                }
                if (zOrder <= order)
                {
                    order--;
                }
                this.Shapes.Remove(child as ShapeBase);
                this.Shapes.Insert(order, child as ShapeBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Simplify(double accuracy)
        {
            if (accuracy > 0.0)
            {
                foreach (ShapeBase base2 in this.Shapes)
                {
                    base2.Simplify(accuracy);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void sjJ2TKLQioE()
        {
            this.wfQ2snGwEJN.Clear();
            this.xrB2sXYZmG3.Clear();
            if (this.SpatialSource == FastReport.Map.SpatialSource.ApplicationData)
            {
                this.Shapes.Clear();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLayout(float dx, float dy)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void v1y2Tb9BsT7(string  )
        {
            foreach (ShapeBase base2 in this.Shapes)
            {
                if (base2.SpatialValue ==  )
                {
                    ShapePolygon polygon = base2 as ShapePolygon;
                    using (Bitmap bitmap = new Bitmap(1, 1))
                    {
                        using (Graphics graphics = Graphics.FromImage(bitmap))
                        {
                            using (GraphicCache cache = new GraphicCache())
                            {
                                FRPaintEventArgs e = new FRPaintEventArgs(graphics, 1f, 1f, cache);
                                this.Map.OffsetX = 0f;
                                this.Map.OffsetY = 0f;
                                this.Map.Zoom = 1f;
                                this.Map.Draw(e);
                                polygon.BoUI0UROgKY(e).Dispose();
                                RectangleF largestBoundsRect = polygon.largestBoundsRect;
                                float num = (this.Map.AbsLeft + (this.Map.Width / 2f)) - (largestBoundsRect.Left + (largestBoundsRect.Width / 2f));
                                float num2 = (this.Map.AbsTop + (this.Map.Height / 2f)) - (largestBoundsRect.Top + (largestBoundsRect.Height / 2f));
                                float num7 = Math.Min((float) ((this.Map.Width - this.Map.Padding.Horizontal) / largestBoundsRect.Width), (float) ((this.Map.Height - this.Map.Padding.Vertical) / largestBoundsRect.Height)) * 0.95f;
                                this.Map.OffsetX = num;
                                this.Map.OffsetY = num2;
                                this.Map.Zoom = num7;
                            }
                        }
                    }
                    break;
                }
            }
        }

        [Browsable(false)]
        public LayerType Type
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.P4A2TxJsV8K;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.P4A2TxJsV8K = value;
        }

        [Category("Data"), DefaultValue(0)]
        public FastReport.Map.SpatialSource SpatialSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.x2H2TfQv4Zw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.x2H2TfQv4Zw = value;
                if (value == FastReport.Map.SpatialSource.ApplicationData)
                {
                    this.LabelColumn = "NAME";
                    this.SpatialColumn = "LOCATION";
                    this.Box.MinX = -180.0;
                    this.Box.MaxX = 180.0;
                    this.Box.MinY = -90.0;
                    this.Box.MaxY = 83.623031;
                }
            }
        }

        public string Shapefile
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.FJb2TQmfgLc;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.FJb2TQmfgLc = value;
        }

        [Category("Data")]
        public DataSourceBase DataSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hOG2TrEelRe;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hOG2TrEelRe = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string Filter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uxk2TcurO8q;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uxk2TcurO8q = value;
        }

        [Category("Data"), Editor(typeof(LJs0hMFbFUcVtJNh5p4), typeof(UITypeEditor))]
        public string SpatialColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KK82TJG2j38;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KK82TJG2j38 = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string SpatialValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.som2TzXpVnW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.som2TzXpVnW = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string LatitudeValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jfk2sZVraV2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jfk2sZVraV2 = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string LongitudeValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.G5Q2s2gMvbq;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.G5Q2s2gMvbq = value;
        }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string LabelValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.M2X2sI8174F;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.M2X2sI8174F = value;
        }

        [Category("Data"), Editor(typeof(ExpressionEditor), typeof(UITypeEditor))]
        public string AnalyticalValue
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EGf2sgfkSxx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EGf2sgfkSxx = value;
        }

        [Editor(typeof(LJs0hMFbFUcVtJNh5p4), typeof(UITypeEditor)), Category("Appearance")]
        public string LabelColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vTJ2sVC1p9x;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vTJ2sVC1p9x = value;
        }

        [Category("Appearance"), DefaultValue(1)]
        public MapLabelKind LabelKind
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zA42soXj80X;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zA42soXj80X = value;
        }

        [Category("Appearance")]
        public string LabelFormat
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cZy2spcEVt9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.cZy2spcEVt9 = value;
        }

        [DefaultValue((float) 2f), Category("Appearance")]
        public float Accuracy
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.zvr2skVUjFV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.zvr2skVUjFV = value;
        }

        [Category("Appearance"), DefaultValue((float) 1f)]
        public float LabelsVisibleAtZoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.oh02s8DBhRu;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.oh02s8DBhRu = value;
        }

        [DefaultValue(0), Category("Data")]
        public TotalType Function
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.meM2sYB6XxO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.meM2sYB6XxO = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool Visible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JlP2TdybjI2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JlP2TdybjI2 = value;
        }

        [Browsable(false)]
        public BoundingBox Box
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jbt2T6NKSAF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jbt2T6NKSAF = value;
        }

        [Browsable(false)]
        public ShapeCollection Shapes =>
            this.EDn2TBtZnOX;

        [Category("Appearance")]
        public ShapeStyle DefaultShapeStyle =>
            this.ngQ2TypU71j;

        [Category("Appearance"), DefaultValue(0)]
        public MapPalette Palette
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.w7f2Tub638w;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.w7f2Tub638w = value;
        }

        [Category("Appearance")]
        public FastReport.Map.ColorRanges ColorRanges =>
            this.x522sAaybv6;

        [Category("Appearance")]
        public FastReport.Map.SizeRanges SizeRanges =>
            this.WTS2slRxbXZ;

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string ZoomPolygon
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vQh2s5ObLH1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vQh2s5ObLH1 = value;
        }

        [Browsable(false)]
        public string BoxAsString
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Box.kDcg2NUKjgn();
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Box.kYTg2LZFhFg(value);
        }

        [Browsable(false)]
        public MapObject Map =>
            base.Parent as MapObject;
    }
}

