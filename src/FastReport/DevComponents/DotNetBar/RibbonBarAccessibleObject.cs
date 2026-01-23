namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Windows.Forms;

    public class RibbonBarAccessibleObject : ItemControlAccessibleObject
    {
        public RibbonBarAccessibleObject(ItemControl owner);
        public override AccessibleObject GetChild(int iIndex);
        public override int GetChildCount();
    }
}

