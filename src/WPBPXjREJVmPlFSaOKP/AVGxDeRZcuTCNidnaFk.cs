namespace WPBPXjREJVmPlFSaOKP
{
    using FastReport.Table;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using ul5TTqZ9PWE6kZvCVt;

    internal class AVGxDeRZcuTCNidnaFk
    {
        private TableObject vEOIm9ilycq;
        private TableResult k3kImGy073t;
        private ko2Jf8RKbifTcUK4C5X sChIm38qcLX;
        private bool NMEImWE7SBC;
        private int aDDIme3DCiG;
        private int VNOImbhvcqA;
        private int R7KImwv5ftX;
        private int DGNImhdMIy1;
        private List<YUZfwrRIH17NMcN2BYx> EMFImFZVcZq;
        private List<YUZfwrRIH17NMcN2BYx> Rc5ImDWM1no;
        private bool xT1ImqfftlT;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public AVGxDeRZcuTCNidnaFk(TableObject  , TableResult  )
        {
            this.vEOIm9ilycq =  ;
            this.k3kImGy073t =  ;
            this.EMFImFZVcZq = new List<YUZfwrRIH17NMcN2BYx>();
            this.Rc5ImDWM1no = new List<YUZfwrRIH17NMcN2BYx>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ATaImR2omw4(int  )
        {
            this.VNOImbhvcqA =  ;
            if (this.sChIm38qcLX == ((ko2Jf8RKbifTcUK4C5X) 0))
            {
                this.NMEImWE7SBC = false;
            }
            if (this.NMEImWE7SBC)
            {
                this.DGNImhdMIy1 = (this.sChIm38qcLX != ((ko2Jf8RKbifTcUK4C5X) 1)) ? (this.DGNImhdMIy1 + 1) : 0;
                TableColumn column2 = null;
                if (this.k3kImGy073t.Columns.Count > this.DGNImhdMIy1)
                {
                    column2 = this.k3kImGy073t.Columns[this.DGNImhdMIy1];
                }
                else
                {
                    column2 = new TableColumn();
                    column2.Assign(this.vEOIm9ilycq.Columns[ ]);
                    this.k3kImGy073t.Columns.Add(column2);
                }
                column2.PageBreak = this.xT1ImqfftlT;
                this.t2OImjuFcBQ(this.VNOImbhvcqA, this.aDDIme3DCiG, this.DGNImhdMIy1, this.R7KImwv5ftX);
            }
            else
            {
                switch (this.sChIm38qcLX)
                {
                    case ((ko2Jf8RKbifTcUK4C5X) 0):
                        this.DGNImhdMIy1 = 0;
                        break;

                    case ((ko2Jf8RKbifTcUK4C5X) 1):
                        this.DGNImhdMIy1++;
                        break;

                    default:
                        break;
                }
                TableColumn column = new TableColumn();
                column.Assign(this.vEOIm9ilycq.Columns[ ]);
                column.PageBreak = this.xT1ImqfftlT;
                this.k3kImGy073t.Columns.Add(column);
                this.Rc5ImDWM1no.Clear();
            }
            this.sChIm38qcLX = (ko2Jf8RKbifTcUK4C5X) 2;
            this.xT1ImqfftlT = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void c7OImt7auVV(int  )
        {
            this.aDDIme3DCiG =  ;
            if (this.sChIm38qcLX == ((ko2Jf8RKbifTcUK4C5X) 0))
            {
                this.NMEImWE7SBC = true;
            }
            if (!this.NMEImWE7SBC)
            {
                this.R7KImwv5ftX = (this.sChIm38qcLX != ((ko2Jf8RKbifTcUK4C5X) 2)) ? (this.R7KImwv5ftX + 1) : 0;
                TableRow row2 = null;
                if (this.k3kImGy073t.Rows.Count > this.R7KImwv5ftX)
                {
                    row2 = this.k3kImGy073t.Rows[this.R7KImwv5ftX];
                }
                else
                {
                    row2 = new TableRow();
                    row2.Assign(this.vEOIm9ilycq.Rows[ ]);
                    this.k3kImGy073t.Rows.Add(row2);
                }
                row2.PageBreak = this.xT1ImqfftlT;
                this.t2OImjuFcBQ(this.VNOImbhvcqA, this.aDDIme3DCiG, this.DGNImhdMIy1, this.R7KImwv5ftX);
            }
            else
            {
                switch (this.sChIm38qcLX)
                {
                    case ((ko2Jf8RKbifTcUK4C5X) 0):
                        this.R7KImwv5ftX = 0;
                        break;

                    case ((ko2Jf8RKbifTcUK4C5X) 2):
                        this.R7KImwv5ftX++;
                        break;

                    default:
                        break;
                }
                TableRow row = new TableRow();
                row.Assign(this.vEOIm9ilycq.Rows[ ]);
                row.PageBreak = this.xT1ImqfftlT;
                this.k3kImGy073t.Rows.Add(row);
                this.EMFImFZVcZq.Clear();
            }
            this.sChIm38qcLX = (ko2Jf8RKbifTcUK4C5X) 1;
            this.xT1ImqfftlT = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool jeVImEJrgSE() => 
            this.vEOIm9ilycq.ManualBuildAutoSpans;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void nbiImCmHtyV()
        {
            this.xT1ImqfftlT = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void t2OImjuFcBQ(int  , int  , int  , int  )
        {
            TableCell cell = this.vEOIm9ilycq[ ,  ];
            zihXHYNh8GpSASlViC ic = this.k3kImGy073t.tdK28bJWxMM( ,  );
            this.vEOIm9ilycq.MoU28QbU2y4(ic);
            bool flag = true;
            if (!this.jeVImEJrgSE())
            {
                ic.ColSpan = cell.ColSpan;
                ic.RowSpan = cell.RowSpan;
            }
            else if (this.NMEImWE7SBC)
            {
                if (this.EMFImFZVcZq.Count > 0)
                {
                    YUZfwrRIH17NMcN2BYx yx = this.EMFImFZVcZq[0];
                    if (  == ((yx.FgaImmQ2jbV.X + yx.iyVImK6YT8c.ColSpan) - 1))
                    {
                        yx.HJvImPROjKc = true;
                    }
                    if (((yx.HJvImPROjKc && (  == yx.FgaImmQ2jbV.X)) || (  < yx.FgaImmQ2jbV.X)) || (  > ((yx.FgaImmQ2jbV.X + yx.iyVImK6YT8c.ColSpan) - 1)))
                    {
                        this.EMFImFZVcZq.Clear();
                    }
                    else
                    {
                        yx.EjlIma7nrIe.ColSpan++;
                        flag = false;
                    }
                }
                if ((cell.ColSpan > 1) && (this.EMFImFZVcZq.Count == 0))
                {
                    YUZfwrRIH17NMcN2BYx item = new YUZfwrRIH17NMcN2BYx();
                    this.EMFImFZVcZq.Add(item);
                    item.iyVImK6YT8c = cell;
                    item.EjlIma7nrIe = ic;
                    item.FgaImmQ2jbV = new Point( ,  );
                    item.rLmIm028Zbp = new Point( ,  );
                }
                if (this.DGNImhdMIy1 == 0)
                {
                    for (int i = 0; i < this.Rc5ImDWM1no.Count; i++)
                    {
                        YUZfwrRIH17NMcN2BYx yx3 = this.Rc5ImDWM1no[i];
                        if (  == ((yx3.FgaImmQ2jbV.Y + yx3.iyVImK6YT8c.RowSpan) - 1))
                        {
                            yx3.HJvImPROjKc = true;
                        }
                        if (((!yx3.HJvImPROjKc || (  != yx3.FgaImmQ2jbV.Y)) && (  >= yx3.FgaImmQ2jbV.Y)) && (  <= ((yx3.FgaImmQ2jbV.Y + yx3.iyVImK6YT8c.RowSpan) - 1)))
                        {
                            yx3.EjlIma7nrIe.RowSpan++;
                        }
                        else
                        {
                            this.Rc5ImDWM1no.RemoveAt(i);
                            i--;
                        }
                    }
                }
                int num2 = 0;
                while (true)
                {
                    if (num2 < this.Rc5ImDWM1no.Count)
                    {
                        YUZfwrRIH17NMcN2BYx yx4 = this.Rc5ImDWM1no[num2];
                        if ((  < yx4.rLmIm028Zbp.X) || ((  > ((yx4.rLmIm028Zbp.X + yx4.EjlIma7nrIe.ColSpan) - 1)) || ((  < yx4.rLmIm028Zbp.Y) || (  > (yx4.rLmIm028Zbp.Y + yx4.EjlIma7nrIe.RowSpan)))))
                        {
                            num2++;
                            continue;
                        }
                        flag = false;
                    }
                    if ((cell.RowSpan > 1) && flag)
                    {
                        YUZfwrRIH17NMcN2BYx item = new YUZfwrRIH17NMcN2BYx();
                        this.Rc5ImDWM1no.Add(item);
                        item.iyVImK6YT8c = cell;
                        item.EjlIma7nrIe = ic;
                        item.FgaImmQ2jbV = new Point( ,  );
                        item.rLmIm028Zbp = new Point( ,  );
                    }
                    break;
                }
            }
            else
            {
                if (this.Rc5ImDWM1no.Count > 0)
                {
                    YUZfwrRIH17NMcN2BYx yx6 = this.Rc5ImDWM1no[0];
                    if (  == ((yx6.FgaImmQ2jbV.Y + yx6.iyVImK6YT8c.RowSpan) - 1))
                    {
                        yx6.HJvImPROjKc = true;
                    }
                    if (((yx6.HJvImPROjKc && (  == yx6.FgaImmQ2jbV.Y)) || (  < yx6.FgaImmQ2jbV.Y)) || (  > ((yx6.FgaImmQ2jbV.Y + yx6.iyVImK6YT8c.RowSpan) - 1)))
                    {
                        this.Rc5ImDWM1no.Clear();
                    }
                    else
                    {
                        yx6.EjlIma7nrIe.RowSpan++;
                        flag = false;
                    }
                }
                if ((cell.RowSpan > 1) && (this.Rc5ImDWM1no.Count == 0))
                {
                    YUZfwrRIH17NMcN2BYx item = new YUZfwrRIH17NMcN2BYx();
                    this.Rc5ImDWM1no.Add(item);
                    item.iyVImK6YT8c = cell;
                    item.EjlIma7nrIe = ic;
                    item.FgaImmQ2jbV = new Point( ,  );
                    item.rLmIm028Zbp = new Point( ,  );
                }
                if (this.R7KImwv5ftX == 0)
                {
                    for (int i = 0; i < this.EMFImFZVcZq.Count; i++)
                    {
                        YUZfwrRIH17NMcN2BYx yx8 = this.EMFImFZVcZq[i];
                        if (  == ((yx8.FgaImmQ2jbV.X + yx8.iyVImK6YT8c.ColSpan) - 1))
                        {
                            yx8.HJvImPROjKc = true;
                        }
                        if (((!yx8.HJvImPROjKc || (  != yx8.FgaImmQ2jbV.X)) && (  >= yx8.FgaImmQ2jbV.X)) && (  <= ((yx8.FgaImmQ2jbV.X + yx8.iyVImK6YT8c.ColSpan) - 1)))
                        {
                            yx8.EjlIma7nrIe.ColSpan++;
                        }
                        else
                        {
                            this.EMFImFZVcZq.RemoveAt(i);
                            i--;
                        }
                    }
                }
                int num4 = 0;
                while (true)
                {
                    if (num4 < this.EMFImFZVcZq.Count)
                    {
                        YUZfwrRIH17NMcN2BYx yx9 = this.EMFImFZVcZq[num4];
                        if ((  < yx9.rLmIm028Zbp.X) || ((  > ((yx9.rLmIm028Zbp.X + yx9.EjlIma7nrIe.ColSpan) - 1)) || ((  < yx9.rLmIm028Zbp.Y) || (  > (yx9.rLmIm028Zbp.Y + yx9.EjlIma7nrIe.RowSpan)))))
                        {
                            num4++;
                            continue;
                        }
                        flag = false;
                    }
                    if ((cell.ColSpan > 1) && flag)
                    {
                        YUZfwrRIH17NMcN2BYx item = new YUZfwrRIH17NMcN2BYx();
                        this.EMFImFZVcZq.Add(item);
                        item.iyVImK6YT8c = cell;
                        item.EjlIma7nrIe = ic;
                        item.FgaImmQ2jbV = new Point( ,  );
                        item.rLmIm028Zbp = new Point( ,  );
                    }
                    break;
                }
            }
            if (flag)
            {
                cell.SaveState();
                cell.GetData();
                ic.CH8o4KB7TX(cell, true);
                cell.RestoreState();
            }
        }

        private enum ko2Jf8RKbifTcUK4C5X
        {
        }

        private class YUZfwrRIH17NMcN2BYx
        {
            public TableCell iyVImK6YT8c;
            public zihXHYNh8GpSASlViC EjlIma7nrIe;
            public Point FgaImmQ2jbV;
            public Point rLmIm028Zbp;
            public bool HJvImPROjKc;
        }
    }
}

