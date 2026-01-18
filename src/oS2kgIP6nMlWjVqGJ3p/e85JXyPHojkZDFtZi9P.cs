namespace oS2kgIP6nMlWjVqGJ3p
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Dialog;
    using FastReport.Utils;
    using n4RD3KHmo5SVOGUsul6;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class e85JXyPHojkZDFtZi9P
    {
        private GP1vqyHlpY8WBAOSwum NOc2OzSl0Jl;
        private SortedList<float, ComponentBase> tVl2vZflIqU;
        private SortedList<float, ComponentBase> uu92v2m1Xvn;
        private List<RectangleF> Llx2vII5Mis;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public e85JXyPHojkZDFtZi9P(GP1vqyHlpY8WBAOSwum  )
        {
            this.NOc2OzSl0Jl =  ;
            this.tVl2vZflIqU = new SortedList<float, ComponentBase>();
            this.uu92v2m1Xvn = new SortedList<float, ComponentBase>();
            this.Llx2vII5Mis = new List<RectangleF>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Ejf2Or8fxuS()
        {
            this.Llx2vII5Mis.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void fX62OfwaUGJ(float  , ComponentBase  )
        {
              = Converter.DecreasePrecision( , 2);
            int num = this.tVl2vZflIqU.IndexOfKey( );
            if (num != -1)
            {
                this.Llx2vII5Mis.Add(new RectangleF( ,  .AbsTop,  , this.tVl2vZflIqU.Values[num].AbsTop));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void hLP2OBTBBF8(Graphics  )
        {
            foreach (RectangleF ef in this.Llx2vII5Mis)
            {
                 .DrawLine(Pens.CornflowerBlue, ef.Left, ef.Top, ef.Width, ef.Height);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KXZ2OQbYGX2(float  , ComponentBase  )
        {
              = Converter.DecreasePrecision( , 2);
            int num = this.uu92v2m1Xvn.IndexOfKey( );
            if (num != -1)
            {
                this.Llx2vII5Mis.Add(new RectangleF( .AbsLeft,  , this.uu92v2m1Xvn.Values[num].AbsLeft,  ));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void N3u2OdY8TDj(float  , ComponentBase  )
        {
              = Converter.DecreasePrecision( , 2);
            if (!this.tVl2vZflIqU.ContainsKey( ))
            {
                this.tVl2vZflIqU.Add( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void OJV2Ou8c2lA()
        {
            this.Llx2vII5Mis.Clear();
            foreach (Base base2 in this.Designer.SelectedObjects)
            {
                if (base2 is ComponentBase)
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    this.fX62OfwaUGJ(base3.AbsLeft, base3);
                    this.fX62OfwaUGJ(base3.AbsRight, base3);
                    this.KXZ2OQbYGX2(base3.AbsTop, base3);
                    this.KXZ2OQbYGX2(base3.AbsBottom, base3);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rFq2O6FlPDG(float  , ComponentBase  )
        {
              = Converter.DecreasePrecision( , 2);
            if (!this.uu92v2m1Xvn.ContainsKey( ))
            {
                this.uu92v2m1Xvn.Add( ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void V7S2OyEPHN5()
        {
            this.tVl2vZflIqU.Clear();
            this.uu92v2m1Xvn.Clear();
            foreach (Base base2 in this.Designer.Objects)
            {
                if ((base2 is ComponentBase) && !this.Designer.SelectedObjects.Contains(base2))
                {
                    ComponentBase base3 = base2 as ComponentBase;
                    this.N3u2OdY8TDj(base3.AbsLeft, base3);
                    this.N3u2OdY8TDj(base3.AbsRight, base3);
                    this.rFq2O6FlPDG(base3.AbsTop, base3);
                    this.rFq2O6FlPDG(base3.AbsBottom, base3);
                }
            }
        }

        public DialogPage Page =>
            this.NOc2OzSl0Jl.Page as DialogPage;

        public FastReport.Design.Designer Designer =>
            this.NOc2OzSl0Jl.Designer;
    }
}

