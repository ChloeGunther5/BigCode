namespace FastReport.Matrix
{
    using System;
    using System.Collections;
    using System.Runtime.CompilerServices;
    using xsnpIQJ8rmKZhSCepyG;

    public class MatrixData
    {
        private MatrixHeader phxp3GAxu3 = new MatrixHeader();
        private MatrixHeader WkSpWpuUo6;
        private MatrixCells FELpe1hqdo;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal MatrixData()
        {
            this.phxp3GAxu3.Name = "MatrixColumns";
            this.WkSpWpuUo6 = new MatrixHeader();
            this.WkSpWpuUo6.Name = "MatrixRows";
            this.FELpe1hqdo = new MatrixCells();
            this.FELpe1hqdo.Name = "MatrixCells";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddValue(object[] columnValues, object[] rowValues, object[] cellValues)
        {
            this.AddValue(columnValues, rowValues, cellValues, 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddValue(object[] columnValues, object[] rowValues, object[] cellValues, int dataRowNo)
        {
            gpd0YrJgbu7ydaXbVro vro = this.Columns.Y5825qxS9Xc(columnValues, true, dataRowNo);
            gpd0YrJgbu7ydaXbVro vro2 = this.Rows.Y5825qxS9Xc(rowValues, true, dataRowNo);
            this.Cells.hVGgnU0VKDp(vro.zwfILECSkRn(), vro2.zwfILECSkRn(), cellValues);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Clear()
        {
            this.Columns.PYJ25mqLatC();
            this.Rows.PYJ25mqLatC();
            this.Cells.qu2gnWjoo3D();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ArrayList d0Yp9yxYkW(int  , int  , int  ) => 
            this.Cells.mtbgnGxCDbr( ,  ,  );

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void kiFpGLM7aq(int  , int  , object[]  )
        {
            this.Cells.fBrgn3Oo9fU( ,  ,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal object mkypUUHgVr(int  , int  , int  ) => 
            this.Cells.EAfgn9L9F2Z( ,  ,  );

        public MatrixHeader Columns =>
            this.phxp3GAxu3;

        public MatrixHeader Rows =>
            this.WkSpWpuUo6;

        public MatrixCells Cells =>
            this.FELpe1hqdo;
    }
}

