namespace FastReport.Dialog
{
    using FastReport.Data;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class DataSelectorControl : DataFilterBaseControl
    {
        private Panel J7s2MlK43Aj = new Panel();
        private ListBox a852MkXXSDE;
        private ListBox miR2M8cyb8W;
        private Button uQc2M5iPwTM;
        private Button rW22MnB6CEi;
        private Button Dkn2MXhM1If;
        private Button CIV2MMuuDvb;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DataSelectorControl()
        {
            this.J7s2MlK43Aj.Resize += new EventHandler(this.yAF2MIW6S0G);
            this.a852MkXXSDE = new ListBox();
            this.a852MkXXSDE.Parent = this.J7s2MlK43Aj;
            this.a852MkXXSDE.IntegralHeight = false;
            this.a852MkXXSDE.SelectionMode = SelectionMode.MultiExtended;
            this.a852MkXXSDE.SelectedIndexChanged += new EventHandler(this.FbZ2MATqJYx);
            this.miR2M8cyb8W = new ListBox();
            this.miR2M8cyb8W.Parent = this.J7s2MlK43Aj;
            this.miR2M8cyb8W.IntegralHeight = false;
            this.miR2M8cyb8W.SelectionMode = SelectionMode.MultiExtended;
            this.miR2M8cyb8W.SelectedIndexChanged += new EventHandler(this.mUv2MYOimFe);
            this.uQc2M5iPwTM = new Button();
            this.uQc2M5iPwTM.Parent = this.J7s2MlK43Aj;
            this.uQc2M5iPwTM.Text = ">";
            this.uQc2M5iPwTM.Click += new EventHandler(this.gfM2MgXG26W);
            this.rW22MnB6CEi = new Button();
            this.rW22MnB6CEi.Parent = this.J7s2MlK43Aj;
            this.rW22MnB6CEi.Text = ">>";
            this.rW22MnB6CEi.Click += new EventHandler(this.nxg2MViax48);
            this.Dkn2MXhM1If = new Button();
            this.Dkn2MXhM1If.Parent = this.J7s2MlK43Aj;
            this.Dkn2MXhM1If.Text = "<";
            this.Dkn2MXhM1If.Click += new EventHandler(this.hfJ2MoltVoc);
            this.CIV2MMuuDvb = new Button();
            this.CIV2MMuuDvb.Parent = this.J7s2MlK43Aj;
            this.CIV2MMuuDvb.Text = "<<";
            this.CIV2MMuuDvb.Click += new EventHandler(this.dlt2MpX4tG0);
            base.Control = this.J7s2MlK43Aj;
            this.a6R2M2dwGHQ();
            this.vO82MZMN3Iy();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void a6R2M2dwGHQ()
        {
            this.uQc2M5iPwTM.Enabled = this.a852MkXXSDE.SelectedItems.Count > 0;
            this.rW22MnB6CEi.Enabled = this.a852MkXXSDE.Items.Count > 0;
            this.Dkn2MXhM1If.Enabled = this.miR2M8cyb8W.SelectedItems.Count > 0;
            this.CIV2MMuuDvb.Enabled = this.miR2M8cyb8W.Items.Count > 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dlt2MpX4tG0(object  , EventArgs  )
        {
            while (this.miR2M8cyb8W.Items.Count > 0)
            {
                object obj2 = this.miR2M8cyb8W.Items[0];
                this.miR2M8cyb8W.Items.Remove(obj2);
                this.a852MkXXSDE.Items.Add(obj2);
            }
            base.OnFilterChanged();
            this.a6R2M2dwGHQ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs e)
        {
            base.Draw(e);
            if ((base.Control.Width > 0) && (base.Control.Height > 0))
            {
                foreach (Control control in this.J7s2MlK43Aj.Controls)
                {
                    using (Bitmap bitmap = FNF0rwJJ4ldsuMELpeu.z63ISE3uU4q(control, true))
                    {
                        e.Graphics.DrawImage(bitmap, (int) (((int) this.AbsLeft) + control.Left), (int) (((int) this.AbsTop) + control.Top));
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FbZ2MATqJYx(object  , EventArgs  )
        {
            this.a6R2M2dwGHQ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void FillData(DataSourceBase dataSource, Column column)
        {
            this.a852MkXXSDE.Items.Clear();
            this.a852MkXXSDE.Items.AddRange(base.GetListOfData(dataSource, column));
            if (this.a852MkXXSDE.Items.Count > 0)
            {
                this.a852MkXXSDE.SelectedIndex = 0;
            }
            this.a6R2M2dwGHQ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue()
        {
            List<string> list = new List<string>();
            foreach (object obj2 in this.miR2M8cyb8W.Items)
            {
                list.Add((string) obj2);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void gfM2MgXG26W(object  , EventArgs  )
        {
            int index = 0;
            while (this.a852MkXXSDE.SelectedItems.Count > 0)
            {
                object obj2 = this.a852MkXXSDE.SelectedItems[0];
                index = this.a852MkXXSDE.Items.IndexOf(obj2);
                this.a852MkXXSDE.Items.Remove(obj2);
                this.miR2M8cyb8W.Items.Add(obj2);
            }
            if (index >= this.a852MkXXSDE.Items.Count)
            {
                index = this.a852MkXXSDE.Items.Count - 1;
            }
            if (index < 0)
            {
                index = 0;
            }
            if (index < this.a852MkXXSDE.Items.Count)
            {
                this.a852MkXXSDE.SelectedIndex = index;
            }
            base.OnFilterChanged();
            this.a6R2M2dwGHQ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hfJ2MoltVoc(object  , EventArgs  )
        {
            int index = 0;
            while (this.miR2M8cyb8W.SelectedItems.Count > 0)
            {
                object obj2 = this.miR2M8cyb8W.SelectedItems[0];
                index = this.miR2M8cyb8W.Items.IndexOf(obj2);
                this.miR2M8cyb8W.Items.Remove(obj2);
                this.a852MkXXSDE.Items.Add(obj2);
            }
            if (index >= this.miR2M8cyb8W.Items.Count)
            {
                index = this.miR2M8cyb8W.Items.Count - 1;
            }
            if (index < 0)
            {
                index = 0;
            }
            if (index < this.miR2M8cyb8W.Items.Count)
            {
                this.miR2M8cyb8W.SelectedIndex = index;
            }
            base.OnFilterChanged();
            this.a6R2M2dwGHQ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mUv2MYOimFe(object  , EventArgs  )
        {
            this.a6R2M2dwGHQ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nxg2MViax48(object  , EventArgs  )
        {
            while (this.a852MkXXSDE.Items.Count > 0)
            {
                object obj2 = this.a852MkXXSDE.Items[0];
                this.a852MkXXSDE.Items.Remove(obj2);
                this.miR2M8cyb8W.Items.Add(obj2);
            }
            base.OnFilterChanged();
            this.a6R2M2dwGHQ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            DataSelectorControl diffObject = writer.DiffObject as DataSelectorControl;
            base.Serialize(writer);
            if (this.Sorted != diffObject.Sorted)
            {
                writer.WriteBool("Sorted", this.Sorted);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vO82MZMN3Iy()
        {
            this.a852MkXXSDE.Size = new Size((this.J7s2MlK43Aj.Width / 2) - 0x1c, this.J7s2MlK43Aj.Height);
            this.miR2M8cyb8W.Size = this.a852MkXXSDE.Size;
            this.miR2M8cyb8W.Left = this.J7s2MlK43Aj.Width - this.miR2M8cyb8W.Width;
            this.uQc2M5iPwTM.Size = new Size(0x20, 0x18);
            this.uQc2M5iPwTM.Location = new Point(this.miR2M8cyb8W.Left - 0x2c, 0);
            this.rW22MnB6CEi.Size = this.uQc2M5iPwTM.Size;
            this.rW22MnB6CEi.Location = new Point(this.uQc2M5iPwTM.Left, this.uQc2M5iPwTM.Height + 1);
            this.Dkn2MXhM1If.Size = this.uQc2M5iPwTM.Size;
            this.Dkn2MXhM1If.Location = new Point(this.uQc2M5iPwTM.Left, this.uQc2M5iPwTM.Height * 3);
            this.CIV2MMuuDvb.Size = this.uQc2M5iPwTM.Size;
            this.CIV2MMuuDvb.Location = new Point(this.uQc2M5iPwTM.Left, this.Dkn2MXhM1If.Bottom + 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yAF2MIW6S0G(object  , EventArgs  )
        {
            this.vO82MZMN3Iy();
        }

        [DefaultValue(false), Category("Behavior")]
        public bool Sorted
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.a852MkXXSDE.Sorted;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.a852MkXXSDE.Sorted = value;
                this.miR2M8cyb8W.Sorted = value;
            }
        }

        public override float Width
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Width;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Width = value;
                this.vO82MZMN3Iy();
            }
        }

        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Height = value;
                this.vO82MZMN3Iy();
            }
        }

        [Browsable(false)]
        public bool AutoFill
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.AutoFill;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.AutoFill = value;
        }

        [Browsable(false)]
        public bool AutoFilter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.AutoFilter;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.AutoFilter = value;
        }
    }
}

