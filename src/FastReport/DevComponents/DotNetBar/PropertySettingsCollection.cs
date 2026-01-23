namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections.Generic;
    using System.Collections.ObjectModel;
    using System.ComponentModel;
    using System.Reflection;

    public class PropertySettingsCollection : Collection<PropertySettings>
    {
        private Dictionary<PropertyDescriptor, PropertySettings> _DictionaryByDescriptor = new Dictionary<PropertyDescriptor, PropertySettings>();
        private AdvPropertyGrid _Owner;

        public PropertySettingsCollection(AdvPropertyGrid owner)
        {
            this._Owner = owner;
        }

        protected override void ClearItems()
        {
            PropertySettings[] array = new PropertySettings[base.Count];
            base.CopyTo(array, 0);
            base.ClearItems();
            foreach (PropertySettings settings in array)
            {
                this.OnAfterItemRemoved(settings);
            }
        }

        protected override void InsertItem(int index, PropertySettings item)
        {
            base.InsertItem(index, item);
            this.OnAfterItemAdded(item);
        }

        private void OnAfterItemAdded(PropertySettings item)
        {
            this._Owner.PropertySettingsItemAdded(item);
        }

        private void OnAfterItemRemoved(PropertySettings info)
        {
            this._Owner.PropertySettingsItemRemoved(info);
        }

        protected override void RemoveItem(int index)
        {
            PropertySettings info = base[index];
            base.RemoveItem(index);
            this.OnAfterItemRemoved(info);
        }

        protected override void SetItem(int index, PropertySettings item)
        {
            PropertySettings info = base[index];
            base.SetItem(index, item);
            this.OnAfterItemRemoved(info);
            this.OnAfterItemAdded(item);
        }

        public virtual PropertySettings this[string propertyName]
        {
            get
            {
                PropertySettings settings2;
                using (IEnumerator<PropertySettings> enumerator = base.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            PropertySettings current = enumerator.Current;
                            if (current.PropertyName != propertyName)
                            {
                                continue;
                            }
                            settings2 = current;
                        }
                        else
                        {
                            return null;
                        }
                        break;
                    }
                }
                return settings2;
            }
        }

        public virtual PropertySettings this[PropertyDescriptor propertyDescriptor]
        {
            get
            {
                PropertySettings settings2;
                using (IEnumerator<PropertySettings> enumerator = base.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            PropertySettings current = enumerator.Current;
                            if (!current.PropertyDescriptor.Equals(propertyDescriptor))
                            {
                                continue;
                            }
                            settings2 = current;
                        }
                        else
                        {
                            return null;
                        }
                        break;
                    }
                }
                return settings2;
            }
        }

        public virtual PropertySettings this[PropertyDescriptor propertyDescriptor, string propertyName]
        {
            get
            {
                PropertySettings settings = null;
                PropertySettings settings3;
                using (IEnumerator<PropertySettings> enumerator = base.GetEnumerator())
                {
                    while (true)
                    {
                        if (enumerator.MoveNext())
                        {
                            PropertySettings current = enumerator.Current;
                            if ((current.PropertyDescriptor == null) || !current.PropertyDescriptor.Equals(propertyDescriptor))
                            {
                                if (current.PropertyName != propertyName)
                                {
                                    continue;
                                }
                                settings = current;
                                continue;
                            }
                            settings3 = current;
                        }
                        else
                        {
                            return settings;
                        }
                        break;
                    }
                }
                return settings3;
            }
        }

        public AdvPropertyGrid Owner =>
            this._Owner;
    }
}

