namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class ItemControlAccessibleObject : Control.ControlAccessibleObject
    {
        private ItemControl m_Owner;

        public ItemControlAccessibleObject(ItemControl owner);
        internal void GenerateEvent(BaseItem sender, AccessibleEvents e);
        public override AccessibleObject GetChild(int iIndex);
        public override int GetChildCount();

        protected ItemControl Owner { get; }

        public override AccessibleRole Role { get; }

        public override AccessibleObject Parent { get; }

        public override Rectangle Bounds { get; }

        public override AccessibleStates State { get; }
    }
}

