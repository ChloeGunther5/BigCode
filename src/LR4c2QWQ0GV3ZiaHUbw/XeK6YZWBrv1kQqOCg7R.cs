namespace LR4c2QWQ0GV3ZiaHUbw
{
    using FastReport.Table;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class XeK6YZWBrv1kQqOCg7R
    {
        private TableBase FawIQiIej1a;
        private List<TableColumn> BSnIQST0pNs;
        private List<TableRow> qG2IQ7hxUEe;
        private TableCell[,] QcQIQ4oruId;
        private Size t9kIQ1iJ47q;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XeK6YZWBrv1kQqOCg7R(TableBase  )
        {
            this.FawIQiIej1a =  ;
            this.BSnIQST0pNs = new List<TableColumn>();
            this.qG2IQ7hxUEe = new List<TableRow>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void cEhIQ2xJ1JV()
        {
            this.qG2IQ7hxUEe.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Co0IQYR8RR7(Rectangle  )
        {
            this.XYwIQZ7Q8mb();
            this.fLFIQIu2Ldr( , true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void eINIQVllNio(int  )
        {
            int num = 0;
            while (num < this.BSnIQST0pNs.Count)
            {
                this.FawIQiIej1a.Columns.Insert(  + num, this.BSnIQST0pNs[num]);
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.FawIQiIej1a.RowCount)
                    {
                        num++;
                        break;
                    }
                    this.FawIQiIej1a[  + num, num2] = this.QcQIQ4oruId[num, num2];
                    num2++;
                }
            }
            this.XYwIQZ7Q8mb();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fLFIQIu2Ldr(Rectangle  , bool  )
        {
            this.QcQIQ4oruId = new TableCell[ .Width,  .Height];
            this.t9kIQ1iJ47q =  .Size;
            int num = 0;
            while (num <  .Width)
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >=  .Height)
                    {
                        num++;
                        break;
                    }
                    this.QcQIQ4oruId[num, num2] = this.FawIQiIej1a[num +  .X, num2 +  .Y];
                    if ( )
                    {
                        this.FawIQiIej1a[num +  .X, num2 +  .Y] = new TableCell();
                    }
                    num2++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool kgQIQXPENKW() => 
            !this.vtuIQkkdPAr() && (this.QcQIQ4oruId != null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool LqVIQ5Zy8Hu() => 
            this.qG2IQ7hxUEe.Count > 0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rRTIQopUKgd(TableRow[]  )
        {
            this.cEhIQ2xJ1JV();
            foreach (TableRow row in  )
            {
                this.FawIQiIej1a.Rows.Remove(row);
                this.qG2IQ7hxUEe.Add(row);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SR7IQgkotyR(TableColumn[]  )
        {
            this.XYwIQZ7Q8mb();
            this.QcQIQ4oruId = new TableCell[ .Length, this.FawIQiIej1a.RowCount];
            int index = 0;
            while (index <  .Length)
            {
                this.BSnIQST0pNs.Add( [index]);
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.FawIQiIej1a.RowCount)
                    {
                        index++;
                        break;
                    }
                    this.QcQIQ4oruId[index, num2] = this.FawIQiIej1a[ [index].Index, num2];
                    num2++;
                }
            }
            foreach (TableColumn column in  )
            {
                this.FawIQiIej1a.Columns.Remove(column);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool vtuIQkkdPAr() => 
            this.BSnIQST0pNs.Count > 0;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void wpMIQpUQHei(int  )
        {
            for (int i = 0; i < this.qG2IQ7hxUEe.Count; i++)
            {
                this.FawIQiIej1a.Rows.Insert(  + i, this.qG2IQ7hxUEe[i]);
            }
            this.cEhIQ2xJ1JV();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void XQPIQlijudl(Point  )
        {
            int num = 0;
            while (num < this.t9kIQ1iJ47q.Width)
            {
                int num2 = 0;
                while (true)
                {
                    if (num2 >= this.t9kIQ1iJ47q.Height)
                    {
                        num++;
                        break;
                    }
                    this.FawIQiIej1a[num +  .X, num2 +  .Y] = this.QcQIQ4oruId[num, num2].Clone();
                    num2++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XYwIQZ7Q8mb()
        {
            this.BSnIQST0pNs.Clear();
            this.QcQIQ4oruId = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Y7QIQARy1ut(Rectangle  )
        {
            this.fLFIQIu2Ldr( , false);
        }
    }
}

