namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class DataItemVisualEventArgs : EventArgs
    {
        public object Visual;
        public readonly object DataItem;

        public DataItemVisualEventArgs(object visual, object dataItem)
        {
            this.Visual = visual;
            this.DataItem = dataItem;
        }
    }
}

