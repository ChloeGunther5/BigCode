namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    public class StyleBase : IFRSerializable
    {
        private FastReport.Border KAK2Li7BElU;
        private FillBase Wvw2LSEghPZ;
        private FillBase gO32L76F8XF;
        private System.Drawing.Font ypD2L4FepiB;
        private bool jZe2L1f3P7H;
        private bool mfA2LO1HqJE;
        private bool oLo2LvgS4VY;
        private bool Iwf2LNd8Kfy;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public StyleBase()
        {
            this.Border = new FastReport.Border();
            this.Fill = new SolidFill();
            this.TextFill = new SolidFill(Color.Black);
            this.Font = Config.DesignerSettings.DefaultFont;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Assign(StyleBase source)
        {
            this.Border = source.Border.Clone();
            this.Fill = source.Fill.Clone();
            this.TextFill = source.TextFill.Clone();
            this.Font = source.Font;
            this.ApplyBorder = source.ApplyBorder;
            this.ApplyFill = source.ApplyFill;
            this.ApplyTextFill = source.ApplyTextFill;
            this.ApplyFont = source.ApplyFont;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader)
        {
            reader.ReadProperties(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Serialize(FRWriter writer)
        {
            StyleBase diffObject = writer.DiffObject as StyleBase;
            this.Border.Serialize(writer, "Border", diffObject.Border);
            this.Fill.Serialize(writer, "Fill", diffObject.Fill);
            this.TextFill.Serialize(writer, "TextFill", diffObject.TextFill);
            if (!this.Font.Equals(diffObject.Font))
            {
                writer.WriteValue("Font", this.Font);
            }
            if (this.ApplyBorder != diffObject.ApplyBorder)
            {
                writer.WriteBool("ApplyBorder", this.ApplyBorder);
            }
            if (this.ApplyFill != diffObject.ApplyFill)
            {
                writer.WriteBool("ApplyFill", this.ApplyFill);
            }
            if (this.ApplyTextFill != diffObject.ApplyTextFill)
            {
                writer.WriteBool("ApplyTextFill", this.ApplyTextFill);
            }
            if (this.ApplyFont != diffObject.ApplyFont)
            {
                writer.WriteBool("ApplyFont", this.ApplyFont);
            }
        }

        public FastReport.Border Border
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KAK2Li7BElU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KAK2Li7BElU = value;
        }

        public FillBase Fill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Wvw2LSEghPZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Wvw2LSEghPZ = value;
        }

        public FillBase TextFill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.gO32L76F8XF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.gO32L76F8XF = value;
        }

        public System.Drawing.Font Font
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ypD2L4FepiB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ypD2L4FepiB = value;
        }

        public bool ApplyBorder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.jZe2L1f3P7H;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.jZe2L1f3P7H = value;
        }

        public bool ApplyFill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mfA2LO1HqJE;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mfA2LO1HqJE = value;
        }

        public bool ApplyTextFill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.oLo2LvgS4VY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.oLo2LvgS4VY = value;
        }

        public bool ApplyFont
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Iwf2LNd8Kfy;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Iwf2LNd8Kfy = value;
        }
    }
}

