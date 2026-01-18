namespace FastReport.Design.ToolWindows
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.DevComponents.DotNetBar.Controls;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using ORHOkkHwjWkIqZa3x5e;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    public class PropertiesWindow : ToolWindowBase
    {
        private bool kR12OliVNgA;
        private wU9gMoHofwQfPUKlBtk H1D2OkjCl8E;
        private ComboBoxEx Bve2O8nInvV;
        private Bar xjI2O54Kv2d;
        private ButtonItem T8j2OnRZYtA;
        private ButtonItem rya2OX5cQBR;
        private ButtonItem YkD2OMjmbTL;
        private ButtonItem LWb2OiV3cII;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public PropertiesWindow(Designer designer) : base(designer)
        {
            this.set_Name("PropertiesWindow");
            base.set_Image(Res.GetImage(0x44));
            this.Bve2O8nInvV = new ComboBoxEx();
            this.Bve2O8nInvV.Dock = DockStyle.Top;
            this.Bve2O8nInvV.set_DisableInternalDrawing(true);
            this.Bve2O8nInvV.DropDownStyle = ComboBoxStyle.DropDownList;
            this.Bve2O8nInvV.DrawMode = DrawMode.OwnerDrawFixed;
            this.Bve2O8nInvV.ItemHeight = FNF0rwJJ4ldsuMELpeu.QudISKcRn2i() + 2;
            this.Bve2O8nInvV.DrawItem += new DrawItemEventHandler(this.mWj21zhvUwY);
            this.Bve2O8nInvV.SelectedValueChanged += new EventHandler(this.HcS2OZrRHX6);
            this.xjI2O54Kv2d = new Bar();
            this.xjI2O54Kv2d.Dock = DockStyle.Top;
            this.xjI2O54Kv2d.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.xjI2O54Kv2d.set_RoundCorners(false);
            this.T8j2OnRZYtA = new ButtonItem();
            this.T8j2OnRZYtA.set_AutoCheckOnClick(true);
            this.T8j2OnRZYtA.set_OptionGroup("1");
            this.T8j2OnRZYtA.set_Image(Res.GetImage(0x45));
            this.T8j2OnRZYtA.add_Click(new EventHandler(this.L172OgDtoQh));
            this.rya2OX5cQBR = new ButtonItem();
            this.rya2OX5cQBR.set_AutoCheckOnClick(true);
            this.rya2OX5cQBR.set_OptionGroup("1");
            this.rya2OX5cQBR.set_Image(Res.GetImage(0x43));
            this.rya2OX5cQBR.add_Click(new EventHandler(this.L172OgDtoQh));
            this.YkD2OMjmbTL = new ButtonItem();
            this.YkD2OMjmbTL.set_BeginGroup(true);
            this.YkD2OMjmbTL.set_AutoCheckOnClick(true);
            this.YkD2OMjmbTL.set_OptionGroup("2");
            this.YkD2OMjmbTL.set_Checked(true);
            this.YkD2OMjmbTL.set_Image(Res.GetImage(0x4e));
            this.YkD2OMjmbTL.add_Click(new EventHandler(this.L242OVtbbFw));
            this.LWb2OiV3cII = new ButtonItem();
            this.LWb2OiV3cII.set_AutoCheckOnClick(true);
            this.LWb2OiV3cII.set_OptionGroup("2");
            this.LWb2OiV3cII.set_Image(Res.GetImage(0x4f));
            this.LWb2OiV3cII.add_Click(new EventHandler(this.GWO2Oow6AUu));
            ButtonItem[] itemArray = new ButtonItem[] { this.T8j2OnRZYtA, this.rya2OX5cQBR, this.YkD2OMjmbTL, this.LWb2OiV3cII };
            this.xjI2O54Kv2d.get_Items().AddRange(itemArray);
            this.H1D2OkjCl8E = new wU9gMoHofwQfPUKlBtk();
            this.H1D2OkjCl8E.Dock = DockStyle.Fill;
            this.H1D2OkjCl8E.Clg2giniaIS = true;
            this.H1D2OkjCl8E.ToolbarVisible = false;
            this.H1D2OkjCl8E.PropertyValueChanged += new PropertyValueChangedEventHandler(this.TA52O2eK6V1);
            base.Shortcut = 0x73;
            base.ParentControl.VisibleChanged += new EventHandler(this.zua2OIJQF6P);
            Control[] controls = new Control[] { this.H1D2OkjCl8E, this.xjI2O54Kv2d, this.Bve2O8nInvV };
            base.ParentControl.Controls.AddRange(controls);
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ASE2OASKi7m(char  )
        {
            this.H1D2OkjCl8E.Focus();
            MIi2OYDxyvD(this.H1D2OkjCl8E.ActiveControl.Handle, 0x102,  , IntPtr.Zero);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Gnp2OpAEpbF(Base  , SortedList<string, Base> BMT6QF6OisJWmK0ms1B)
        {
            string key = (  is Report) ? "" :  .Name;
            if (!BMT6QF6OisJWmK0ms1B.ContainsKey(key))
            {
                BMT6QF6OisJWmK0ms1B.Add(key,  );
            }
            if ( .HasFlag(Flags.CanShowChildrenInReportTree))
            {
                foreach (Base base2 in  .ChildObjects)
                {
                    this.Gnp2OpAEpbF(base2, BMT6QF6OisJWmK0ms1B);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void GWO2Oow6AUu(object  , EventArgs  )
        {
            this.H1D2OkjCl8E.EuM2g7mwkpv(1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HcS2OZrRHX6(object  , EventArgs  )
        {
            if (!this.kR12OliVNgA)
            {
                Base selectedItem = this.Bve2O8nInvV.SelectedItem as Base;
                if (!(selectedItem is Report) && (base.Designer.hAp27oTompN() != null))
                {
                    this.kR12OliVNgA = true;
                    base.Designer.hAp27oTompN().UDg2oIGp3vV(selectedItem.Page);
                    this.kR12OliVNgA = false;
                }
                if (base.Designer.SelectedObjects != null)
                {
                    base.Designer.SelectedObjects.Clear();
                    base.Designer.SelectedObjects.Add(selectedItem);
                    base.Designer.SelectionChanged(null);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void L172OgDtoQh(object  , EventArgs  )
        {
            this.H1D2OkjCl8E.PropertySort = this.T8j2OnRZYtA.get_Checked() ? PropertySort.Categorized : PropertySort.Alphabetical;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void L242OVtbbFw(object  , EventArgs  )
        {
            this.H1D2OkjCl8E.EuM2g7mwkpv(0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            this.set_Text(Res.Get("Designer,ToolWindow,Properties"));
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Lock()
        {
            base.Lock();
            this.H1D2OkjCl8E.SelectedObjects = null;
        }

        [DllImport("user32.dll", EntryPoint="SendMessage", CharSet=CharSet.Auto)]
        internal static extern int MIi2OYDxyvD(IntPtr  , int  , int  , IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private void mWj21zhvUwY(object  , DrawItemEventArgs  )
        {
             .DrawBackground();
            Graphics dc =  .Graphics;
            if ( .Index < 0)
            {
                SelectedObjectCollection selectedObjects = base.Designer.SelectedObjects;
                TextRenderer.DrawText(dc, (selectedObjects.Count == 0) ? "" : ((selectedObjects.Count > 1) ? string.Format(Res.Get("Designer,ToolWindow,Properties,NObjectsSelected"), selectedObjects.Count) : selectedObjects[0].Name),  .Font, new Point( .Bounds.X,  .Bounds.Y),  .ForeColor);
            }
            else
            {
                Base base2 = this.Bve2O8nInvV.get_Items()[ .Index] as Base;
                using (Font font = new Font( .Font, FontStyle.Bold))
                {
                    SizeF ef = (SizeF) TextRenderer.MeasureText(base2.Name, font);
                    if (base2 is Report)
                    {
                        TextRenderer.DrawText(dc, base2.ClassName, font, new Point( .Bounds.X,  .Bounds.Y),  .ForeColor);
                    }
                    else
                    {
                        TextRenderer.DrawText(dc, base2.Name, font,  .Bounds,  .ForeColor, TextFormatFlags.VerticalCenter);
                        TextRenderer.DrawText(dc, base2.ClassName,  .Font, new Rectangle( .Bounds.X + ((int) ef.Width),  .Bounds.Y,  .Bounds.Width - ((int) ef.Width),  .Bounds.Height),  .ForeColor, TextFormatFlags.VerticalCenter);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void RestoreState()
        {
            XmlItem item = Config.Root.FindItem("Designer").FindItem(this.get_Name());
            this.H1D2OkjCl8E.PropertySort = (item.GetProp("Sort") == "Alphabetical") ? PropertySort.Alphabetical : PropertySort.CategorizedAlphabetical;
            this.T8j2OnRZYtA.set_Checked(this.H1D2OkjCl8E.PropertySort == PropertySort.CategorizedAlphabetical);
            this.rya2OX5cQBR.set_Checked(!this.T8j2OnRZYtA.get_Checked());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SaveState()
        {
            Config.Root.FindItem("Designer").FindItem(this.get_Name()).SetProp("Sort", this.H1D2OkjCl8E.PropertySort.ToString());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SelectionChanged()
        {
            if (!this.kR12OliVNgA)
            {
                this.kR12OliVNgA = true;
                int num = this.H1D2OkjCl8E.Ddj2gSt5L39();
                try
                {
                    if ((base.Designer.SelectedObjects != null) && (base.Designer.SelectedObjects.Count == 1))
                    {
                        this.Bve2O8nInvV.SelectedIndex = this.Bve2O8nInvV.get_Items().IndexOf(base.Designer.SelectedObjects[0]);
                        this.Bve2O8nInvV.Refresh();
                        this.H1D2OkjCl8E.SelectedObjects = base.Designer.SelectedObjects.ToArray();
                    }
                    else
                    {
                        this.Bve2O8nInvV.SelectedItem = null;
                        this.H1D2OkjCl8E.SelectedObjects = base.Designer.SelectedObjects?.ToArray();
                        this.Bve2O8nInvV.Refresh();
                    }
                }
                finally
                {
                    this.kR12OliVNgA = false;
                    if (num == 1)
                    {
                        ContainerControl designer = base.Designer;
                        while (true)
                        {
                            if (!(designer.ActiveControl is ContainerControl))
                            {
                                this.H1D2OkjCl8E.EuM2g7mwkpv(num);
                                if (designer != null)
                                {
                                    designer.Focus();
                                }
                                break;
                            }
                            designer = designer.ActiveControl as ContainerControl;
                        }
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TA52O2eK6V1(object  , PropertyValueChangedEventArgs  )
        {
            base.Designer.SetModified(null, "Change");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateContent()
        {
            this.Bve2O8nInvV.BeginUpdate();
            try
            {
                this.Bve2O8nInvV.get_Items().Clear();
                if (base.Designer.ActiveReport != null)
                {
                    Report report = base.Designer.ActiveReport.Report;
                    SortedList<string, Base> list = new SortedList<string, Base>();
                    this.Gnp2OpAEpbF(report, list);
                    foreach (Base base2 in list.Values)
                    {
                        this.Bve2O8nInvV.get_Items().Add(base2);
                    }
                }
                this.SelectionChanged();
            }
            finally
            {
                this.Bve2O8nInvV.EndUpdate();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateUIStyle()
        {
            base.UpdateUIStyle();
            this.xjI2O54Kv2d.set_Style(UIStyleUtils.GetDotNetBarStyle(base.Designer.UIStyle));
            this.Bve2O8nInvV.set_Style(this.xjI2O54Kv2d.get_Style());
            Color controlColor = UIStyleUtils.GetControlColor(base.Designer.UIStyle);
            this.H1D2OkjCl8E.BackColor = controlColor;
            this.H1D2OkjCl8E.LineColor = controlColor;
            this.H1D2OkjCl8E.HelpBackColor = controlColor;
            base.ParentControl.BackColor = controlColor;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zua2OIJQF6P(object  , EventArgs  )
        {
            this.H1D2OkjCl8E.Clg2giniaIS = true;
        }
    }
}

