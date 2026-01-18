namespace CMdOsNAH0iithXYlDHs
{
    using FastReport;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;
    using System.Runtime.InteropServices;
    using SZWkQRAPI5ytg7sENgd;

    internal class LbnWiWAdQpt6TdTApct
    {
        private List<HQ1pYlA6f9tswgLsWVC> eNI29UpvHFq = new List<HQ1pYlA6f9tswgLsWVC>();

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void d3b29NorOcK(string  , Graphics  , Font  , Brush  , RectangleF  , StringFormat  , HorzAlign  , float  , bool  )
        {
            int num;
            bool flag = ( .FormatFlags & StringFormatFlags.NoWrap) == 0;
            StringFormatFlags formatFlags =  .FormatFlags;
             .FormatFlags |= StringFormatFlags.NoWrap;
            if (  == 0f)
            {
                  =  .GetHeight( );
            }
            float num2 = this.Xr329CQMASG( ,  ,  ,  .Width,  .Height,  ,  ,  , ( .FormatFlags & StringFormatFlags.DirectionRightToLeft) > 0, flag,  .Trimming, out num);
            float top =  .Top;
            if ( .LineAlignment == StringAlignment.Center)
            {
                top =  .Top + (( .Height - num2) / 2f);
            }
            else if ( .LineAlignment == StringAlignment.Far)
            {
                top = ( .Top + ( .Height - num2)) - 1f;
            }
            Region clip =  .Clip;
             .SetClip( , CombineMode.Intersect);
            foreach (HQ1pYlA6f9tswgLsWVC swvc in this.eNI29UpvHFq)
            {
                swvc.nk629e3A9sm( ,  ,  ,  .Left, top,  .Width,  .Height,  );
            }
             .SetClip(clip, CombineMode.Replace);
             .FormatFlags = formatFlags;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe void GM529LRkuyH(string  , Graphics  , Font  , Brush  , RectangleF  , StringFormat  , HorzAlign  , float  , float  , bool  , bool  )
        {
            GraphicsState gstate =  .Save();
             .ScaleTransform( , 1f);
            RectangleF* efPtr1 = & ;
            efPtr1.X /=  ;
            RectangleF* efPtr2 = & ;
            efPtr2.Width /=  ;
            if ((  != HorzAlign.Justify) && (!  && (  == 0f)))
            {
                 .DrawString( ,  ,  ,  ,  );
            }
            else
            {
                this.d3b29NorOcK( ,  ,  ,  ,  ,  ,  ,  ,  );
            }
             .Restore(gstate);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public List<HQ1pYlA6f9tswgLsWVC> jhh29jIyF6I() => 
            this.eNI29UpvHFq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private unsafe void jLq29TF99Ws(string  , Graphics  , Font  , Brush  , RectangleF  , StringFormat  , HorzAlign  , float  , float  , int  , bool  , bool  )
        {
            GraphicsState gstate =  .Save();
            Region clip =  .Clip;
             .SetClip( , CombineMode.Intersect);
             .TranslateTransform( .Left + ( .Width / 2f),  .Top + ( .Height / 2f));
             .RotateTransform((float)  );
             .X = - .Width / 2f;
             .Y = - .Height / 2f;
            if (((  >= 90) && (  < 180)) || ((  >= 270) && (  < 360)))
            {
                  = new RectangleF( .Y,  .X,  .Height,  .Width);
            }
             .ScaleTransform( , 1f);
            RectangleF* efPtr1 = & ;
            efPtr1.X /=  ;
            RectangleF* efPtr2 = & ;
            efPtr2.Width /=  ;
            if (((  != 0) && ((  != 90) && ((  != 180) && (  != 270)))) || ((  != HorzAlign.Justify) && (!  && (  == 0f))))
            {
                 .DrawString( ,  ,  ,  ,  );
            }
            else
            {
                this.d3b29NorOcK( ,  ,  ,  ,  ,  ,  ,  ,  );
            }
             .Restore(gstate);
             .SetClip(clip, CombineMode.Replace);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float KcY29tlHQ0v(string  , Graphics  , Font  , float  , float  , bool  )
        {
            int num;
            return this.Xr329CQMASG( ,  ,  ,  , 1000000f, HorzAlign.Left,  , false, false,  , StringTrimming.None, out num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void lJj29vi5pZD(string  )
        {
            int num = 0;
            foreach (string str in  .Split(new char[] { '\n' }))
            {
                string str2 = str;
                if ((str2.Length > 0) && (str2[str2.Length - 1] == '\r'))
                {
                    str2 = str2.Remove(str2.Length - 1);
                }
                this.eNI29UpvHFq.Add(new HQ1pYlA6f9tswgLsWVC(str2, num));
                num += str.Length + 1;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float lZo29RtDVMs(string  , Graphics  , Font  , float  , float  , HorzAlign  , float  , bool  , bool  , bool  , StringTrimming  )
        {
            int num;
            return this.Xr329CQMASG( ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  , out num);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Sag29sS1hrV(string  , Graphics  , Font  , Brush  , RectangleF  , StringFormat  , HorzAlign  , float  , float  , int  , bool  , bool  )
        {
              =   % 360;
            if (  == 0)
            {
                this.GM529LRkuyH( ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  );
            }
            else
            {
                this.jLq29TF99Ws( ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  ,  );
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public float Xr329CQMASG(string  , Graphics  , Font  , float  , float  , HorzAlign  , float  , bool  , bool  , bool  , StringTrimming  , out int  )
        {
            if (  == 0f)
            {
                  =  .GetHeight( );
            }
            this.lJj29vi5pZD( );
              = -1;
            float num = 0f;
            foreach (HQ1pYlA6f9tswgLsWVC swvc in this.eNI29UpvHFq)
            {
                int num2 = -1;
                num = swvc.fdX29WlSpQY( ,  , num, (float) ((int) Math.Round((double)  )),  ,  ,  ,  ,  ,  , out num2);
                if ( )
                {
                    swvc.LNN293FYrYl((float) ((int)  ));
                }
                if ((num2 != -1) && (  == -1))
                {
                      = num2;
                }
            }
            if (  == -1)
            {
                  =  .Length;
            }
            return num;
        }
    }
}

