namespace aFRGIN0uwB5FJuCt7tk
{
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal class JQesg60QvXLytjaOOvB
    {
        private List<pJpOXi0oS3jcDhloKCT> LNb2Qeovuch = new List<pJpOXi0oS3jcDhloKCT>();
        private List<pJpOXi0oS3jcDhloKCT> XJe2Qb9kOF6;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void a5w2QUkivFn()
        {
            this.XJe2Qb9kOF6 = this.LNb2Qeovuch;
            this.LNb2Qeovuch = new List<pJpOXi0oS3jcDhloKCT>();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public pJpOXi0oS3jcDhloKCT Bdg2QCoqmry(string  ) => 
            this.FG72QjtJ6VM( , this.LNb2Qeovuch);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void BjN2QtrESOL(string  , int  , float  )
        {
            pJpOXi0oS3jcDhloKCT item = new pJpOXi0oS3jcDhloKCT {
                l8t2QwCfnka =  ,
                X1H2QhNiQ06 =  ,
                co72QFtgDbT =  
            };
            this.LNb2Qeovuch.Add(item);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void BVJ2Qss1FPN(int  , float  )
        {
            if ((  >= 0) && (  < this.LNb2Qeovuch.Count))
            {
                float num = this.LNb2Qeovuch[ ].co72QFtgDbT;
                float num2 =   - num;
                for (int i =  ; i < this.LNb2Qeovuch.Count; i++)
                {
                    pJpOXi0oS3jcDhloKCT local2 = this.LNb2Qeovuch[i];
                    local2.X1H2QhNiQ06++;
                    pJpOXi0oS3jcDhloKCT local3 = this.LNb2Qeovuch[i];
                    local3.co72QFtgDbT += num2;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void cwQ2QEyaBiX()
        {
            this.LNb2Qeovuch.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private pJpOXi0oS3jcDhloKCT FG72QjtJ6VM(string  , List<pJpOXi0oS3jcDhloKCT> fnyQmt0Do8RSdX4NQtI)
        {
            pJpOXi0oS3jcDhloKCT okct2;
            if (fnyQmt0Do8RSdX4NQtI == null)
            {
                return null;
            }
            using (List<pJpOXi0oS3jcDhloKCT>.Enumerator enumerator = fnyQmt0Do8RSdX4NQtI.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        pJpOXi0oS3jcDhloKCT current = enumerator.Current;
                        if (current.l8t2QwCfnka !=  )
                        {
                            continue;
                        }
                        okct2 = current;
                    }
                    else
                    {
                        return null;
                    }
                    break;
                }
            }
            return okct2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal int fG82Q3TgMOl() => 
            this.LNb2Qeovuch.Count;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void prY2QGXH7p8(XmlItem  )
        {
            this.cwQ2QEyaBiX();
            for (int i = 0; i <  .Count; i++)
            {
                XmlItem item =  [i];
                this.BjN2QtrESOL(Converter.FromXml(item.GetProp("Name")), int.Parse(item.GetProp("Page")), (float) Converter.FromString(typeof(float), item.GetProp("Offset")));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Trv2Q9UMtpD(XmlItem  )
        {
             .Clear();
            foreach (pJpOXi0oS3jcDhloKCT okct in this.LNb2Qeovuch)
            {
                XmlItem item =  .Add();
                item.Name = "item";
                item.SetProp("Name", Converter.ToXml(okct.l8t2QwCfnka));
                item.SetProp("Page", okct.X1H2QhNiQ06.ToString());
                item.SetProp("Offset", Converter.ToString(okct.co72QFtgDbT));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int wQ42QRkWKbM(string  )
        {
            pJpOXi0oS3jcDhloKCT okct = this.Bdg2QCoqmry( );
            okct ??= this.FG72QjtJ6VM( , this.XJe2Qb9kOF6);
            return ((okct == null) ? 0 : (okct.X1H2QhNiQ06 + 1));
        }

        internal class pJpOXi0oS3jcDhloKCT
        {
            public string l8t2QwCfnka;
            public int X1H2QhNiQ06;
            public float co72QFtgDbT;
        }
    }
}

