namespace BByj5rF4XWIxqBY9FcN
{
    using FastReport.Export.OoXML;
    using LZiA8HA591HYXOLRBMy;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Text;

    internal class sfPdRiF8CODL3j9ex7B : GZQpuwAmKu9xibXG3C2
    {
        private List<Nf8KaGFknQsPA3tqmpw> jv7IXawO3Kr = new List<Nf8KaGFknQsPA3tqmpw>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void ELKIXFh4JW2(int  , int  , string  )
        {
            int num = this.jv7IXawO3Kr.Count + 2;
            this.jv7IXawO3Kr.Add(new Nf8KaGFknQsPA3tqmpw(num,  ,  ,  ));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string fHtjmbhQlWK()
        {
            throw new Exception("Not decalred");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal StringBuilder Ga7IXDBSxCA(Excel2007Export  )
        {
            StringBuilder builder = new StringBuilder(0x200);
            builder.Append("<hyperlinks>");
            foreach (Nf8KaGFknQsPA3tqmpw spatqmpw in this.jv7IXawO3Kr)
            {
                builder.AppendFormat("<hyperlink ref=\"{0}\" r:id=\"{1}{2}\"/>",  .lDtIMGkKCwf(spatqmpw.QF9IX0OoxtM, spatqmpw.dm8IXP8tL9h + 1), "rId", spatqmpw.chlIXmE72fN.ToString());
            }
            builder.Append("</hyperlinks>\n");
            return builder;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal StringBuilder VikIXqBJ9KJ()
        {
            StringBuilder builder = new StringBuilder(0x100);
            foreach (Nf8KaGFknQsPA3tqmpw spatqmpw in this.jv7IXawO3Kr)
            {
                int num = spatqmpw.chlIXmE72fN;
                builder.AppendFormat("<Relationship TargetMode=\"External\" Target={0} Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink\" Id={1}/>", base.s3O2Fgidygv(spatqmpw.Jt0IXHnUgTb), base.s3O2Fgidygv("rId" + num.ToString()));
            }
            return builder;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string WbmjmSNcHxY()
        {
            throw new Exception("Not decalred");
        }

        public override string FileName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                throw new Exception("Not decalred");
            }
        }

        internal int Count =>
            this.jv7IXawO3Kr.Count;

        [StructLayout(LayoutKind.Sequential)]
        private struct Nf8KaGFknQsPA3tqmpw
        {
            internal int chlIXmE72fN;
            internal int QF9IX0OoxtM;
            internal int dm8IXP8tL9h;
            internal string Jt0IXHnUgTb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            internal Nf8KaGFknQsPA3tqmpw(int  , int  , int  , string  )
            {
                this.chlIXmE72fN =  ;
                this.QF9IX0OoxtM =  ;
                this.dm8IXP8tL9h =  ;
                this.Jt0IXHnUgTb =  ;
            }
        }
    }
}

