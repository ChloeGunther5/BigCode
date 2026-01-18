namespace FastReport.Design.ToolWindows
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class MessagesWindow : ToolWindowBase
    {
        private ListViewEx zcyKCBoEpB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public MessagesWindow(Designer designer) : base(designer)
        {
            this.set_Name("MessagesWindow");
            base.set_Image(Res.GetImage(70));
            this.zcyKCBoEpB = new ListViewEx();
            this.zcyKCBoEpB.Dock = DockStyle.Fill;
            this.zcyKCBoEpB.set_BorderStyle(BorderStyle.None);
            this.zcyKCBoEpB.FullRowSelect = true;
            this.zcyKCBoEpB.View = View.Details;
            this.zcyKCBoEpB.HideSelection = false;
            this.zcyKCBoEpB.DoubleClick += new EventHandler(this.SbkKRPkd1x);
            base.ParentControl.Controls.Add(this.zcyKCBoEpB);
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddMessage(string description, string objName)
        {
            ListViewItem item = new ListViewItem {
                Text = description,
                Tag = objName
            };
            this.zcyKCBoEpB.Items.Add(item);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddMessage(string description, int line, int column)
        {
            ListViewItem item = new ListViewItem {
                Text = description
            };
            ListViewItem.ListViewSubItem item2 = new ListViewItem.ListViewSubItem();
            if (line != -1)
            {
                item2.Text = line.ToString();
            }
            item2.Tag = line;
            item.SubItems.Add(item2);
            item2 = new ListViewItem.ListViewSubItem();
            if (column != -1)
            {
                item2.Text = column.ToString();
            }
            item2.Tag = column;
            item.SubItems.Add(item2);
            this.zcyKCBoEpB.Items.Add(item);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ClearMessages()
        {
            this.zcyKCBoEpB.Items.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            MyRes res = new MyRes("Designer,ToolWindow,Messages");
            this.set_Text(res.Get(""));
            this.zcyKCBoEpB.Columns.Clear();
            this.zcyKCBoEpB.Columns.Add(res.Get("Description"));
            this.zcyKCBoEpB.Columns.Add(res.Get("Line"));
            this.zcyKCBoEpB.Columns.Add(res.Get("Column"));
            this.zcyKCBoEpB.Columns[0].Width = 600;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void SbkKRPkd1x(object  , EventArgs  )
        {
            ListViewItem item = this.zcyKCBoEpB.SelectedItems[0];
            if (item.SubItems.Count > 1)
            {
                base.Designer.hAp27oTompN().IlF2Vh7kYZT();
                base.Designer.ActiveReport.RdWgMqf6b8O().Thy2Qorik0X((int) item.SubItems[1].Tag, (int) item.SubItems[2].Tag);
            }
            else
            {
                Base base2 = base.Designer.ActiveReport.FindObject((string) item.Tag);
                if (base2 != null)
                {
                    base.Designer.SelectedObjects.Clear();
                    base.Designer.SelectedObjects.Add(base2);
                    base.Designer.SelectionChanged(null);
                }
            }
        }
    }
}

