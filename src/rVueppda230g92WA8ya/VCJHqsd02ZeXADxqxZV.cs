namespace rVueppda230g92WA8ya
{
    using FastReport.Map;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    internal class VCJHqsd02ZeXADxqxZV : PropertyDescriptor
    {
        private ShapeSpatialData dVrUuIC1j8;
        private string k2lUrdNdHG;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public VCJHqsd02ZeXADxqxZV(ShapeSpatialData  , string  , Attribute[]  ) : base( ,  )
        {
            this.dVrUuIC1j8 =  ;
            this.k2lUrdNdHG =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool CanResetValue(object  ) => 
            false;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override object GetValue(object  ) => 
            this.dVrUuIC1j8.GetValue(this.k2lUrdNdHG);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void ResetValue(object  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SetValue(object  , object  )
        {
            this.dVrUuIC1j8.SetValue(this.k2lUrdNdHG, (string)  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool ShouldSerializeValue(object  ) => 
            false;

        public override string Category =>
            "Spatial";

        public override string DisplayName =>
            this.k2lUrdNdHG;

        public override string Description =>
            "";

        public override Type ComponentType =>
            this.dVrUuIC1j8.GetType();

        public override bool IsReadOnly =>
            false;

        public override Type PropertyType =>
            typeof(string);
    }
}

