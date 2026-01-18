namespace FastReport.Utils
{
    using fK9JAHP8E6A1iddD7E;
    using System;
    using System.Drawing;
    using System.IO;
    using System.IO.Compression;
    using System.Reflection;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public static class ResourceLoader
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Bitmap GetBitmap(string resource) => 
            GetBitmap("FastReport", resource);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Bitmap GetBitmap(string assembly, string resource)
        {
            Bitmap bitmap3;
            using (Stream stream = GetStream(assembly, resource))
            {
                using (Bitmap bitmap = new Bitmap(stream))
                {
                    bitmap3 = DlOe2X6fE2j2I94S5B.KNc2cGUYP(bitmap);
                }
            }
            return bitmap3;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Cursor GetCursor(string resource) => 
            GetCursor("FastReport", resource);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Cursor GetCursor(string assembly, string resource)
        {
            Stream stream = GetStream(assembly, resource);
            Cursor cursor = new Cursor(stream);
            stream.Dispose();
            return cursor;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Icon GetIcon(string resource) => 
            GetIcon("FastReport", resource);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Icon GetIcon(string assembly, string resource)
        {
            Stream stream = GetStream(assembly, resource);
            Icon icon = new Icon(stream);
            stream.Dispose();
            return icon;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Stream GetStream(string resource) => 
            GetStream("FastReport", resource);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Stream GetStream(string assembly, string resource)
        {
            foreach (Assembly assembly2 in AppDomain.CurrentDomain.GetAssemblies())
            {
                AssemblyName name = new AssemblyName(assembly2.FullName);
                if (name.Name == assembly)
                {
                    return assembly2.GetManifestResourceStream(assembly + ".Resources." + resource);
                }
            }
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Stream UnpackStream(string resource) => 
            UnpackStream("FastReport", resource);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Stream UnpackStream(string assembly, string resource)
        {
            Stream stream4;
            using (Stream stream = GetStream(assembly, resource))
            {
                using (Stream stream2 = new GZipStream(stream, CompressionMode.Decompress, true))
                {
                    MemoryStream stream3 = new MemoryStream();
                    byte[] buffer = new byte[0x1000];
                    while (true)
                    {
                        int count = stream2.Read(buffer, 0, 0x1000);
                        if (count == 0)
                        {
                            stream3.Position = 0L;
                            stream4 = stream3;
                            break;
                        }
                        stream3.Write(buffer, 0, count);
                    }
                }
            }
            return stream4;
        }
    }
}

