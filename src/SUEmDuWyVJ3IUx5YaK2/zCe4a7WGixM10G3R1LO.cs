namespace SUEmDuWyVJ3IUx5YaK2
{
    using System;
    using System.IO;
    using System.IO.Compression;
    using System.Runtime.CompilerServices;
    using System.Text;

    internal static class zCe4a7WGixM10G3R1LO
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string AMsIf6wd0M4(string  ) => 
            Convert.ToBase64String(IpLIfdotKTA(new UTF8Encoding().GetBytes( )));

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static byte[] E3TIfBHZRlM(byte[]  )
        {
            byte[] buffer;
            using (MemoryStream stream = new MemoryStream( ))
            {
                if (!RMvIfulC9NR(stream))
                {
                    buffer =  ;
                }
                else
                {
                    using (MemoryStream stream2 = ohWIffX2nJm(stream, true) as MemoryStream)
                    {
                        buffer = stream2.ToArray();
                    }
                }
            }
            return buffer;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static byte[] IpLIfdotKTA(byte[]  )
        {
            using (MemoryStream stream = new MemoryStream())
            {
                using (Stream stream2 = new GZipStream(stream, CompressionMode.Compress, true))
                {
                    stream2.Write( , 0,  .Length);
                }
                return stream.ToArray();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Stream LifIfQUMopT(Stream  ) => 
            new GZipStream( , CompressionMode.Compress, true);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Stream ohWIffX2nJm(Stream  , bool  )
        {
            int num =  .ReadByte();
            int num2 =  .ReadByte();
             .Position -= 2L;
            if ((num != 0x1f) || (num2 != 0x8b))
            {
                return null;
            }
            if (! )
            {
                return new GZipStream( , CompressionMode.Decompress);
            }
            Stream stream = new MemoryStream();
            using (GZipStream stream2 = new GZipStream( , CompressionMode.Decompress))
            {
                byte[] buffer = new byte[0x1000];
                while (true)
                {
                    int count = stream2.Read(buffer, 0, 0x1000);
                    if (count == 0)
                    {
                        break;
                    }
                    stream.Write(buffer, 0, count);
                }
            }
            stream.Position = 0L;
            return stream;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool RMvIfulC9NR(Stream  )
        {
            int num =  .ReadByte();
            int num2 =  .ReadByte();
             .Position -= 2L;
            return ((num == 0x1f) && (num2 == 0x8b));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string YpeIfycgP79(string  ) => 
            new UTF8Encoding().GetString(E3TIfBHZRlM(Convert.FromBase64String( )));
    }
}

