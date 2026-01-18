namespace FastReport
{
    using FastReport.Data;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class DataColumnSmartTag : SmartTagBase
    {
        private DataSourceBase xXDiPQuboM;
        private string KK0iHDuq6d;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataColumnSmartTag(ComponentBase obj) : base(obj)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void CreateItems()
        {
            ToolStripMenuItem item = new ToolStripMenuItem {
                Text = Res.Get("Misc,None"),
                Image = Res.GetImage(0x4c)
            };
            item.Click += new EventHandler(this.yJbiaaoDSp);
            if (this.DataColumn == "")
            {
                item.Font = new Font(item.Font, FontStyle.Bold);
            }
            base.Menu.Items.Add(item);
            this.xXDiPQuboM = this.FindRootDataSource();
            if (this.xXDiPQuboM != null)
            {
                this.dyyiKt6Hpe(base.Menu.Items, this.xXDiPQuboM);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dyyiKt6Hpe(ToolStripItemCollection  , DataSourceBase  )
        {
            ArrayList list = new ArrayList();
            this.nQKiqxfNAB( ,  , null, list);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string etGi0hXG4w(ToolStripMenuItem  )
        {
            string str = "";
            while (  != null)
            {
                str = (str == "") ?  .Text : ( .Text + "." + str);
                  =  .OwnerItem as ToolStripMenuItem;
            }
            return (this.xXDiPQuboM.Alias + "." + str);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual DataSourceBase FindRootDataSource()
        {
            DataSourceBase dataSource = null;
            DataBand dataBand = (base.Obj as ReportComponentBase).DataBand;
            if (dataBand != null)
            {
                dataSource = dataBand.DataSource;
            }
            if (dataSource == null)
            {
                foreach (Base base3 in base.Obj.Report.Dictionary.AllObjects)
                {
                    if ((base3 is DataSourceBase) && (base3 as DataSourceBase).Enabled)
                    {
                        dataSource = base3 as DataSourceBase;
                        break;
                    }
                }
            }
            return dataSource;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JXWimSMXqP(object  , EventArgs  )
        {
            this.KK0iHDuq6d = this.etGi0hXG4w(  as ToolStripMenuItem);
            this.ItemClicked();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nQKiqxfNAB(ToolStripItemCollection  , DataSourceBase  , Relation  , ArrayList  )
        {
            bool flag =  .Contains( );
             .Add( );
            if (!flag)
            {
                foreach (Relation relation in base.Obj.Report.Dictionary.Relations)
                {
                    if (!ReferenceEquals(relation,  ) && (relation.Enabled && (ReferenceEquals(relation.ChildDataSource,  ) && (relation.ParentDataSource != null))))
                    {
                        ToolStripMenuItem item = new ToolStripMenuItem {
                            Text = relation.ParentDataSource.Alias,
                            Image = Res.GetImage(0x3a)
                        };
                         .Add(item);
                        item.Font = (this.DataColumn.IndexOf(this.etGi0hXG4w(item)) != 0) ? new Font(item.Font, FontStyle.Regular) : new Font(item.Font, FontStyle.Bold);
                        this.nQKiqxfNAB(item.DropDownItems, relation.ParentDataSource, relation,  );
                    }
                }
            }
            foreach (Column column in  .Columns)
            {
                ToolStripMenuItem item2 = new ToolStripMenuItem {
                    Tag = column,
                    Text = column.Alias,
                    Image = Res.GetImage(column.dNEhobwCZa())
                };
                item2.Click += new EventHandler(this.JXWimSMXqP);
                 .Add(item2);
                item2.Font = (this.DataColumn != this.etGi0hXG4w(item2)) ? new Font(item2.Font, FontStyle.Regular) : new Font(item2.Font, FontStyle.Bold);
            }
             .Remove( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yJbiaaoDSp(object  , EventArgs  )
        {
            this.KK0iHDuq6d = "";
            this.ItemClicked();
        }

        public string DataColumn
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.KK0iHDuq6d;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.KK0iHDuq6d = value;
        }
    }
}

