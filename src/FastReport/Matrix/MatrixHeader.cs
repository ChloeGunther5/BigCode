namespace FastReport.Matrix
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using xsnpIQJ8rmKZhSCepyG;

    public class MatrixHeader : CollectionBase, IFRSerializable
    {
        private gpd0YrJgbu7ydaXbVro sOM25fPljQm = new gpd0YrJgbu7ydaXbVro(null);
        private int LV125Qo7RV3;
        private string wjN25dwcF9k;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal MatrixHeader()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Add(MatrixHeaderDescriptor value) => 
            base.List.Add(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddRange(MatrixHeaderDescriptor[] range)
        {
            foreach (MatrixHeaderDescriptor descriptor in range)
            {
                this.Add(descriptor);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool Contains(MatrixHeaderDescriptor value) => 
            base.List.Contains(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Deserialize(FRReader reader)
        {
            base.Clear();
            while (reader.NextItem())
            {
                MatrixHeaderDescriptor descriptor = new MatrixHeaderDescriptor();
                reader.Read(descriptor);
                this.Add(descriptor);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int IndexOf(MatrixHeaderDescriptor value) => 
            base.List.IndexOf(value);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Insert(int index, MatrixHeaderDescriptor value)
        {
            base.List.Insert(index, value);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void PYJ25mqLatC()
        {
            this.veE250tGoP5().aMRILNmgB0D();
            this.LV125Qo7RV3 = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Remove(MatrixHeaderDescriptor value)
        {
            int index = this.IndexOf(value);
            if (index != -1)
            {
                base.List.RemoveAt(index);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Serialize(FRWriter writer)
        {
            writer.ItemName = this.Name;
            foreach (MatrixHeaderDescriptor descriptor in this)
            {
                writer.Write(descriptor);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MatrixHeaderDescriptor[] ToArray()
        {
            MatrixHeaderDescriptor[] descriptorArray = new MatrixHeaderDescriptor[base.Count];
            for (int i = 0; i < base.Count; i++)
            {
                descriptorArray[i] = this[i];
            }
            return descriptorArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal gpd0YrJgbu7ydaXbVro veE250tGoP5() => 
            this.sOM25fPljQm;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vhb25Kfr1og(gpd0YrJgbu7ydaXbVro  , int  , bool  )
        {
            if (  < base.Count)
            {
                foreach (gpd0YrJgbu7ydaXbVro vro in  .vcfILtmNqTO())
                {
                    this.vhb25Kfr1og(vro,   + 1,  );
                }
                if (this[ ].Totals && (  || (!this[ ].SuppressTotals || ( .vcfILtmNqTO().Count > 1))))
                {
                    gpd0YrJgbu7ydaXbVro item = new gpd0YrJgbu7ydaXbVro( );
                    item.m8RILe0Qid5(true);
                    item.Value =  .Value;
                    item.H9yILFrsajB( .CZFILhpBT1c());
                    item.TemplateColumn = this[ ].TemplateTotalColumn;
                    item.TemplateRow = this[ ].TemplateTotalRow;
                    item.TemplateCell = this[ ].TemplateTotalCell;
                    item.UIhILUyVxdt(this.LV125Qo7RV3);
                    this.LV125Qo7RV3++;
                    if (this[ ].TotalsFirst && ! )
                    {
                         .vcfILtmNqTO().Insert(0, item);
                    }
                    else
                    {
                         .vcfILtmNqTO().Add(item);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal gpd0YrJgbu7ydaXbVro Y5825qxS9Xc(object[]  , bool  , int  )
        {
            gpd0YrJgbu7ydaXbVro vro = this.veE250tGoP5();
            for (int i = 0; i <  .Length; i++)
            {
                int num2 = vro.oy1ILvd2LYO( [i], this[i].Sort);
                if (num2 >= 0)
                {
                    vro = vro.vcfILtmNqTO()[num2];
                }
                else
                {
                    if (! )
                    {
                        return null;
                    }
                    gpd0YrJgbu7ydaXbVro item = new gpd0YrJgbu7ydaXbVro(vro) {
                        Value =  [i],
                        TemplateColumn = this[i].TemplateColumn,
                        TemplateRow = this[i].TemplateRow,
                        TemplateCell = this[i].TemplateCell
                    };
                    item.H9yILFrsajB( );
                    item.PageBreak = this[i].PageBreak;
                    if (i == ( .Length - 1))
                    {
                        item.UIhILUyVxdt(this.LV125Qo7RV3);
                        this.LV125Qo7RV3++;
                    }
                    vro.vcfILtmNqTO().Insert(~num2, item);
                    vro = item;
                }
            }
            return vro;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void YVq25axxMX2(bool  )
        {
            this.vhb25Kfr1og(this.veE250tGoP5(), 0,  );
        }

        public MatrixHeaderDescriptor this[int index]
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.List[index] as MatrixHeaderDescriptor;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.List[index] = value;
        }

        internal string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wjN25dwcF9k;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.wjN25dwcF9k = value;
        }
    }
}

