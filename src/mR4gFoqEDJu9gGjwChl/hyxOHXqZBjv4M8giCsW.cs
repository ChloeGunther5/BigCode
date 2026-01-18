namespace mR4gFoqEDJu9gGjwChl
{
    using NT8I08qNLb5eFlK7At0;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using System.Windows.Forms;

    internal class hyxOHXqZBjv4M8giCsW : RichTextBox
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        private int f3G2mx3AHdu(float  ) => 
            (int) ((  / 96f) * 1440f);

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ib12mQq2VHW(ref e0RyhtqIaoMEYUlIpWO  )
        {
            uun2mPoKoyi(base.Handle, 0x444, 1, ref  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KqU2md6WpL7(uint  , bool  )
        {
            e0RyhtqIaoMEYUlIpWO structure = new e0RyhtqIaoMEYUlIpWO();
            structure.X8r20sW786G = Marshal.SizeOf(structure);
            structure.zcH20tK3v1o =  ;
            if ( )
            {
                structure.oSv20REsfVC =  ;
            }
            this.ib12mQq2VHW(ref structure);
        }

        [DllImport("user32", EntryPoint="SendMessage", CharSet=CharSet.Auto)]
        private static extern int lCq2ma4LcHE(IntPtr  , int  , int  , IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void mYG2myNfmIT(string  )
        {
            e0RyhtqIaoMEYUlIpWO structure = new e0RyhtqIaoMEYUlIpWO();
            structure.X8r20sW786G = Marshal.SizeOf(structure);
            structure.zcH20tK3v1o = 0x20000000;
            structure.hHE20Gt7pLo = new char[0x20];
             .CopyTo(0, structure.hHE20Gt7pLo, 0, Math.Min( .Length, 0x1f));
            this.ib12mQq2VHW(ref structure);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnHandleCreated(EventArgs  )
        {
            base.OnHandleCreated( );
            yIO2mmfNZ19(base.Handle, 0x4ca, 1, 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private float PrV2mfQKyrR(int  ) => 
            (((float)  ) / 1440f) * 96f;

        [DllImport("kernel32.dll", EntryPoint="LoadLibrary", CharSet=CharSet.Auto)]
        private static extern IntPtr QJb2mHA2Mm3(string  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void rGV2mc0mLKh(bool  )
        {
            this.KqU2md6WpL7(2,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Rq72mrRp4HY(bool  )
        {
            this.KqU2md6WpL7(1,  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public int Ruq2mBBUmlO(Graphics  , Graphics  , RectangleF  , int  , int  , bool  , out int  )
        {
            fAhcAbq3OCinBqMMbtb mbtb;
            qx3E10qbuL7yPxfe2s2 pxfes;
            qx3E10qbuL7yPxfe2s2 pxfes2;
            SfRAY6qjR7AQCF4WiZJ izj;
            mbtb.mK520mCEL5V =  ;
            mbtb.dZe200Fu8gl =  ;
            pxfes.qEr20dSly49 = this.f3G2mx3AHdu( .Left);
            pxfes.M5o206yuUVe = this.f3G2mx3AHdu( .Top);
            pxfes.DjR20BnBNlQ = this.f3G2mx3AHdu( .Right);
            pxfes.Tk620y8pGra = this.f3G2mx3AHdu( .Bottom);
            pxfes2.qEr20dSly49 = pxfes.qEr20dSly49;
            pxfes2.M5o206yuUVe = pxfes.M5o206yuUVe;
            pxfes2.DjR20BnBNlQ = pxfes.DjR20BnBNlQ;
            pxfes2.Tk620y8pGra = pxfes.Tk620y8pGra;
            IntPtr hdc =  .GetHdc();
            IntPtr ptr2 = ReferenceEquals( ,  ) ? hdc :  .GetHdc();
            izj.HOs20QXOHtY = mbtb;
            izj.uFJ20PfaoNs = hdc;
            izj.m0A20H5kaY1 = ptr2;
            izj.SeR20xEbLwl = pxfes;
            izj.dj520fnxAf5 = pxfes2;
            int num =   ? 0 : 1;
            IntPtr ptr = Marshal.AllocCoTaskMem(Marshal.SizeOf(izj));
            Marshal.StructureToPtr(izj, ptr, false);
            int num2 = lCq2ma4LcHE(base.Handle, 0x439, num, ptr);
              = 0;
            if ( )
            {
                izj = (SfRAY6qjR7AQCF4WiZJ) Marshal.PtrToStructure(ptr, typeof(SfRAY6qjR7AQCF4WiZJ));
                  = (int) Math.Round((double) (((float) izj.SeR20xEbLwl.Tk620y8pGra) / 15f));
            }
            Marshal.FreeCoTaskMem(ptr);
             .ReleaseHdc(hdc);
            if (!ReferenceEquals( ,  ))
            {
                 .ReleaseHdc(ptr2);
            }
            yIO2mmfNZ19(base.Handle, 0x439, 0, 0);
            return num2;
        }

        [DllImport("user32", EntryPoint="SendMessage", CharSet=CharSet.Auto)]
        private static extern int tte2m0OMu5n(IntPtr  , int  , int  , ref ws5hURqKQ42UiLifTQf  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public void u372mJb0VEC(bool  )
        {
            this.KqU2md6WpL7(4,  );
        }

        [DllImport("user32", EntryPoint="SendMessage", CharSet=CharSet.Auto)]
        private static extern int uun2mPoKoyi(IntPtr  , int  , int  , ref e0RyhtqIaoMEYUlIpWO  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public int XLX2m6fbor4(Graphics  , Graphics  , RectangleF  , int  , int  , bool  )
        {
            int num;
            return this.Ruq2mBBUmlO( ,  ,  ,  ,  ,  , out num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void y8D2mu48e1v(int  )
        {
            e0RyhtqIaoMEYUlIpWO structure = new e0RyhtqIaoMEYUlIpWO();
            structure.X8r20sW786G = Marshal.SizeOf(structure);
            structure.zcH20tK3v1o = 0x80000000;
            structure.QWs20CM4BLq =   * 20;
            this.ib12mQq2VHW(ref structure);
        }

        [DllImport("user32", EntryPoint="SendMessage", CharSet=CharSet.Auto)]
        private static extern int yIO2mmfNZ19(IntPtr  , int  , int  , int  );

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden), Browsable(false)]
        public zNGIuxqXoYaNGENp68R djf2028hCns
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                ws5hURqKQ42UiLifTQf structure = new ws5hURqKQ42UiLifTQf();
                structure.lG520IygfWQ = Marshal.SizeOf(structure);
                tte2m0OMu5n(base.Handle, 0x43d, 1, ref structure);
                return (((structure.lYZ20gVvpkp & 8) != 0) ? ((zNGIuxqXoYaNGENp68R) structure.CyY20lulq0a) : ((zNGIuxqXoYaNGENp68R) 1));
            }
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                ws5hURqKQ42UiLifTQf structure = new ws5hURqKQ42UiLifTQf();
                structure.lG520IygfWQ = Marshal.SizeOf(structure);
                structure.lYZ20gVvpkp = 8;
                structure.CyY20lulq0a = (short) value;
                tte2m0OMu5n(base.Handle, 0x447, 1, ref structure);
            }
        }

        protected override System.Windows.Forms.CreateParams CreateParams
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                System.Windows.Forms.CreateParams createParams = base.CreateParams;
                if (QJb2mHA2Mm3("msftedit.dll") != IntPtr.Zero)
                {
                    createParams.ClassName = "RICHEDIT50W";
                }
                return createParams;
            }
        }

        [StructLayout(LayoutKind.Sequential, CharSet=CharSet.Auto)]
        private struct e0RyhtqIaoMEYUlIpWO
        {
            public int X8r20sW786G;
            public uint zcH20tK3v1o;
            public uint oSv20REsfVC;
            public int QWs20CM4BLq;
            public int xNq20jbEHJW;
            public int NNe20EUumnm;
            public byte KvC20UkIssE;
            public byte hio209OjwFh;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=0x20)]
            public char[] hHE20Gt7pLo;
            public short ESl203MHBRW;
            public short u6520WV5doc;
            public int aKU20eOb9Xp;
            public int dEN20bfyff4;
            public uint Cbt20wTbPcK;
            public short le720h4gCRo;
            public short y7J20FLQAHB;
            public byte pRC20DnCEdJ;
            public byte vV320qJ9Spp;
            public byte CEk20KhF0YX;
            public byte GYX20au6igN;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct fAhcAbq3OCinBqMMbtb
        {
            public int mK520mCEL5V;
            public int dZe200Fu8gl;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct qx3E10qbuL7yPxfe2s2
        {
            public int qEr20dSly49;
            public int M5o206yuUVe;
            public int DjR20BnBNlQ;
            public int Tk620y8pGra;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct SfRAY6qjR7AQCF4WiZJ
        {
            public IntPtr uFJ20PfaoNs;
            public IntPtr m0A20H5kaY1;
            public hyxOHXqZBjv4M8giCsW.qx3E10qbuL7yPxfe2s2 SeR20xEbLwl;
            public hyxOHXqZBjv4M8giCsW.qx3E10qbuL7yPxfe2s2 dj520fnxAf5;
            public hyxOHXqZBjv4M8giCsW.fAhcAbq3OCinBqMMbtb HOs20QXOHtY;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct ws5hURqKQ42UiLifTQf
        {
            public int lG520IygfWQ;
            public uint lYZ20gVvpkp;
            public short ufL20VyhGKU;
            public short aNr20oNTHME;
            public int qTS20p08yqC;
            public int MlC20YNVmCU;
            public int hI020A6Es4v;
            public short CyY20lulq0a;
            public short JLn20kTZuXf;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst=0x20)]
            public int[] pXQ208pVL0U;
            public int yo2205K0Vu7;
            public int nNG20nOVfPr;
            public int eNu20XMBJ0s;
            public short dbx20MiDspw;
            public byte Qch20iSpN79;
            public byte Qv220S834Zj;
            public short CeS207gPe8G;
            public short hue204rqNxF;
            public short go5201b2IWO;
            public short Gvf20OAby0Q;
            public short Ibv20vEOuvA;
            public short P4w20NivuSe;
            public short NHN20Ltolwh;
            public short Hjs20TD6FGc;
        }
    }
}

