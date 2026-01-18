namespace fpbfOG0YnPguwOn1VMI
{
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using sHZgydFFpcVFwmPoG43;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class cMsQKX0OK0N6oYjEQtr : ButtonItem
    {
        private Bitmap ATJ2rBVfo70;
        protected ControlContainerItem J2R2ryrHP8N;
        private kDR2yCFaKftNAOhLExh l1x2ruHcwBp;
        private System.Drawing.Color Bbt2rrub2EM;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public cMsQKX0OK0N6oYjEQtr()
        {
            this.set_PopupType(1);
            this.l1x2ruHcwBp = new kDR2yCFaKftNAOhLExh();
            this.l1x2ruHcwBp.pEAIAFmZBBY(new EventHandler(this.lg02r0A8l5b));
            this.J2R2ryrHP8N = new ControlContainerItem();
            this.J2R2ryrHP8N.set_Control(this.l1x2ruHcwBp);
            this.get_SubItems().Add(this.J2R2ryrHP8N);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public cMsQKX0OK0N6oYjEQtr(int  , System.Drawing.Color  ) : this()
        {
            this.ImageIndex =  ;
            this.q1P2rfihoiY( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public System.Drawing.Color C5O2rxMSIOM() => 
            this.Bbt2rrub2EM;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void FNf2rmfTvgj(UIStyle  )
        {
            this.l1x2ruHcwBp.tJYIAbxMLUx( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lg02r0A8l5b(object  , EventArgs  )
        {
            this.Color = this.l1x2ruHcwBp.Color;
            this.q1P2rfihoiY(this.Color);
            this.ClosePopup();
            this.RaiseClick();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void q1P2rfihoiY(System.Drawing.Color  )
        {
            this.Bbt2rrub2EM =  ;
            if (this.ATJ2rBVfo70 != null)
            {
                Graphics graphics = Graphics.FromImage(this.ATJ2rBVfo70);
                Brush brush = new SolidBrush((  == System.Drawing.Color.Transparent) ? System.Drawing.Color.White :  );
                graphics.FillRectangle(brush, 1, 13, 15, 3);
                brush.Dispose();
                graphics.Dispose();
            }
        }

        public System.Drawing.Color Color
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.l1x2ruHcwBp.Color;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.l1x2ruHcwBp.Color = value;
        }

        public int ImageIndex
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                -1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.ATJ2rBVfo70 = Res.GetImage(value);
                base.set_Image(this.ATJ2rBVfo70);
            }
        }
    }
}

