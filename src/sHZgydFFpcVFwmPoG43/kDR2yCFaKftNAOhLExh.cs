namespace sHZgydFFpcVFwmPoG43
{
    using AkJxjfFRFK77MX6Nb1R;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using fOKj5kFT0dZy86UMmWO;
    using i1xUxdFvd6kR5ba5GYF;
    using RJHyiNFfb0dd8Ekivgx;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class kDR2yCFaKftNAOhLExh : UserControl
    {
        private TabStrip RNlIAKMxJP7;
        private List<KV3uo5FJFJ1kg7E7nl1> GCmIAawy2ls = new List<KV3uo5FJFJ1kg7E7nl1>();
        private Panel rMfIAmKrRKX;
        private Label oEtIA06VSNR;
        private TrackBar nXpIAPVSbMG;
        private System.Drawing.Color eqUIAHaLxee;
        private EventHandler hEyIAxSkPmQ;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public kDR2yCFaKftNAOhLExh()
        {
            KV3uo5FJFJ1kg7E7nl1[] collection = new KV3uo5FJFJ1kg7E7nl1[] { new eifTsMF2X1MECnMOZ6H(this), new kvojQFFyunGZpVm2ASE(this), new OKTur6F7MqUX4xM1huS(this) };
            this.GCmIAawy2ls.AddRange(collection);
            this.RNlIAKMxJP7 = new TabStrip();
            this.RNlIAKMxJP7.set_CanReorderTabs(false);
            this.RNlIAKMxJP7.get_Tabs().Add(new TabItem());
            this.RNlIAKMxJP7.get_Tabs().Add(new TabItem());
            this.RNlIAKMxJP7.get_Tabs().Add(new TabItem());
            this.RNlIAKMxJP7.add_SelectedTabChanged(new TabStrip.SelectedTabChangedEventHandler(this, this.wVGIA3U00PK));
            this.RNlIAKMxJP7.Height = 0x19;
            this.RNlIAKMxJP7.Dock = DockStyle.Top;
            this.RNlIAKMxJP7.set_TabAlignment(2);
            this.RNlIAKMxJP7.set_ShowFocusRectangle(false);
            this.oEtIA06VSNR = new Label();
            this.oEtIA06VSNR.AutoSize = true;
            this.nXpIAPVSbMG = new TrackBar();
            this.nXpIAPVSbMG.Minimum = 0;
            this.nXpIAPVSbMG.Maximum = 0xff;
            this.nXpIAPVSbMG.TickStyle = TickStyle.None;
            this.nXpIAPVSbMG.AutoSize = false;
            this.rMfIAmKrRKX = new Panel();
            Control[] controls = new Control[] { this.oEtIA06VSNR, this.nXpIAPVSbMG };
            this.rMfIAmKrRKX.Controls.AddRange(controls);
            Control[] controlArray2 = new Control[] { this.RNlIAKMxJP7, this.rMfIAmKrRKX };
            base.Controls.AddRange(controlArray2);
            foreach (KV3uo5FJFJ1kg7E7nl1 kvuofjfjkgenl in this.GCmIAawy2ls)
            {
                base.Controls.Add(kvuofjfjkgenl);
            }
            this.fXkIAeI1qiv();
            base.Size = new Size(0xc5, 0x113);
            this.tJYIAbxMLUx(Config.UIStyle);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void fXkIAeI1qiv()
        {
            MyRes res = new MyRes("Designer,ColorSelector");
            this.RNlIAKMxJP7.get_Tabs().get_Item(0).set_Text(res.Get("CustomColors"));
            this.RNlIAKMxJP7.get_Tabs().get_Item(1).set_Text(res.Get("WebColors"));
            this.RNlIAKMxJP7.get_Tabs().get_Item(2).set_Text(res.Get("SystemColors"));
            this.oEtIA06VSNR.Text = res.Get("Transparency");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnResize(EventArgs  )
        {
            base.OnResize( );
            foreach (KV3uo5FJFJ1kg7E7nl1 kvuofjfjkgenl in this.GCmIAawy2ls)
            {
                kvuofjfjkgenl.Location = new Point(0, this.RNlIAKMxJP7.Height);
                kvuofjfjkgenl.Size = new Size(base.Width, (base.Height - this.RNlIAKMxJP7.Height) - 0x17);
            }
            this.rMfIAmKrRKX.Location = new Point(0, base.Height - 0x17);
            this.rMfIAmKrRKX.Size = new Size(base.Width, 0x17);
            this.oEtIA06VSNR.Location = new Point(4, 4);
            this.nXpIAPVSbMG.Location = new Point(this.oEtIA06VSNR.Width + 4, 4);
            this.nXpIAPVSbMG.Size = new Size((base.Width - this.nXpIAPVSbMG.Left) - 3, 0x13);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OsSIADKfsBS(EventHandler  )
        {
            EventHandler hEyIAxSkPmQ = this.hEyIAxSkPmQ;
            while (true)
            {
                EventHandler comparand = hEyIAxSkPmQ;
                EventHandler handler3 = comparand -  ;
                hEyIAxSkPmQ = Interlocked.CompareExchange<EventHandler>(ref this.hEyIAxSkPmQ, handler3, comparand);
                if (ReferenceEquals(hEyIAxSkPmQ, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void pEAIAFmZBBY(EventHandler  )
        {
            EventHandler hEyIAxSkPmQ = this.hEyIAxSkPmQ;
            while (true)
            {
                EventHandler comparand = hEyIAxSkPmQ;
                EventHandler handler3 = comparand +  ;
                hEyIAxSkPmQ = Interlocked.CompareExchange<EventHandler>(ref this.hEyIAxSkPmQ, handler3, comparand);
                if (ReferenceEquals(hEyIAxSkPmQ, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void tJYIAbxMLUx(UIStyle  )
        {
            eTabStripStyle style = UIStyleUtils.GetTabStripStyle1( );
            if (style == 6)
            {
                style = 4;
            }
            this.RNlIAKMxJP7.set_Style(style);
            System.Drawing.Color controlColor = UIStyleUtils.GetControlColor( );
            this.rMfIAmKrRKX.BackColor = controlColor;
            this.BackColor = controlColor;
            this.RNlIAKMxJP7.BackColor = controlColor;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wVGIA3U00PK(object  , TabStripTabChangedEventArgs  )
        {
            Control objA = this.GCmIAawy2ls[this.RNlIAKMxJP7.get_SelectedTabIndex()];
            foreach (KV3uo5FJFJ1kg7E7nl1 kvuofjfjkgenl in this.GCmIAawy2ls)
            {
                kvuofjfjkgenl.Visible = ReferenceEquals(objA, kvuofjfjkgenl);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void zrxIAWKXYOl(System.Drawing.Color  )
        {
            int num = this.nXpIAPVSbMG.Value;
            this.eqUIAHaLxee = (num != 0xff) ? ((num != 0) ? System.Drawing.Color.FromArgb(0xff - num,  ) :  ) : System.Drawing.Color.Transparent;
            if (this.hEyIAxSkPmQ != null)
            {
                this.hEyIAxSkPmQ(this, EventArgs.Empty);
            }
        }

        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.eqUIAHaLxee;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                if (value.A == 0)
                {
                    value = System.Drawing.Color.Transparent;
                }
                this.eqUIAHaLxee = value;
                if (this.GCmIAawy2ls[1].SelectColor(value))
                {
                    this.RNlIAKMxJP7.set_SelectedTabIndex(1);
                }
                else if (this.GCmIAawy2ls[2].SelectColor(value))
                {
                    this.RNlIAKMxJP7.set_SelectedTabIndex(2);
                }
                else
                {
                    this.GCmIAawy2ls[0].SelectColor(value);
                    this.RNlIAKMxJP7.set_SelectedTabIndex(0);
                }
                if (value.A == 0)
                {
                    this.nXpIAPVSbMG.Value = 0;
                }
                else
                {
                    this.nXpIAPVSbMG.Value = 0xff - value.A;
                }
            }
        }
    }
}

