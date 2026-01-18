namespace FastReport
{
    using System;
    using System.Runtime.CompilerServices;

    public class SelectedObjectCollection : ObjectCollection
    {
        public bool IsPageSelected =>
            (base.Count == 1) && (base[0] is PageBase);

        public bool IsReportSelected =>
            (base.Count == 1) && (base[0] is Report);
    }
}

