namespace FastReport.Export.Email
{
    using FastReport.TypeConverters;
    using System;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class EmailSettings
    {
        private string dPE2SOg4L5M = "";
        private string miO2SvEtv7r = "";
        private string Jcx2SNZ6NMm = "";
        private string J7C2SLmEQov = "";
        private int S7N2STkAsT9 = 0x19;
        private string MAl2SssBQfN = "";
        private string o4m2StHYZJJ = "";
        private bool Rj72SR4QvlZ;
        private bool Jkb2SCW0tDh = true;
        private bool R4m2SjvR3RB;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(EmailSettings source)
        {
            this.Address = source.Address;
            this.Name = source.Name;
            this.MessageTemplate = source.MessageTemplate;
            this.Host = source.Host;
            this.Port = source.Port;
            this.UserName = source.UserName;
            this.Password = source.Password;
            this.EnableSSL = source.EnableSSL;
            this.AllowUI = source.AllowUI;
            this.UseMAPI = source.UseMAPI;
        }

        public string Address
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dPE2SOg4L5M;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dPE2SOg4L5M = value;
        }

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.miO2SvEtv7r;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.miO2SvEtv7r = value;
        }

        public string MessageTemplate
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Jcx2SNZ6NMm;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Jcx2SNZ6NMm = value;
        }

        public string Host
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.J7C2SLmEQov;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.J7C2SLmEQov = value;
        }

        [DefaultValue(0x19)]
        public int Port
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.S7N2STkAsT9;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.S7N2STkAsT9 = value;
        }

        public string UserName
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.MAl2SssBQfN;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.MAl2SssBQfN = value;
        }

        public string Password
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.o4m2StHYZJJ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.o4m2StHYZJJ = value;
        }

        [DefaultValue(false)]
        public bool EnableSSL
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Rj72SR4QvlZ;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Rj72SR4QvlZ = value;
        }

        [DefaultValue(true)]
        public bool AllowUI
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Jkb2SCW0tDh;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Jkb2SCW0tDh = value;
        }

        [DefaultValue(false)]
        public bool UseMAPI
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.R4m2SjvR3RB;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.R4m2SjvR3RB = value;
        }
    }
}

