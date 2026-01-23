namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Collections;
    using System.Reflection;

    public class Office2007RibbonTabItemColorTableCollection : CollectionBase
    {
        public int Add(Office2007RibbonTabItemColorTable colorTable);
        public bool Contains(Office2007RibbonTabItemColorTable value);
        public bool Contains(string name);
        internal void CopyTo(Office2007RibbonTabItemColorTable[] array);
        public void CopyTo(Office2007RibbonTabItemColorTable[] array, int index);
        public int IndexOf(Office2007RibbonTabItemColorTable value);
        public void Insert(int index, Office2007RibbonTabItemColorTable value);
        protected override void OnClear();
        public void Remove(Office2007RibbonTabItemColorTable value);

        public Office2007RibbonTabItemColorTable this[int index] { get; set; }

        public Office2007RibbonTabItemColorTable this[string name] { get; }
    }
}

