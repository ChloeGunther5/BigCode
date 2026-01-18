namespace o7u1ni0rYFQIhPAyPAf
{
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using x7HQU9derdhatLMLIDd;

    internal class aMkKKt0i9opF6M9K4YL : ListBox
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public aMkKKt0i9opF6M9K4YL()
        {
            Type[] typeArray2 = new Type[] { typeof(bool), typeof(byte), typeof(char), typeof(DateTime), typeof(decimal), typeof(double), typeof(short), typeof(int), typeof(long) };
            typeArray2[9] = typeof(sbyte);
            typeArray2[10] = typeof(float);
            typeArray2[11] = typeof(string);
            typeArray2[12] = typeof(TimeSpan);
            typeArray2[13] = typeof(ushort);
            typeArray2[14] = typeof(uint);
            typeArray2[15] = typeof(ulong);
            typeArray2[0x10] = typeof(byte[]);
            Type[] items = typeArray2;
            this.DrawMode = DrawMode.OwnerDrawFixed;
            this.ItemHeight = 0x10;
            base.Items.AddRange(items);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDrawItem(DrawItemEventArgs  )
        {
             .DrawBackground();
            if ( .Index >= 0)
            {
                using (SolidBrush brush = new SolidBrush( .ForeColor))
                {
                    Type type = base.Items[ .Index] as Type;
                     .Graphics.DrawImage(Res.GetImage(wXqfWTdvpfEAS2Z8h5t.acVeKn6fQI(type)),  .Bounds.Location);
                     .Graphics.DrawString(type.Name,  .Font, brush, (float) ( .Bounds.X + 20), (float)  .Bounds.Y);
                }
            }
        }
    }
}

