namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class BarBaseControlAccessibleObject : Control.ControlAccessibleObject
    {
        private BarBaseControl m_Owner;

        public BarBaseControlAccessibleObject(BarBaseControl owner) : base(owner)
        {
            this.m_Owner = owner;
        }

        internal void GenerateEvent(BaseItem sender, AccessibleEvents e)
        {
            int index = this.m_Owner.GetBaseItemContainer().SubItems.IndexOf(sender);
            if ((index >= 0) && ((this.m_Owner != null) && !this.m_Owner.IsDisposed))
            {
                this.m_Owner.InternalAccessibilityNotifyClients(e, index);
            }
        }

        public override AccessibleObject GetChild(int iIndex) => 
            ((this.m_Owner == null) || (this.m_Owner.IsDisposed || (this.m_Owner.GetBaseItemContainer() == null))) ? null : this.m_Owner.GetBaseItemContainer().SubItems[iIndex].AccessibleObject;

        public override int GetChildCount() => 
            ((this.m_Owner == null) || (this.m_Owner.IsDisposed || (this.m_Owner.GetBaseItemContainer() == null))) ? 0 : this.m_Owner.GetBaseItemContainer().SubItems.Count;

        public override AccessibleRole Role =>
            ((this.m_Owner == null) || this.m_Owner.IsDisposed) ? AccessibleRole.None : this.m_Owner.AccessibleRole;

        public override AccessibleObject Parent =>
            ((this.m_Owner == null) || this.m_Owner.IsDisposed) ? null : this.m_Owner.Parent.AccessibilityObject;

        public override Rectangle Bounds =>
            ((this.m_Owner == null) || (this.m_Owner.IsDisposed || (this.m_Owner.Parent == null))) ? Rectangle.Empty : this.m_Owner.Parent.RectangleToScreen(this.m_Owner.Bounds);

        public override AccessibleStates State =>
            ((this.m_Owner == null) || this.m_Owner.IsDisposed) ? AccessibleStates.None : AccessibleStates.None;
    }
}

