namespace cuLXZbPdT3D2PyoB3cl
{
    using FastReport;
    using FastReport.Design;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class vSYr5YPxvP6wVoZLugG
    {
        private List<PictureObject> x1o2OEn0UUj;
        private Designer rmt2OUUUbEv;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public vSYr5YPxvP6wVoZLugG(Designer  )
        {
            this.rmt2OUUUbEv =  ;
            this.x1o2OEn0UUj = new List<PictureObject>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void atV2OLjfXi7()
        {
            this.x1o2OEn0UUj.Clear();
            if (this.rmt2OUUUbEv.SelectedObjects != null)
            {
                foreach (Base base2 in this.rmt2OUUUbEv.SelectedObjects)
                {
                    if (base2 is PictureObject)
                    {
                        this.x1o2OEn0UUj.Add(base2 as PictureObject);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool Ghf2ONKSdBA(PictureObject  ) => 
            ! .HasRestriction(Restrictions.DontModify);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private List<PictureObject> i3S2OCmkQF9() => 
            this.x1o2OEn0UUj.FindAll(new Predicate<PictureObject>(this.Ghf2ONKSdBA));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void qJg2OTBCqeR(PictureBoxSizeMode  )
        {
            foreach (PictureObject obj2 in this.i3S2OCmkQF9())
            {
                obj2.SizeMode =  ;
            }
        }

        public PictureObject First =>
            (this.x1o2OEn0UUj.Count > 0) ? this.x1o2OEn0UUj[0] : null;

        public int Count =>
            this.x1o2OEn0UUj.Count;

        public bool Enabled =>
            (this.Count > 1) || ((this.Count == 1) && this.Ghf2ONKSdBA(this.First));
    }
}

