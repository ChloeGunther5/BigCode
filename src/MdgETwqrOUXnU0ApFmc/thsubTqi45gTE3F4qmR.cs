namespace MdgETwqrOUXnU0ApFmc
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Design;
    using FastReport.Forms;
    using FastReport.Utils;
    using NsBvDvq9yqqmlar8hD0;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class thsubTqi45gTE3F4qmR : BaseDialogForm
    {
        private IContainer eR42mEZIWFr;
        private ListBox Fy62mUoICXg;
        private Button cB72m9wYH8b;
        private Button jFy2mGmiIOQ;
        private GroupBox lE22m3REg8a;
        private GroupBox HWa2mW49dc2;
        private Button zrk2meZHmKW;
        private Button LSc2mbQJG2b;
        private Button pE12mwalr0W;
        private Label K4f2mhA7bii;
        private DataColumnComboBox raG2mFFTDyJ;
        private Designer wt92mDjo4El;
        private Report en22mqWtgQd;
        private ReportPage Tpj2mKJgClb;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public thsubTqi45gTE3F4qmR(Designer  )
        {
            this.wt92mDjo4El =  ;
            this.en22mqWtgQd =  .ActiveReport;
            this.Tpj2mKJgClb =  .hAp27oTompN().zvj2o2lR4KP() as ReportPage;
            this.rnO2mSVcI5W();
            this.tdL2mCb1hEv();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dbV2mjpsVy9()
        {
            if (base.DialogResult == DialogResult.OK)
            {
                float num = Units.Millimeters * 10f;
                if ((gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.Inches) || (gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.BrR2f22USlx() == PageUnits.HundrethsOfInch))
                {
                    num = Units.Inches * 0.4f;
                }
                GroupHeaderBand band = null;
                DataBand band2 = null;
                int index = -1;
                foreach (BandBase base2 in this.Tpj2mKJgClb.Bands)
                {
                    if (base2 is GroupHeaderBand)
                    {
                        index = base2.ZOrder;
                        band = base2 as GroupHeaderBand;
                        band2 = (base2 as GroupHeaderBand).Bgt2fCLGsVy();
                    }
                    else
                    {
                        if (!(base2 is DataBand))
                        {
                            continue;
                        }
                        index = base2.ZOrder;
                        band2 = base2 as DataBand;
                    }
                    break;
                }
                if (index == -1)
                {
                    band2 = new DataBand {
                        Height = num
                    };
                    index = 0;
                }
                band2.Parent = null;
                Base base3 = null;
                int num3 = 0;
                while (true)
                {
                    if (num3 >= this.Fy62mUoICXg.Items.Count)
                    {
                        if (this.Fy62mUoICXg.Items.Count <= 0)
                        {
                            if (!string.IsNullOrEmpty(band2.Name))
                            {
                                this.Tpj2mKJgClb.Bands.Insert(index, band2);
                            }
                        }
                        else
                        {
                            GroupHeaderBand band4 = this.Fy62mUoICXg.Items[0] as GroupHeaderBand;
                            this.Tpj2mKJgClb.Bands.Insert(index, band4);
                            if (string.IsNullOrEmpty(band4.Bgt2fCLGsVy().Name))
                            {
                                band4.Bgt2fCLGsVy().CreateUniqueName();
                            }
                            for (int i = 0; i < this.Fy62mUoICXg.Items.Count; i++)
                            {
                                GroupHeaderBand band5 = this.Fy62mUoICXg.Items[i] as GroupHeaderBand;
                                if (string.IsNullOrEmpty(band5.Name))
                                {
                                    band5.Height = num;
                                    band5.CreateUniqueName();
                                    TextObject obj2 = new TextObject {
                                        Parent = band5
                                    };
                                    obj2.CreateUniqueName();
                                    obj2.Bounds = new RectangleF(new PointF(0f, 0f), obj2.GetPreferredSize());
                                    obj2.Text = "[" + band5.Condition + "]";
                                    band5.GroupFooter = new GroupFooterBand();
                                    band5.GroupFooter.Height = num;
                                    band5.GroupFooter.CreateUniqueName();
                                }
                            }
                        }
                        if ((band != null) && !this.Fy62mUoICXg.Items.Contains(band))
                        {
                            band.Dispose();
                        }
                        break;
                    }
                    GroupHeaderBand band3 = this.Fy62mUoICXg.Items[num3] as GroupHeaderBand;
                    band3.Parent = base3;
                    band3.Data = (num3 < (this.Fy62mUoICXg.Items.Count - 1)) ? null : band2;
                    base3 = band3;
                    num3++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.eR42mEZIWFr != null))
            {
                this.eR42mEZIWFr.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eSp2m7MIF6a(GroupHeaderBand  )
        {
            if (  != null)
            {
                this.Fy62mUoICXg.Items.Add( );
                this.eSp2m7MIF6a( .NestedGroup);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FZH2mT1p2KQ(object  , EventArgs  )
        {
            object selectedItem = this.Fy62mUoICXg.SelectedItem;
            int selectedIndex = this.Fy62mUoICXg.SelectedIndex;
            this.Fy62mUoICXg.Items.Remove(selectedItem);
            this.Fy62mUoICXg.Items.Insert(selectedIndex - 1, selectedItem);
            this.Fy62mUoICXg.SelectedItem = selectedItem;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jxj2mOlBG8L(object  , EventArgs  )
        {
            if (!string.IsNullOrEmpty(this.raG2mFFTDyJ.Text))
            {
                GroupHeaderBand item = new GroupHeaderBand {
                    Condition = this.raG2mFFTDyJ.Text
                };
                item.SetReport(this.en22mqWtgQd);
                this.Fy62mUoICXg.Items.Add(item);
                this.Fy62mUoICXg.SelectedItem = item;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KgG2m4v4ktP()
        {
            int selectedIndex = this.Fy62mUoICXg.SelectedIndex;
            this.pE12mwalr0W.Enabled = selectedIndex != -1;
            this.LSc2mbQJG2b.Enabled = selectedIndex != -1;
            this.cB72m9wYH8b.Enabled = selectedIndex > 0;
            this.jFy2mGmiIOQ.Enabled = (selectedIndex >= 0) && (selectedIndex < (this.Fy62mUoICXg.Items.Count - 1));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,GroupExpert");
            this.Text = res.Get("");
            this.lE22m3REg8a.Text = res.Get("Condition");
            this.K4f2mhA7bii.Text = res.Get("Hint");
            this.zrk2meZHmKW.Text = res.Get("Add");
            this.HWa2mW49dc2.Text = res.Get("Groups");
            this.pE12mwalr0W.Text = res.Get("Edit");
            this.LSc2mbQJG2b.Text = res.Get("Delete");
            this.cB72m9wYH8b.Image = Res.GetImage(0xd0);
            this.jFy2mGmiIOQ.Image = Res.GetImage(0xd1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MTW2m1ZU4xh(object  , DrawItemEventArgs  )
        {
             .Graphics.FillRectangle((( .State & DrawItemState.Selected) != DrawItemState.None) ? SystemBrushes.Highlight : SystemBrushes.Window, new Rectangle( .Bounds.X + 0x16,  .Bounds.Y,  .Bounds.Width - 0x16,  .Bounds.Height));
            if ( .Index >= 0)
            {
                GroupHeaderBand band = this.Fy62mUoICXg.Items[ .Index] as GroupHeaderBand;
                Image image = RegisteredObjects.H3oIAMctmIp(band).Image;
                 .Graphics.DrawImage(image,  .Bounds.X + 2,  .Bounds.Y);
                TextRenderer.DrawText( .Graphics, band.GetInfoText(),  .Font, new Point( .Bounds.X + 0x18,  .Bounds.Y + (( .Bounds.Height - this.Fy62mUoICXg.ItemHeight) / 2)),  .ForeColor);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rgy2mtKrwyo(object  , EventArgs  )
        {
            this.K4f2mhA7bii.Width = this.lE22m3REg8a.Width - (this.K4f2mhA7bii.Left * 2);
            this.Fy62mUoICXg.Height = (this.HWa2mW49dc2.Height - this.Fy62mUoICXg.Top) - 12;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rnO2mSVcI5W()
        {
            this.Fy62mUoICXg = new ListBox();
            this.cB72m9wYH8b = new Button();
            this.jFy2mGmiIOQ = new Button();
            this.lE22m3REg8a = new GroupBox();
            this.raG2mFFTDyJ = new DataColumnComboBox();
            this.K4f2mhA7bii = new Label();
            this.zrk2meZHmKW = new Button();
            this.HWa2mW49dc2 = new GroupBox();
            this.LSc2mbQJG2b = new Button();
            this.pE12mwalr0W = new Button();
            this.lE22m3REg8a.SuspendLayout();
            this.HWa2mW49dc2.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0xd8, 0xfc);
            base.btnCancel.Location = new Point(0x128, 0xfc);
            this.Fy62mUoICXg.DrawMode = DrawMode.OwnerDrawFixed;
            this.Fy62mUoICXg.FormattingEnabled = true;
            this.Fy62mUoICXg.IntegralHeight = false;
            this.Fy62mUoICXg.Location = new Point(12, 20);
            this.Fy62mUoICXg.Name = "lbGroups";
            this.Fy62mUoICXg.Size = new Size(0xfc, 0x70);
            this.Fy62mUoICXg.TabIndex = 6;
            this.Fy62mUoICXg.DrawItem += new DrawItemEventHandler(this.MTW2m1ZU4xh);
            this.Fy62mUoICXg.SelectedIndexChanged += new EventHandler(this.Xht2mvbNQMm);
            this.cB72m9wYH8b.Location = new Point(0x114, 0x54);
            this.cB72m9wYH8b.Name = "btnUp";
            this.cB72m9wYH8b.Size = new Size(0x18, 0x17);
            this.cB72m9wYH8b.TabIndex = 5;
            this.cB72m9wYH8b.UseVisualStyleBackColor = true;
            this.cB72m9wYH8b.Click += new EventHandler(this.FZH2mT1p2KQ);
            this.jFy2mGmiIOQ.Location = new Point(0x114, 0x6c);
            this.jFy2mGmiIOQ.Name = "btnDown";
            this.jFy2mGmiIOQ.Size = new Size(0x18, 0x17);
            this.jFy2mGmiIOQ.TabIndex = 5;
            this.jFy2mGmiIOQ.UseVisualStyleBackColor = true;
            this.jFy2mGmiIOQ.Click += new EventHandler(this.vna2msfiZvL);
            this.lE22m3REg8a.Controls.Add(this.zrk2meZHmKW);
            this.lE22m3REg8a.Controls.Add(this.raG2mFFTDyJ);
            this.lE22m3REg8a.Controls.Add(this.K4f2mhA7bii);
            this.lE22m3REg8a.Location = new Point(8, 4);
            this.lE22m3REg8a.Name = "gbGroupCondition";
            this.lE22m3REg8a.Size = new Size(0x16c, 0x58);
            this.lE22m3REg8a.TabIndex = 7;
            this.lE22m3REg8a.TabStop = false;
            this.lE22m3REg8a.Text = "Group condition";
            this.raG2mFFTDyJ.Location = new Point(12, 0x34);
            this.raG2mFFTDyJ.Name = "cbxDataColumn";
            this.raG2mFFTDyJ.Size = new Size(0xfc, 0x15);
            this.raG2mFFTDyJ.TabIndex = 5;
            this.K4f2mhA7bii.Location = new Point(12, 20);
            this.K4f2mhA7bii.Name = "lblHint";
            this.K4f2mhA7bii.Size = new Size(0x150, 0x1c);
            this.K4f2mhA7bii.TabIndex = 4;
            this.K4f2mhA7bii.Text = "Select a data column or type an expression, then press \"Add\" button to add a new group.";
            this.zrk2meZHmKW.Location = new Point(0x114, 0x34);
            this.zrk2meZHmKW.Name = "btnAdd";
            this.zrk2meZHmKW.Size = new Size(0x4b, 0x17);
            this.zrk2meZHmKW.TabIndex = 3;
            this.zrk2meZHmKW.Text = "Add";
            this.zrk2meZHmKW.UseVisualStyleBackColor = true;
            this.zrk2meZHmKW.Click += new EventHandler(this.jxj2mOlBG8L);
            this.HWa2mW49dc2.Controls.Add(this.LSc2mbQJG2b);
            this.HWa2mW49dc2.Controls.Add(this.pE12mwalr0W);
            this.HWa2mW49dc2.Controls.Add(this.jFy2mGmiIOQ);
            this.HWa2mW49dc2.Controls.Add(this.Fy62mUoICXg);
            this.HWa2mW49dc2.Controls.Add(this.cB72m9wYH8b);
            this.HWa2mW49dc2.Location = new Point(8, 0x60);
            this.HWa2mW49dc2.Name = "gbGroups";
            this.HWa2mW49dc2.Size = new Size(0x16c, 0x90);
            this.HWa2mW49dc2.TabIndex = 8;
            this.HWa2mW49dc2.TabStop = false;
            this.HWa2mW49dc2.Text = "Groups";
            this.LSc2mbQJG2b.Location = new Point(0x114, 0x30);
            this.LSc2mbQJG2b.Name = "btnDelete";
            this.LSc2mbQJG2b.Size = new Size(0x4b, 0x17);
            this.LSc2mbQJG2b.TabIndex = 8;
            this.LSc2mbQJG2b.Text = "Delete";
            this.LSc2mbQJG2b.UseVisualStyleBackColor = true;
            this.LSc2mbQJG2b.Click += new EventHandler(this.yES2mLOgDN7);
            this.pE12mwalr0W.Location = new Point(0x114, 20);
            this.pE12mwalr0W.Name = "btnEdit";
            this.pE12mwalr0W.Size = new Size(0x4b, 0x17);
            this.pE12mwalr0W.TabIndex = 7;
            this.pE12mwalr0W.Text = "Edit...";
            this.pE12mwalr0W.UseVisualStyleBackColor = true;
            this.pE12mwalr0W.Click += new EventHandler(this.vgE2mNuHVUk);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(380, 0x11c);
            base.Controls.Add(this.HWa2mW49dc2);
            base.Controls.Add(this.lE22m3REg8a);
            base.Name = "GroupExpertForm";
            this.Text = "Group Expert";
            base.Shown += new EventHandler(this.rgy2mtKrwyo);
            base.FormClosed += new FormClosedEventHandler(this.wIs2mRWje0d);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.lE22m3REg8a, 0);
            base.Controls.SetChildIndex(this.HWa2mW49dc2, 0);
            this.lE22m3REg8a.ResumeLayout(false);
            this.HWa2mW49dc2.ResumeLayout(false);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tdL2mCb1hEv()
        {
            this.raG2mFFTDyJ.Report = this.en22mqWtgQd;
            this.Fy62mUoICXg.ItemHeight = FNF0rwJJ4ldsuMELpeu.QudISKcRn2i() + 2;
            foreach (BandBase base2 in this.Tpj2mKJgClb.Bands)
            {
                if (base2 is GroupHeaderBand)
                {
                    this.eSp2m7MIF6a(base2 as GroupHeaderBand);
                    break;
                }
            }
            this.KgG2m4v4ktP();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vgE2mNuHVUk(object  , EventArgs  )
        {
            (this.Fy62mUoICXg.SelectedItem as GroupHeaderBand).InvokeEditor();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vna2msfiZvL(object  , EventArgs  )
        {
            object selectedItem = this.Fy62mUoICXg.SelectedItem;
            int selectedIndex = this.Fy62mUoICXg.SelectedIndex;
            this.Fy62mUoICXg.Items.Remove(selectedItem);
            this.Fy62mUoICXg.Items.Insert(selectedIndex + 1, selectedItem);
            this.Fy62mUoICXg.SelectedItem = selectedItem;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wIs2mRWje0d(object  , FormClosedEventArgs  )
        {
            this.dbV2mjpsVy9();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Xht2mvbNQMm(object  , EventArgs  )
        {
            this.KgG2m4v4ktP();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yES2mLOgDN7(object  , EventArgs  )
        {
            int selectedIndex = this.Fy62mUoICXg.SelectedIndex;
            this.Fy62mUoICXg.Items.RemoveAt(selectedIndex);
            if (selectedIndex >= this.Fy62mUoICXg.Items.Count)
            {
                selectedIndex--;
            }
            if (selectedIndex < 0)
            {
                selectedIndex = 0;
            }
            if (selectedIndex < this.Fy62mUoICXg.Items.Count)
            {
                this.Fy62mUoICXg.SelectedIndex = selectedIndex;
            }
        }
    }
}

