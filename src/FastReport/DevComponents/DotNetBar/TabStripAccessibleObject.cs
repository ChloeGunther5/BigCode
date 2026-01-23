namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class TabStripAccessibleObject : Control.ControlAccessibleObject
    {
        private TabStrip _Item;

        public TabStripAccessibleObject(TabStrip tabStrip);
        public override AccessibleObject GetChild(int index);
        public override int GetChildCount();
        public override AccessibleObject Navigate(AccessibleNavigation navdir);
        public override void Select(AccessibleSelection flags);

        public TabStrip Item { get; set; }

        public override string Description { get; }

        public override AccessibleObject Parent { get; }

        public override Rectangle Bounds { get; }

        public override AccessibleRole Role { get; }
    }
}

