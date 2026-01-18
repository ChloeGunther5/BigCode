namespace VET6qUR1GxVepoEEOA3
{
    using FastReport;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class c3lBYkRniS0dNMMswgv
    {
        private Dictionary<string, List<TextObjectBase>> G48I0se7PHM = new Dictionary<string, List<TextObjectBase>>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void eQOI0Looc71(List<TextObjectBase> SwXAvKRkSpUdqVAEPXL)
        {
            float absTop = SwXAvKRkSpUdqVAEPXL[0].AbsTop;
            for (int i = 0; i < (SwXAvKRkSpUdqVAEPXL.Count - 1); i++)
            {
                SwXAvKRkSpUdqVAEPXL[i].Dispose();
            }
            TextObjectBase base2 = SwXAvKRkSpUdqVAEPXL[SwXAvKRkSpUdqVAEPXL.Count - 1];
            float num3 = base2.AbsTop - absTop;
            base2.Top -= num3;
            base2.Height += num3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void JJZI013y0IG()
        {
            foreach (List<TextObjectBase> list in this.G48I0se7PHM.Values)
            {
                this.N2II0OxrpRN(list);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void MCTI04GADKE(TextObjectBase  )
        {
            if (!this.G48I0se7PHM.ContainsKey( .Name))
            {
                List<TextObjectBase> list2 = new List<TextObjectBase> {
                     
                };
                this.G48I0se7PHM.Add( .Name, list2);
            }
            else
            {
                List<TextObjectBase> list = this.G48I0se7PHM[ .Name];
                TextObjectBase base2 = list[list.Count - 1];
                bool flag = true;
                if ( .Text != base2.Text)
                {
                    flag = false;
                }
                else if (Math.Abs((float) (( .Parent as ReportComponentBase).Top - (base2.Parent as ReportComponentBase).Bottom)) > 0.5f)
                {
                    flag = false;
                }
                if (flag)
                {
                    list.Add( );
                }
                else
                {
                    this.N2II0OxrpRN(list);
                    list.Clear();
                    list.Add( );
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void N2II0OxrpRN(List<TextObjectBase> iHYKyKRgoniTt88qJQ2)
        {
            if (iHYKyKRgoniTt88qJQ2.Count != 0)
            {
                switch (iHYKyKRgoniTt88qJQ2[0].Duplicates)
                {
                    case Duplicates.Hide:
                        this.X8QI0NePAm8(iHYKyKRgoniTt88qJQ2);
                        return;

                    case Duplicates.Clear:
                        this.xyRI0vUXoCg(iHYKyKRgoniTt88qJQ2);
                        return;

                    case Duplicates.Merge:
                        this.eQOI0Looc71(iHYKyKRgoniTt88qJQ2);
                        return;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void p3QI0TUafRl(ReportPage  )
        {
            ObjectCollection allObjects =  .AllObjects;
            for (int i = 0; i < allObjects.Count; i++)
            {
                Base base2 = allObjects[i];
                base2.ExtractMacros();
                if (base2 is BandBase)
                {
                    (base2 as BandBase).UpdateWidth();
                }
                if ((base2 is TextObjectBase) && ((base2 as TextObjectBase).Duplicates != Duplicates.Show))
                {
                    this.MCTI04GADKE(base2 as TextObjectBase);
                }
            }
            this.JJZI013y0IG();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void X8QI0NePAm8(List<TextObjectBase> NuOX8JR49yZSMN7vUWJ)
        {
            for (int i = 0; i < NuOX8JR49yZSMN7vUWJ.Count; i++)
            {
                if (i > 0)
                {
                    NuOX8JR49yZSMN7vUWJ[i].Dispose();
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xyRI0vUXoCg(List<TextObjectBase> vBgPCUR8LdVAYgyQ09L)
        {
            for (int i = 0; i < vBgPCUR8LdVAYgyQ09L.Count; i++)
            {
                if (i > 0)
                {
                    vBgPCUR8LdVAYgyQ09L[i].Text = "";
                }
            }
        }
    }
}

