namespace sJiuhZJIGNcRoooFEuP
{
    using System;
    using System.Drawing;
    using System.Drawing.Drawing2D;
    using System.Runtime.CompilerServices;

    internal class ypNZjjJKZqZf4VDCoqG
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public static unsafe void y4oINuaG7wB(string  , Graphics  , Font  , Brush  , Pen  , RectangleF  , StringFormat  , int  , float  )
        {
            GraphicsState gstate =  .Save();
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
            if (  == null)
            {
                 .DrawString( ,  ,  ,  ,  );
            }
            else
            {
                GraphicsPath path = new GraphicsPath();
                path.AddString( ,  .FontFamily, Convert.ToInt32( .Style), ( .DpiY *  .Size) / 72f,  ,  );
                 .FillPath( , path);
                 .DrawPath( , path);
            }
             .Restore(gstate);
        }
    }
}

