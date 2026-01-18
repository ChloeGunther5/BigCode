namespace FastReport
{
    using FastReport.TypeConverters;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;

    [TypeConverter(typeof(FRExpandableObjectConverter))]
    public class EmailSettings
    {
        private string[] dAv2EAjZpuk;
        private string HYN2ElCd1IP;
        private string kHE2EktRdwH;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public EmailSettings()
        {
            this.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void any2EZ6YqSZ(FRWriter  , EmailSettings  )
        {
            if (this.Recipients !=  .Recipients)
            {
                 .WriteValue("EmailSettings.Recipients", this.Recipients);
            }
            if (this.Subject !=  .Subject)
            {
                 .WriteStr("EmailSettings.Subject", this.Subject);
            }
            if (this.Message !=  .Message)
            {
                 .WriteStr("EmailSettings.Message", this.Message);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void aO82EIqqOwm(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                this.dAv2EAjZpuk = null;
            }
            else
            {
                this.Recipients = value.Replace("\r\n", "\n").Split(new char[] { '\n' });
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Assign(EmailSettings source)
        {
            this.Recipients = source.Recipients;
            this.Subject = source.Subject;
            this.Message = source.Message;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Clear()
        {
            this.dAv2EAjZpuk = null;
            this.HYN2ElCd1IP = "";
            this.kHE2EktRdwH = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string ivX2E2i4mBn()
        {
            if (this.Recipients == null)
            {
                return "";
            }
            string str = "";
            foreach (string str2 in this.Recipients)
            {
                str = str + str2 + "\r\n";
            }
            return str.Substring(0, str.Length - 2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string kNG2EVFWHKq() => 
            (this.Recipients == null) ? "" : this.Recipients[0];

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal string[] pEa2Ept76VV()
        {
            if ((this.Recipients == null) || (this.Recipients.Length == 1))
            {
                return null;
            }
            List<string> list = new List<string>();
            for (int i = 1; i < this.Recipients.Length; i++)
            {
                list.Add(this.Recipients[i]);
            }
            return list.ToArray();
        }

        public string[] Recipients
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dAv2EAjZpuk;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dAv2EAjZpuk = value;
        }

        public string Subject
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.HYN2ElCd1IP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.HYN2ElCd1IP = value;
        }

        public string Message
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kHE2EktRdwH;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kHE2EktRdwH = value;
        }
    }
}

