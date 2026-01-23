namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class ItemBindingData
    {
        private WeakReference _DataItem;
        private int _BindingIndex;
        private object _Tag;

        public ItemBindingData(object dataItem, int bindingIndex)
        {
            this.DataItem = dataItem;
            this._BindingIndex = bindingIndex;
        }

        public object DataItem
        {
            get => 
                (this._DataItem != null) ? (!this._DataItem.IsAlive ? null : this._DataItem.Target) : null;
            set
            {
                if (value != null)
                {
                    this._DataItem = new WeakReference(value);
                }
                else
                {
                    this._DataItem = null;
                }
            }
        }

        public int BindingIndex
        {
            get => 
                this._BindingIndex;
            set => 
                this._BindingIndex = value;
        }

        public object Tag
        {
            get => 
                this._Tag;
            set => 
                this._Tag = value;
        }
    }
}

