namespace GKxan221wjhU5TZ43LF
{
    using gqKJ9Yf4fisGTJ6nJtc;
    using System;
    using System.Collections;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using wnE9sZfciCHon8oRXZ9;

    internal class LqHqKs2nZofksXTMBZp : EUh1iGfkJWVFMvsXfMd
    {
        private IntPtr eYKIwOxGTLo;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public LqHqKs2nZofksXTMBZp(EUh1iGfkJWVFMvsXfMd  ) : base( )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal GraphicsPath BTJIw4Gu4Bh(int  , int  , float  , Point  , out CdMIvt2gwDqWwj2nmL6  )
        {
            IntPtr ptr = edHIGQ3eujh(this.eYKIwOxGTLo,  );
              = (CdMIvt2gwDqWwj2nmL6) Marshal.PtrToStructure(ptr, typeof(CdMIvt2gwDqWwj2nmL6));
             .d7IIwvRwL3a = PESIGPGgT4i( .d7IIwvRwL3a);
             .EZQIwTULgj0 = PESIGPGgT4i( .EZQIwTULgj0);
             .a14IwsYkEt2 = PESIGPGgT4i( .a14IwsYkEt2);
             .r9pIwN62JBE = PESIGPGgT4i( .r9pIwN62JBE);
             .CiZIwLWoFIF = PESIGPGgT4i( .CiZIwLWoFIF);
            ushort[] numArray = new ushort[ .d7IIwvRwL3a];
            IntPtr ptr2 = edHIGQ3eujh(ptr, Marshal.SizeOf((CdMIvt2gwDqWwj2nmL6)  ));
            for (int i = 0; i < numArray.Length; i++)
            {
                numArray[i] = zYqIG0xpKMj((ushort) Marshal.PtrToStructure(ptr2, typeof(ushort)));
                ptr2 = edHIGQ3eujh(ptr2, 2);
            }
            ptr2 = edHIGQ3eujh(ptr2, 2);
            byte[] destination = new byte[zYqIG0xpKMj((ushort) Marshal.PtrToStructure(ptr2, typeof(ushort)))];
            Marshal.Copy(ptr2, destination, 0, destination.Length);
            ptr2 = edHIGQ3eujh(ptr2, destination.Length);
            int num3 = numArray[numArray.Length - 1] + 1;
            byte[] buffer2 = new byte[num3];
            Hig88S2cBd2Epix0Xem[] xemArray = new Hig88S2cBd2Epix0Xem[num3];
            byte num4 = 0;
            byte num5 = 0;
            for (int j = 0; j < num3; j++)
            {
                if (num4 > 0)
                {
                    buffer2[j] = num5;
                    num4 = (byte) (num4 - 1);
                }
                else
                {
                    ptr2 = this.d6yIw7cstLY(ptr2, out buffer2[j]);
                    if ((buffer2[j] & 8) != 0)
                    {
                        ptr2 = this.d6yIw7cstLY(ptr2, out num4);
                        num5 = buffer2[j];
                    }
                }
                xemArray[j] = new Hig88S2cBd2Epix0Xem();
                xemArray[j].gdDIwUiyMJZ = (buffer2[j] & 1) != 0;
            }
            for (int k = 0; k < numArray.Length; k++)
            {
                xemArray[numArray[k]].FTKIw94WbsZ = true;
            }
            short num8 = 0;
            for (int m = 0; m < num3; m++)
            {
                bool flag = (buffer2[m] & 0x10) != 0;
                if ((buffer2[m] & 2) != 0)
                {
                    byte num10 = Marshal.ReadByte(ptr2);
                    ptr2 = edHIGQ3eujh(ptr2, 1);
                    num8 = (short) (num8 + (flag ? ((short) num10) : ((short) -num10)));
                }
                else if (!flag)
                {
                    num8 = (short) (num8 + PESIGPGgT4i(Marshal.ReadInt16(ptr2)));
                    ptr2 = edHIGQ3eujh(ptr2, 2);
                }
                xemArray[m].wOkIwjXTGYe = ((float) num8) /  ;
            }
            num8 = 0;
            for (int n = 0; n < num3; n++)
            {
                bool flag2 = (buffer2[n] & 0x20) != 0;
                if ((buffer2[n] & 4) != 0)
                {
                    byte num12 = Marshal.ReadByte(ptr2);
                    ptr2 = edHIGQ3eujh(ptr2, 1);
                    num8 = (short) (num8 + (flag2 ? ((short) num12) : ((short) -num12)));
                }
                else if (!flag2)
                {
                    num8 = (short) (num8 + PESIGPGgT4i(Marshal.ReadInt16(ptr2)));
                    ptr2 = edHIGQ3eujh(ptr2, 2);
                }
                xemArray[n].la4IwEL7WuE = ((float) num8) /  ;
            }
            bool flag3 = true;
            GraphicsPath path = new GraphicsPath(FillMode.Winding);
            Hig88S2cBd2Epix0Xem xem1 = xemArray[0];
            flag3 = true;
            PointF tf = new PointF(xemArray[0].Point.X +  .X,  .Y - xemArray[0].Point.Y);
            PointF tf2 = tf = tf;
            for (int num13 = 0; num13 < xemArray.Length; num13++)
            {
                PointF tf3;
                PointF tf4;
                PointF tf5;
                bool flag5;
                bool gdDIwUiyMJZ = xemArray[num13].gdDIwUiyMJZ;
                if ((num13 + 1) < xemArray.Length)
                {
                    tf4 = new PointF(xemArray[num13 + 1].Point.X +  .X,  .Y - xemArray[num13 + 1].Point.Y);
                    flag5 = xemArray[num13 + 1].gdDIwUiyMJZ;
                }
                else
                {
                    tf4 = new PointF(xemArray[0].Point.X +  .X,  .Y - xemArray[0].Point.Y);
                    flag5 = xemArray[0].gdDIwUiyMJZ;
                }
                if (flag3)
                {
                    path.StartFigure();
                    tf2 = tf;
                    flag3 = false;
                }
                if (xemArray[num13].FTKIw94WbsZ)
                {
                    flag3 = true;
                    tf5 = new PointF(xemArray[num13].Point.X +  .X,  .Y - xemArray[num13].Point.Y);
                    tf3 = tf2;
                    if (gdDIwUiyMJZ)
                    {
                        path.AddLine(tf, tf3);
                    }
                    else
                    {
                        this.wrkIw1Ctjj4(path, tf, tf5, tf3,  );
                    }
                    tf = tf4;
                }
                else if (gdDIwUiyMJZ)
                {
                    if (flag5)
                    {
                        tf3 = tf4;
                        path.AddLine(tf, tf3);
                        tf = tf3;
                    }
                }
                else
                {
                    tf5 = new PointF(xemArray[num13].Point.X +  .X,  .Y - xemArray[num13].Point.Y);
                    if (flag5)
                    {
                        tf3 = tf4;
                        this.wrkIw1Ctjj4(path, tf, tf5, tf3,  );
                        tf = tf3;
                    }
                    else
                    {
                        tf3 = new PointF(( .X + ((xemArray[num13 + 1].wOkIwjXTGYe - xemArray[num13].wOkIwjXTGYe) / 2f)) + xemArray[num13].wOkIwjXTGYe,  .Y - (((xemArray[num13 + 1].la4IwEL7WuE - xemArray[num13].la4IwEL7WuE) / 2f) + xemArray[num13].la4IwEL7WuE));
                        this.wrkIw1Ctjj4(path, tf, tf5, tf3,  );
                        tf = tf3;
                    }
                }
            }
            return path;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private IntPtr d6yIw7cstLY(IntPtr  , out byte  )
        {
              = Marshal.ReadByte( );
            return edHIGQ3eujh( , 1);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal ArrayList mCuIwStuWj3(int  , int  )
        {
            ArrayList list = new ArrayList();
            IntPtr ptr = edHIGQ3eujh(this.eYKIwOxGTLo,  );
            CdMIvt2gwDqWwj2nmL6 structure = this.NM2IwiuR2SK( );
            if (structure.d7IIwvRwL3a < 0)
            {
                IntPtr ptr2 = edHIGQ3eujh(ptr, Marshal.SizeOf(structure));
                while (true)
                {
                    pILp4M2827W1IMGUdg1 udg = (pILp4M2827W1IMGUdg1) Marshal.PtrToStructure(ptr2, typeof(pILp4M2827W1IMGUdg1));
                    udg.MAEIwtbpg6X = zYqIG0xpKMj(udg.MAEIwtbpg6X);
                    udg.AmtIwRAxY4C = zYqIG0xpKMj(udg.AmtIwRAxY4C);
                    list.Add(udg.AmtIwRAxY4C);
                    ptr2 = edHIGQ3eujh(ptr2, Marshal.SizeOf(udg));
                    ptr2 = ((udg.MAEIwtbpg6X & 1) == 0) ? edHIGQ3eujh(ptr2, 2) : edHIGQ3eujh(ptr2, 4);
                    if ((udg.MAEIwtbpg6X & 8) != 0)
                    {
                        ptr2 = edHIGQ3eujh(ptr2, 2);
                    }
                    else if ((udg.MAEIwtbpg6X & 0x40) != 0)
                    {
                        ptr2 = edHIGQ3eujh(ptr2, 4);
                    }
                    else if ((udg.MAEIwtbpg6X & 0x80) != 0)
                    {
                        ptr2 = edHIGQ3eujh(ptr2, 8);
                    }
                    if ((udg.MAEIwtbpg6X & 0x20) == 0)
                    {
                        if ((udg.MAEIwtbpg6X & 0x100) != 0)
                        {
                            ptr2 = edHIGQ3eujh(ptr2, 2 + zYqIG0xpKMj((ushort) Marshal.PtrToStructure(ptr2, typeof(ushort))));
                        }
                        break;
                    }
                }
            }
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal override void nGJjFFTEQWl(IntPtr  )
        {
            this.eYKIwOxGTLo = edHIGQ3eujh( , (int) base.OfeI3APY2d1.ecqI387y6MF);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CdMIvt2gwDqWwj2nmL6 NM2IwiuR2SK(int  )
        {
            CdMIvt2gwDqWwj2nmL6 ml = (CdMIvt2gwDqWwj2nmL6) Marshal.PtrToStructure(edHIGQ3eujh(this.eYKIwOxGTLo,  ), typeof(CdMIvt2gwDqWwj2nmL6));
            ml.d7IIwvRwL3a = PESIGPGgT4i(ml.d7IIwvRwL3a);
            ml.EZQIwTULgj0 = PESIGPGgT4i(ml.EZQIwTULgj0);
            ml.a14IwsYkEt2 = PESIGPGgT4i(ml.a14IwsYkEt2);
            ml.r9pIwN62JBE = PESIGPGgT4i(ml.r9pIwN62JBE);
            ml.CiZIwLWoFIF = PESIGPGgT4i(ml.CiZIwLWoFIF);
            return ml;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe void wrkIw1Ctjj4(GraphicsPath  , PointF  , PointF  , PointF  , Point  )
        {
            PointF tf =  ;
            PointF* tfPtr1 = &tf;
            tfPtr1.X += 0.6666667f * ( .X -  .X);
            PointF* tfPtr2 = &tf;
            tfPtr2.Y += 0.6666667f * ( .Y -  .Y);
            PointF tf2 =  ;
            PointF* tfPtr3 = &tf2;
            tfPtr3.X += ( .X -  .X) / 3f;
            PointF* tfPtr4 = &tf2;
            tfPtr4.Y += ( .Y -  .Y) / 3f;
             .AddBezier( , tf, tf2,  );
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct CdMIvt2gwDqWwj2nmL6
        {
            [FieldOffset(0)]
            public short d7IIwvRwL3a;
            [FieldOffset(2)]
            public short r9pIwN62JBE;
            [FieldOffset(4)]
            public short CiZIwLWoFIF;
            [FieldOffset(6)]
            public short EZQIwTULgj0;
            [FieldOffset(8)]
            public short a14IwsYkEt2;
        }

        internal class Hig88S2cBd2Epix0Xem
        {
            public float wOkIwjXTGYe;
            public float la4IwEL7WuE;
            public bool gdDIwUiyMJZ;
            public bool FTKIw94WbsZ;

            public PointF Point =>
                new PointF(this.wOkIwjXTGYe, this.la4IwEL7WuE);
        }

        [StructLayout(LayoutKind.Explicit, Pack=1)]
        public struct pILp4M2827W1IMGUdg1
        {
            [FieldOffset(0)]
            public ushort MAEIwtbpg6X;
            [FieldOffset(2)]
            public ushort AmtIwRAxY4C;
        }

        public enum tcwjJf240oPCCL81MDl
        {
        }

        internal enum vMrG0R2kByLwl8kGNeN
        {
        }
    }
}

