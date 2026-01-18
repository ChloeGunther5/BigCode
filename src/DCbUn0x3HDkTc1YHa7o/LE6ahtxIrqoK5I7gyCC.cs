namespace DCbUn0x3HDkTc1YHa7o
{
    using FastReport;
    using FastReport.Preview;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.Reflection;
    using System.Runtime.CompilerServices;

    [DefaultMember("Item")]
    internal class LE6ahtxIrqoK5I7gyCC : IDisposable
    {
        private List<ReportPage> r9aNgUUIAm;
        private PreparedPages a9NNV0v1Lp;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LE6ahtxIrqoK5I7gyCC(PreparedPages  )
        {
            this.a9NNV0v1Lp =  ;
            this.r9aNgUUIAm = new List<ReportPage>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CkxvB8Q2rf(ReportPage  )
        {
            this.r9aNgUUIAm.Add(this.qX3v6Q4nry( , null) as ReportPage);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.p6wvyV8QFM();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void gTPvcyhZCf()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportPage ORnN2RrKrl(int  ) => 
            this.r9aNgUUIAm[ ];

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void p6wvyV8QFM()
        {
            while (this.r9aNgUUIAm.Count > 0)
            {
                this.r9aNgUUIAm[0].Dispose();
                this.r9aNgUUIAm.RemoveAt(0);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Base qX3v6Q4nry(Base  , Base  )
        {
            if ((  is ReportComponentBase) && !(  as ReportComponentBase).FlagPreviewVisible)
            {
                return null;
            }
            Base diff = Activator.CreateInstance( .GetType()) as Base;
            using (XmlItem item = new XmlItem())
            {
                using (FRWriter writer = new FRWriter(item))
                {
                    using (FRReader reader = new FRReader(null, item))
                    {
                        writer.SaveChildren = false;
                        writer.SerializeTo = SerializeTo.SourcePages;
                        writer.Write( , diff);
                        reader.Read(diff);
                    }
                }
            }
            diff.Name =  .Name;
            diff.OriginalComponent =  ;
             .OriginalComponent = diff;
            if (diff is ReportComponentBase)
            {
                (diff as ReportComponentBase).AssignPreviewEvents( );
            }
            string str = "";
            string str2 = "Page" + this.r9aNgUUIAm.Count.ToString() + "." + diff.Name;
            if (diff is BandBase)
            {
                str = "b";
            }
            else if (!(diff is PageBase))
            {
                str = diff.BaseName[0].ToString().ToLower();
            }
            else
            {
                str = "page";
                str2 = "Page" + this.r9aNgUUIAm.Count.ToString();
            }
            diff.Alias = this.a9NNV0v1Lp.Dictionary.Sw7NAsIWjZ(str, str2, diff);
             .Alias = diff.Alias;
            foreach (Base base3 in  .ChildObjects)
            {
                this.qX3v6Q4nry(base3, diff);
            }
            diff.Parent =  ;
            return diff;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void sH9vrUMx28(Watermark  )
        {
            foreach (ReportPage page in this.r9aNgUUIAm)
            {
                page.Watermark =  .Clone();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int stAvushRNY(ReportPage  ) => 
            this.r9aNgUUIAm.IndexOf( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void V41vJ8ys0M(XmlItem  )
        {
            this.p6wvyV8QFM();
            for (int i = 0; i <  .Count; i++)
            {
                using (FRReader reader = new FRReader(null,  [i]))
                {
                    this.r9aNgUUIAm.Add(reader.Read() as ReportPage);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void zS4vzXGvSk(XmlItem  )
        {
             .Clear();
            for (int i = 0; i < this.r9aNgUUIAm.Count; i++)
            {
                using (FRWriter writer = new FRWriter( .Add()))
                {
                    writer.Write(this.r9aNgUUIAm[i]);
                }
            }
        }

        public int Count =>
            this.r9aNgUUIAm.Count;
    }
}

