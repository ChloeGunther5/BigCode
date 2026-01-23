namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.Collections;
    using System.Reflection;

    public class Office2007RibbonTabGroupColorTableCollection : CollectionBase
    {
        public int Add(Office2007RibbonTabGroupColorTable colorTable) => 
            base.List.Add(colorTable);

        public bool Contains(Office2007RibbonTabGroupColorTable value) => 
            base.List.Contains(value);

        public bool Contains(string name)
        {
            bool flag;
            using (IEnumerator enumerator = base.List.GetEnumerator())
            {
                while (true)
                {
                    if (enumerator.MoveNext())
                    {
                        Office2007RibbonTabGroupColorTable current = (Office2007RibbonTabGroupColorTable) enumerator.Current;
                        if (current.Name != name)
                        {
                            continue;
                        }
                        flag = true;
                    }
                    else
                    {
                        return false;
                    }
                    break;
                }
            }
            return flag;
        }

        internal void CopyTo(Office2007RibbonTabGroupColorTable[] array)
        {
            base.List.CopyTo(array, 0);
        }

        public void CopyTo(Office2007RibbonTabGroupColorTable[] array, int index)
        {
            base.List.CopyTo(array, index);
        }

        public int IndexOf(Office2007RibbonTabGroupColorTable value) => 
            base.List.IndexOf(value);

        public void Insert(int index, Office2007RibbonTabGroupColorTable value)
        {
            base.List.Insert(index, value);
        }

        protected override void OnClear()
        {
            base.OnClear();
        }

        public void Remove(Office2007RibbonTabGroupColorTable value)
        {
            base.List.Remove(value);
        }

        public Office2007RibbonTabGroupColorTable this[int index]
        {
            get => 
                (Office2007RibbonTabGroupColorTable) base.List[index];
            set => 
                base.List[index] = value;
        }

        public Office2007RibbonTabGroupColorTable this[string name]
        {
            get
            {
                Office2007RibbonTabGroupColorTable table2;
                using (IEnumerator enumerator = base.List.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            Office2007RibbonTabGroupColorTable current = (Office2007RibbonTabGroupColorTable) enumerator.Current;
                            if (current.Name != name)
                            {
                                continue;
                            }
                            table2 = current;
                        }
                        else
                        {
                            return null;
                        }
                        break;
                    }
                }
                return table2;
            }
        }
    }
}

