namespace YJNWm0HiYlPGhEVslCN
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class alFxqCHUQ4ypEDOoy0W : ItemContainer
    {
        private bool u6k2gRnwjP1;
        protected Designer LG72gCq7It7;
        protected ButtonItem OhO2gjV8tSI;
        protected ListBox QCq2gEDNZT1;
        protected Label njF2gUkxv5k;
        protected ControlContainerItem HQL2g9NhuWS;
        protected ControlContainerItem ERm2gGa6U5F;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public alFxqCHUQ4ypEDOoy0W(Designer  , ButtonItem  )
        {
            this.LG72gCq7It7 =  ;
            this.OhO2gjV8tSI =  ;
            this.set_LayoutOrientation(1);
             .set_PopupType(1);
             .get_SubItems().Add(this);
             .add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.dtH2gtlW2di));
            this.QCq2gEDNZT1 = new ListBox();
            this.QCq2gEDNZT1.Size = new Size(150, 200);
            this.QCq2gEDNZT1.BorderStyle = BorderStyle.None;
            this.QCq2gEDNZT1.SelectionMode = SelectionMode.MultiSimple;
            this.QCq2gEDNZT1.MouseMove += new MouseEventHandler(this.kAQ2gL7gB1U);
            this.QCq2gEDNZT1.MouseDown += new MouseEventHandler(this.AcK2gT6tbBE);
            this.HQL2g9NhuWS = new ControlContainerItem();
            this.HQL2g9NhuWS.set_Control(this.QCq2gEDNZT1);
            this.get_SubItems().Add(this.HQL2g9NhuWS);
            this.njF2gUkxv5k = new Label();
            this.njF2gUkxv5k.AutoSize = false;
            this.njF2gUkxv5k.Size = new Size(150, 30);
            this.njF2gUkxv5k.TextAlign = ContentAlignment.MiddleCenter;
            this.njF2gUkxv5k.BackColor = Color.Transparent;
            this.ERm2gGa6U5F = new ControlContainerItem();
            this.ERm2gGa6U5F.set_Control(this.njF2gUkxv5k);
            this.get_SubItems().Add(this.ERm2gGa6U5F);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AcK2gT6tbBE(object  , MouseEventArgs  )
        {
            int num = this.QCq2gEDNZT1.SelectedItems.Count + 1;
            this.OhO2gjV8tSI.ClosePopup();
            this.DoUndoRedo(num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void DoUndoRedo(int  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dtH2gtlW2di(object  , PopupOpenEventArgs  )
        {
            this.PopulateItems();
            this.UfJ2gsjubpl();
            this.lw52gNlE6QE(0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kAQ2gL7gB1U(object  , MouseEventArgs  )
        {
            int num = this.QCq2gEDNZT1.IndexFromPoint( .X,  .Y);
            this.lw52gNlE6QE(num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lw52gNlE6QE(int  )
        {
            if (!this.u6k2gRnwjP1)
            {
                this.u6k2gRnwjP1 = true;
                int topIndex = this.QCq2gEDNZT1.TopIndex;
                this.QCq2gEDNZT1.BeginUpdate();
                this.QCq2gEDNZT1.SelectedIndices.Clear();
                if (this.QCq2gEDNZT1.Items.Count > 0)
                {
                    for (int i =  ; i >= 0; i--)
                    {
                        this.QCq2gEDNZT1.SelectedIndices.Add(i);
                    }
                }
                this.QCq2gEDNZT1.TopIndex = topIndex;
                this.QCq2gEDNZT1.EndUpdate();
                this.UpdateLabel();
                this.u6k2gRnwjP1 = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void PopulateItems()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UfJ2gsjubpl()
        {
            float num = FNF0rwJJ4ldsuMELpeu.dOFISsYl01Y(string.Format(Res.Get("Designer,UndoRedo,UndoN"), (int) 100), this.njF2gUkxv5k.Font).Width + 10f;
            for (int i = 0; i < this.QCq2gEDNZT1.Items.Count; i++)
            {
                string str = (string) this.QCq2gEDNZT1.Items[i];
                SizeF ef2 = FNF0rwJJ4ldsuMELpeu.dOFISsYl01Y(str, this.QCq2gEDNZT1.Font);
                float width = ef2.Width;
                if (width > num)
                {
                    num = width;
                }
            }
            float num4 = ((this.QCq2gEDNZT1.Items.Count > 10) ? 10 : this.QCq2gEDNZT1.Items.Count) * this.QCq2gEDNZT1.ItemHeight;
            this.HQL2g9NhuWS.set_Size(new Size(((int) num) + 10, (int) num4));
            this.njF2gUkxv5k.Size = new Size(((int) num) + 10, 20);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void UpdateLabel()
        {
        }
    }
}

