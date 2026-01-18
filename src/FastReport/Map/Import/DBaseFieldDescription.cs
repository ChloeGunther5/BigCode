namespace FastReport.Map.Import
{
    using System;
    using System.Runtime.CompilerServices;

    public class DBaseFieldDescription
    {
        private string zKAIUSxerhu;
        private DBaseFieldType HUCIU7OZmni;
        private int uApIU4i5RNU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DBaseFieldDescription()
        {
            this.zKAIUSxerhu = "";
            this.HUCIU7OZmni = DBaseFieldType.Char;
            this.uApIU4i5RNU = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DBaseFieldDescription(string name, DBaseFieldType type, int length)
        {
            this.zKAIUSxerhu = name;
            this.HUCIU7OZmni = type;
            this.uApIU4i5RNU = length;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DBaseFieldDescription(string name, string type, int length)
        {
            this.zKAIUSxerhu = name;
            this.oF3IUiGlBYC(type);
            this.uApIU4i5RNU = length;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void oF3IUiGlBYC(string  )
        {
            if (  == "C")
            {
                this.HUCIU7OZmni = DBaseFieldType.Char;
            }
            else if (  == "D")
            {
                this.HUCIU7OZmni = DBaseFieldType.Date;
            }
            else if (  == "N")
            {
                this.HUCIU7OZmni = DBaseFieldType.Numeric;
            }
            else if (  == "L")
            {
                this.HUCIU7OZmni = DBaseFieldType.Logical;
            }
            else if (  == "M")
            {
                this.HUCIU7OZmni = DBaseFieldType.Memo;
            }
            else
            {
                this.HUCIU7OZmni = DBaseFieldType.Char;
            }
        }

        public string Name =>
            this.zKAIUSxerhu;

        public DBaseFieldType Type =>
            this.HUCIU7OZmni;

        public int Length =>
            this.uApIU4i5RNU;
    }
}

