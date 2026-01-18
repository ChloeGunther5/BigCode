namespace g1lX6mP48MryGaW0vOI
{
    using FastReport;
    using FastReport.Utils;
    using NsBvDvq9yqqmlar8hD0;
    using PNYo7pPgmYrncw7qdBn;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    internal class v6laPLP8yWIQZP9Bhgu : ReportComponentBase
    {
        private BxOZdBP1orLRQwJPfRP rI12E7tklXO;
        private BandBase aKp2E4c8gH5;
        private BandBase kgn2E16lX6i;
        private float wXX2EOoV8iC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public v6laPLP8yWIQZP9Bhgu()
        {
            this.Border.Lines = BorderLines.All;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void A7c2E8mRw3V()
        {
            this.aKp2E4c8gH5 = null;
            this.kgn2E16lX6i = null;
            List<BandBase> list = new List<BandBase>();
            foreach (Base base2 in base.Page.AllObjects)
            {
                if (base2 is BandBase)
                {
                    list.Add(base2 as BandBase);
                }
            }
            int num = (!gUg4C6qLiXjp1Emnhq7.IWt2KqcobaM || !base.IsDesigning) ? 4 : BandBase.Pyp2pDaJI5O;
            foreach (BandBase base3 in list)
            {
                if ((this.AbsTop > (base3.AbsTop - num)) && (this.AbsTop < (base3.AbsBottom + 1f)))
                {
                    this.aKp2E4c8gH5 = base3;
                    break;
                }
            }
            foreach (BandBase base4 in list)
            {
                if ((base.AbsBottom > (base4.AbsTop - num)) && (base.AbsBottom < (base4.AbsBottom + 1f)))
                {
                    this.kgn2E16lX6i = base4;
                    break;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Assign(Base  )
        {
            base.Assign( );
            v6laPLP8yWIQZP9Bhgu bhgu =   as v6laPLP8yWIQZP9Bhgu;
            this.Shape = bhgu.Shape;
            this.EndBand = bhgu.EndBand;
            this.EndBandHeight = bhgu.EndBandHeight;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void CheckParent(bool  )
        {
            if (((base.Parent is BandBase) && (this.IsSelected && !base.IsAncestor)) && ((this.Top < 0f) || ((this.Top > (base.Parent as BandBase).Height) || ((this.EndBand == null) || ((this.EndBandHeight < 0f) || (this.EndBandHeight > this.EndBand.Height))))))
            {
                this.A7c2E8mRw3V();
                if ((this.aKp2E4c8gH5 != null) && base.HasFlag(Flags.CanChangeParent))
                {
                    this.Top = ((int) Math.Round((double) ((this.AbsTop - this.aKp2E4c8gH5.AbsTop) / base.Page.SnapSize.Height))) * base.Page.SnapSize.Height;
                    base.Parent = this.aKp2E4c8gH5;
                }
                if (this.kgn2E16lX6i != null)
                {
                    this.Height = (this.kgn2E16lX6i.AbsTop - this.AbsTop) + (((int) Math.Round((double) ((base.AbsBottom - this.kgn2E16lX6i.AbsTop) / base.Page.SnapSize.Height))) * base.Page.SnapSize.Height);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Draw(FRPaintEventArgs  )
        {
            if (base.IsDesigning)
            {
                this.EndBandHeight = this.EndBandHeight;
            }
            base.Draw( );
            if (this.Shape == ((BxOZdBP1orLRQwJPfRP) 0))
            {
                this.Border.Lines = BorderLines.Left;
                this.Width = 0f;
            }
            this.Border.Draw( , new RectangleF(this.AbsLeft *  .ScaleX, this.AbsTop *  .ScaleY, this.Width *  .ScaleX, this.Height *  .ScaleY));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override SelectionPoint[] GetSelectionPoints()
        {
            if (this.Shape != ((BxOZdBP1orLRQwJPfRP) 0))
            {
                return base.GetSelectionPoints();
            }
            return new SelectionPoint[] { new SelectionPoint(this.AbsLeft, this.AbsTop, SizingPoint.TopCenter), new SelectionPoint(this.AbsLeft, this.AbsTop + this.Height, SizingPoint.BottomCenter) };
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void OnBeforeInsert(int  )
        {
            this.Shape = (BxOZdBP1orLRQwJPfRP)  ;
            this.Border.Lines = BorderLines.All;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override bool PointInObject(PointF  )
        {
            bool flag;
            using (Pen pen = new Pen(Color.Black, 10f))
            {
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddLine(this.AbsLeft, this.AbsTop, base.AbsRight, this.AbsTop);
                    path.AddLine(base.AbsRight, this.AbsTop, base.AbsRight, base.AbsBottom);
                    path.AddLine(base.AbsRight, base.AbsBottom, this.AbsLeft, base.AbsBottom);
                    path.AddLine(this.AbsLeft, base.AbsBottom, this.AbsLeft, this.AbsTop);
                    flag = path.IsOutlineVisible( , pen);
                }
            }
            return flag;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter  )
        {
            v6laPLP8yWIQZP9Bhgu diffObject =  .DiffObject as v6laPLP8yWIQZP9Bhgu;
            base.Serialize( );
            if (this.Shape != diffObject.Shape)
            {
                 .WriteValue("Shape", this.Shape);
            }
            if (this.EndBand != null)
            {
                 .WriteRef("EndBand", this.EndBand);
            }
            if (base.FloatDiff(this.EndBandHeight, diffObject.EndBandHeight))
            {
                 .WriteFloat("EndBandHeight", this.EndBandHeight);
            }
        }

        [Category("Appearance"), DefaultValue(0)]
        public BxOZdBP1orLRQwJPfRP Shape
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rI12E7tklXO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.rI12E7tklXO = value;
        }

        [Category("Layout")]
        public BandBase EndBand
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kgn2E16lX6i;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kgn2E16lX6i = value;
        }

        [Category("Layout")]
        public float EndBandHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.wXX2EOoV8iC;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.wXX2EOoV8iC = value;
                if (this.kgn2E16lX6i != null)
                {
                    this.Height = (this.kgn2E16lX6i.AbsTop - this.AbsTop) + this.wXX2EOoV8iC;
                }
            }
        }

        public override float Top
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Top;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Top = value;
                if (this.kgn2E16lX6i != null)
                {
                    this.wXX2EOoV8iC = base.AbsBottom - this.kgn2E16lX6i.AbsTop;
                }
            }
        }

        public override float Height
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Height;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                base.Height = value;
                if (this.kgn2E16lX6i != null)
                {
                    this.wXX2EOoV8iC = base.AbsBottom - this.kgn2E16lX6i.AbsTop;
                }
            }
        }
    }
}

