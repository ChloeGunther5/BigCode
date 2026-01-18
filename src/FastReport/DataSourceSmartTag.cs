namespace FastReport
{
    using FastReport.Data;
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class DataSourceSmartTag : SmartTagBase
    {
        private DataSourceBase vys2dtpPXGd;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataSourceSmartTag(ComponentBase obj) : base(obj)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void CreateItems()
        {
            ToolStripMenuItem item = new ToolStripMenuItem {
                Text = Res.Get("Misc,None"),
                Image = Res.GetImage(0x4c)
            };
            item.Click += new EventHandler(this.wQE2dsbngeC);
            if (this.DataSource == null)
            {
                item.Font = new Font(item.Font, FontStyle.Bold);
            }
            base.Menu.Items.Add(item);
            foreach (DataConnectionBase base2 in base.Obj.Report.Dictionary.Connections)
            {
                foreach (DataSourceBase base3 in base2.Tables)
                {
                    if (base3.Enabled)
                    {
                        this.jnI2dTxULiF(base.Menu.Items, base3);
                    }
                }
            }
            foreach (DataSourceBase base4 in base.Obj.Report.Dictionary.DataSources)
            {
                if (base4.Enabled)
                {
                    this.jnI2dTxULiF(base.Menu.Items, base4);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jnI2dTxULiF(ToolStripItemCollection  , DataSourceBase  )
        {
            ToolStripMenuItem item = new ToolStripMenuItem {
                Tag =  ,
                Text =  .Alias,
                Image = Res.GetImage(0xde)
            };
            item.Click += new EventHandler(this.wQE2dsbngeC);
             .Add(item);
            if (ReferenceEquals(this.DataSource,  ))
            {
                item.Font = new Font(item.Font, FontStyle.Bold);
            }
            else
            {
                item.Font = new Font(item.Font, FontStyle.Regular);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wQE2dsbngeC(object  , EventArgs  )
        {
            this.vys2dtpPXGd = (  as ToolStripMenuItem).Tag as DataSourceBase;
            this.ItemClicked();
        }

        public DataSourceBase DataSource
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vys2dtpPXGd;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vys2dtpPXGd = value;
        }
    }
}

