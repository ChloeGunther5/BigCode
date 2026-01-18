namespace fYbSSRWWU8i5kddnrfJ
{
    using FastReport.Utils;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;

    internal class Nib7C4WRde7cnkTGhFR
    {
        private bool y1aIfPK2xHe;
        private Stream pVTIfH3UKWq;
        private StreamWriter OtGIfxKVWSi;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Nib7C4WRde7cnkTGhFR(Stream  )
        {
            this.pVTIfH3UKWq =  ;
            this.OtGIfxKVWSi = new StreamWriter(this.pVTIfH3UKWq, Encoding.UTF8);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Bj9IfF36r6M(XmlItem  , int  )
        {
            string str = this.y1aIfPK2xHe ? (this.rOXIfhGuy0P( ) + "<" +  .Name) : ("<" +  .Name);
            if ( .Text != "")
            {
                str = ! .Text.StartsWith(" ") ? (str + " " +  .Text) : (str +  .Text);
            }
            str = (( .Count != 0) || ( .Value != "")) ? (str + ">") : (str + "/>");
            if (( .Count == 0) && ( .Value != ""))
            {
                string[] strArray = new string[] { str,  .Value, "</",  .Name, ">" };
                str = string.Concat(strArray);
            }
            this.ou4Ifw4WTvl(str);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void eAhIfmUIvbh(bool  )
        {
            this.y1aIfPK2xHe =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void nGNIfqhkk7p()
        {
            this.ou4Ifw4WTvl("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ou4Ifw4WTvl(string  )
        {
            if (!this.y1aIfPK2xHe)
            {
                this.OtGIfxKVWSi.Write( );
            }
            else
            {
                this.OtGIfxKVWSi.Write(  + "\r\n");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool pa1IfapoP3k() => 
            this.y1aIfPK2xHe;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rhmIfKheDHs(XmlItem  )
        {
            this.nGNIfqhkk7p();
            this.zOpIfDDyyts( , 0);
            this.OtGIfxKVWSi.Flush();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string rOXIfhGuy0P(int  ) => 
            "".PadLeft( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zOpIfDDyyts(XmlItem  , int  )
        {
            if (!this.y1aIfPK2xHe)
            {
                  = 0;
            }
            this.Bj9IfF36r6M( ,  );
            for (int i = 0; i <  .Count; i++)
            {
                this.zOpIfDDyyts( [i],   + 2);
            }
            if ( .Count > 0)
            {
                if (!this.y1aIfPK2xHe)
                {
                    this.ou4Ifw4WTvl("</" +  .Name + ">");
                }
                else
                {
                    this.ou4Ifw4WTvl(this.rOXIfhGuy0P( ) + "</" +  .Name + ">");
                }
            }
        }
    }
}

