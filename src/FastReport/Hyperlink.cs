namespace FastReport
{
    using FastReport.Data;
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using LouKcxMLWRWrYwMhl4;
    using System;
    using System.ComponentModel;
    using System.Drawing.Design;
    using System.IO;
    using System.Runtime.CompilerServices;
    using TOQvIPWLUElDOcJiWmh;
    using Vce54LdcneRI6wdTADt;
    using wTVEk8aUCTFp4Fsuh4I;
    using yqbxW4ybt2jR0JQ8inO;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class Hyperlink
    {
        private ReportComponentBase VPj2LJasKJF;
        private HyperlinkKind OCC2LzrytPJ;
        private string uRw2TZqSnfa;
        private string Owl2T28YWD6;
        private string Bq32TIfSH8Y;
        private string dsA2Tgp8SlY;
        private string mxp2TVak2uq;
        private string OZL2ToBV6hM;
        private string Xbc2TpGgpm1;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Hyperlink(ReportComponentBase parent)
        {
            this.zBB2LxjOZQ4(parent);
            this.uRw2TZqSnfa = "";
            this.Owl2T28YWD6 = "";
            this.Bq32TIfSH8Y = "";
            this.dsA2Tgp8SlY = "";
            this.mxp2TVak2uq = "";
            this.OZL2ToBV6hM = ";";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(Hyperlink source)
        {
            this.Kind = source.Kind;
            this.Expression = source.Expression;
            this.Value = source.Value;
            this.DetailReportName = source.DetailReportName;
            this.ReportParameter = source.ReportParameter;
            this.DetailPageName = source.DetailPageName;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void GHc2Lfw55xV()
        {
            if (!string.IsNullOrEmpty(this.Expression))
            {
                object obj2 = this.Report.Calc(this.Expression);
                this.Value = (obj2 == null) ? "" : obj2.ToString();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool Kmf2LHWPZmf(Hyperlink  ) => 
            (  != null) && ((this.Kind ==  .Kind) && ((this.Expression ==  .Expression) && ((this.DetailReportName ==  .DetailReportName) && ((this.ReportParameter ==  .ReportParameter) && (this.DetailPageName ==  .DetailPageName)))));

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void kt12LBVcG51()
        {
            if ((!string.IsNullOrEmpty(this.DetailReportName) && !string.IsNullOrEmpty(this.Report.FileName)) && !Path.IsPathRooted(this.DetailReportName))
            {
                this.DetailReportName = Path.GetDirectoryName(this.Report.FileName) + Path.DirectorySeparatorChar + this.DetailReportName;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal FastReport.Report piZ2LQ14vRs(bool  )
        {
            FastReport.Report report = FastReport.Report.FromFile(this.DetailReportName);
            this.Report.Dictionary.PlZ29BhadV8(report.Dictionary);
            if ( )
            {
                this.Rd42LdTLKAi(report);
            }
            return report;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void Rd42LdTLKAi(FastReport.Report  )
        {
            if (!string.IsNullOrEmpty(this.ReportParameter))
            {
                Parameter parameter =  .GetParameter(this.ReportParameter);
                if (parameter != null)
                {
                    if (this.Value.IndexOf(this.ValuesSeparator) != -1)
                    {
                        string[] separator = new string[] { this.ValuesSeparator };
                        string[] strArray = this.Value.Split(separator, StringSplitOptions.RemoveEmptyEntries);
                        for (int i = 0; i < strArray.Length; i++)
                        {
                            if (i < parameter.Parameters.Count)
                            {
                                parameter.Parameters[i].AsString = strArray[i];
                            }
                        }
                    }
                    else
                    {
                        parameter.AsString = this.Value;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void VAM2Ly8EC08()
        {
            this.Xbc2TpGgpm1 = this.Value;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void WDl2L64vcnu(FRWriter  , Hyperlink  )
        {
            if (this.Kind !=  .Kind)
            {
                 .WriteValue("Hyperlink.Kind", this.Kind);
            }
            if (this.Expression !=  .Expression)
            {
                 .WriteStr("Hyperlink.Expression", this.Expression);
            }
            if (this.Value !=  .Value)
            {
                 .WriteStr("Hyperlink.Value", this.Value);
            }
            if (this.DetailReportName !=  .DetailReportName)
            {
                string detailReportName = this.DetailReportName;
                if (( .SerializeTo == SerializeTo.Report) && ((this.Report != null) && !string.IsNullOrEmpty(this.Report.FileName)))
                {
                    detailReportName = ebIR3hyjugDTFI8C12p.cj0gMMQpA3n(this.DetailReportName, Path.GetDirectoryName(this.Report.FileName));
                }
                 .WriteStr("Hyperlink.DetailReportName", detailReportName);
            }
            if (this.DetailPageName !=  .DetailPageName)
            {
                 .WriteStr("Hyperlink.DetailPageName", this.DetailPageName);
            }
            if (this.ReportParameter !=  .ReportParameter)
            {
                 .WriteStr("Hyperlink.ReportParameter", this.ReportParameter);
            }
            if (this.ValuesSeparator !=  .ValuesSeparator)
            {
                 .WriteStr("Hyperlink.ValuesSeparator", this.ValuesSeparator);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool x4O2LPX5uyh() => 
            this.ValuesSeparator != ";";

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void XEc2LugcHmA()
        {
            this.Value = this.Xbc2TpGgpm1;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void zBB2LxjOZQ4(ReportComponentBase  )
        {
            this.VPj2LJasKJF =  ;
        }

        [DefaultValue(0)]
        public HyperlinkKind Kind
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OCC2LzrytPJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OCC2LzrytPJ = value;
        }

        [Editor(typeof(wiS43BpBtUhwqOnhG6), typeof(UITypeEditor))]
        public string Expression
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uRw2TZqSnfa;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.uRw2TZqSnfa = value;
        }

        public string Value
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Owl2T28YWD6;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Owl2T28YWD6 = value;
        }

        [Editor(typeof(t3VopmWwTAYgUtTAEVb), typeof(UITypeEditor))]
        public string DetailReportName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Bq32TIfSH8Y;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Bq32TIfSH8Y = value;
        }

        [Editor(typeof(XfwuKQaMR0dXW9HONRc), typeof(UITypeEditor))]
        public string DetailPageName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dsA2Tgp8SlY;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dsA2Tgp8SlY = value;
        }

        [Editor(typeof(LBRhqFdktvkWS2B3TgY), typeof(UITypeEditor))]
        public string ReportParameter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mxp2TVak2uq;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.mxp2TVak2uq = value;
        }

        public string ValuesSeparator
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.OZL2ToBV6hM;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.OZL2ToBV6hM = value;
        }

        internal ReportComponentBase Parent =>
            this.VPj2LJasKJF;

        internal FastReport.Report Report =>
            this.VPj2LJasKJF.Report;
    }
}

