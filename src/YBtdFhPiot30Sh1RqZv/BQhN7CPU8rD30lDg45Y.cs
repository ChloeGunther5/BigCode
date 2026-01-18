namespace YBtdFhPiot30Sh1RqZv
{
    using fTDFqV0Vv6euMPUAe1D;
    using QVNKN50n3L7tV174c6x;
    using System;
    using System.Runtime.CompilerServices;
    using System.Text;

    internal abstract class BQhN7CPU8rD30lDg45Y
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected BQhN7CPU8rD30lDg45Y()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual int BGjjIAIts8w() => 
            20;

        protected abstract string cT6jIbjr4oM(bool  , long  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public string Ex92s4nysli(decimal  , bool  , string  , string  , string  , string  , string  , string  ) => 
            this.hhh2sineZKl( , new SilE6Y053JnmEt0glLr( ,  ,  ,  ), new SilE6Y053JnmEt0glLr( ,  ,  ,  ));

        protected abstract SilE6Y053JnmEt0glLr FBwjIiw24Ru();
        [MethodImpl(MethodImplOptions.NoInlining)]
        private string hhh2sineZKl(decimal  , SilE6Y053JnmEt0glLr  , SilE6Y053JnmEt0glLr  )
        {
            bool flag = false;
            if (  < 0M)
            {
                  = - ;
                flag = true;
            }
            long num = (long)  ;
            int num2 = (int) (((  - num) + 0.005M) * 100M);
            StringBuilder builder = new StringBuilder();
            this.YW4jIkKaGrB(num,  , builder);
            if (flag)
            {
                builder.Insert(0, this.oOgjIQtPrew() + " ");
            }
            if (  != null)
            {
                builder.Append(this.QvAjIJhyGU8() + num2.ToString("00 "));
                builder.Append(this.X7YjIa1aCEa((long) num2,  ));
            }
            builder[0] = char.ToUpper(builder[0]);
            return builder.ToString();
        }

        protected abstract string KIMjI5jaFA3();
        protected abstract SilE6Y053JnmEt0glLr kT1jIPpMd4S();
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual string MrojI1Qcbqy() => 
            " ";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string N8E2s7FWh9T(decimal  , bool  , string  , string  , string  ) => 
            this.hhh2sineZKl( , new SilE6Y053JnmEt0glLr( ,  ,  ,  ), null);

        protected abstract string oOgjIQtPrew();
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual string QvAjIJhyGU8() => 
            "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public string rAH2sS62hE7(decimal  , string  )
        {
            string str;
            try
            {
                HObawF0Sq2mUq8AriY8 iy = this.wMqjIWh0ALP( );
                str = this.hhh2sineZKl( , iy.SsB2yQsoK0B, iy.rgY2yd320tQ);
            }
            catch
            {
                string[] strArray = new string[] { "Currency \"",  , "\" is not defined in the \"", base.GetType().Name, "\" converter." };
                throw new Exception(string.Concat(strArray));
            }
            return str;
        }

        protected abstract SilE6Y053JnmEt0glLr rakjIgJ61Vb();
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual string RLIjIRpPauL() => 
            " ";

        protected abstract SilE6Y053JnmEt0glLr rm3jI2HDAa3();
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual string UQEjINnA3jo(long  , SilE6Y053JnmEt0glLr  )
        {
            long num =   % 0x3e8L;
            if (num == 0L)
            {
                return "";
            }
            StringBuilder builder = new StringBuilder();
            string str = this.xGVjIO1Lr8L( .s5H2yP9aiVx, num);
            if (str != "")
            {
                builder.Append(str);
            }
            string str2 = this.RLIjIRpPauL();
            if ((  < 0x3e8L) && (str == ""))
            {
                str2 = "";
            }
            num = num % ((long) 100);
            if (num < this.BGjjIAIts8w())
            {
                string str3 = this.VaHjISg0IL2( .s5H2yP9aiVx, num);
                if (str3 != "")
                {
                    builder.Append(str2 + str3);
                }
            }
            else
            {
                string str4 = this.cT6jIbjr4oM( .s5H2yP9aiVx, num / ((long) 10));
                string str5 = this.VaHjISg0IL2( .s5H2yP9aiVx, num % ((long) 10));
                if ((str4 != "") && (str5 != ""))
                {
                    builder.Append(str2 + str4 + this.MrojI1Qcbqy() + str5);
                }
                else if (str4 != "")
                {
                    builder.Append(str2 + str4);
                }
                else if (str5 != "")
                {
                    builder.Append(str2 + str5);
                }
            }
            builder.Append(" ");
            builder.Append(this.X7YjIa1aCEa( ,  ));
            if (builder.Length != 0)
            {
                builder.Append(" ");
            }
            return builder.ToString().TrimStart(new char[] { ' ' });
        }

        protected abstract string VaHjISg0IL2(bool  , long  );
        protected abstract HObawF0Sq2mUq8AriY8 wMqjIWh0ALP(string  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual string X7YjIa1aCEa(long  , SilE6Y053JnmEt0glLr  ) => 
            ((  % ((long) 100)) != 1L) ?  .Uuw2yfrwpHV :  .nli2yH8rD6H;

        protected abstract string xGVjIO1Lr8L(bool  , long  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void YW4jIkKaGrB(long  , SilE6Y053JnmEt0glLr  , StringBuilder  )
        {
            if (  == 0L)
            {
                 .Append(this.KIMjI5jaFA3() + " " +  .Uuw2yfrwpHV + " ");
            }
            else
            {
                if ((  % 0x3e8L) != 0L)
                {
                     .Append(this.UQEjINnA3jo( ,  ));
                }
                else
                {
                     .Append( .Uuw2yfrwpHV + " ");
                }
                  /= 0x3e8L;
                 .Insert(0, this.UQEjINnA3jo( , this.FBwjIiw24Ru()));
                  /= 0x3e8L;
                 .Insert(0, this.UQEjINnA3jo( , this.rakjIgJ61Vb()));
                  /= 0x3e8L;
                 .Insert(0, this.UQEjINnA3jo( , this.kT1jIPpMd4S()));
                  /= 0x3e8L;
                 .Insert(0, this.UQEjINnA3jo( , this.rm3jI2HDAa3()));
            }
        }
    }
}

