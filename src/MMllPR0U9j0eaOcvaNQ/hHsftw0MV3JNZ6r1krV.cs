namespace MMllPR0U9j0eaOcvaNQ
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    internal class hHsftw0MV3JNZ6r1krV : DataSourceSmartTag
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public hHsftw0MV3JNZ6r1krV(ComponentBase  ) : base( )
        {
            base.DataSource = (base.Obj as DataBand).DataSource;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ItemClicked()
        {
            (base.Obj as DataBand).DataSource = base.DataSource;
            base.ItemClicked();
        }
    }
}

