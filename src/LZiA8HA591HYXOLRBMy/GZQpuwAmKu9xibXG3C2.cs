namespace LZiA8HA591HYXOLRBMy
{
    using FastReport.Export.OoXML;
    using FastReport.Utils;
    using System;
    using System.Collections;
    using System.Drawing.Drawing2D;
    using System.IO;
    using System.Runtime.CompilerServices;
    using UDVCqqf7l4GPQkmaFZk;

    internal abstract class GZQpuwAmKu9xibXG3C2
    {
        private ArrayList cxO2FnmMGCq = new ArrayList();
        private int cLg2FXRVaub;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected GZQpuwAmKu9xibXG3C2()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected string aEp2FoK04NW(float  ) => 
            "\"" + Converter.ToString( ) + "\" ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string EIR2FYTPa2H(string  , string  )
        {
            int num;
            string str = "";
            string[] strArray = Path.GetDirectoryName( ).Split(new char[] { '\\' });
            string[] strArray2 = Path.GetDirectoryName( ).Split(new char[] { '\\' });
            int index = 0;
            while ((index != strArray.Length) && ((index != strArray2.Length) && (strArray2[index].CompareTo(strArray[index]) == 0)))
            {
                index++;
            }
            for (num = index; num < strArray.Length; num++)
            {
                str = str + "../";
            }
            for (num = index; num < strArray2.Length; num++)
            {
                str = str + strArray2[num];
            }
            if (str != "")
            {
                str = str + "/";
            }
            return str;
        }

        public abstract string fHtjmbhQlWK();
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected string flA2FpX7K8O(DashStyle  )
        {
            switch ( )
            {
                case DashStyle.Solid:
                    return "<a:prstDash val=\"solid\"/>";

                case DashStyle.Dash:
                    return "<a:prstDash val=\"dash\"/>";

                case DashStyle.Dot:
                    return "<a:prstDash val=\"dot\"/>";

                case DashStyle.DashDot:
                    return "<a:prstDash val=\"dashDot\"/>";

                case DashStyle.DashDotDot:
                    return "<a:prstDash val=\"sysDashDotDot\"/>";
            }
            throw new Exception("Unsupported dash style");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void L4B2FAxiUB0(OOExportBase  )
        {
            if (this.cxO2FnmMGCq.Count != 0)
            {
                string str = Path.GetDirectoryName(this.FileName) + "/_rels/";
                string str2 = Path.GetFileName(this.FileName) + ".rels";
                string str3 = "";
                MemoryStream stream = new MemoryStream();
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\">");
                foreach (GZQpuwAmKu9xibXG3C2 bxgc in this.cxO2FnmMGCq)
                {
                    str3 = this.EIR2FYTPa2H(this.FileName, bxgc.FileName) + Path.GetFileName(bxgc.FileName);
                    w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "<Relationship Id=" + this.s3O2Fgidygv(bxgc.rId) + "Type=" + this.s3O2Fgidygv(bxgc.WbmjmSNcHxY()) + "Target=" + this.s3O2Fgidygv(str3) + "/>");
                }
                w263TxfTVOCeGs55XTA.U70IEEOthpL(stream, "</Relationships>");
                stream.Position = 0L;
                 .dr12FfqwiY9().AddStream(w263TxfTVOCeGs55XTA.RHtIEPwBe2J(str + str2), stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected string L5L2FVJTfs3(long  ) => 
            "\"" +  .ToString() + "\" ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool PGW2Flfh8Wk(int  , GZQpuwAmKu9xibXG3C2  )
        {
            if (this.cxO2FnmMGCq.Contains( ))
            {
                return false;
            }
             .cLg2FXRVaub =  ;
            this.cxO2FnmMGCq.Add( );
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected string s3O2Fgidygv(string  ) => 
            "\"" +   + "\" ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ArrayList sCv2F8HpRya() => 
            this.cxO2FnmMGCq;

        public abstract string WbmjmSNcHxY();

        public abstract string FileName { get; }

        internal string rId =>
            "rId" + this.cLg2FXRVaub.ToString();
    }
}

