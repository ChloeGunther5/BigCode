namespace BdPXLOJys4fw7CSHTMk
{
    using System;
    using System.Drawing.Printing;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;

    internal static class AaTj8FJGGUW2dP0fAXQ
    {
        [DllImport("winspool.drv", EntryPoint="OpenPrinter")]
        private static extern int B1WI7jBEjT0(string  , out IntPtr  , IntPtr  );
        [DllImport("kernel32.dll", EntryPoint="GlobalFree")]
        private static extern int eN8I7GZfHxN(IntPtr  );
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static void PYpI736kBCL(PrinterSettings  )
        {
            try
            {
                IntPtr ptr2;
                IntPtr hdevmode =  .GetHdevmode( .DefaultPageSettings);
                B1WI7jBEjT0( .PrinterName, out ptr2, IntPtr.Zero);
                IntPtr ptr3 = vWxI7UKOdfp(hdevmode);
                int num = VELI7CX7tfh(IntPtr.Zero, ptr2,  .PrinterName, ptr3, ptr3, 14);
                u2mI79Wgh0Y(hdevmode);
                if (num == 1)
                {
                     .SetHdevmode(hdevmode);
                     .DefaultPageSettings.SetHdevmode(hdevmode);
                }
                zCZI7E3pVl5(ptr2);
            }
            catch
            {
            }
        }

        [DllImport("kernel32.dll", EntryPoint="GlobalUnlock")]
        private static extern int u2mI79Wgh0Y(IntPtr  );
        [DllImport("winspool.drv", EntryPoint="DocumentPropertiesW")]
        private static extern int VELI7CX7tfh(IntPtr  , IntPtr  , [MarshalAs(UnmanagedType.LPWStr)] string  , IntPtr  , IntPtr  , int  );
        [DllImport("kernel32.dll", EntryPoint="GlobalLock")]
        private static extern IntPtr vWxI7UKOdfp(IntPtr  );
        [DllImport("winspool.drv", EntryPoint="ClosePrinter")]
        private static extern int zCZI7E3pVl5(IntPtr  );
    }
}

