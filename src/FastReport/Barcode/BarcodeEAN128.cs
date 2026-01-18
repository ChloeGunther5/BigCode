namespace FastReport.Barcode
{
    using System;
    using System.Runtime.CompilerServices;

    public class BarcodeEAN128 : Barcode128
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public BarcodeEAN128()
        {
            base.AutoEncode = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override string WVrjwl3eGOH()
        {
            base.AutoEncode = false;
            string str = base.q1Z8Sui38C;
            base.q1Z8Sui38C = "&C;" + base.q1Z8Sui38C.Replace("(", "&1;").Replace(")", "");
            string str2 = base.WVrjwl3eGOH();
            base.q1Z8Sui38C = str;
            return str2;
        }
    }
}

