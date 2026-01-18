namespace OlETQJANDBkjq96VA9N
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using jf7GuK6GR9tLqi1NynU;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class w42YjNAXdZnwQIFs7sm : ca39RU6WnSyho1hjOSV
    {
        public ButtonItem Gpe2elutiuL;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public w42YjNAXdZnwQIFs7sm(Designer  ) : base( )
        {
            this.Gpe2elutiuL = base.CreateMenuItem(Res.Get("ComponentMenu,ChildBand,FillUnusedSpace"), new EventHandler(this.hWI2eYLlYcP));
            this.Gpe2elutiuL.set_BeginGroup(true);
            this.Gpe2elutiuL.set_AutoCheckOnClick(true);
            base.slv2nX6dsnV.set_BeginGroup(false);
            int index = base.Items.IndexOf(base.slv2nX6dsnV);
            base.Items.Insert(index, this.Gpe2elutiuL);
            ChildBand band = base.Designer.SelectedObjects[0] as ChildBand;
            if (band.Parent is DataBand)
            {
                Panel panel = new Panel {
                    BackColor = Color.Transparent,
                    Padding = new Padding(6, 0, 0, 0)
                };
                Label label = new Label {
                    Text = Res.Get("ComponentMenu,ChildBand,CompleteToNRows"),
                    AutoSize = true,
                    Parent = panel
                };
                int num2 = label.Width + 8;
                label.AutoSize = false;
                label.Width = num2;
                label.Dock = DockStyle.Left;
                label.TextAlign = ContentAlignment.MiddleLeft;
                NumericUpDown down = new NumericUpDown {
                    Parent = panel,
                    Left = num2 + 6,
                    Top = 2,
                    Width = 50,
                    Value = band.CompleteToNRows
                };
                down.ValueChanged += new EventHandler(this.Nj62eALquFf);
                panel.Width = down.Right + 8;
                panel.Height = down.Height + 4;
                ControlContainerItem item = new ControlContainerItem();
                item.set_Control(panel);
                base.Items.Insert(index + 1, item);
            }
            ChildBand band2 = base.Designer.SelectedObjects[0] as ChildBand;
            this.Gpe2elutiuL.set_Enabled(!band2.HasRestriction(Restrictions.DontModify));
            this.Gpe2elutiuL.set_Checked(band2.FillUnusedSpace);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hWI2eYLlYcP(object  , EventArgs  )
        {
            foreach (Base base2 in base.Designer.SelectedObjects)
            {
                if ((base2 is ChildBand) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as ChildBand).FillUnusedSpace = this.Gpe2elutiuL.get_Checked();
                }
            }
            base.Change();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Nj62eALquFf(object  , EventArgs  )
        {
            foreach (Base base2 in base.Designer.SelectedObjects)
            {
                if ((base2 is ChildBand) && !base2.HasRestriction(Restrictions.DontModify))
                {
                    (base2 as ChildBand).CompleteToNRows = (int) (  as NumericUpDown).Value;
                }
            }
            base.Change();
        }
    }
}

