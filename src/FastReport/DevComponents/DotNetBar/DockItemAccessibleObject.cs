namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class DockItemAccessibleObject : AccessibleObject
    {
        private DockContainerItem m_Owner;
        private bool m_Hot;

        public DockItemAccessibleObject(DockContainerItem owner)
        {
            this.m_Owner = owner;
        }

        public override void DoDefaultAction()
        {
            if (this.m_Owner != null)
            {
                this.m_Owner.Selected = true;
                base.DoDefaultAction();
            }
        }

        public override AccessibleObject GetChild(int iIndex) => 
            ((this.m_Owner == null) || ((iIndex < 0) || ((iIndex >= 1) || (this.m_Owner.Control == null)))) ? null : this.m_Owner.Control.AccessibilityObject;

        public override int GetChildCount() => 
            (this.m_Owner != null) ? ((this.m_Owner.Control != null) ? 1 : 0) : 0;

        public override AccessibleObject GetSelected() => 
            (this.m_Owner != null) ? base.GetSelected() : base.GetSelected();

        public override AccessibleObject HitTest(int x, int y)
        {
            if (this.m_Owner != null)
            {
                Point p = new Point(x, y);
                if (this.m_Owner.Control != null)
                {
                    Control control = this.m_Owner.Control;
                    if ((control != null) && control.ClientRectangle.Contains(control.PointToClient(p)))
                    {
                        return control.AccessibilityObject;
                    }
                }
            }
            return base.HitTest(x, y);
        }

        public override AccessibleObject Navigate(AccessibleNavigation navdir)
        {
            if (this.m_Owner == null)
            {
                return base.Navigate(navdir);
            }
            if (((navdir != AccessibleNavigation.FirstChild) && (navdir != AccessibleNavigation.LastChild)) || (this.m_Owner.Control == null))
            {
                return base.Navigate(navdir);
            }
            return this.m_Owner.Control.AccessibilityObject;
        }

        internal DockContainerItem Owner =>
            this.m_Owner;

        public override string Name
        {
            get => 
                (this.m_Owner != null) ? ((this.m_Owner.AccessibleName == "") ? ((this.m_Owner.Text == null) ? this.m_Owner.Tooltip : this.m_Owner.Text.Replace("&", "")) : this.m_Owner.AccessibleName) : "";
            set => 
                this.m_Owner.AccessibleName = value;
        }

        public override string Description =>
            (this.m_Owner != null) ? ((this.m_Owner.AccessibleDescription == "") ? "" : this.m_Owner.AccessibleDescription) : "";

        public override AccessibleRole Role =>
            ((this.m_Owner == null) || !this.m_Owner.IsAccessible) ? AccessibleRole.None : ((this.m_Owner.AccessibleRole == AccessibleRole.Default) ? AccessibleRole.Pane : this.m_Owner.AccessibleRole);

        public override AccessibleStates State
        {
            get
            {
                if (this.m_Owner == null)
                {
                    return AccessibleStates.Unavailable;
                }
                AccessibleStates none = AccessibleStates.None;
                if (!this.m_Owner.IsAccessible)
                {
                    return AccessibleStates.Unavailable;
                }
                if (!this.m_Owner.Displayed || !this.m_Owner.Visible)
                {
                    none |= AccessibleStates.Invisible;
                }
                else
                {
                    if (!this.m_Owner.GetEnabled())
                    {
                        return AccessibleStates.Unavailable;
                    }
                    none = !this.m_Owner.Selected ? (none | (AccessibleStates.Selectable | AccessibleStates.Focusable)) : (none | AccessibleStates.Selected);
                }
                return none;
            }
        }

        public override AccessibleObject Parent
        {
            get
            {
                if (this.m_Owner == null)
                {
                    return null;
                }
                if ((this.m_Owner.Parent != null) && (!(this.m_Owner.Parent is GenericItemContainer) || !((GenericItemContainer) this.m_Owner.Parent).SystemContainer))
                {
                    return this.m_Owner.Parent.AccessibleObject;
                }
                Control containerControl = this.m_Owner.ContainerControl as Control;
                return containerControl?.AccessibilityObject;
            }
        }

        public override Rectangle Bounds
        {
            get
            {
                if (this.m_Owner == null)
                {
                    return Rectangle.Empty;
                }
                Control containerControl = this.m_Owner.ContainerControl as Control;
                return ((containerControl == null) ? this.m_Owner.Bounds : containerControl.RectangleToScreen(this.m_Owner.DisplayRectangle));
            }
        }

        public override string DefaultAction =>
            (this.m_Owner.AccessibleDefaultActionDescription == "") ? "Select" : this.m_Owner.AccessibleDefaultActionDescription;

        public override string KeyboardShortcut =>
            this.m_Owner.ShortcutString;
    }
}

