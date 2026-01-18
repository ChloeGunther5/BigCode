namespace FastReport.Matrix
{
    using FastReport;
    using FastReport.Table;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    public class MatrixDescriptor : IFRSerializable
    {
        private string xHy2m8eu8bx;
        private TableColumn HZm2m5475LL;
        private TableRow clJ2mnNPv2Q;
        private TableCell lVJ2mX9YnAU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Assign(MatrixDescriptor source)
        {
            this.Expression = source.Expression;
            this.TemplateCell = source.TemplateCell;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader)
        {
            reader.ReadProperties(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Serialize(FRWriter writer)
        {
            MatrixDescriptor diffObject = writer.DiffObject as MatrixDescriptor;
            if (this.Expression != diffObject.Expression)
            {
                writer.WriteStr("Expression", this.Expression);
            }
        }

        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xHy2m8eu8bx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xHy2m8eu8bx = value;
        }

        public TableColumn TemplateColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HZm2m5475LL;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HZm2m5475LL = value;
        }

        public TableRow TemplateRow
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.clJ2mnNPv2Q;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.clJ2mnNPv2Q = value;
        }

        public TableCell TemplateCell
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.lVJ2mX9YnAU;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.lVJ2mX9YnAU = value;
        }
    }
}

