namespace Kx845kRRwk065ygcMy1
{
    using NS4Z51dQOYwCL8PFr0W;
    using System;
    using System.Collections;
    using System.Runtime.CompilerServices;
    using TUdOu4FxiYJaQeJMUOb;

    internal sealed class mn9W3SR22Sfuf87a62k
    {
        private ALxjdndB4L61wG9jUKF dsPIDVIReit;
        private ArrayList DkCIDoW6783;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public mn9W3SR22Sfuf87a62k(ALxjdndB4L61wG9jUKF  )
        {
            if (!ALxjdndB4L61wG9jUKF.aFKbg5CXsC.Equals( ))
            {
                throw new ArgumentException("Only QR Code is supported at this time");
            }
            this.dsPIDVIReit =  ;
            this.DkCIDoW6783 = ArrayList.Synchronized(new ArrayList(10));
            this.DkCIDoW6783.Add(new HfZlFPFsQRgOhtqnQOt( , new int[] { 1 }));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void mmgIDgJBeOR(int[]  , int  )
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
            int[] sourceArray = new HfZlFPFsQRgOhtqnQOt(this.dsPIDVIReit, destinationArray).as9IYlxOEvA( , 1).XnEIYk3uUip(this.Y0BIDIk7QqM( ))[1].VEhIY8UpeIZ();
            int num2 =   - sourceArray.Length;
            for (int i = 0; i < num2; i++)
            {
                 [length + i] = 0;
            }
            Array.Copy(sourceArray, 0,  , length + num2, sourceArray.Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private HfZlFPFsQRgOhtqnQOt Y0BIDIk7QqM(int  )
        {
            if (  >= this.DkCIDoW6783.Count)
            {
                HfZlFPFsQRgOhtqnQOt ot = (HfZlFPFsQRgOhtqnQOt) this.DkCIDoW6783[this.DkCIDoW6783.Count - 1];
                for (int i = this.DkCIDoW6783.Count; i <=  ; i++)
                {
                    int[] numArray = new int[] { 1, this.dsPIDVIReit.ByEeuw0KKk(i - 1) };
                    HfZlFPFsQRgOhtqnQOt ot2 = ot.kwXIYADG0Vy(new HfZlFPFsQRgOhtqnQOt(this.dsPIDVIReit, numArray));
                    this.DkCIDoW6783.Add(ot2);
                    ot = ot2;
                }
            }
            return (HfZlFPFsQRgOhtqnQOt) this.DkCIDoW6783[ ];
        }
    }
}

