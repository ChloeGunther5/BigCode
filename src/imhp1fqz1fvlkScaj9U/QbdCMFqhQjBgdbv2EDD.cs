namespace imhp1fqz1fvlkScaj9U
{
    using FastReport;
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Threading;

    internal class QbdCMFqhQjBgdbv2EDD : ButtonItem
    {
        private FastReport.LineStyle NeQ2HQbw82p;
        private ItemContainer i7s2HdjGbrF;
        private EventHandler ssH2H6Wu6qj;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public QbdCMFqhQjBgdbv2EDD()
        {
            this.set_AutoExpandOnClick(true);
            this.set_PopupType(1);
            this.rhB2HmFiUJ8();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void BMp2HxNCC7g(EventHandler  )
        {
            EventHandler objA = this.ssH2H6Wu6qj;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.ssH2H6Wu6qj, handler3, comparand);
                if (object.ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hV92HKydN34(FastReport.LineStyle  )
        {
            ButtonItem item = new ButtonItem();
            Bitmap image = new Bitmap(0x58, 14);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                using (Pen pen = new Pen(Color.Black, 2f))
                {
                    DashStyle[] styleArray2 = new DashStyle[6];
                    styleArray2[1] = DashStyle.Dash;
                    styleArray2[2] = DashStyle.Dot;
                    styleArray2[3] = DashStyle.DashDot;
                    styleArray2[4] = DashStyle.DashDotDot;
                    pen.DashStyle = styleArray2[(int)  ];
                    if (  == FastReport.LineStyle.Double)
                    {
                        pen.Width = 5f;
                        pen.CompoundArray = new float[] { 0f, 0.4f, 0.6f, 1f };
                    }
                    graphics.DrawLine(pen, 4, 7, 0x54, 7);
                }
            }
            item.set_Image(image);
            item.set_Tag( );
            item.add_Click(new EventHandler(this.jdI2HafNumP));
            this.i7s2HdjGbrF.get_SubItems().Add(item);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void jdI2HafNumP(object  , EventArgs  )
        {
            this.NeQ2HQbw82p = (FastReport.LineStyle) (  as ButtonItem).get_Tag();
            if (this.ssH2H6Wu6qj != null)
            {
                this.ssH2H6Wu6qj(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rhB2HmFiUJ8()
        {
            this.i7s2HdjGbrF = new ItemContainer();
            this.i7s2HdjGbrF.set_LayoutOrientation(1);
            this.get_SubItems().Add(this.i7s2HdjGbrF);
            this.hV92HKydN34(FastReport.LineStyle.Solid);
            this.hV92HKydN34(FastReport.LineStyle.Dash);
            this.hV92HKydN34(FastReport.LineStyle.Dot);
            this.hV92HKydN34(FastReport.LineStyle.DashDot);
            this.hV92HKydN34(FastReport.LineStyle.DashDotDot);
            this.hV92HKydN34(FastReport.LineStyle.Double);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ruf2HHKldhQ(EventHandler  )
        {
            EventHandler objA = this.ssH2H6Wu6qj;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.ssH2H6Wu6qj, handler3, comparand);
                if (object.ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        public FastReport.LineStyle LineStyle
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NeQ2HQbw82p;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.NeQ2HQbw82p = value;
                foreach (BaseItem item in this.i7s2HdjGbrF.get_SubItems())
                {
                    (item as ButtonItem).set_Checked(((FastReport.LineStyle) (item as ButtonItem).get_Tag()) == value);
                }
            }
        }
    }
}

