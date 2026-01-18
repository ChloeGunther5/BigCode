namespace VFrm7NH3fRSC7VZeRUo
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class MtnZLNHIyeQj1IO87JF : TabItem
    {
        [MethodImpl(MethodImplOptions.NoInlining)]
        public MtnZLNHIyeQj1IO87JF()
        {
            TabControlPanel panel = new TabControlPanel {
                Dock = DockStyle.Fill
            };
            panel.set_TabItem(this);
            base.set_AttachedControl(panel);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void CQ72VLyLkf8()
        {
            base.get_Parent().set_SelectedTab(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void dam2VTL2GeZ()
        {
            base.get_Parent().get_Tabs().Remove(this);
            base.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void URl2VNjAPys(TabControl  )
        {
            TabControlPanel panel = base.get_AttachedControl() as TabControlPanel;
             .get_Tabs().Add(this);
             .Controls.Add(panel);
             .ApplyDefaultPanelStyle(panel);
            panel.Padding = new Padding(0);
            if ( .get_Style() == 7)
            {
                panel.get_Style().set_BorderSide(8);
                panel.Padding = new Padding(0, 0, 0, 1);
                panel.get_Style().get_BorderColor().set_Color(SystemColors.ControlDark);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public Control XKQ2VsnRkZ3() => 
            base.get_AttachedControl();
    }
}

