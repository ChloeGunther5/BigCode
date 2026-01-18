namespace LZYCs4RpZ6IQKKW1ASn
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Dialog;
    using FastReport.Utils;
    using Is4qgmJwC7K2Kckn5Pi;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class HW7sM7R9PkFsFJ3IewP : ComponentMenuBase
    {
        public ButtonItem LNoImM8sqeH;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public HW7sM7R9PkFsFJ3IewP(Designer  ) : base( )
        {
            this.LNoImM8sqeH = base.CreateMenuItem(Res.Get("ComponentMenu,GridControl,EditColumns"), new EventHandler(this.VIxImXCQ3Nh));
            this.LNoImM8sqeH.set_BeginGroup(true);
            int index = base.Items.IndexOf(base.miCut);
            base.Items.Insert(index, this.LNoImM8sqeH);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VIxImXCQ3Nh(object  , EventArgs  )
        {
            GridControl control = base.Designer.SelectedObjects[0] as GridControl;
            using (mieNoKJodIagRLbhrKm km = new mieNoKJodIagRLbhrKm())
            {
                km.Grid = control;
                if (km.ShowDialog() == DialogResult.OK)
                {
                    base.Change();
                }
            }
        }
    }
}

