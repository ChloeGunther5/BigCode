namespace FastReport.Barcode
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    public class BarcodeCodabar : LinearBarcodeBase
    {
        private static jFtNayfeCGYeyAROxfj[] soeIEBfasfp;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static BarcodeCodabar()
        {
            jFtNayfeCGYeyAROxfj[] oxfjArray = new jFtNayfeCGYeyAROxfj[20];
            oxfjArray[0] = new jFtNayfeCGYeyAROxfj("1", "5050615");
            oxfjArray[1] = new jFtNayfeCGYeyAROxfj("2", "5051506");
            oxfjArray[2] = new jFtNayfeCGYeyAROxfj("3", "6150505");
            oxfjArray[3] = new jFtNayfeCGYeyAROxfj("4", "5060515");
            oxfjArray[4] = new jFtNayfeCGYeyAROxfj("5", "6050515");
            oxfjArray[5] = new jFtNayfeCGYeyAROxfj("6", "5150506");
            oxfjArray[6] = new jFtNayfeCGYeyAROxfj("7", "5150605");
            oxfjArray[7] = new jFtNayfeCGYeyAROxfj("8", "5160505");
            oxfjArray[8] = new jFtNayfeCGYeyAROxfj("9", "6051505");
            oxfjArray[9] = new jFtNayfeCGYeyAROxfj("0", "5050516");
            oxfjArray[10] = new jFtNayfeCGYeyAROxfj("-", "5051605");
            oxfjArray[11] = new jFtNayfeCGYeyAROxfj("$", "5061505");
            oxfjArray[12] = new jFtNayfeCGYeyAROxfj(":", "6050606");
            oxfjArray[13] = new jFtNayfeCGYeyAROxfj("/", "6060506");
            oxfjArray[14] = new jFtNayfeCGYeyAROxfj(".", "6060605");
            oxfjArray[15] = new jFtNayfeCGYeyAROxfj("+", "5060606");
            oxfjArray[0x10] = new jFtNayfeCGYeyAROxfj("A", "5061515");
            oxfjArray[0x11] = new jFtNayfeCGYeyAROxfj("B", "5151506");
            oxfjArray[0x12] = new jFtNayfeCGYeyAROxfj("C", "5051516");
            oxfjArray[0x13] = new jFtNayfeCGYeyAROxfj("D", "5051615");
            soeIEBfasfp = oxfjArray;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeCodabar()
        {
            base.ax28KC29df = 2f;
            base.hxb8ax1IyS = 3f;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            string str = soeIEBfasfp[this.y4YIE6hei6Z("A")].ahsIEuAeY0l + "0";
            foreach (char ch in base.q1Z8Sui38C)
            {
                int index = this.y4YIE6hei6Z(ch.ToString());
                str = str + soeIEBfasfp[index].ahsIEuAeY0l + "0";
            }
            return (str + soeIEBfasfp[this.y4YIE6hei6Z("B")].ahsIEuAeY0l);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private int y4YIE6hei6Z(string  )
        {
            for (int i = 0; i < soeIEBfasfp.Length; i++)
            {
                if (  == soeIEBfasfp[i].DRqIEytqpg6)
                {
                    return i;
                }
            }
            return -1;
        }

        public override bool IsNumeric =>
            false;

        [StructLayout(LayoutKind.Sequential)]
        private struct jFtNayfeCGYeyAROxfj
        {
            public string DRqIEytqpg6;
            public string ahsIEuAeY0l;
            [MethodImpl(MethodImplOptions.NoInlining)]
            public jFtNayfeCGYeyAROxfj(string  , string  )
            {
                this.DRqIEytqpg6 =  ;
                this.ahsIEuAeY0l =  ;
            }
        }
    }
}

