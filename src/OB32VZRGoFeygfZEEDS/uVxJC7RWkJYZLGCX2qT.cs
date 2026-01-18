namespace OB32VZRGoFeygfZEEDS
{
    using eFi3P8ax3ZF7E0s2f0L;
    using gjxQimPcMABvX6NvIQF;
    using System;
    using System.Runtime.CompilerServices;
    using YhhKB5xTfQq3q11iFfi;

    internal sealed class uVxJC7RWkJYZLGCX2qT
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        private uVxJC7RWkJYZLGCX2qT()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int A4qIDpBect0(oHB7X1asqFtKQT38nn0  ) => 
            sdBID8oEZxU( , true) + sdBID8oEZxU( , false);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int CNNIDYx4sf0(oHB7X1asqFtKQT38nn0  )
        {
            int num = 0;
            sbyte[][] numArray =  .nlw2ckdj5lq();
            int width =  .Width;
            int height =  .Height;
            int index = 0;
            while (index < (height - 1))
            {
                int num5 = 0;
                while (true)
                {
                    if (num5 >= (width - 1))
                    {
                        index++;
                        break;
                    }
                    int num6 = numArray[index][num5];
                    if ((num6 == numArray[index][num5 + 1]) && ((num6 == numArray[index + 1][num5]) && (num6 == numArray[index + 1][num5 + 1])))
                    {
                        num += 3;
                    }
                    num5++;
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int F6GIDA6rv4T(oHB7X1asqFtKQT38nn0  )
        {
            int num = 0;
            sbyte[][] numArray =  .nlw2ckdj5lq();
            int width =  .Width;
            int height =  .Height;
            int index = 0;
            while (index < height)
            {
                int num5 = 0;
                while (true)
                {
                    if (num5 >= width)
                    {
                        index++;
                        break;
                    }
                    if ((((num5 + 6) < width) && ((numArray[index][num5] == 1) && ((numArray[index][num5 + 1] == 0) && ((numArray[index][num5 + 2] == 1) && ((numArray[index][num5 + 3] == 1) && ((numArray[index][num5 + 4] == 1) && ((numArray[index][num5 + 5] == 0) && (numArray[index][num5 + 6] == 1)))))))) && ((((num5 + 10) < width) && ((numArray[index][num5 + 7] == 0) && ((numArray[index][num5 + 8] == 0) && ((numArray[index][num5 + 9] == 0) && (numArray[index][num5 + 10] == 0))))) || (((num5 - 4) >= 0) && ((numArray[index][num5 - 1] == 0) && ((numArray[index][num5 - 2] == 0) && ((numArray[index][num5 - 3] == 0) && (numArray[index][num5 - 4] == 0)))))))
                    {
                        num += 40;
                    }
                    if ((((index + 6) < height) && ((numArray[index][num5] == 1) && ((numArray[index + 1][num5] == 0) && ((numArray[index + 2][num5] == 1) && ((numArray[index + 3][num5] == 1) && ((numArray[index + 4][num5] == 1) && ((numArray[index + 5][num5] == 0) && (numArray[index + 6][num5] == 1)))))))) && ((((index + 10) < height) && ((numArray[index + 7][num5] == 0) && ((numArray[index + 8][num5] == 0) && ((numArray[index + 9][num5] == 0) && (numArray[index + 10][num5] == 0))))) || (((index - 4) >= 0) && ((numArray[index - 1][num5] == 0) && ((numArray[index - 2][num5] == 0) && ((numArray[index - 3][num5] == 0) && (numArray[index - 4][num5] == 0)))))))
                    {
                        num += 40;
                    }
                    num5++;
                }
            }
            return num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static int FXVIDlYAxQA(oHB7X1asqFtKQT38nn0  )
        {
            int num = 0;
            sbyte[][] numArray =  .nlw2ckdj5lq();
            int width =  .Width;
            int height =  .Height;
            int index = 0;
            while (index < height)
            {
                int num5 = 0;
                while (true)
                {
                    if (num5 >= width)
                    {
                        index++;
                        break;
                    }
                    if (numArray[index][num5] == 1)
                    {
                        num++;
                    }
                    num5++;
                }
            }
            int num6 =  .Height *  .Width;
            return ((Math.Abs((int) (((((double) num) / ((double) num6)) * 100.0) - 50.0)) / 5) * 10);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public static bool Qw6IDkpJP7n(int  , int  , int  )
        {
            int num;
            int num2;
            if (!tyn2rsPkUt3RfmuBSMU.X6K2UnR54mx( ))
            {
                throw new ArgumentException("Invalid mask pattern");
            }
            switch ( )
            {
                case 0:
                    num = (  +  ) & 1;
                    break;

                case 1:
                    num =   & 1;
                    break;

                case 2:
                    num =   % 3;
                    break;

                case 3:
                    num = (  +  ) % 3;
                    break;

                case 4:
                    num = (KLETIXxyoVdEmXc0oME.DyRior2hcP( , 1) + (  / 3)) & 1;
                    break;

                case 5:
                    num2 =   *  ;
                    num = (num2 & 1) + (num2 % 3);
                    break;

                case 6:
                    num2 =   *  ;
                    num = ((num2 & 1) + (num2 % 3)) & 1;
                    break;

                case 7:
                    num = (((  *  ) % 3) + ((  +  ) & 1)) & 1;
                    break;

                default:
                    throw new ArgumentException("Invalid mask pattern: " +  );
            }
            return (num == 0);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int sdBID8oEZxU(oHB7X1asqFtKQT38nn0  , bool  )
        {
            int num = 0;
            int num2 = 0;
            int num3 = -1;
            int num4 =   ?  .Height :  .Width;
            int num5 =   ?  .Width :  .Height;
            sbyte[][] numArray =  .nlw2ckdj5lq();
            int index = 0;
            while (index < num4)
            {
                int num7 = 0;
                while (true)
                {
                    if (num7 >= num5)
                    {
                        num2 = 0;
                        index++;
                        break;
                    }
                    int num8 =   ? numArray[index][num7] : numArray[num7][index];
                    if (num8 != num3)
                    {
                        num2 = 1;
                        num3 = num8;
                    }
                    else
                    {
                        num2++;
                        if (num2 == 5)
                        {
                            num += 3;
                        }
                        else if (num2 > 5)
                        {
                            num++;
                        }
                    }
                    num7++;
                }
            }
            return num;
        }
    }
}

