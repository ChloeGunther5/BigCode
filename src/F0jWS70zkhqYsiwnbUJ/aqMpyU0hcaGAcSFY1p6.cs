namespace F0jWS70zkhqYsiwnbUJ
{
    using DZmHi7az5nlAEDjLlv9;
    using hbd0LbWHgPTX2D3wwZ3;
    using System;
    using System.Collections.Generic;
    using System.Runtime.CompilerServices;

    internal sealed class aqMpyU0hcaGAcSFY1p6
    {
        private readonly Krc04pWdVZCSetTDtdU wpG2cI7VPgE;
        private readonly IList<CMEF2uahEur0c2LLqq4> nDM2cg0G6dH;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public aqMpyU0hcaGAcSFY1p6(Krc04pWdVZCSetTDtdU  )
        {
            this.wpG2cI7VPgE =  ;
            this.nDM2cg0G6dH = new List<CMEF2uahEur0c2LLqq4>();
            this.nDM2cg0G6dH.Add(new CMEF2uahEur0c2LLqq4( , new int[] { 1 }));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void J5W2c2bodB5(int[]  , int  )
        {
            if (  == 0)
            {
                throw new ArgumentException("No error correction bytes");
            }
            int length =  .Length -  ;
            if (length <= 0)
            {
                throw new ArgumentException("No data bytes provided");
            }
            int[] destinationArray = new int[length];
            Array.Copy( , 0, destinationArray, 0, length);
            int[] sourceArray = new CMEF2uahEur0c2LLqq4(this.wpG2cI7VPgE, destinationArray).pIUIprZBhsG( , 1).SNVIpcsSTm9(this.X9R2cZFncWO( ))[1].KohIpJdX6og();
            int num2 =   - sourceArray.Length;
            for (int i = 0; i < num2; i++)
            {
                 [length + i] = 0;
            }
            Array.Copy(sourceArray, 0,  , length + num2, sourceArray.Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private CMEF2uahEur0c2LLqq4 X9R2cZFncWO(int  )
        {
            if (  >= this.nDM2cg0G6dH.Count)
            {
                CMEF2uahEur0c2LLqq4 lqq = this.nDM2cg0G6dH[this.nDM2cg0G6dH.Count - 1];
                for (int i = this.nDM2cg0G6dH.Count; i <=  ; i++)
                {
                    int[] numArray = new int[] { 1, this.wpG2cI7VPgE.Ny0IHryAmJr((i - 1) + this.wpG2cI7VPgE.awdIxobJYJ6()) };
                    CMEF2uahEur0c2LLqq4 item = lqq.OYxIpyJEgnf(new CMEF2uahEur0c2LLqq4(this.wpG2cI7VPgE, numArray));
                    this.nDM2cg0G6dH.Add(item);
                    lqq = item;
                }
            }
            return this.nDM2cg0G6dH[ ];
        }
    }
}

