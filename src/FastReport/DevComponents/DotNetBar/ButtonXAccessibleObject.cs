namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Drawing;
    using System.Windows.Forms;

    public class ButtonXAccessibleObject : Control.ControlAccessibleObject
    {
        private ButtonX m_Owner;

        public ButtonXAccessibleObject(ButtonX owner);
        public override void DoDefaultAction();
        public override AccessibleObject GetChild(int iIndex);
        public override int GetChildCount();

        protected ButtonX Owner { get; }

        public override AccessibleRole Role { get; }

        public override AccessibleObject Parent { get; }

        public override Rectangle Bounds { get; }

        public override AccessibleStates State { get; }

        public override string Value { get; set; }

        public override string DefaultAction { get; }
    }
}

