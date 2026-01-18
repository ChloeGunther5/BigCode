namespace FastReport.Export.Email
{
    using Ipse14aCvQG4Us6FgI6;
    using med6tqa8RM7PCgYcQoE;
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using w3E4Q1akbFouBAbSkUc;

    public static class MAPI
    {
        private static string[] x3NIpY9VEjW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        static MAPI()
        {
            string[] strArray = new string[] { "OK [0]", "User abort [1]", "General MAPI failure [2]", "MAPI login failure [3]", "Disk full [4]", "Insufficient memory [5]", "Access denied [6]", "-unknown- [7]", "Too many sessions [8]" };
            strArray[9] = "Too many files were specified [9]";
            strArray[10] = "Too many recipients were specified [10]";
            strArray[11] = "A specified attachment was not found [11]";
            strArray[12] = "Attachment open failure [12]";
            strArray[13] = "Attachment write failure [13]";
            strArray[14] = "Unknown recipient [14]";
            strArray[15] = "Bad recipient type [15]";
            strArray[0x10] = "No messages [16]";
            strArray[0x11] = "Invalid message [17]";
            strArray[0x12] = "Text too large [18]";
            strArray[0x13] = "Invalid session [19]";
            strArray[20] = "Type not supported [20]";
            strArray[0x15] = "A recipient was specified ambiguously [21]";
            strArray[0x16] = "Message in use [22]";
            strArray[0x17] = "Network failure [23]";
            strArray[0x18] = "Invalid edit fields [24]";
            strArray[0x19] = "Invalid recipients [25]";
            strArray[0x1a] = "Not supported [26]";
            x3NIpY9VEjW = strArray;
        }

        [DllImport("MAPI32.DLL", EntryPoint="MAPILogoff", CharSet=CharSet.Ansi)]
        private static extern int aTWIocv2YIY(IntPtr  , IntPtr  , int  , int  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool CNhIpVM5QUh(IntPtr  , ref IntPtr  )
        {
            int num = KGaIor2sYYs( , null, null, 0, 0, ref  );
            if (num != 0)
            {
                num = KGaIor2sYYs( , null, null, 1, 0, ref  );
            }
            return (num == 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static IntPtr DDwIozu39ku(string[]  )
        {
            IntPtr ptr = HcSIp2gY3D2(typeof(TbS4xracuP5HDf699ro),  .Length);
            for (int i = 0; i <  .Length; i++)
            {
                TbS4xracuP5HDf699ro structure = new TbS4xracuP5HDf699ro {
                    xrGIod8tf33 = -1,
                    tjlIoBjdReT = Path.GetFileName( [i]),
                    qomIo6y5paQ =  [i]
                };
                Marshal.StructureToPtr(structure, LZAIpIELRnE(ptr, typeof(TbS4xracuP5HDf699ro), ( .Length - 1) - i), false);
            }
            return ptr;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static IntPtr EwvIpZtahqQ(string[]  , string[]  )
        {
            IntPtr ptr = HcSIp2gY3D2(typeof(GmtHFda48IDM0KX6bnR),  .Length);
            for (int i = 0; i <  .Length; i++)
            {
                GmtHFda48IDM0KX6bnR structure = new GmtHFda48IDM0KX6bnR {
                    uoRIomQIQkF = (i == 0) ? 1 : 2
                };
                if ( .Length > i)
                {
                    structure.JMxIo0OqE3L =  [i];
                }
                structure.q3fIoPoGJU7 =  [i];
                Marshal.StructureToPtr(structure, LZAIpIELRnE(ptr, typeof(GmtHFda48IDM0KX6bnR), ( .Length - 1) - i), false);
            }
            return ptr;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string GetErrorText(int error) => 
            (error > 0x1a) ? ("MAPI error [" + error.ToString() + "]") : x3NIpY9VEjW[error];

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static IntPtr HcSIp2gY3D2(Type  , int  ) => 
            Marshal.AllocHGlobal((int) (Marshal.SizeOf( ) *  ));

        [DllImport("MAPI32.DLL", EntryPoint="MAPILogon", CharSet=CharSet.Ansi)]
        private static extern int KGaIor2sYYs(IntPtr  , string  , string  , int  , int  , ref IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void kjTIppq4uEo(IntPtr  , Type  , int  )
        {
            if (  != IntPtr.Zero)
            {
                int num = 0;
                while (true)
                {
                    if (num >=  )
                    {
                        Marshal.FreeHGlobal( );
                        break;
                    }
                    Marshal.DestroyStructure(LZAIpIELRnE( ,  , num),  );
                    num++;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static IntPtr LZAIpIELRnE(IntPtr  , Type  , int  ) => 
            (IntPtr) (((long)  ) + (  * Marshal.SizeOf( )));

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void M72IpgoeasS(IntPtr  , IntPtr  )
        {
            if (  != IntPtr.Zero)
            {
                aTWIocv2YIY( ,  , 0, 0);
                  = IntPtr.Zero;
            }
        }

        [DllImport("MAPI32.DLL", EntryPoint="MAPISendMail", CharSet=CharSet.Ansi)]
        private static extern int qNWIouSXYjo(IntPtr  , IntPtr  , yQC7O4agXJSUTwdTug9  , int  , int  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int SendMail(IntPtr handle, string[] files, string mailSubject, string mailBody, string[] recipentName, string[] recipientAddress)
        {
            IntPtr zero = IntPtr.Zero;
            int num = 0;
            if (CNhIpVM5QUh(handle, ref zero))
            {
                yQC7O4agXJSUTwdTug9 tug = xWdIoJEkUiB(files, mailSubject, mailBody, recipentName, recipientAddress);
                num = qNWIouSXYjo(zero, handle, tug, 8, 0);
                M72IpgoeasS(handle, zero);
                zs8IpouS4hO(tug);
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static yQC7O4agXJSUTwdTug9 xWdIoJEkUiB(string[]  , string  , string  , string[]  , string[]  )
        {
            yQC7O4agXJSUTwdTug9 tug = new yQC7O4agXJSUTwdTug9 {
                FWoIoGPavLo =  ,
                LjHIo3Ctcgt =  
            };
            if ( .Length > 0)
            {
                tug.cTqIoqBxpBl =  .Length;
                tug.BnNIoKHVNcC = DDwIozu39ku( );
            }
            if ( .Length > 0)
            {
                tug.jTsIoFNY2yy =  .Length;
                tug.BC0IoDjTpCR = EwvIpZtahqQ( ,  );
            }
            return tug;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void zs8IpouS4hO(yQC7O4agXJSUTwdTug9  )
        {
            kjTIppq4uEo( .BnNIoKHVNcC, typeof(TbS4xracuP5HDf699ro),  .cTqIoqBxpBl);
            kjTIppq4uEo( .BC0IoDjTpCR, typeof(GmtHFda48IDM0KX6bnR),  .jTsIoFNY2yy);
              = null;
        }
    }
}

