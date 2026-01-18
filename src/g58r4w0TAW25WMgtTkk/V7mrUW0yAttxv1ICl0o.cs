namespace g58r4w0TAW25WMgtTkk
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    internal class V7mrUW0yAttxv1ICl0o : ComboBox
    {
        private bool alR2QLB69Tw;
        private EventHandler Teu2QTFbcc1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public V7mrUW0yAttxv1ICl0o()
        {
            base.DrawMode = DrawMode.OwnerDrawFixed;
            base.DropDownStyle = ComboBoxStyle.DropDownList;
            base.ItemHeight = 0x18;
            base.IntegralHeight = false;
            this.NcY2QieY6aU();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void EQ52QvRlRyn(EventHandler  )
        {
            EventHandler objA = this.Teu2QTFbcc1;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand -  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.Teu2QTFbcc1, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void NcY2QieY6aU()
        {
            HatchStyle[] styleArray2 = new HatchStyle[] { HatchStyle.BackwardDiagonal, HatchStyle.Cross, HatchStyle.DarkDownwardDiagonal, HatchStyle.DarkHorizontal, HatchStyle.DarkUpwardDiagonal, HatchStyle.DarkVertical, HatchStyle.DashedDownwardDiagonal, HatchStyle.DashedHorizontal, HatchStyle.DashedUpwardDiagonal };
            styleArray2[9] = HatchStyle.DashedVertical;
            styleArray2[10] = HatchStyle.DiagonalBrick;
            styleArray2[11] = HatchStyle.DiagonalCross;
            styleArray2[12] = HatchStyle.Divot;
            styleArray2[13] = HatchStyle.DottedDiamond;
            styleArray2[14] = HatchStyle.DottedGrid;
            styleArray2[15] = HatchStyle.ForwardDiagonal;
            styleArray2[0x11] = HatchStyle.HorizontalBrick;
            styleArray2[0x12] = HatchStyle.LargeCheckerBoard;
            styleArray2[0x13] = HatchStyle.LargeConfetti;
            styleArray2[20] = HatchStyle.LightDownwardDiagonal;
            styleArray2[0x15] = HatchStyle.LightHorizontal;
            styleArray2[0x16] = HatchStyle.LightUpwardDiagonal;
            styleArray2[0x17] = HatchStyle.LightVertical;
            styleArray2[0x18] = HatchStyle.NarrowHorizontal;
            styleArray2[0x19] = HatchStyle.NarrowVertical;
            styleArray2[0x1a] = HatchStyle.OutlinedDiamond;
            styleArray2[0x1b] = HatchStyle.Percent05;
            styleArray2[0x1c] = HatchStyle.Percent10;
            styleArray2[0x1d] = HatchStyle.Percent20;
            styleArray2[30] = HatchStyle.Percent25;
            styleArray2[0x1f] = HatchStyle.Percent30;
            styleArray2[0x20] = HatchStyle.Percent40;
            styleArray2[0x21] = HatchStyle.Percent50;
            styleArray2[0x22] = HatchStyle.Percent60;
            styleArray2[0x23] = HatchStyle.Percent70;
            styleArray2[0x24] = HatchStyle.Percent75;
            styleArray2[0x25] = HatchStyle.Percent80;
            styleArray2[0x26] = HatchStyle.Percent90;
            styleArray2[0x27] = HatchStyle.Plaid;
            styleArray2[40] = HatchStyle.Shingle;
            styleArray2[0x29] = HatchStyle.SmallCheckerBoard;
            styleArray2[0x2a] = HatchStyle.SmallConfetti;
            styleArray2[0x2b] = HatchStyle.SmallGrid;
            styleArray2[0x2c] = HatchStyle.SolidDiamond;
            styleArray2[0x2d] = HatchStyle.Sphere;
            styleArray2[0x2e] = HatchStyle.Trellis;
            styleArray2[0x2f] = HatchStyle.Vertical;
            styleArray2[0x30] = HatchStyle.Weave;
            styleArray2[0x31] = HatchStyle.WideDownwardDiagonal;
            styleArray2[50] = HatchStyle.WideUpwardDiagonal;
            styleArray2[0x33] = HatchStyle.ZigZag;
            HatchStyle[] styleArray = styleArray2;
            this.C742Q7rZO1m.Clear();
            foreach (HatchStyle style in styleArray)
            {
                this.C742Q7rZO1m.Add(style);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDrawItem(DrawItemEventArgs  )
        {
             .DrawBackground();
            Graphics graphics =  .Graphics;
            if ( .Index >= 0)
            {
                HatchStyle hatchstyle = (HatchStyle) this.C742Q7rZO1m[ .Index];
                Rectangle rect = new Rectangle( .Bounds.Left + 2,  .Bounds.Top + 2, 20, 20);
                using (Brush brush = new HatchBrush(hatchstyle, Color.Black, Color.White))
                {
                    graphics.FillRectangle(brush, rect);
                    graphics.DrawRectangle(Pens.Black, rect);
                    using (Brush brush2 = new SolidBrush( .ForeColor))
                    {
                        graphics.DrawString(hatchstyle.ToString(),  .Font, brush2, (float) ( .Bounds.Left + 0x1c), (float) ( .Bounds.Top + 5));
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnSelectedIndexChanged(EventArgs  )
        {
            base.OnSelectedIndexChanged( );
            if (!this.alR2QLB69Tw && (this.Teu2QTFbcc1 != null))
            {
                this.Teu2QTFbcc1(this, EventArgs.Empty);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rKU2QOi9dpB(EventHandler  )
        {
            EventHandler objA = this.Teu2QTFbcc1;
            while (true)
            {
                EventHandler comparand = objA;
                EventHandler handler3 = comparand +  ;
                objA = Interlocked.CompareExchange<EventHandler>(ref this.Teu2QTFbcc1, handler3, comparand);
                if (ReferenceEquals(objA, comparand))
                {
                    return;
                }
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public ComboBox.ObjectCollection C742Q7rZO1m =>
            base.Items;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public HatchStyle Style
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                (base.SelectedItem != null) ? ((HatchStyle) base.SelectedItem) : HatchStyle.BackwardDiagonal;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.alR2QLB69Tw = true;
                base.SelectedItem = value;
                this.alR2QLB69Tw = false;
            }
        }
    }
}

