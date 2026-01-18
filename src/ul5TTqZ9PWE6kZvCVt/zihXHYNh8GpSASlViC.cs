namespace ul5TTqZ9PWE6kZvCVt
{
    using FastReport;
    using FastReport.Table;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class zihXHYNh8GpSASlViC : IDisposable
    {
        private string uEtoPIp5b8 = "";
        private object ItUoH4nxmn;
        private string qs3oxUfu58 = "";
        private int rTgofeh5yv = 1;
        private int IhGoQhYgTk = 1;
        private ReportComponentCollection mjGodPQQs2;
        private TableCell Uo8o6NpOID;
        private TableCell Nv8oBKg0Uk;
        private TableBase EPXoyHu3pG;
        private Point wSMou98SrP;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void a5aotrt94B(ReportComponentCollection  )
        {
            this.mjGodPQQs2 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TableCell CaeoKROVKS() => 
            this.Nv8oBKg0Uk;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CH8o4KB7TX(TableCell  , bool  )
        {
            this.Text =  .Text;
            this.Value =  .Value;
            this.LU4oGBheFb( .Hyperlink.Value);
            this.mjGodPQQs2 = null;
            if (( .Objects != null) &&  )
            {
                this.mjGodPQQs2 = new ReportComponentCollection();
                foreach (ReportComponentBase base2 in  .Objects)
                {
                    if (base2.Visible)
                    {
                        ReportComponentBase base3 = Activator.CreateInstance(base2.GetType()) as ReportComponentBase;
                        base3.AssignAll(base2);
                        this.mjGodPQQs2.Add(base3);
                    }
                }
            }
            this.vZyo1rp9cU( );
            this.Nv8oBKg0Uk =  ;
            if (this.mjGodPQQs2 != null)
            {
                this.MjsoNZcdYS(this.Width, this.Height, this.Width -  .UhW2ompPemy().Width, this.Height -  .UhW2ompPemy().Height);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportComponentCollection crvosZN6wB() => 
            this.mjGodPQQs2;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            if ((this.Uo8o6NpOID == null) && (this.Nv8oBKg0Uk != null))
            {
                this.Nv8oBKg0Uk.Dispose();
            }
            this.Nv8oBKg0Uk = null;
            this.Uo8o6NpOID = null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float imtovxrfIx(float  )
        {
            TableCell cell = this.Cell;
            cell.SetReport(this.Table.Report);
            cell.Width =  ;
            float num = cell.CalcHeight();
            if (this.mjGodPQQs2 != null)
            {
                ReportComponentCollection components = this.mjGodPQQs2.E5wI2T3I9n();
                float[] numArray = new float[components.Count];
                int index = 0;
                while (true)
                {
                    if (index >= components.Count)
                    {
                        float[] numArray2 = new float[components.Count];
                        int num5 = 0;
                        while (true)
                        {
                            if (num5 >= components.Count)
                            {
                                float bottom = 0f;
                                int num11 = 0;
                                while (true)
                                {
                                    if (num11 >= components.Count)
                                    {
                                        if (num < bottom)
                                        {
                                            num = bottom;
                                        }
                                        foreach (ReportComponentBase base6 in this.mjGodPQQs2)
                                        {
                                            if (base6.GrowToBottom)
                                            {
                                                base6.Height = num - base6.Top;
                                            }
                                        }
                                        break;
                                    }
                                    ReportComponentBase base5 = components[num11];
                                    base5.Height = numArray[num11];
                                    base5.Top += numArray2[num11];
                                    if (base5.Bottom > bottom)
                                    {
                                        bottom = base5.Bottom;
                                    }
                                    num11++;
                                }
                                break;
                            }
                            ReportComponentBase base3 = components[num5];
                            float num6 = numArray[num5] - base3.Height;
                            if (num6 != 0f)
                            {
                                for (int i = num5 + 1; i < components.Count; i++)
                                {
                                    ReportComponentBase base4 = components[i];
                                    if ((base4.ShiftMode != ShiftMode.Never) && ((base4.Top >= (base3.Bottom - 0.0001)) && ((base4.ShiftMode != ShiftMode.WhenOverlapped) || ((base4.Left <= (base3.Right - 0.0001)) && (base3.Left <= (base4.Right - 0.0001))))))
                                    {
                                        float num8 = numArray2[num5];
                                        float num9 = numArray2[i];
                                        numArray2[i] = (num6 <= 0f) ? Math.Min(num6 + num8, num9) : Math.Max(num6 + num8, num9);
                                    }
                                }
                            }
                            num5++;
                        }
                        break;
                    }
                    ReportComponentBase base2 = components[index];
                    float height = base2.Height;
                    if (base2.CanGrow || base2.CanShrink)
                    {
                        float num4 = base2.CalcHeight();
                        if ((base2.CanGrow && (num4 > height)) || (base2.CanShrink && (num4 < height)))
                        {
                            height = num4;
                        }
                    }
                    numArray[index] = height;
                    index++;
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string kbvo9wUbpO() => 
            this.qs3oxUfu58;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float KQjoOq0Lr9()
        {
            TableCell cell = this.Cell;
            cell.SetReport(this.Table.Report);
            return cell.CalcWidth();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LU4oGBheFb(string  )
        {
            this.qs3oxUfu58 =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void MjsoNZcdYS(float  , float  , float  , float  )
        {
            if (this.crvosZN6wB() != null)
            {
                TableCell cell = this.Cell;
                cell.Width =  ;
                cell.Height =  ;
                cell.UpdateLayout( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void oRvo7E9ndV(zihXHYNh8GpSASlViC  )
        {
            this.xAToSbDgOL( .Cell);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void vZyo1rp9cU(TableCell  )
        {
            this.Uo8o6NpOID = this.Table.Styles.RKHokwcSGD( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void xAToSbDgOL(TableCell  )
        {
            if (this.Nv8oBKg0Uk != null)
            {
                this.Nv8oBKg0Uk.ub42o0efuos(null);
                this.Nv8oBKg0Uk.Dispose();
            }
            this.Text =  .Text;
            this.ColSpan =  .ColSpan;
            this.RowSpan =  .RowSpan;
            this.mjGodPQQs2 =  .Objects;
            this.Uo8o6NpOID = null;
            this.Nv8oBKg0Uk =  ;
             .ub42o0efuos(this);
        }

        public TableBase Table
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EPXoyHu3pG;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.EPXoyHu3pG = value;
        }

        public string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uEtoPIp5b8;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uEtoPIp5b8 = value;
        }

        public object Value
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ItUoH4nxmn;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ItUoH4nxmn = value;
        }

        public int ColSpan
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rTgofeh5yv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.rTgofeh5yv != value)
                {
                    this.rTgofeh5yv = value;
                    float width = this.Width;
                    this.MjsoNZcdYS(width, this.Height, width - this.Width, 0f);
                    if (this.Table != null)
                    {
                        this.Table.xd328Fig89C();
                    }
                }
            }
        }

        public int RowSpan
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.IhGoQhYgTk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.IhGoQhYgTk != value)
                {
                    this.IhGoQhYgTk = value;
                    float height = this.Height;
                    this.MjsoNZcdYS(this.Width, height, 0f, height - this.Height);
                    if (this.Table != null)
                    {
                        this.Table.xd328Fig89C();
                    }
                }
            }
        }

        public Point Address
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wSMou98SrP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.wSMou98SrP = value;
        }

        public TableCell Cell
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (!this.Table.jW528H7DYvI())
                {
                    if (this.Nv8oBKg0Uk == null)
                    {
                        this.Nv8oBKg0Uk = new TableCell();
                        this.Nv8oBKg0Uk.ub42o0efuos(this);
                    }
                    return this.Nv8oBKg0Uk;
                }
                TableCell cell = this.Uo8o6NpOID;
                cell ??= this.Table.Styles.yNho8vLc8E();
                if (this.Nv8oBKg0Uk != null)
                {
                    cell.Alias = this.Nv8oBKg0Uk.Alias;
                    cell.OriginalComponent = this.Nv8oBKg0Uk.OriginalComponent;
                }
                cell.ub42o0efuos(this);
                cell.Hyperlink.Value = this.kbvo9wUbpO();
                return cell;
            }
        }

        public TableCell Style =>
            this.Uo8o6NpOID;

        public float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this.Table == null)
                {
                    return 0f;
                }
                float num = 0f;
                for (int i = 0; i < this.ColSpan; i++)
                {
                    Point address = this.Address;
                    if ((address.X + i) < this.Table.Columns.Count)
                    {
                        num += this.Table.Columns[this.Address.X + i].Width;
                    }
                }
                return num;
            }
        }

        public float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                if (this.Table == null)
                {
                    return 0f;
                }
                float num = 0f;
                for (int i = 0; i < this.RowSpan; i++)
                {
                    Point address = this.Address;
                    if ((address.Y + i) < this.Table.Rows.Count)
                    {
                        num += this.Table.Rows[this.Address.Y + i].Height;
                    }
                }
                return num;
            }
        }
    }
}

