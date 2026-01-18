namespace onQntQA1IysccewNxOA
{
    using FastReport.Export.OoXML;
    using NGWkDy0tBbARahnHGws;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    internal class YPpSaeAnYW9Z2JmrRlP : IDisposable
    {
        private Hashtable La52F1ULjvL = new Hashtable();

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal YPpSaeAnYW9Z2JmrRlP()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            foreach (QBUumA0CSUr8JXLEMKG urjxlemkg in this.La52F1ULjvL.Values)
            {
                urjxlemkg.Dispose();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal QBUumA0CSUr8JXLEMKG H3O2F7W7pYP(XPSExport  , Font  , out bool  )
        {
            QBUumA0CSUr8JXLEMKG urjxlemkg;
            FontStyle style =  .Style & (FontStyle.Italic | FontStyle.Bold);
            int key =  .Name.GetHashCode() + style.GetHashCode();
            if (!this.La52F1ULjvL.ContainsKey(key))
            {
                urjxlemkg = new QBUumA0CSUr8JXLEMKG( );
                this.La52F1ULjvL.Add(key, urjxlemkg);
                  = true;
            }
            else
            {
                urjxlemkg = this.La52F1ULjvL[key] as QBUumA0CSUr8JXLEMKG;
                urjxlemkg.Vod2rWmuSuq( );
                  = false;
            }
            return urjxlemkg;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void JKq2F4V5pWL(XPSExport  )
        {
            foreach (QBUumA0CSUr8JXLEMKG urjxlemkg in this.La52F1ULjvL.Values)
            {
                urjxlemkg.X1t2rUPY0wD( );
            }
        }
    }
}

