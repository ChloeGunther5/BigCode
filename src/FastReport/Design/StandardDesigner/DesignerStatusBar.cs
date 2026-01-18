namespace FastReport.Design.StandardDesigner
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Forms;
    using FastReport.Utils;
    using HnPHPTFBk6M5FDeE0yb;
    using NsBvDvq9yqqmlar8hD0;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class DesignerStatusBar : Bar, IDesignerPlugin
    {
        private FastReport.Design.Designer TxC2cWNDLbX;
        private LabelItem J2W2cetjA8P;
        private LabelItem vM22cbj1b8L;
        private LabelItem lXJ2cwWjpoA;
        private ItemContainer DcM2chUXjqV;
        private ItemContainer U6q2cFvbd69;
        private ButtonItem OlW2cDMw42k;
        private ButtonItem uGO2cqxHisj;
        private ButtonItem OPb2cKBLt9I;
        private SliderItem zbR2caTUNlq;
        private bool PdO2cma5Pep;
        private Timer lDQ2c0BnGGg;
        private float HaK2cPUYaPa;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DesignerStatusBar(FastReport.Design.Designer designer)
        {
            base.set_Name("StatusBar");
            this.TxC2cWNDLbX = designer;
            base.set_BarType(2);
            base.set_GrabHandleStyle(9);
            this.Font = FNF0rwJJ4ldsuMELpeu.wwSISDcYX9q();
            base.set_PaddingBottom(2);
            base.set_PaddingTop(3);
            this.J2W2cetjA8P = new LabelItem();
            this.J2W2cetjA8P.set_Image(Res.GetImage(0x3e));
            this.J2W2cetjA8P.set_Width(160);
            this.J2W2cetjA8P.set_Height(0x13);
            this.vM22cbj1b8L = new LabelItem();
            this.vM22cbj1b8L.set_Image(Res.GetImage(0x3f));
            this.vM22cbj1b8L.set_Width(160);
            this.vM22cbj1b8L.set_Height(0x13);
            this.lXJ2cwWjpoA = new LabelItem();
            this.lXJ2cwWjpoA.set_Height(0x13);
            this.lXJ2cwWjpoA.set_Stretch(true);
            this.lXJ2cwWjpoA.set_EnableMarkup(false);
            this.DcM2chUXjqV = new ItemContainer();
            this.DcM2chUXjqV.get_BackgroundStyle().set_Class("Office2007StatusBarBackground2");
            this.U6q2cFvbd69 = new ItemContainer();
            this.U6q2cFvbd69.set_BeginGroup(true);
            this.U6q2cFvbd69.set_VerticalItemAlignment(1);
            this.OlW2cDMw42k = new ButtonItem();
            this.OlW2cDMw42k.set_Image(ResourceLoader.GetBitmap("ZoomPageWidth.png"));
            this.OlW2cDMw42k.add_Click(new EventHandler(this.wWa2csWSFpe));
            this.uGO2cqxHisj = new ButtonItem();
            this.uGO2cqxHisj.set_Image(ResourceLoader.GetBitmap("ZoomWholePage.png"));
            this.uGO2cqxHisj.add_Click(new EventHandler(this.DaG2ctnICmD));
            this.OPb2cKBLt9I = new ButtonItem();
            this.OPb2cKBLt9I.set_Image(ResourceLoader.GetBitmap("Zoom100.png"));
            this.OPb2cKBLt9I.add_Click(new EventHandler(this.yPt2cR7Udc2));
            BaseItem[] itemArray = new BaseItem[] { this.OlW2cDMw42k, this.uGO2cqxHisj, this.OPb2cKBLt9I };
            this.U6q2cFvbd69.get_SubItems().AddRange(itemArray);
            this.zbR2caTUNlq = new SliderItem();
            this.zbR2caTUNlq.set_Maximum(200);
            this.zbR2caTUNlq.set_Step(5);
            this.zbR2caTUNlq.set_Text("100%");
            this.zbR2caTUNlq.set_Value(100);
            this.zbR2caTUNlq.set_Width(120);
            this.zbR2caTUNlq.add_ValueChanged(new EventHandler(this.v5x2cCtsnht));
            BaseItem[] itemArray2 = new BaseItem[] { this.U6q2cFvbd69, this.zbR2caTUNlq };
            this.DcM2chUXjqV.get_SubItems().AddRange(itemArray2);
            BaseItem[] itemArray3 = new BaseItem[] { this.J2W2cetjA8P, this.vM22cbj1b8L, this.lXJ2cwWjpoA, this.DcM2chUXjqV };
            base.get_Items().AddRange(itemArray3);
            this.Dock = DockStyle.Bottom;
            this.TxC2cWNDLbX.Controls.Add(this);
            this.lDQ2c0BnGGg = new Timer();
            this.lDQ2c0BnGGg.Interval = 50;
            this.lDQ2c0BnGGg.Tick += new EventHandler(this.dhT2cjpq1Rj);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private gUg4C6qLiXjp1Emnhq7 a4B2cGTQvuL() => 
            ((this.TxC2cWNDLbX.hAp27oTompN() == null) || !(this.TxC2cWNDLbX.hAp27oTompN().JoW2oV4eio0() is k90lmsFeeEX6VpLmpu7)) ? null : (this.Designer.hAp27oTompN().JoW2oV4eio0() as k90lmsFeeEX6VpLmpu7).YRsIlePsjST();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DaG2ctnICmD(object  , EventArgs  )
        {
            if (this.a4B2cGTQvuL() != null)
            {
                this.a4B2cGTQvuL().Bmm2Kk0sChw();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dhT2cjpq1Rj(object  , EventArgs  )
        {
            this.lDQ2c0BnGGg.Stop();
            this.Zoom = this.HaK2cPUYaPa;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dOw2cTQFxtv()
        {
            this.PdO2cma5Pep = true;
            int num = (int) (this.Zoom * 100f);
            this.zbR2caTUNlq.set_Text(num.ToString() + "%");
            if (num < 100)
            {
                num = (int) Math.Round((double) (((float) (num - 0x19)) / 0.75f));
            }
            else if (num > 100)
            {
                num = ((num - 100) / 4) + 100;
            }
            this.zbR2caTUNlq.set_Value(num);
            this.PdO2cma5Pep = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DesignerOptionsPage GetOptionsPage() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Localize()
        {
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Lock()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RestoreState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SaveState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SelectionChanged()
        {
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Unlock()
        {
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateContent()
        {
            this.dOw2cTQFxtv();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateLocationAndSize(string location, string size)
        {
            this.J2W2cetjA8P.set_Visible(!string.IsNullOrEmpty(location));
            this.J2W2cetjA8P.set_Text(location);
            this.vM22cbj1b8L.set_Visible(!string.IsNullOrEmpty(size));
            this.vM22cbj1b8L.set_Text(size);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateText(string s)
        {
            SelectedObjectCollection selectedObjects = this.TxC2cWNDLbX.SelectedObjects;
            string str = (selectedObjects.Count == 0) ? "" : ((selectedObjects.Count > 1) ? string.Format(Res.Get("Designer,ToolWindow,Properties,NObjectsSelected"), selectedObjects.Count) : selectedObjects[0].Name);
            if (!string.IsNullOrEmpty(s))
            {
                str = str + ":  " + s.Replace('\r', ' ').Replace('\n', ' ');
            }
            this.lXJ2cwWjpoA.set_Text(str);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateUIStyle()
        {
            base.set_Style(UIStyleUtils.GetDotNetBarStyle(this.Designer.UIStyle));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void v5x2cCtsnht(object  , EventArgs  )
        {
            if (!this.PdO2cma5Pep)
            {
                int num = this.zbR2caTUNlq.get_Value();
                num = (num >= 100) ? (((num - 100) * 4) + 100) : (((int) Math.Round((double) (num * 0.75f))) + 0x19);
                this.zbR2caTUNlq.set_Text(num.ToString() + "%");
                this.HaK2cPUYaPa = ((float) num) / 100f;
                this.lDQ2c0BnGGg.Start();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wWa2csWSFpe(object  , EventArgs  )
        {
            if (this.a4B2cGTQvuL() != null)
            {
                this.a4B2cGTQvuL().lPE2Kl4ZYIE();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yPt2cR7Udc2(object  , EventArgs  )
        {
            if (this.a4B2cGTQvuL() != null)
            {
                this.Zoom = 1f;
            }
        }

        private FastReport.Design.Designer Designer =>
            this.TxC2cWNDLbX;

        private float Zoom
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                gUg4C6qLiXjp1Emnhq7.S7O2KhZ3uqx;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (this.a4B2cGTQvuL() != null)
                {
                    this.a4B2cGTQvuL().Vy62Kpe60IT(value);
                }
            }
        }

        public string PluginName =>
            base.get_Name();
    }
}

