namespace FastReport.Utils
{
    using System;
    using System.IO;
    using System.Runtime.CompilerServices;
    using System.Security.Cryptography;
    using System.Text;

    public static class Crypter
    {
        private static string ixpIqx8KC4M = typeof(Crypter).FullName;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ComputeHash(Stream input)
        {
            HMACSHA1 hmacsha = new HMACSHA1();
            long position = input.Position;
            input.Position = 0L;
            byte[] buffer = hmacsha.ComputeHash(input);
            input.Position = position;
            return BitConverter.ToString(buffer).Replace("-", string.Empty);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string ComputeHash(byte[] input) => 
            BitConverter.ToString(new HMACSHA1().ComputeHash(input)).Replace("-", string.Empty);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Stream Decrypt(Stream source, string password)
        {
            PasswordDeriveBytes bytes = new PasswordDeriveBytes(password, Encoding.UTF8.GetBytes("Salt"));
            ICryptoTransform transform = new RijndaelManaged { Padding = PaddingMode.ISO10126 }.CreateDecryptor(bytes.GetBytes(0x10), bytes.GetBytes(0x10));
            int num2 = source.ReadByte();
            int num3 = source.ReadByte();
            if ((source.ReadByte() == 0x72) && ((num2 == 0x69) && (num3 == 0x6a)))
            {
                return new CryptoStream(source, transform, CryptoStreamMode.Read);
            }
            source.Position -= 3L;
            return null;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string DecryptString(string data) => 
            DecryptString(data, ixpIqx8KC4M);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string DecryptString(string data, string password)
        {
            string str;
            if (string.IsNullOrEmpty(data) || (string.IsNullOrEmpty(password) || !data.StartsWith("rij")))
            {
                return data;
            }
            data = data.Substring(3);
            using (Stream stream = Converter.FromString(typeof(Stream), data) as Stream)
            {
                using (Stream stream2 = Decrypt(stream, password))
                {
                    byte[] bytes = new byte[data.Length];
                    str = Encoding.UTF8.GetString(bytes, 0, stream2.Read(bytes, 0, bytes.Length));
                }
            }
            return str;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static Stream Encrypt(Stream dest, string password)
        {
            PasswordDeriveBytes bytes = new PasswordDeriveBytes(password, Encoding.UTF8.GetBytes("Salt"));
            ICryptoTransform transform = new RijndaelManaged { Padding = PaddingMode.ISO10126 }.CreateEncryptor(bytes.GetBytes(0x10), bytes.GetBytes(0x10));
            byte[] buffer = new byte[] { 0x72, 0x69, 0x6a };
            dest.Write(buffer, 0, 3);
            return new CryptoStream(dest, transform, CryptoStreamMode.Write);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string EncryptString(string data) => 
            EncryptString(data, ixpIqx8KC4M);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static string EncryptString(string data, string password)
        {
            if (string.IsNullOrEmpty(data) || string.IsNullOrEmpty(password))
            {
                return data;
            }
            using (MemoryStream stream = new MemoryStream())
            {
                using (Stream stream2 = Encrypt(stream, password))
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(data);
                    stream2.Write(bytes, 0, bytes.Length);
                }
                return ("rij" + Convert.ToBase64String(stream.ToArray()));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool IsStreamEncrypted(Stream stream)
        {
            int num = stream.ReadByte();
            int num2 = stream.ReadByte();
            int num3 = stream.ReadByte();
            stream.Position -= 3L;
            return ((num == 0x72) && ((num2 == 0x69) && (num3 == 0x6a)));
        }

        public static string DefaultPassword
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                ixpIqx8KC4M = value;
        }
    }
}

