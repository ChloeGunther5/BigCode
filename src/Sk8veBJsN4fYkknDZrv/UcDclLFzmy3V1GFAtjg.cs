namespace Sk8veBJsN4fYkknDZrv
{
    using FastReport;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    internal class UcDclLFzmy3V1GFAtjg
    {
        public Border UffIiYEtj4d = new Border();
        public FillBase TYEIiAdjAtC = new SolidFill();
        public Font YctIilU9mJB = Config.DesignerSettings.DefaultFont;
        public HorzAlign LvuIikoQFX5;
        public VertAlign ErsIi8lCs1Z;
        public FillBase xv8Ii5XQDVx = new SolidFill(Color.Black);
        public int a8GIinUuK4a;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void xlHIipcQrTA(ReportComponentBase  )
        {
            if (  != null)
            {
                if ((this.UffIiYEtj4d != null) &&  .FlagUseBorder)
                {
                     .Border = this.UffIiYEtj4d.Clone();
                }
                if ( .FlagUseFill)
                {
                     .Fill = this.TYEIiAdjAtC.Clone();
                }
            }
            if (  is TextObject)
            {
                TextObject obj2 =   as TextObject;
                if (this.YctIilU9mJB != null)
                {
                    obj2.Font = this.YctIilU9mJB;
                }
                obj2.HorzAlign = this.LvuIikoQFX5;
                obj2.VertAlign = this.ErsIi8lCs1Z;
                obj2.TextFill = this.xv8Ii5XQDVx.Clone();
                obj2.Angle = this.a8GIinUuK4a;
            }
        }
    }
}

