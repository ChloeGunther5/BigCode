namespace HaRwFAwf5pQ0oj4eV6
{
    using FastReport.Design;
    using FastReport.Forms;
    using FastReport.Utils;
    using FastReport.Wizards;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class B1F4JioLO3aspqGBKP : BaseDialogForm
    {
        private Designer BrHo2SWEcJ;
        private IContainer cBsoIi6tIH;
        private ListView HRsogZJ08W;
        private ColumnHeader RyIoVbeU6R;
        private ColumnHeader nddoouAtNB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public B1F4JioLO3aspqGBKP(Designer  )
        {
            this.BrHo2SWEcJ =  ;
            this.CJfVrZ8odm();
            this.Localize();
            this.gx9VuHSvi1();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void CJfVrZ8odm()
        {
            this.HRsogZJ08W = new ListView();
            this.RyIoVbeU6R = new ColumnHeader();
            this.nddoouAtNB = new ColumnHeader();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0xf8, 0xd8);
            base.btnOk.Text = "Add";
            base.btnCancel.Location = new Point(0x148, 0xd8);
            ColumnHeader[] values = new ColumnHeader[] { this.RyIoVbeU6R, this.nddoouAtNB };
            this.HRsogZJ08W.Columns.AddRange(values);
            this.HRsogZJ08W.HideSelection = false;
            this.HRsogZJ08W.Location = new Point(8, 8);
            this.HRsogZJ08W.MultiSelect = false;
            this.HRsogZJ08W.Name = "lvWizards";
            this.HRsogZJ08W.Size = new Size(0x18c, 0xc4);
            this.HRsogZJ08W.TabIndex = 1;
            this.HRsogZJ08W.UseCompatibleStateImageBehavior = false;
            this.HRsogZJ08W.View = View.SmallIcon;
            this.HRsogZJ08W.SelectedIndexChanged += new EventHandler(this.L7bVBhmxOE);
            this.HRsogZJ08W.DoubleClick += new EventHandler(this.yiRVyS2eep);
            this.RyIoVbeU6R.Width = 180;
            this.nddoouAtNB.Width = 180;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x19c, 250);
            base.Controls.Add(this.HRsogZJ08W);
            base.Name = "AddNewItemForm";
            this.Text = "Add New Item";
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.HRsogZJ08W, 0);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private ObjectInfo csJVznMlE9() => 
            (this.HRsogZJ08W.SelectedItems.Count > 0) ? (this.HRsogZJ08W.SelectedItems[0].Tag as ObjectInfo) : null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.cBsoIi6tIH != null))
            {
                this.cBsoIi6tIH.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gx9VuHSvi1()
        {
            this.HRsogZJ08W.SmallImageList = Res.GetImages();
            this.nIOV6SMa8y();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void L7bVBhmxOE(object  , EventArgs  )
        {
            base.btnOk.Enabled = !ReferenceEquals(this.csJVznMlE9(), null);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,AddNewItem");
            this.Text = res.Get("");
            base.btnOk.Text = res.Get("Add");
            this.HRsogZJ08W.Groups.Add("0", res.Get("Reports"));
            this.HRsogZJ08W.Groups.Add("1", res.Get("ReportItems"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public WizardBase MqQVcMIeRX() => 
            (this.csJVznMlE9() != null) ? (Activator.CreateInstance(this.csJVznMlE9().Object) as WizardBase) : null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nIOV6SMa8y()
        {
            List<ObjectInfo> list = new List<ObjectInfo>();
            RegisteredObjects.Objects.EnumItems(list);
            bool flag = !ReferenceEquals(this.BrHo2SWEcJ.ActiveReport, null);
            foreach (ObjectInfo info in list)
            {
                if ((info.Object != null) && (info.Object.IsSubclassOf(typeof(WizardBase)) && (flag || (info.Flags != 1))))
                {
                    ListViewItem item = this.HRsogZJ08W.Items.Add(Res.TryGet(info.Text), info.ImageIndex);
                    item.Tag = info;
                    item.Group = this.HRsogZJ08W.Groups[info.Flags.ToString()];
                }
            }
            if (this.HRsogZJ08W.Items.Count > 0)
            {
                this.HRsogZJ08W.Items[0].Selected = true;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yiRVyS2eep(object  , EventArgs  )
        {
            if (this.csJVznMlE9() != null)
            {
                base.DialogResult = DialogResult.OK;
            }
        }
    }
}

