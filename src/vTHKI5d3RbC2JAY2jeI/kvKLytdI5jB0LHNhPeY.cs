namespace vTHKI5d3RbC2JAY2jeI
{
    using FastReport;
    using System;
    using System.Runtime.CompilerServices;

    internal class kvKLytdI5jB0LHNhPeY : DataColumnSmartTag
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public kvKLytdI5jB0LHNhPeY(ComponentBase  ) : base( )
        {
            base.DataColumn = (base.Obj as TextObject).sW3RMPHF2A((base.Obj as TextObject).Text);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ItemClicked()
        {
            (base.Obj as TextObject).Text = (base.DataColumn == "") ? "" : (base.Obj as TextObject).E5ARXkOoSF(base.DataColumn);
            base.ItemClicked();
        }
    }
}

