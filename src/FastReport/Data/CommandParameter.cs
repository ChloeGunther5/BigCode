namespace FastReport.Data
{
    using FastReport;
    using FastReport.TypeEditors;
    using FastReport.Utils;
    using oQktTEAvJcQ7EYRBGMR;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.Runtime.CompilerServices;
    using z4RQavAuQvBMT2l9qkK;

    public class CommandParameter : Base
    {
        private int oa5gV6akYfE;
        private int D7ngVBLvMqq;
        private string i1ugVy0hwou;
        private string cBcgVuhRRkD;
        private object DuwgVruPu09;
        private object XjQgVcyB9N3;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CommandParameter();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void FBigVQJohRD(object value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void FR0gVPuoHYh();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string[] GetExpressions();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal object SjpgVf4qJtO();
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Type TmwgVH9JoAW();

        [Editor(typeof(aJYdDmA7qHbS7G9qljq), typeof(UITypeEditor)), TypeConverter(typeof(apShotAQBEZZX8RfPRy)), Category("Data")]
        public int DataType { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Category("Data"), DefaultValue(0)]
        public int Size { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Editor(typeof(ExpressionEditor), typeof(UITypeEditor)), Category("Data")]
        public string Expression { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        public string DefaultValue { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false)]
        public object Value { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        [Browsable(false)]
        public FastReport.Restrictions Restrictions { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        private enum N9Bym5ya1n7SXykn1RE
        {
        }
    }
}

