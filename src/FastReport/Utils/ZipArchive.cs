namespace FastReport.Utils
{
    using esgUWPH4EWvqb9KnZds;
    using hHKiC4HzUf6WJFTAKEu;
    using hXImtCHYyMym5OUKIv2;
    using R1gxsFd4Fmd1aDmaCo3;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.IO.Compression;
    using System.Runtime.CompilerServices;
    using t9yoUNHt4vaH3OweSlw;

    public class ZipArchive
    {
        private string hmm2AS8esUH;
        private string D8D2A7jstYD;
        private List<M6mLkVH86y66tomZfSh> kch2A4E4e0h = new List<M6mLkVH86y66tomZfSh>();
        private List<Moe7iAHhGuZXUx9ZBSM> Yf72A12gZgs = new List<Moe7iAHhGuZXUx9ZBSM>();
        private string A9X2AOOkDot;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ZipArchive()
        {
            this.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private uint a7C2AMC5qLX(Stream  , Stream  )
        {
            int num3;
             .Position = 0L;
            int count = 0x2000;
            uint num2 = epishmd8gtyeNScfgtK.Hc5KUlvhUc();
            byte[] buffer = new byte[count];
            while ((num3 =  .Read(buffer, 0, count)) > 0)
            {
                 .Write(buffer, 0, num3);
                num2 = epishmd8gtyeNScfgtK.S6BK95cfsC(num2, buffer, 0, num3);
            }
            return epishmd8gtyeNScfgtK.sLeKGtmW6e(num2);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddDir(string DirName)
        {
            List<string> list = new List<string>();
            list.AddRange(Directory.GetFiles(DirName));
            foreach (string str in list)
            {
                if ((File.GetAttributes(str) & FileAttributes.Hidden) == 0)
                {
                    this.AddFile(str);
                }
            }
            List<string> list2 = new List<string>();
            list2.AddRange(Directory.GetDirectories(DirName));
            foreach (string str2 in list2)
            {
                if ((File.GetAttributes(str2) & FileAttributes.Hidden) == 0)
                {
                    this.AddDir(str2);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddFile(string FileName)
        {
            if (!File.Exists(FileName))
            {
                this.D8D2A7jstYD = this.D8D2A7jstYD + "File " + FileName + " not found\r";
            }
            else
            {
                this.kch2A4E4e0h.Add(new M6mLkVH86y66tomZfSh(FileName));
                if (this.hmm2AS8esUH == string.Empty)
                {
                    this.hmm2AS8esUH = Path.GetDirectoryName(FileName);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void AddStream(string fileName, Stream stream)
        {
            this.kch2A4E4e0h.Add(new M6mLkVH86y66tomZfSh(fileName, stream));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Clear()
        {
            foreach (M6mLkVH86y66tomZfSh sh in this.kch2A4E4e0h)
            {
                sh.RKR2ANGfdVy();
            }
            foreach (Moe7iAHhGuZXUx9ZBSM uxzbsm in this.Yf72A12gZgs)
            {
                uxzbsm.tDW28YMqspX();
            }
            this.kch2A4E4e0h.Clear();
            this.Yf72A12gZgs.Clear();
            this.D8D2A7jstYD = "";
            this.hmm2AS8esUH = "";
            this.A9X2AOOkDot = "";
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void R5p2AiF3vMB(Stream  , Moe7iAHhGuZXUx9ZBSM  )
        {
            if ( .Length <= 0x80L)
            {
                 .IsF28AZTiPP().rLa2AQahPRx(this.a7C2AMC5qLX( ,  .oXx28ks5csv()));
                 .IsF28AZTiPP().i7T2AmFJm71(0);
            }
            else
            {
                using (DeflateStream stream = new DeflateStream( .oXx28ks5csv(), CompressionMode.Compress, true))
                {
                     .IsF28AZTiPP().rLa2AQahPRx(this.a7C2AMC5qLX( , stream));
                }
                 .IsF28AZTiPP().i7T2AmFJm71(8);
            }
             .IsF28AZTiPP().C6x2ABDf1Cu((uint)  .oXx28ks5csv().Length);
             .IsF28AZTiPP().aYC2Arw02IR((uint)  .Length);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SaveToFile(string FileName)
        {
            using (FileStream stream = new FileStream(FileName, FileMode.Create))
            {
                this.SaveToStream(stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SaveToStream(Stream Stream)
        {
            Moe7iAHhGuZXUx9ZBSM uxzbsm;
            for (int i = 0; i < this.kch2A4E4e0h.Count; i++)
            {
                MemoryStream stream2;
                uxzbsm = new Moe7iAHhGuZXUx9ZBSM();
                uxzbsm.n2G288iytxG(stream2 = new MemoryStream());
                using (stream2)
                {
                    if (!this.kch2A4E4e0h[i].UFS2AtX8s89())
                    {
                        uxzbsm.IsF28AZTiPP().FileName = this.kch2A4E4e0h[i].Name;
                        this.kch2A4E4e0h[i].Stream.Position = 0L;
                        this.R5p2AiF3vMB(this.kch2A4E4e0h[i].Stream, uxzbsm);
                    }
                    else
                    {
                        uxzbsm.IsF28AZTiPP().FileName = this.kch2A4E4e0h[i].Name.Replace(this.hmm2AS8esUH + @"\", "");
                        using (FileStream stream = new FileStream(this.kch2A4E4e0h[i].Name, FileMode.Open))
                        {
                            this.R5p2AiF3vMB(stream, uxzbsm);
                        }
                    }
                    uxzbsm.Offset = (uint) Stream.Position;
                    uxzbsm.IsF28AZTiPP().co42AHjNV0U(this.kch2A4E4e0h[i].Pxw2AjEsP93());
                    uxzbsm.VuU28pX4F7o(Stream);
                }
                uxzbsm.n2G288iytxG(null);
                this.Yf72A12gZgs.Add(uxzbsm);
            }
            long position = Stream.Position;
            for (int j = 0; j < this.Yf72A12gZgs.Count; j++)
            {
                uxzbsm = this.Yf72A12gZgs[j];
                T9Q9uyHOGtQt8J723LO qtjlo = new T9Q9uyHOGtQt8J723LO();
                qtjlo.BrB2kpyBjwE(uxzbsm.IsF28AZTiPP().HNa2Aaf3ImY());
                qtjlo.l2o2klg4jK3(uxzbsm.IsF28AZTiPP().lii2APINi6l());
                qtjlo.ke12kgZCVML(uxzbsm.IsF28AZTiPP().axj2ADh2Js4());
                qtjlo.dmO2k51wYPV(uxzbsm.IsF28AZTiPP().o9y2AfqNlHA());
                qtjlo.wAL2kMwvPjP(uxzbsm.IsF28AZTiPP().NZU2A6AXsBq());
                qtjlo.Mk12k7SCKtw(uxzbsm.IsF28AZTiPP().pm02Aul6pER());
                qtjlo.HDk2kwGmBkp(uxzbsm.Offset);
                qtjlo.FileName = uxzbsm.IsF28AZTiPP().FileName;
                qtjlo.ybb2lu7yvJl(Stream);
            }
            gPdiWkHCIIohUs5R6nY ny = new gPdiWkHCIIohUs5R6nY();
            ny.fZ52lEAZ0Zt((ushort) this.kch2A4E4e0h.Count);
            ny.rTs2lGWepd2((ushort) this.kch2A4E4e0h.Count);
            ny.fsV2leISAPy((uint) (Stream.Position - position));
            ny.aYC2lhRA0u8((uint) position);
            ny.rwE2lO0gyKE(Stream);
        }

        public string RootFolder
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.hmm2AS8esUH;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.hmm2AS8esUH = value;
        }

        public string Errors
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.D8D2A7jstYD;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.D8D2A7jstYD = value;
        }

        public string Comment
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.A9X2AOOkDot;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.A9X2AOOkDot = value;
        }

        public int FileCount =>
            this.kch2A4E4e0h.Count;
    }
}

