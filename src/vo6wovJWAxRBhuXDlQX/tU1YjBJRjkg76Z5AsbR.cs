namespace vo6wovJWAxRBhuXDlQX
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Table;
    using FastReport.Utils;
    using hZKjbK601L6aYC7SOP1;
    using Rd2JGo6HfZ12LJcaxdF;
    using S8o6Unx5fnSkGSAba4w;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class tU1YjBJRjkg76Z5AsbR : BXVKn86dbkuXWQQ51oV
    {
        private SelectedObjectCollection uEeISrPYSfC;
        private TableBase YquISckZPcH;
        private TableCell KB1ISJAYVhl;
        public ButtonItem AT6ISzGpRa5;
        public ButtonItem g7OI7Z8Trc6;
        public ButtonItem qeUI72FJ2qR;
        public ButtonItem FAiI7IJgkHU;
        public ButtonItem R5wI7gw9w7E;
        public ButtonItem SaTI7Vkxqul;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public tU1YjBJRjkg76Z5AsbR(Designer  ) : base( )
        {
            this.uEeISrPYSfC = base.Designer.SelectedObjects;
            this.KB1ISJAYVhl = this.uEeISrPYSfC[0] as TableCell;
            this.YquISckZPcH = this.KB1ISJAYVhl.Parent.Parent as TableBase;
            this.AT6ISzGpRa5 = base.Of728OLOuQA(null, Res.Get("ComponentMenu,TextObject,Format"), new EventHandler(this.JhqISQb3jkt));
            this.g7OI7Z8Trc6 = base.Of728OLOuQA(Res.GetImage(0xd9), Res.Get("ComponentMenu,TableCell,Join"), new EventHandler(this.ig4ISdTTeLf));
            this.g7OI7Z8Trc6.set_AutoCheckOnClick(true);
            this.qeUI72FJ2qR = base.Of728OLOuQA(Res.GetImage(0x52), Res.Get("ComponentMenu,TextObject,Clear"), new EventHandler(this.F3oIS6d0pm4));
            this.FAiI7IJgkHU = base.Of728OLOuQA(Res.GetImage(5), Res.Get("Designer,Menu,Edit,Cut"), new EventHandler(this.FE3ISBUK7Vd));
            this.FAiI7IJgkHU.set_BeginGroup(true);
            this.R5wI7gw9w7E = base.Of728OLOuQA(Res.GetImage(6), Res.Get("Designer,Menu,Edit,Copy"), new EventHandler(this.hCNISyDg8P5));
            this.SaTI7Vkxqul = base.Of728OLOuQA(Res.GetImage(7), Res.Get("Designer,Menu,Edit,Paste"), new EventHandler(this.RWWISufTGQ8));
            bool flag = this.uEeISrPYSfC.Count > 1;
            bool flag2 = ((this.uEeISrPYSfC.Count == 1) && (this.KB1ISJAYVhl != null)) && ((this.KB1ISJAYVhl.ColSpan > 1) || (this.KB1ISJAYVhl.RowSpan > 1));
            this.g7OI7Z8Trc6.set_Enabled(flag || flag2);
            this.g7OI7Z8Trc6.set_Checked(flag2);
            if (this.g7OI7Z8Trc6.get_Checked())
            {
                this.g7OI7Z8Trc6.set_Text(Res.Get("ComponentMenu,TableCell,Split"));
            }
            this.SaTI7Vkxqul.set_Enabled(this.YquISckZPcH.Clipboard.kgQIQXPENKW());
            BaseItem[] itemArray = new BaseItem[] { this.AT6ISzGpRa5, this.g7OI7Z8Trc6, this.qeUI72FJ2qR, this.FAiI7IJgkHU, this.R5wI7gw9w7E, this.SaTI7Vkxqul };
            base.jA528NtORh5().AddRange(itemArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void F3oIS6d0pm4(object  , EventArgs  )
        {
            foreach (Base base2 in this.uEeISrPYSfC)
            {
                if (base2 is TableCell)
                {
                    (base2 as TableCell).Text = "";
                }
            }
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FE3ISBUK7Vd(object  , EventArgs  )
        {
            this.YquISckZPcH.Clipboard.Co0IQYR8RR7(this.YquISckZPcH.GdS28wwrgso());
            this.YquISckZPcH.CreateUniqueNames();
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hCNISyDg8P5(object  , EventArgs  )
        {
            this.YquISckZPcH.Clipboard.Y7QIQARy1ut(this.YquISckZPcH.GdS28wwrgso());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ig4ISdTTeLf(object  , EventArgs  )
        {
            if (!this.g7OI7Z8Trc6.get_Checked())
            {
                this.KB1ISJAYVhl.ColSpan = 1;
                this.KB1ISJAYVhl.RowSpan = 1;
            }
            else
            {
                Rectangle rectangle = this.YquISckZPcH.GdS28wwrgso();
                int num = 0;
                while (true)
                {
                    if (num >= rectangle.Width)
                    {
                        this.KB1ISJAYVhl.ColSpan = rectangle.Width;
                        this.KB1ISJAYVhl.RowSpan = rectangle.Height;
                        this.uEeISrPYSfC.Clear();
                        this.uEeISrPYSfC.Add(this.KB1ISJAYVhl);
                        break;
                    }
                    int num2 = 0;
                    while (true)
                    {
                        if (num2 >= rectangle.Height)
                        {
                            num++;
                            break;
                        }
                        TableCell objA = this.YquISckZPcH[num + rectangle.X, num2 + rectangle.Y];
                        objA.ColSpan = 1;
                        objA.RowSpan = 1;
                        if (!object.ReferenceEquals(objA, this.KB1ISJAYVhl))
                        {
                            objA.Text = "";
                        }
                        num2++;
                    }
                }
            }
            this.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JhqISQb3jkt(object  , EventArgs  )
        {
            using (wGEqpPxmAghDutr63FL dutrfl = new wGEqpPxmAghDutr63FL())
            {
                dutrfl.QV7Nr0mmWZ(this.KB1ISJAYVhl);
                if (dutrfl.ShowDialog() == DialogResult.OK)
                {
                    r5coR66qRaposbevNCQ vncq = new r5coR66qRaposbevNCQ(base.Designer);
                    vncq.Bdi25NliMpH();
                    vncq.RYl25v5IXxj(dutrfl.Formats);
                    this.Change();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void RWWISufTGQ8(object  , EventArgs  )
        {
            this.YquISckZPcH.Clipboard.XQPIQlijudl(this.KB1ISJAYVhl.Address);
            this.YquISckZPcH.CreateUniqueNames();
            this.uEeISrPYSfC.Clear();
            this.uEeISrPYSfC.Add(this.YquISckZPcH);
            this.Change();
        }
    }
}

