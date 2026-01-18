namespace FastReport.Barcode
{
    using a8waT7GBsrg5HxAIIvm;
    using FastReport.Utils;
    using jk9JCEWEYuQTqAPlfXM;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(evgMZEGehCvTW5gCbee))]
    public abstract class BarcodeBase
    {
        internal string q1Z8Sui38C = "";
        internal int dU2870Wjbj;
        internal bool VLk843uuAu;
        internal float tCf81ZMsRH;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Assign(BarcodeBase source)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void Buejwnoa50m(Graphics g, RectangleF displayRect)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeBase Clone()
        {
            BarcodeBase base2 = Activator.CreateInstance(base.GetType()) as BarcodeBase;
            base2.Assign(this);
            return base2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual string j93jwt3msZ8(string data) => 
            data;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual SizeF N5Pjwc06Otd() => 
            SizeF.Empty;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void rOZjwa6v2Am(string text, bool showText, int angle, float zoom)
        {
            this.q1Z8Sui38C = text;
            this.VLk843uuAu = showText;
            this.dU2870Wjbj = ((angle / 90) * 90) % 360;
            this.tCf81ZMsRH = zoom;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal virtual void Serialize(FRWriter writer, string prefix, BarcodeBase diff)
        {
            if (diff.GetType() != base.GetType())
            {
                writer.WriteStr("Barcode", this.Name);
            }
        }

        [Browsable(false)]
        public string Name =>
            fX3jFhWZvaZoFmgpUtb.d8lI6nLVWuD(base.GetType());
    }
}

