namespace VJJxdEdrBUy1gd7nso7
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using gGdNoUPznEPGgskqNfF;
    using HnPHPTFBk6M5FDeE0yb;
    using NsBvDvq9yqqmlar8hD0;
    using sdEPGuqwKGtAannV6tR;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using yjW0ryqDpFf9gZa9QiD;

    internal class qFbgOpdi6hHQJew3WwL : SplitContainer
    {
        private H9bXI2qujlyaTFP2Sa9 deuwfWtWyt;
        private XkrErlqoLKvjgA0sMeI wdowQZopSE;
        private Button CHIwdA9ld0;
        private Lnwrx0dXvvuL6GUOhcZ NZ3w6rBtcS;
        private TFEpMXPhQPjGb2K5AXP kbNwBCl5U0;
        private k90lmsFeeEX6VpLmpu7 JsVwycMBaG;
        private gUg4C6qLiXjp1Emnhq7 ceGwuWwhwb;
        private ReportPage J3wwrTAXX6;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public qFbgOpdi6hHQJew3WwL(k90lmsFeeEX6VpLmpu7  )
        {
            this.JsVwycMBaG =  ;
            this.J3wwrTAXX6 =  .Page as ReportPage;
            this.ceGwuWwhwb = new gUg4C6qLiXjp1Emnhq7(this.JsVwycMBaG);
            this.ceGwuWwhwb.LocationChanged += new EventHandler(this.h1rwbEj0t7);
            this.deuwfWtWyt = new H9bXI2qujlyaTFP2Sa9( );
            this.deuwfWtWyt.Height = 0x18;
            this.deuwfWtWyt.Dock = DockStyle.Top;
            this.wdowQZopSE = new XkrErlqoLKvjgA0sMeI( );
            this.wdowQZopSE.Dock = DockStyle.Left;
            this.wdowQZopSE.Width = 0x18;
            this.CHIwdA9ld0 = new Button();
            this.CHIwdA9ld0.Location = new Point(4, 4);
            this.CHIwdA9ld0.Size = new Size(0x10, 0x10);
            this.CHIwdA9ld0.FlatStyle = FlatStyle.Flat;
            this.CHIwdA9ld0.FlatAppearance.BorderColor = SystemColors.ButtonFace;
            this.CHIwdA9ld0.FlatAppearance.BorderSize = 0;
            this.CHIwdA9ld0.Cursor = Cursors.Hand;
            this.CHIwdA9ld0.Image = Res.GetImage(0x51);
            this.CHIwdA9ld0.Click += new EventHandler(this.y5UwwTj1UD);
            this.deuwfWtWyt.Controls.Add(this.CHIwdA9ld0);
            this.kbNwBCl5U0 = new TFEpMXPhQPjGb2K5AXP(this.JsVwycMBaG);
            this.kbNwBCl5U0.Dock = DockStyle.Fill;
            this.NZ3w6rBtcS = new Lnwrx0dXvvuL6GUOhcZ(this.ceGwuWwhwb);
            this.NZ3w6rBtcS.Dock = DockStyle.Fill;
            base.Panel1.Controls.Add(this.kbNwBCl5U0);
            Control[] controls = new Control[] { this.NZ3w6rBtcS, this.wdowQZopSE, this.deuwfWtWyt };
            base.Panel2.Controls.AddRange(controls);
            base.Panel1MinSize = 20;
            base.FixedPanel = FixedPanel.Panel1;
            base.SplitterDistance = 120;
            base.SplitterMoved += new SplitterEventHandler(this.AsSwhwrH0Z);
            this.alKweak8C0();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void alKweak8C0()
        {
            this.deuwfWtWyt.Offset = this.ceGwuWwhwb.Left + 0x18;
            this.deuwfWtWyt.Refresh();
            this.wdowQZopSE.Offset = this.ceGwuWwhwb.Top;
            this.wdowQZopSE.Refresh();
            this.kbNwBCl5U0.Offset = this.ceGwuWwhwb.Top;
            this.kbNwBCl5U0.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AsSwhwrH0Z(object  , SplitterEventArgs  )
        {
            this.ceGwuWwhwb.Focus();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void h1rwbEj0t7(object  , EventArgs  )
        {
            this.alKweak8C0();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public gUg4C6qLiXjp1Emnhq7 hXXwPRPmX8() => 
            this.ceGwuWwhwb;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void L9ywFniowg(bool  )
        {
            this.kbNwBCl5U0.Visible =  ;
            base.Panel1Collapsed = ! ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void o26wDl7XrQ()
        {
            this.NZ3w6rBtcS.set_ColorSchemeStyle(UIStyleUtils.GetDotNetBarStyle(this.Designer.UIStyle));
            this.NZ3w6rBtcS.set_Office2007ColorTable(UIStyleUtils.GetOffice2007ColorScheme(this.Designer.UIStyle));
            Color controlColor = UIStyleUtils.GetControlColor(this.Designer.UIStyle);
            this.kbNwBCl5U0.BackColor = controlColor;
            this.deuwfWtWyt.BackColor = controlColor;
            this.wdowQZopSE.BackColor = controlColor;
            this.ceGwuWwhwb.BackColor = controlColor;
            this.BackColor = controlColor;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Refresh()
        {
            base.Refresh();
            this.ceGwuWwhwb.Refresh();
            this.deuwfWtWyt.Refresh();
            this.wdowQZopSE.Refresh();
            this.kbNwBCl5U0.Refresh();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public H9bXI2qujlyaTFP2Sa9 t9kwqsrBc5() => 
            this.deuwfWtWyt;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public XkrErlqoLKvjgA0sMeI wAbwa5yo0C() => 
            this.wdowQZopSE;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void y5UwwTj1UD(object  , EventArgs  )
        {
            gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM = !gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM;
            this.JsVwycMBaG.UpdateContent();
        }

        public TFEpMXPhQPjGb2K5AXP Structure =>
            this.kbNwBCl5U0;

        private FastReport.Design.Designer Designer =>
            this.JsVwycMBaG.Designer;

        private class Lnwrx0dXvvuL6GUOhcZ : PanelX
        {
            private Control SOYwzMn1W7;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public Lnwrx0dXvvuL6GUOhcZ(Control  )
            {
                this.SOYwzMn1W7 =  ;
                base.set_AutoScroll(true);
                base.set_FastScrolling(false);
                base.Controls.Add( );
                 .Resize += new EventHandler(this.VixwJsRwrA);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            protected override void OnPaint(PaintEventArgs  )
            {
                base.OnPaint( );
                ShadowPaintInfo info = new ShadowPaintInfo {
                    Graphics =  .Graphics,
                    Rectangle = this.SOYwzMn1W7.Bounds,
                    Size = 6
                };
                ShadowPainter.Paint2(info);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            protected override void OnScroll(ScrollEventArgs  )
            {
                base.OnScroll( );
                this.yqvwcVKkK3();
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private unsafe void VixwJsRwrA(object  , EventArgs  )
            {
                Size size = new Size(this.SOYwzMn1W7.Width + 10, this.SOYwzMn1W7.Height + 10);
                if (size.Width > base.Width)
                {
                    Size* sizePtr1 = &size;
                    sizePtr1.Height += SystemInformation.HorizontalScrollBarHeight;
                }
                if (size.Height > base.Height)
                {
                    Size* sizePtr2 = &size;
                    sizePtr2.Width += SystemInformation.VerticalScrollBarWidth;
                }
                base.set_AutoScrollMinSize(size);
                base.set_AutoScrollPosition(base.get_AutoScrollPosition());
                this.yqvwcVKkK3();
                this.Refresh();
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void yqvwcVKkK3()
            {
                this.SOYwzMn1W7.Location = new Point(base.get_AutoScrollPosition().X, base.get_AutoScrollPosition().Y);
            }
        }
    }
}

