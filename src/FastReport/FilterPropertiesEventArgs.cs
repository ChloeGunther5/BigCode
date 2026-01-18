namespace FastReport
{
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    public class FilterPropertiesEventArgs
    {
        private PropertyDescriptor E0VRwT7wY2;
        private bool fmSRhiDVYQ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal FilterPropertiesEventArgs(PropertyDescriptor property)
        {
            this.E0VRwT7wY2 = property;
            this.fmSRhiDVYQ = false;
        }

        public PropertyDescriptor Property
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.E0VRwT7wY2;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.E0VRwT7wY2 = value;
        }

        public bool Skip
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.fmSRhiDVYQ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.fmSRhiDVYQ = value;
        }
    }
}

