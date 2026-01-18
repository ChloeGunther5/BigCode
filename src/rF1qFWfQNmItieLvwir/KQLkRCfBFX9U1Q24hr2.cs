namespace rF1qFWfQNmItieLvwir
{
    using System;
    using System.Runtime.CompilerServices;

    internal class KQLkRCfBFX9U1Q24hr2
    {
        private byte[] KY7IUvfxlu0 = new byte[0x100];

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void DX9IU1hFO4u(byte[]  )
        {
            byte[] buffer = new byte[0x100];
            int length =  .GetLength(0);
            if (( .Length > 0) && (length <= 0x100))
            {
                for (int j = 0; j < 0x100; j++)
                {
                    this.KY7IUvfxlu0[j] = (byte) j;
                    buffer[j] =  [j % length];
                }
            }
            byte index = 0;
            for (int i = 0; i < 0x100; i++)
            {
                index = (byte) ((index + this.KY7IUvfxlu0[i]) + buffer[i]);
                byte num5 = this.KY7IUvfxlu0[i];
                this.KY7IUvfxlu0[i] = this.KY7IUvfxlu0[index];
                this.KY7IUvfxlu0[index] = num5;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public byte[] HrZIUOE5GWK(byte[]  )
        {
            byte index = 0;
            byte num2 = 0;
            int length =  .GetLength(0);
            byte[] buffer = new byte[length];
            for (int i = 0; i < length; i++)
            {
                index = (byte) (index + 1);
                num2 = (byte) (num2 + this.KY7IUvfxlu0[index]);
                byte num5 = this.KY7IUvfxlu0[index];
                this.KY7IUvfxlu0[index] = this.KY7IUvfxlu0[num2];
                this.KY7IUvfxlu0[num2] = num5;
                buffer[i] = (byte) ( [i] ^ this.KY7IUvfxlu0[(byte) (this.KY7IUvfxlu0[index] + this.KY7IUvfxlu0[num2])]);
            }
            return buffer;
        }
    }
}

