namespace FastReport.Matrix
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    public class MatrixCells : CollectionBase, IFRSerializable
    {
        private List<ArrayList>[] c14gnwC7rrg;
        private string gwrgnhX5cDU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal MatrixCells();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Add(MatrixCellDescriptor value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRange(MatrixCellDescriptor[] range);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(MatrixCellDescriptor value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal object EAfgn9L9F2Z(int  , int  , int  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void fBrgn3Oo9fU(int  , int  , object[]  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void hVGgnU0VKDp(int  , int  , object[]  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(MatrixCellDescriptor value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Insert(int index, MatrixCellDescriptor value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ArrayList mtbgnGxCDbr(int  , int  , int  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oHygnE3Xa6x(int  , int  , object  , List<ArrayList> FFJZtuyT4IjBR7j8xed);
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Q5agnj73XPW(int  , int  , object  , List<ArrayList> KYOF5NyyWX6tYGtL3xV);
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void qu2gnWjoo3D();
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Remove(MatrixCellDescriptor value);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer);
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void sl2gnCAoDHt(int  , int  , List<ArrayList> DXG13YyG4EnN7w4kHOC);
        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixCellDescriptor[] ToArray();

        public MatrixCellDescriptor this[int index] { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }

        internal string Name { [MethodImpl(MethodImplOptions.NoInlining)] get; [MethodImpl(MethodImplOptions.NoInlining)] set; }
    }
}

