namespace FXb4LJqQER8VOA94ptR
{
    using FastReport.Design;
    using HnPHPTFBk6M5FDeE0yb;
    using NsBvDvq9yqqmlar8hD0;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class rtRwu2qBO9eHBh3XGy3 : Control
    {
        private k90lmsFeeEX6VpLmpu7 V7s2q1g076p;
        private float tLm2qOooMZP;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public rtRwu2qBO9eHBh3XGy3(k90lmsFeeEX6VpLmpu7  )
        {
            this.V7s2q1g076p =  ;
            base.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            base.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public k90lmsFeeEX6VpLmpu7 IGl2qSL4Q2s() => 
            this.V7s2q1g076p;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public gUg4C6qLiXjp1Emnhq7 jjF2qMGVvwU() => 
            this.V7s2q1g076p.YRsIlePsjST();

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected bool NN42q5F6rPB(ref float  , ref float  )
        {
            bool flag = gUg4C6qLiXjp1Emnhq7.SBA2KbOi1Tm;
            if (Control.ModifierKeys == Keys.Alt)
            {
                flag = !flag;
            }
            bool flag2 = true;
            float snapSize = gUg4C6qLiXjp1Emnhq7.TQe2KWCr49r.SnapSize;
            if (flag)
            {
                flag2 = ((  >= snapSize) || ((  <= -snapSize) || (  >= snapSize))) || (  <= -snapSize);
                if (flag2)
                {
                      = ((int) (  / snapSize)) * snapSize;
                      = ((int) (  / snapSize)) * snapSize;
                }
            }
            return flag2;
        }

        public float Offset
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tLm2qOooMZP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.tLm2qOooMZP = value;
        }

        public FastReport.Design.Designer Designer =>
            this.V7s2q1g076p.Designer;
    }
}

