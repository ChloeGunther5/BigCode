namespace FastReport.Cloud.StorageClient.SkyDrive
{
    using System;
    using System.Runtime.CompilerServices;

    public class ClientInfo
    {
        private string kkV2rcjFBCI;
        private string kjv2rJqGHDF;
        private string NuS2rzeAkJw;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ClientInfo(string name, string id, string secret)
        {
            this.kkV2rcjFBCI = name;
            this.kjv2rJqGHDF = id;
            this.NuS2rzeAkJw = secret;
        }

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kkV2rcjFBCI;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kkV2rcjFBCI = value;
        }

        public string Id
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kjv2rJqGHDF;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kjv2rJqGHDF = value;
        }

        public string Secret
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.NuS2rzeAkJw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.NuS2rzeAkJw = value;
        }
    }
}

