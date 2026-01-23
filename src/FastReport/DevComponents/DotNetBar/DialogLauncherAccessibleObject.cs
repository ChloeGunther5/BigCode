namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class DialogLauncherAccessibleObject : AccessibleObject
    {
        private RibbonBar m_Owner;
        private bool m_Hot;

        public DialogLauncherAccessibleObject(RibbonBar owner);
        public override void DoDefaultAction();
        public override AccessibleObject GetChild(int iIndex);
        public override int GetChildCount();
        public override AccessibleObject GetSelected();
        public override AccessibleObject HitTest(int x, int y);
        public override AccessibleObject Navigate(AccessibleNavigation navdir);
        private void OnMouseEnter(object sender, EventArgs e);
        private void OnMouseLeave(object sender, EventArgs e);

        public override string Name { get; set; }

        public override string Description { get; }

        public override AccessibleRole Role { get; }

        public override AccessibleStates State { get; }

        public override AccessibleObject Parent { get; }

        public override Rectangle Bounds { get; }

        public override string DefaultAction { get; }

        public override string KeyboardShortcut { get; }
    }
}

