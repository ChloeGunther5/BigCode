namespace FastReport.Map.Import
{
    using FastReport.Map;
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Text;

    public class DbfFileImport
    {
        private string EeKIU8mADv5;
        private Stream n3UIU5tU5fS;
        private MapLayer cOZIUn5hnRp;
        private List<DBaseFieldDescription> B11IUXnYtZx;
        private Encoding zVnIUMDBytm;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DbfFileImport()
        {
            this.EeKIU8mADv5 = this.GetFilter();
            this.B11IUXnYtZx = new List<DBaseFieldDescription>();
            this.zVnIUMDBytm = Encoding.ASCII;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ePeIUYT6Fr2(int  , int  )
        {
            for (int i = 0; i <  ; i++)
            {
                this.n3UIU5tU5fS.Seek(1L, SeekOrigin.Current);
                foreach (DBaseFieldDescription description in this.B11IUXnYtZx)
                {
                    string str = "";
                    DBaseFieldType type = description.Type;
                    switch (type)
                    {
                        case DBaseFieldType.Char:
                            str = this.yVRIUgkUQwQ(description.Length);
                            break;

                        case DBaseFieldType.Date:
                            str = this.QwjIUV5Qpk2(description.Length);
                            break;

                        case DBaseFieldType.Numeric:
                            str = this.p8UIUo1NnKE(description.Length);
                            break;

                        case DBaseFieldType.Logical:
                            str = this.WLHIUppwYLJ(description.Length);
                            break;

                        default:
                            break;
                    }
                    if (i < this.cOZIUn5hnRp.Shapes.Count)
                    {
                        this.cOZIUn5hnRp.Shapes[i].SpatialData.SetValue(description.Name, str);
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string fEcIUITDE7p(int  )
        {
            byte[] buffer = new byte[ ];
            this.n3UIU5tU5fS.Read(buffer, 0,  );
            return this.zVnIUMDBytm.GetString(buffer);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected string GetFilter() => 
            new MyRes("FileFilters").Get("DbfFile");

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void ImportFile(MapLayer layer, string filename)
        {
            using (FileStream stream = new FileStream(filename, FileMode.Open, FileAccess.Read))
            {
                this.XkjIUkpS3j3(layer, stream);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string p8UIUo1NnKE(int  ) => 
            this.fEcIUITDE7p( ).Trim();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void PpXIUlQskXx()
        {
            byte[] buffer = new byte[4];
            this.n3UIU5tU5fS.Seek(0L, SeekOrigin.Begin);
            this.n3UIU5tU5fS.Read(buffer, 0, 1);
            this.n3UIU5tU5fS.Seek(4L, SeekOrigin.Begin);
            this.n3UIU5tU5fS.Read(buffer, 0, 4);
            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(buffer, 0, 4);
            }
            int num = BitConverter.ToInt32(buffer, 0);
            this.n3UIU5tU5fS.Read(buffer, 0, 2);
            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(buffer, 0, 2);
            }
            BitConverter.ToInt16(buffer, 0);
            this.n3UIU5tU5fS.Read(buffer, 0, 2);
            if (!BitConverter.IsLittleEndian)
            {
                Array.Reverse(buffer, 0, 2);
            }
            this.n3UIU5tU5fS.Seek((long) 0x1d, SeekOrigin.Begin);
            this.n3UIU5tU5fS.Read(buffer, 0, 1);
            this.zVnIUMDBytm = this.SBCIUAIcIoK(buffer[0]);
            this.qpmIU2RTogr();
            this.ePeIUYT6Fr2(num, BitConverter.ToInt16(buffer, 0));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void qpmIU2RTogr()
        {
            byte[] buffer = new byte[11];
            string name = "";
            string type = "";
            int length = 0;
            this.n3UIU5tU5fS.Seek((long) 0x20, SeekOrigin.Begin);
            for (int i = 0; i < 0x80; i++)
            {
                this.n3UIU5tU5fS.Read(buffer, 0, 11);
                name = this.zVnIUMDBytm.GetString(buffer);
                name = name.Remove(name.IndexOf("\0"));
                this.n3UIU5tU5fS.Read(buffer, 0, 1);
                type = this.zVnIUMDBytm.GetString(buffer, 0, 1);
                this.n3UIU5tU5fS.Seek(4L, SeekOrigin.Current);
                this.n3UIU5tU5fS.Read(buffer, 0, 1);
                length = buffer[0];
                this.B11IUXnYtZx.Add(new DBaseFieldDescription(name, type, length));
                this.n3UIU5tU5fS.Seek((long) 15, SeekOrigin.Current);
                this.n3UIU5tU5fS.Read(buffer, 0, 1);
                if (buffer[0] == 13)
                {
                    return;
                }
                this.n3UIU5tU5fS.Seek(-1L, SeekOrigin.Current);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string QwjIUV5Qpk2(int  )
        {
            char[] chArray = this.fEcIUITDE7p( ).ToCharArray();
            string[] strArray = new string[] { chArray[6].ToString(), chArray[7].ToString(), ".", chArray[4].ToString(), chArray[5].ToString(), ".", chArray[0].ToString(), chArray[1].ToString(), chArray[2].ToString() };
            strArray[9] = chArray[3].ToString();
            return string.Concat(strArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private Encoding SBCIUAIcIoK(int  )
        {
            int codepage = 0;
            int num2 =  ;
            if (num2 > 0x7c)
            {
                switch (num2)
                {
                    case 0x86:
                        codepage = 0x2e1;
                        goto TR_0000;

                    case 0x87:
                        codepage = 0x354;
                        goto TR_0000;

                    case 0x88:
                        codepage = 0x359;
                        goto TR_0000;

                    default:
                        switch (num2)
                        {
                            case 150:
                                codepage = 0x2717;
                                goto TR_0000;

                            case 0x97:
                                codepage = 0x272d;
                                goto TR_0000;

                            case 0x98:
                                codepage = 0x2716;
                                goto TR_0000;

                            default:
                                switch (num2)
                                {
                                    case 200:
                                        codepage = 0x4e2;
                                        goto TR_0000;

                                    case 0xc9:
                                        codepage = 0x4e3;
                                        goto TR_0000;

                                    case 0xca:
                                        codepage = 0x4e6;
                                        goto TR_0000;

                                    case 0xcb:
                                        codepage = 0x4e5;
                                        goto TR_0000;

                                    case 0xcc:
                                        codepage = 0x4e9;
                                        goto TR_0000;

                                    default:
                                        break;
                                }
                                break;
                        }
                        break;
                }
            }
            else
            {
                switch (num2)
                {
                    case 1:
                        codepage = 0x1b5;
                        goto TR_0000;

                    case 2:
                        codepage = 850;
                        goto TR_0000;

                    case 3:
                        codepage = 0x4e4;
                        goto TR_0000;

                    case 4:
                        codepage = 0x2710;
                        goto TR_0000;

                    case 5:
                    case 6:
                    case 7:
                    case 12:
                    case 30:
                    case 0x20:
                    case 0x21:
                    case 0x27:
                    case 40:
                    case 0x29:
                    case 0x2a:
                    case 0x2b:
                    case 0x2c:
                    case 0x2d:
                    case 0x2e:
                    case 0x2f:
                    case 0x30:
                    case 0x31:
                    case 50:
                    case 0x33:
                    case 0x34:
                    case 0x35:
                    case 0x36:
                    case 0x38:
                    case 0x39:
                    case 0x3a:
                    case 0x3b:
                    case 60:
                    case 0x3d:
                    case 0x3e:
                    case 0x3f:
                        break;

                    case 8:
                        codepage = 0x361;
                        goto TR_0000;

                    case 9:
                        codepage = 0x1b5;
                        goto TR_0000;

                    case 10:
                        codepage = 850;
                        goto TR_0000;

                    case 11:
                        codepage = 0x1b5;
                        goto TR_0000;

                    case 13:
                        codepage = 0x1b5;
                        goto TR_0000;

                    case 14:
                        codepage = 850;
                        goto TR_0000;

                    case 15:
                        codepage = 0x1b5;
                        goto TR_0000;

                    case 0x10:
                        codepage = 850;
                        goto TR_0000;

                    case 0x11:
                        codepage = 0x1b5;
                        goto TR_0000;

                    case 0x12:
                        codepage = 850;
                        goto TR_0000;

                    case 0x13:
                        codepage = 0x3a4;
                        goto TR_0000;

                    case 20:
                        codepage = 850;
                        goto TR_0000;

                    case 0x15:
                        codepage = 0x1b5;
                        goto TR_0000;

                    case 0x16:
                        codepage = 850;
                        goto TR_0000;

                    case 0x17:
                        codepage = 0x361;
                        goto TR_0000;

                    case 0x18:
                        codepage = 0x1b5;
                        goto TR_0000;

                    case 0x19:
                        codepage = 0x1b5;
                        goto TR_0000;

                    case 0x1a:
                        codepage = 850;
                        goto TR_0000;

                    case 0x1b:
                        codepage = 0x1b5;
                        goto TR_0000;

                    case 0x1c:
                        codepage = 0x35f;
                        goto TR_0000;

                    case 0x1d:
                        codepage = 850;
                        goto TR_0000;

                    case 0x1f:
                        codepage = 0x354;
                        goto TR_0000;

                    case 0x22:
                        codepage = 0x354;
                        goto TR_0000;

                    case 0x23:
                        codepage = 0x354;
                        goto TR_0000;

                    case 0x24:
                        codepage = 860;
                        goto TR_0000;

                    case 0x25:
                        codepage = 850;
                        goto TR_0000;

                    case 0x26:
                        codepage = 0x362;
                        goto TR_0000;

                    case 0x37:
                        codepage = 850;
                        goto TR_0000;

                    case 0x40:
                        codepage = 0x354;
                        goto TR_0000;

                    default:
                        switch (num2)
                        {
                            case 0x4d:
                                codepage = 0x3a8;
                                goto TR_0000;

                            case 0x4e:
                                codepage = 0x3b5;
                                goto TR_0000;

                            case 0x4f:
                                codepage = 950;
                                goto TR_0000;

                            case 80:
                                codepage = 0x36a;
                                goto TR_0000;

                            case 0x51:
                            case 0x52:
                            case 0x53:
                            case 0x54:
                            case 0x55:
                            case 0x56:
                                break;

                            case 0x57:
                                codepage = 0;
                                goto TR_0000;

                            case 0x58:
                                codepage = 0x4e4;
                                goto TR_0000;

                            case 0x59:
                                codepage = 0x4e4;
                                goto TR_0000;

                            default:
                                switch (num2)
                                {
                                    case 100:
                                        codepage = 0x354;
                                        goto TR_0000;

                                    case 0x65:
                                        codepage = 0x362;
                                        goto TR_0000;

                                    case 0x66:
                                        codepage = 0x361;
                                        goto TR_0000;

                                    case 0x67:
                                        codepage = 0x35d;
                                        goto TR_0000;

                                    case 0x68:
                                        codepage = 0x37f;
                                        goto TR_0000;

                                    case 0x69:
                                        codepage = 620;
                                        goto TR_0000;

                                    case 0x6a:
                                        codepage = 0x2e1;
                                        goto TR_0000;

                                    case 0x6b:
                                        codepage = 0x359;
                                        goto TR_0000;

                                    case 0x6c:
                                        codepage = 0x35f;
                                        goto TR_0000;

                                    case 120:
                                        codepage = 950;
                                        goto TR_0000;

                                    case 0x79:
                                        codepage = 0x3b5;
                                        goto TR_0000;

                                    case 0x7a:
                                        codepage = 0x3a8;
                                        goto TR_0000;

                                    case 0x7b:
                                        codepage = 0x3a4;
                                        goto TR_0000;

                                    case 0x7c:
                                        codepage = 0x36a;
                                        goto TR_0000;

                                    default:
                                        break;
                                }
                                break;
                        }
                        break;
                }
            }
            codepage = 0;
        TR_0000:
            return ((codepage != 0) ? Encoding.GetEncoding(codepage) : Encoding.ASCII);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string WLHIUppwYLJ(int  )
        {
            string str = this.fEcIUITDE7p( ).ToUpper();
            return (((str == "T") || (str == "Y")) ? "true" : (((str == "F") || (str == "N")) ? "false" : ""));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void XkjIUkpS3j3(MapLayer  , Stream  )
        {
            this.n3UIU5tU5fS =  ;
            this.cOZIUn5hnRp =  ;
            this.PpXIUlQskXx();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private string yVRIUgkUQwQ(int  ) => 
            this.fEcIUITDE7p( ).TrimEnd(null);

        public string Filter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.EeKIU8mADv5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            protected set => 
                this.EeKIU8mADv5 = value;
        }
    }
}

