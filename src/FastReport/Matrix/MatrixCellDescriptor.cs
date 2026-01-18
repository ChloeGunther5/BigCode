namespace FastReport.Matrix
{
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class MatrixCellDescriptor : MatrixDescriptor
    {
        private MatrixAggregateFunction Ilt2mMVPHyg;
        private MatrixPercent p4Z2miVH3hN;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixCellDescriptor() : this("", MatrixAggregateFunction.Sum)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixCellDescriptor(string expression) : this(expression, MatrixAggregateFunction.Sum)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixCellDescriptor(string expression, MatrixAggregateFunction function) : this(expression, function, MatrixPercent.None)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixCellDescriptor(string expression, MatrixAggregateFunction function, MatrixPercent percent)
        {
            base.Expression = expression;
            this.Ilt2mMVPHyg = function;
            this.p4Z2miVH3hN = percent;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(MatrixDescriptor source)
        {
            base.Assign(source);
            MatrixCellDescriptor descriptor = source as MatrixCellDescriptor;
            if (descriptor != null)
            {
                this.Function = descriptor.Function;
                this.Percent = descriptor.Percent;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            MatrixCellDescriptor diffObject = writer.DiffObject as MatrixCellDescriptor;
            base.Serialize(writer);
            writer.ItemName = "Cell";
            if (this.Function != diffObject.Function)
            {
                writer.WriteValue("Function", this.Function);
            }
            if (this.Percent != diffObject.Percent)
            {
                writer.WriteValue("Percent", this.Percent);
            }
        }

        public MatrixAggregateFunction Function
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Ilt2mMVPHyg;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Ilt2mMVPHyg = value;
        }

        public MatrixPercent Percent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.p4Z2miVH3hN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.p4Z2miVH3hN = value;
        }
    }
}

