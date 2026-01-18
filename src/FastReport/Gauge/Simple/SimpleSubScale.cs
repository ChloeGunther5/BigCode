namespace FastReport.Gauge.Simple
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    [ToolboxItem(false)]
    public class SimpleSubScale : Component
    {
        private bool YAY2r1teHJQ = true;
        private bool JHO2rOrY3Gl = true;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Assign(SimpleSubScale src)
        {
            this.Enabled = src.Enabled;
            this.ShowCaption = src.ShowCaption;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Serialize(FRWriter writer, string prefix, SimpleSubScale diff)
        {
            if (this.Enabled != diff.Enabled)
            {
                writer.WriteBool(prefix + ".Enabled", this.Enabled);
            }
            if (this.ShowCaption != diff.ShowCaption)
            {
                writer.WriteBool(prefix + ".ShowCaption", this.ShowCaption);
            }
        }

        [Browsable(true)]
        public bool Enabled
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.YAY2r1teHJQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.YAY2r1teHJQ = value;
        }

        [Browsable(true)]
        public bool ShowCaption
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JHO2rOrY3Gl;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JHO2rOrY3Gl = value;
        }
    }
}

