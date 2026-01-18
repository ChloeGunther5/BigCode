namespace FastReport.FastQueryBuilder
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Text.RegularExpressions;
    using zHcr4NGXbW9JAw9GWby;

    public class Field
    {
        private string JMFIzGlwamv;
        private string RcKIz3I5yIP = string.Empty;
        private string cHTIzWgW9Vi = string.Empty;
        private bool rQ3IzeUnXeV;
        private string qHpIzbw3Rpa;
        private string TrTIzwDlMTf;
        internal Type a29IzhumvCy;
        internal XTWjO8GrnwrfoY6Xr3j JhbIzFLAgVW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal Field()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string adSIzUOYOSl() => 
            this.JhbIzFLAgVW.Name + "." + this.Name;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string cvuIzjeqaWG(string  )
        {
            if (this.Name.IndexOfAny(" ~`!@#$%^&*()-+=[]{};:'\",.<>/?\\|".ToCharArray()) == -1)
            {
                return (this.JhbIzFLAgVW.Alias + "." + this.Name);
            }
            object[] objArray = new object[] { this.JhbIzFLAgVW.Alias, ".",  [0], this.Name,  [1] };
            return string.Concat(objArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string Pb7IzE0uoCA(string  , bool  ) => 
            !  ? (this.JhbIzFLAgVW.Alias + "." + this.Name) : this.cvuIzjeqaWG( );

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override string ToString() => 
            this.Name + "(" + this.a29IzhumvCy.Name + ")";

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.JMFIzGlwamv;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.JMFIzGlwamv = value;
        }

        public string Alias
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.RcKIz3I5yIP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.RcKIz3I5yIP = value.Trim();
        }

        public string Filter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.cHTIzWgW9Vi;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.cHTIzWgW9Vi = value.Trim();
                if ((this.cHTIzWgW9Vi != string.Empty) && !new Regex("^(=|<|>).*").IsMatch(this.cHTIzWgW9Vi))
                {
                    if (this.a29IzhumvCy == this.cHTIzWgW9Vi.GetType())
                    {
                        this.cHTIzWgW9Vi = "'" + this.cHTIzWgW9Vi + "'";
                    }
                    this.cHTIzWgW9Vi = '=' + this.cHTIzWgW9Vi;
                }
            }
        }

        public bool Group
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.rQ3IzeUnXeV;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.rQ3IzeUnXeV = value;
        }

        public string Order
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.qHpIzbw3Rpa;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.qHpIzbw3Rpa = value;
        }

        public string Func
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TrTIzwDlMTf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TrTIzwDlMTf = value;
        }
    }
}

