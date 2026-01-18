namespace iIKuw8aQyPQUQw2v0tJ
{
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;

    internal class RP0G8DaBTa41UJ0lTb8 : IDisposable
    {
        private List<jdmvaPaueG6AvX2MG44> dJXI2lq1c4I = new List<jdmvaPaueG6AvX2MG44>();
        private FileStream fPRI2k8BouV;
        private string kJ8I28MHvh5;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public RP0G8DaBTa41UJ0lTb8(bool  )
        {
            if ( )
            {
                this.kJ8I28MHvh5 = Config.axvSKXcivO("");
                this.fPRI2k8BouV = new FileStream(this.kJ8I28MHvh5, FileMode.OpenOrCreate, FileAccess.ReadWrite);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Dispose()
        {
            this.vNpI2g0gGAT();
            if (this.fPRI2k8BouV != null)
            {
                this.fPRI2k8BouV.Dispose();
                this.fPRI2k8BouV = null;
                File.Delete(this.kJ8I28MHvh5);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int JASI22y2UY4(byte[]  )
        {
            jdmvaPaueG6AvX2MG44 item = new jdmvaPaueG6AvX2MG44( , this);
            this.dJXI2lq1c4I.Add(item);
            return (this.dJXI2lq1c4I.Count - 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ld4I2Vy5WBg(XmlItem  )
        {
            this.vNpI2g0gGAT();
            for (int i = 0; i <  .Count; i++)
            {
                 [i].Text =  [i].LrIIfO826tt("Stream", false);
            }
            for (int j = 0; j <  .Count; j++)
            {
                this.JASI22y2UY4(Convert.FromBase64String( [j].Text));
                 [j].Text = "";
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public byte[] T5nI2IlocmL(int  ) => 
            this.dJXI2lq1c4I[ ].Stream;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal FileStream UPUI2YBw5iG() => 
            this.fPRI2k8BouV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void vNpI2g0gGAT()
        {
            foreach (jdmvaPaueG6AvX2MG44 vxmg in this.dJXI2lq1c4I)
            {
                vxmg.Dispose();
            }
            this.dJXI2lq1c4I.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void xO4I2ovMTNY(XmlItem  )
        {
            foreach (jdmvaPaueG6AvX2MG44 vxmg in this.dJXI2lq1c4I)
            {
                XmlItem item =  .Add();
                item.Name = "item";
                item.SetProp("Stream", Converter.ToXml(vxmg.Stream));
                if (this.UPUI2YBw5iG() != null)
                {
                    vxmg.Dispose();
                }
            }
        }

        public int Count =>
            this.dJXI2lq1c4I.Count;

        private class jdmvaPaueG6AvX2MG44 : IDisposable
        {
            private byte[] PpdI2ipPSJW;
            private RP0G8DaBTa41UJ0lTb8 zwyI2SWZu2r;
            private long hYpI27ajQrT;
            private long pcUI24Fr08y;

            [MethodImpl(MethodImplOptions.NoInlining)]
            public jdmvaPaueG6AvX2MG44(byte[]  , RP0G8DaBTa41UJ0lTb8  )
            {
                this.zwyI2SWZu2r =  ;
                this.PpdI2ipPSJW =  ;
                if (this.xfQI2X4KQHv() != null)
                {
                    this.xfQI2X4KQHv().Seek(0L, SeekOrigin.End);
                    this.hYpI27ajQrT = this.xfQI2X4KQHv().Position;
                    this.pcUI24Fr08y =  .Length;
                    this.xfQI2X4KQHv().Write( , 0, (int) this.pcUI24Fr08y);
                    this.xfQI2X4KQHv().Flush();
                    this.uaYI254fU6f();
                }
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public void Dispose()
            {
                this.uaYI254fU6f();
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void uaYI254fU6f()
            {
                this.PpdI2ipPSJW = null;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            public System.IO.Stream xfQI2X4KQHv() => 
                this.zwyI2SWZu2r.UPUI2YBw5iG();

            public byte[] Stream
            {
                [MethodImpl(MethodImplOptions.NoInlining)]
                get
                {
                    if (this.xfQI2X4KQHv() != null)
                    {
                        lock (this.xfQI2X4KQHv())
                        {
                            this.xfQI2X4KQHv().Seek(this.hYpI27ajQrT, SeekOrigin.Begin);
                            this.PpdI2ipPSJW = new byte[this.pcUI24Fr08y];
                            this.xfQI2X4KQHv().Read(this.PpdI2ipPSJW, 0, (int) this.pcUI24Fr08y);
                        }
                    }
                    return this.PpdI2ipPSJW;
                }
            }
        }
    }
}

