namespace enu8tGHgMB2vXu6c7dH
{
    using FastReport.Utils;
    using System;
    using System.Runtime.CompilerServices;

    internal class STnK3mH1fm9VMlEWwCs
    {
        private XmlItem cpO2A58COKS = new XmlItem();
        private XmlItem Hcw2An3hnF8;
        private int Vqc2AX6Ufgs;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public STnK3mH1fm9VMlEWwCs()
        {
            this.cpO2A58COKS.Name = "outline";
            this.Oxo2AZ0urku();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void dGK2YzuVFrR(string  , int  , float  )
        {
            this.Hcw2An3hnF8 = this.Hcw2An3hnF8.Add();
            this.Hcw2An3hnF8.Name = "item";
            this.Hcw2An3hnF8.SetProp("Text", Converter.ToXml( ));
            this.Hcw2An3hnF8.SetProp("Page",  .ToString());
            this.Hcw2An3hnF8.SetProp("Offset", Converter.ToString( ));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void FRn2YcsJSOk(XmlItem  , float  )
        {
            int num = int.Parse( .GetProp("Page"));
            float num2 = Converter.StringToFloat( .GetProp("Offset"));
             .SetProp("Page", Converter.ToString(num + 1));
             .SetProp("Offset", Converter.ToString(num2 +  ));
            for (int i = 0; i <  .Count; i++)
            {
                this.FRn2YcsJSOk( [i],  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void fRp2YJGNZ1s(XmlItem  , float  )
        {
            if ((  != null) && ( .Parent != null))
            {
                int index =  .Parent.IndexOf( );
                if ((index + 1) <  .Parent.Count)
                {
                      =  .Parent[index + 1];
                    float num2 = Converter.StringToFloat( .GetProp("Offset"));
                    this.FRn2YcsJSOk( ,   - num2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void jdF2A2cIjfM()
        {
            if (!ReferenceEquals(this.Hcw2An3hnF8, this.cpO2A58COKS))
            {
                this.Hcw2An3hnF8 = this.Hcw2An3hnF8.Parent;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void L762AocZfP0()
        {
            this.Woa2AginjXC(this.Vqc2AX6Ufgs);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Og12AIwII8e()
        {
            this.Woa2AginjXC(-1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Opo2AVqBf4K()
        {
            this.Vqc2AX6Ufgs = (this.cpO2A58COKS.Count == 0) ? -1 : this.cpO2A58COKS.Count;
            this.Oxo2AZ0urku();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Oxo2AZ0urku()
        {
            this.Hcw2An3hnF8 = this.cpO2A58COKS;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal XmlItem rvl2AknAfnB() => 
            (this.Hcw2An3hnF8.Count == 0) ? null : this.Hcw2An3hnF8[this.Hcw2An3hnF8.Count - 1];

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Woa2AginjXC(int  )
        {
            if (  == -1)
            {
                this.cpO2A58COKS.Clear();
            }
            else if (  < this.cpO2A58COKS.Count)
            {
                this.cpO2A58COKS.Items[ ].Dispose();
            }
            this.Oxo2AZ0urku();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal bool zW52AA03oB9() => 
            this.cpO2A58COKS.Count == 0;

        public XmlItem Xml
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cpO2A58COKS;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.cpO2A58COKS = value;
                this.Hcw2An3hnF8 = this.cpO2A58COKS;
                value.Parent = null;
            }
        }
    }
}

