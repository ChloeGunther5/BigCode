namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class TabItemAccessibleObject : AccessibleObject
    {
        private TabItem _Item;

        public TabItemAccessibleObject(TabItem tabItem);
        public override AccessibleObject Navigate(AccessibleNavigation navdir);
        public override void Select(AccessibleSelection flags);

        public TabItem Item { get; set; }

        public override string Description { get; }

        public override string Value { get; set; }

        public override AccessibleObject Parent { get; }

        public override Rectangle Bounds { get; }

        public override AccessibleRole Role { get; }
    }
}

