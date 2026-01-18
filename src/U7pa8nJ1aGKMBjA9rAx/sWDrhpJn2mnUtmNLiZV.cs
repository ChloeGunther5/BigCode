namespace U7pa8nJ1aGKMBjA9rAx
{
    using FastReport;
    using FastReport.Data;
    using FastReport.Matrix;
    using System;
    using System.Runtime.CompilerServices;

    internal class sWDrhpJn2mnUtmNLiZV : DataColumnSmartTag
    {
        private MatrixObject K9nIL1PHY2y;
        private MatrixDescriptor Gt9ILOFaj6Z;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public sWDrhpJn2mnUtmNLiZV(MatrixObject  , MatrixDescriptor  ) : base( .TemplateCell)
        {
            this.K9nIL1PHY2y =  ;
            this.Gt9ILOFaj6Z =  ;
            string expression =  .Expression;
            if (expression.StartsWith("[") && expression.EndsWith("]"))
            {
                expression = expression.Substring(1, expression.Length - 2);
            }
            base.DataColumn = expression;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override DataSourceBase FindRootDataSource() => 
            this.K9nIL1PHY2y.DataSource;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void ItemClicked()
        {
            this.Gt9ILOFaj6Z.Expression = (base.DataColumn == "") ? "" : ("[" + base.DataColumn + "]");
            this.K9nIL1PHY2y.BuildTemplate();
            base.ItemClicked();
        }
    }
}

