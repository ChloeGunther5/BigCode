namespace riR6VbqmVTPAwddsilW
{
    using FastReport;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class jjE0JUqlBr7PxStZwWt : ComboBox
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public jjE0JUqlBr7PxStZwWt()
        {
            base.DrawMode = DrawMode.OwnerDrawFixed;
            base.ItemHeight = FNF0rwJJ4ldsuMELpeu.QudISKcRn2i() + 2;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnDrawItem(DrawItemEventArgs  )
        {
             .DrawBackground();
            if ( .Index >= 0)
            {
                BandBase base2 = base.Items[ .Index] as BandBase;
                Image image = (base2 == null) ? Res.GetImage(0x4c) : RegisteredObjects.H3oIAMctmIp(base2).Image;
                 .Graphics.DrawImage(image,  .Bounds.X + 2,  .Bounds.Y);
                using (Brush brush = new SolidBrush( .ForeColor))
                {
                    string s = "";
                    if (base2 == null)
                    {
                        s = Res.Get("Misc,None");
                    }
                    else
                    {
                        s = base2.Name;
                        if (base2 is DataBand)
                        {
                            s = s + ": " + base2.GetInfoText();
                        }
                        else if (base2 is DataFooterBand)
                        {
                            s = s + ": " + base2.DataBand.GetInfoText();
                        }
                        else if (base2 is GroupFooterBand)
                        {
                            s = s + ": " + (base2.Parent as GroupHeaderBand).GetInfoText();
                        }
                    }
                     .Graphics.DrawString(s,  .Font, brush, (float) ( .Bounds.X + 0x18), (float) ( .Bounds.Y + (( .Bounds.Height - base.ItemHeight) / 2)));
                }
            }
        }
    }
}

