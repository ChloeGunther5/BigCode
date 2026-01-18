namespace FastReport.Map
{
    using FastReport;
    using FastReport.Utils;
    using rVueppda230g92WA8ya;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class ShapeBase : Base, ICustomTypeDescriptor
    {
        private bool jl12PV27s9E = true;
        private bool Rin2Pol8F5P;
        private ShapeStyle Xd42Pp4O3Np;
        private float p8x2PYVa59g;
        private float Xxh2PAXDHk2;
        private float Rs02PlDqZyw;
        private float r5K2PkVOwBd;
        private float Sur2P8fFr2v = 1f;
        private ShapeSpatialData ajs2P5Ycytl = new ShapeSpatialData();
        private double G7d2PnSiGFu = double.NaN;
        private double StA2PXdsCtW;
        private int fap2PMFoWqJ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base source)
        {
            base.Assign(source);
            ShapeBase base2 = source as ShapeBase;
            this.Visible = base2.Visible;
            this.SpatialData.Assign(base2.SpatialData);
            this.Value = base2.Value;
            this.CenterOffsetX = base2.CenterOffsetX;
            this.CenterOffsetY = base2.CenterOffsetY;
            this.ShapeOffsetX = base2.ShapeOffsetX;
            this.ShapeOffsetY = base2.ShapeOffsetY;
            this.ShapeScale = base2.ShapeScale;
            this.UseCustomStyle = base2.UseCustomStyle;
            if (this.UseCustomStyle)
            {
                this.CustomStyle.Assign(base2.CustomStyle);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool C8X2P2Igcy0() => 
            double.IsNaN(this.Value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Draw(FRPaintEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void DrawLabel(FRPaintEventArgs e)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void FinalizeComponent()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public AttributeCollection GetAttributes() => 
            TypeDescriptor.GetAttributes(this, true);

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
        public object GetEditor(Type editorBaseType) => 
            TypeDescriptor.GetEditor(this, editorBaseType, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EventDescriptorCollection GetEvents() => 
            TypeDescriptor.GetEvents(this, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EventDescriptorCollection GetEvents(Attribute[] attributes) => 
            TypeDescriptor.GetEvents(this, attributes, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PropertyDescriptorCollection GetProperties() => 
            this.GetProperties(null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PropertyDescriptorCollection GetProperties(Attribute[] attr)
        {
            PropertyDescriptorCollection descriptors2 = new PropertyDescriptorCollection(null);
            foreach (PropertyDescriptor descriptor in TypeDescriptor.GetProperties(base.GetType(), attr))
            {
                descriptors2.Add(descriptor);
            }
            foreach (string str in this.SpatialData.GetKeys())
            {
                descriptors2.Add(new VCJHqsd02ZeXADxqxZV(this.SpatialData, str, attr));
            }
            return descriptors2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public object GetPropertyOwner(PropertyDescriptor pd) => 
            this;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool HitTest(PointF point) => 
            false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void InitializeComponent()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void mfY20zOQYTw(int value)
        {
            this.fap2PMFoWqJ = value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int MM320JRfJL8() => 
            this.fap2PMFoWqJ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void RestoreState()
        {
            this.Value = this.StA2PXdsCtW;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SaveState()
        {
            this.StA2PXdsCtW = this.Value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ShapeBase diffObject = writer.DiffObject as ShapeBase;
            base.Serialize(writer);
            if (this.Visible != diffObject.Visible)
            {
                writer.WriteBool("Visible", this.Visible);
            }
            if (!this.SpatialData.IsEqual(diffObject.SpatialData))
            {
                writer.WriteValue("SpatialData", this.SpatialData);
            }
            if (this.Value != diffObject.Value)
            {
                writer.WriteDouble("Value", this.Value);
            }
            if (this.CenterOffsetX != diffObject.CenterOffsetX)
            {
                writer.WriteFloat("CenterOffsetX", this.CenterOffsetX);
            }
            if (this.CenterOffsetY != diffObject.CenterOffsetY)
            {
                writer.WriteFloat("CenterOffsetY", this.CenterOffsetY);
            }
            if (this.ShapeOffsetX != diffObject.ShapeOffsetX)
            {
                writer.WriteFloat("ShapeOffsetX", this.ShapeOffsetX);
            }
            if (this.ShapeOffsetY != diffObject.ShapeOffsetY)
            {
                writer.WriteFloat("ShapeOffsetY", this.ShapeOffsetY);
            }
            if (this.ShapeScale != diffObject.ShapeScale)
            {
                writer.WriteFloat("ShapeScale", this.ShapeScale);
            }
            if (this.UseCustomStyle != diffObject.UseCustomStyle)
            {
                writer.WriteBool("UseCustomStyle", this.UseCustomStyle);
            }
            if (this.UseCustomStyle)
            {
                this.CustomStyle.XrrI6KaYcWx(writer, "CustomStyle", (diffObject.CustomStyle != null) ? diffObject.CustomStyle : new ShapeStyle());
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Simplify(double accuracy)
        {
        }

        [DefaultValue(true), Category("Behavior")]
        public bool Visible
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jl12PV27s9E;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jl12PV27s9E = value;
        }

        [Category("Appearance"), DefaultValue(false)]
        public bool UseCustomStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Rin2Pol8F5P;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.Rin2Pol8F5P = value;
                if (value)
                {
                    this.Xd42Pp4O3Np = new ShapeStyle();
                }
                else
                {
                    this.Xd42Pp4O3Np = null;
                }
            }
        }

        [Category("Appearance")]
        public ShapeStyle CustomStyle =>
            this.Xd42Pp4O3Np;

        [Category("Appearance"), DefaultValue((float) 0f)]
        public float CenterOffsetX
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.p8x2PYVa59g;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.p8x2PYVa59g = value;
        }

        [DefaultValue((float) 0f), Category("Appearance")]
        public float CenterOffsetY
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Xxh2PAXDHk2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Xxh2PAXDHk2 = value;
        }

        [Category("Appearance"), DefaultValue((float) 0f)]
        public float ShapeOffsetX
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Rs02PlDqZyw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Rs02PlDqZyw = value;
        }

        [Category("Appearance"), DefaultValue((float) 0f)]
        public float ShapeOffsetY
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.r5K2PkVOwBd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.r5K2PkVOwBd = value;
        }

        [Category("Appearance"), DefaultValue((float) 1f)]
        public float ShapeScale
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Sur2P8fFr2v;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Sur2P8fFr2v = value;
        }

        [Browsable(false)]
        public ShapeSpatialData SpatialData
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ajs2P5Ycytl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ajs2P5Ycytl = value;
        }

        [Category("Data"), DefaultValue(double.NaN)]
        public double Value
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.G7d2PnSiGFu;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.G7d2PnSiGFu = value;
        }

        [Browsable(false)]
        public MapObject Map =>
            this.Layer.Map;

        [Browsable(false)]
        public MapLayer Layer =>
            base.Parent as MapLayer;

        internal string SpatialValue =>
            this.SpatialData.GetValue(this.Layer.SpatialColumn);
    }
}

