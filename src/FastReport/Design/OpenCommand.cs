namespace FastReport.Design
{
    using d6s1DrHbJD27dn2iZDF;
    using FastReport;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using VFrm7NH3fRSC7VZeRUo;

    public class OpenCommand : DesignerCommand
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        internal OpenCommand(Designer designer) : base(designer)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !base.Restrictions.DontLoadReport && (base.Designer.MdiMode || !ReferenceEquals(base.XIEIFSiCiiU(), null));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            this.LoadFile("");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void LoadFile(string fileName)
        {
            w33GJAHjonATNbX9poH oh = null;
            if (!base.Designer.MdiMode)
            {
                oh = base.XIEIFSiCiiU();
            }
            else
            {
                if (!string.IsNullOrEmpty(fileName))
                {
                    using (List<MtnZLNHIyeQj1IO87JF>.Enumerator enumerator = base.Designer.cS027lEHExO().GetEnumerator())
                    {
                        while (true)
                        {
                            if (!enumerator.MoveNext())
                            {
                                break;
                            }
                            MtnZLNHIyeQj1IO87JF current = enumerator.Current;
                            if ((current is w33GJAHjonATNbX9poH) && (string.Compare((current as w33GJAHjonATNbX9poH).Report.FileName, fileName, true) == 0))
                            {
                                current.CQ72VLyLkf8();
                                return;
                            }
                        }
                    }
                }
                Report report = new Report {
                    Designer = base.Designer
                };
                oh = base.Designer.NsS2SK6wqLW(report);
            }
            if (!oh.UqO2VHNJQ84(fileName))
            {
                if (base.Designer.MdiMode)
                {
                    oh.Dispose();
                }
            }
            else if (base.Designer.MdiMode)
            {
                base.Designer.dPZ2Sa9oK1t(oh);
            }
        }
    }
}

