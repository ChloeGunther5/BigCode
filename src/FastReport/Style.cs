namespace FastReport
{
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class Style : StyleBase
    {
        private string RTW2xuwdIky;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Style()
        {
            this.Name = "";
            base.ApplyBorder = true;
            base.ApplyFill = true;
            base.ApplyTextFill = true;
            base.ApplyFont = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(StyleBase source)
        {
            base.Assign(source);
            this.Name = (source as Style).Name;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Style Clone()
        {
            Style style = new Style();
            style.Assign(this);
            return style;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            writer.ItemName = "Style";
            writer.WriteStr("Name", this.Name);
            base.Serialize(writer);
        }

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RTW2xuwdIky;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RTW2xuwdIky = value;
        }
    }
}

