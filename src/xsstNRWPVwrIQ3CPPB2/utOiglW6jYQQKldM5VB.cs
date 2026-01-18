namespace xsstNRWPVwrIQ3CPPB2
{
    using d2QVY3FHPXNBiCnm0Bk;
    using eEWiDyFP74uxobK4JD5;
    using eFi3P8ax3ZF7E0s2f0L;
    using gjxQimPcMABvX6NvIQF;
    using System;
    using System.Runtime.CompilerServices;
    using YhhKB5xTfQq3q11iFfi;

    internal static class utOiglW6jYQQKldM5VB
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static oHB7X1asqFtKQT38nn0 QfgIxNPbvUA(tyn2rsPkUt3RfmuBSMU  , int  , int  , bool  )
        {
            oHB7X1asqFtKQT38nn0 matrix =  .Matrix;
            int width = matrix.Width;
            int height = matrix.Height;
            int num3 = width + (  ? 8 : 0);
            int num4 = height + (  ? 8 : 0);
            int num5 = Math.Max( , num3);
            int num6 = Math.Max( , num4);
            int num7 = Math.Min((int) (num5 / num3), (int) (num6 / num4));
            int num8 = (num5 - (width * num7)) / 2;
            int num9 = (num6 - (height * num7)) / 2;
            oHB7X1asqFtKQT38nn0 tkqtnn2 = new oHB7X1asqFtKQT38nn0(num5, num6);
            sbyte[][] numArray = tkqtnn2.nlw2ckdj5lq();
            sbyte[] sourceArray = new sbyte[num5];
            for (int i = 0; i < num9; i++)
            {
                vdnIxLJXfOc(numArray[i], (sbyte) KLETIXxyoVdEmXc0oME.u8rilLq9Tm(0xffL));
            }
            sbyte[][] numArray3 = matrix.nlw2ckdj5lq();
            int index = 0;
            while (index < height)
            {
                int num12 = 0;
                while (true)
                {
                    if (num12 >= num8)
                    {
                        int num13 = num8;
                        int num14 = 0;
                        while (true)
                        {
                            if (num14 >= width)
                            {
                                int num17 = num8 + (width * num7);
                                while (true)
                                {
                                    if (num17 >= num5)
                                    {
                                        num13 = num9 + (index * num7);
                                        int num18 = 0;
                                        while (true)
                                        {
                                            if (num18 >= num7)
                                            {
                                                index++;
                                                break;
                                            }
                                            Array.Copy(sourceArray, 0, numArray[num13 + num18], 0, num5);
                                            num18++;
                                        }
                                        break;
                                    }
                                    sourceArray[num17] = (sbyte) KLETIXxyoVdEmXc0oME.u8rilLq9Tm(0xffL);
                                    num17++;
                                }
                                break;
                            }
                            sbyte num15 = (numArray3[index][num14] == 1) ? ((sbyte) 0L) : ((sbyte) KLETIXxyoVdEmXc0oME.u8rilLq9Tm(0xffL));
                            int num16 = 0;
                            while (true)
                            {
                                if (num16 >= num7)
                                {
                                    num13 += num7;
                                    num14++;
                                    break;
                                }
                                sourceArray[num13 + num16] = num15;
                                num16++;
                            }
                        }
                        break;
                    }
                    sourceArray[num12] = (sbyte) KLETIXxyoVdEmXc0oME.u8rilLq9Tm(0xffL);
                    num12++;
                }
            }
            for (int j = num9 + (height * num7); j < num6; j++)
            {
                vdnIxLJXfOc(numArray[j], (sbyte) KLETIXxyoVdEmXc0oME.u8rilLq9Tm(0xffL));
            }
            return tkqtnn2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void vdnIxLJXfOc(sbyte[]  , sbyte  )
        {
            for (int i = 0; i <  .Length; i++)
            {
                 [i] =  ;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static oHB7X1asqFtKQT38nn0 yqlIxvULA5T(string  , int  , int  , vRomV4FdA9u2GRsgusJ  , string  , bool  )
        {
            if ((  == null) || ( .Length == 0))
            {
                throw new ArgumentException("Found empty contents");
            }
            if ((  < 0) || (  < 0))
            {
                object[] objArray = new object[] { "Requested dimensions are too small: ",  , 'x',   };
                throw new ArgumentException(string.Concat(objArray));
            }
            tyn2rsPkUt3RfmuBSMU ubsmu = new tyn2rsPkUt3RfmuBSMU();
            jivlGTF6sRcvm0q7kn6.DtrIY9bH466( ,  ,  , ubsmu);
            return QfgIxNPbvUA(ubsmu,  ,  ,  );
        }
    }
}

