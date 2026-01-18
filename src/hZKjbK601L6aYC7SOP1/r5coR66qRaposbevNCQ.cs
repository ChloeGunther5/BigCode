namespace hZKjbK601L6aYC7SOP1
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Format;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class r5coR66qRaposbevNCQ
    {
        private List<TextObjectBase> JxW25CFuGwf;
        private Designer fSi25jRFrd1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public r5coR66qRaposbevNCQ(Designer  )
        {
            this.fSi25jRFrd1 =  ;
            this.JxW25CFuGwf = new List<TextObjectBase>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Bdi25NliMpH()
        {
            this.JxW25CFuGwf.Clear();
            if (this.fSi25jRFrd1.SelectedObjects != null)
            {
                foreach (Base base2 in this.fSi25jRFrd1.SelectedObjects)
                {
                    if (base2 is TextObjectBase)
                    {
                        this.JxW25CFuGwf.Add(base2 as TextObjectBase);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<TextObjectBase> EFl25tPw3M8() => 
            this.JxW25CFuGwf.FindAll(new Predicate<TextObjectBase>(this.pWe2511da2r));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool pWe2511da2r(TextObjectBase  ) => 
            ! .HasRestriction(Restrictions.DontModify);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RYl25v5IXxj(FormatCollection  )
        {
            foreach (TextObjectBase base2 in this.EFl25tPw3M8())
            {
                base2.Formats.Assign( );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void yXF25OpMYBr(bool  )
        {
            foreach (TextObjectBase base2 in this.EFl25tPw3M8())
            {
                base2.AllowExpressions =  ;
            }
        }

        public TextObjectBase First =>
            (this.JxW25CFuGwf.Count > 0) ? this.JxW25CFuGwf[0] : null;

        public int Count =>
            this.JxW25CFuGwf.Count;

        public bool Enabled =>
            (this.Count > 1) || ((this.Count == 1) && this.pWe2511da2r(this.First));
    }
}

