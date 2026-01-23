namespace FastReport.DevComponents.DotNetBar
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Drawing;
    using System.Threading;

    public class PropertyMultiChoiceEditor : PropertyValueEditor
    {
        private KeyValuePair<object, string>[] _Items;
        private Color _TextColor;
        private bool _MultiSelect;

        public PropertyMultiChoiceEditor()
        {
            this._TextColor = Color.Black;
        }

        public PropertyMultiChoiceEditor(KeyValuePair<object, string>[] items)
        {
            this._TextColor = Color.Black;
            this._Items = items;
        }

        public PropertyMultiChoiceEditor(string commaSeparetedItemList) : this(commaSeparetedItemList, Color.Black)
        {
        }

        public PropertyMultiChoiceEditor(KeyValuePair<object, string>[] items, bool multiSelect)
        {
            this._TextColor = Color.Black;
            this._Items = items;
            this._MultiSelect = multiSelect;
        }

        public PropertyMultiChoiceEditor(string commaSeparetedItemList, bool multiSelect) : this(commaSeparetedItemList, Color.Black, multiSelect)
        {
        }

        public PropertyMultiChoiceEditor(KeyValuePair<object, string>[] items, Color textColor)
        {
            this._TextColor = Color.Black;
            this._Items = items;
            this._TextColor = textColor;
        }

        public PropertyMultiChoiceEditor(string commaSeparatedItemList, Color textColor) : this(commaSeparatedItemList, textColor, false)
        {
        }

        public PropertyMultiChoiceEditor(string[] values, object[] keys) : this(values, keys, Color.Black)
        {
        }

        public PropertyMultiChoiceEditor(KeyValuePair<object, string>[] items, Color textColor, bool multiSelect)
        {
            this._TextColor = Color.Black;
            this._Items = items;
            this._TextColor = textColor;
            this._MultiSelect = multiSelect;
        }

        public PropertyMultiChoiceEditor(string commaSeparatedItemList, Color textColor, bool multiSelect)
        {
            this._TextColor = Color.Black;
            string[] strArray = commaSeparatedItemList.Split(new char[] { ',' });
            this._Items = new KeyValuePair<object, string>[strArray.Length];
            for (int i = 0; i < strArray.Length; i++)
            {
                this._Items[i] = new KeyValuePair<object, string>(strArray[i], strArray[i]);
            }
            this._TextColor = textColor;
            this._MultiSelect = multiSelect;
        }

        public PropertyMultiChoiceEditor(string[] displayValues, object[] keys, Color textColor)
        {
            this._TextColor = Color.Black;
            if (displayValues.Length != keys.Length)
            {
                throw new ArgumentException("values.Length must be same as keys.Length");
            }
            if (displayValues.Length == 0)
            {
                throw new ArgumentException("values.Length must be greater than 0");
            }
            this._Items = new KeyValuePair<object, string>[displayValues.Length];
            for (int i = 0; i < displayValues.Length; i++)
            {
                this._Items[i] = new KeyValuePair<object, string>(keys[i], displayValues[i]);
            }
            this._TextColor = textColor;
        }

        public override IPropertyValueEditor CreateEditor(PropertyDescriptor propertyDescriptor, object targetObject)
        {
            KeyValuePair<object, string>[] itemsDefinition = null;
            bool isMultiChoice = this._MultiSelect;
            string initialSelection = string.Empty;
            if (this._Items != null)
            {
                itemsDefinition = this._Items;
            }
            else if (!propertyDescriptor.PropertyType.IsEnum)
            {
                itemsDefinition = new KeyValuePair<object, string>[] { new KeyValuePair<object, string>(null, "Values not provided") };
            }
            else
            {
                string[] names = Enum.GetNames(propertyDescriptor.PropertyType);
                Array values = Enum.GetValues(propertyDescriptor.PropertyType);
                itemsDefinition = new KeyValuePair<object, string>[names.Length];
                int index = 0;
                while (true)
                {
                    if (index >= values.Length)
                    {
                        if (propertyDescriptor.Attributes[typeof(FlagsAttribute)] is FlagsAttribute)
                        {
                            isMultiChoice = true;
                        }
                        break;
                    }
                    itemsDefinition[index] = new KeyValuePair<object, string>(values.GetValue(index), names[index]);
                    index++;
                }
            }
            if (targetObject != null)
            {
                initialSelection = !propertyDescriptor.PropertyType.IsEnum ? ((string) propertyDescriptor.GetValue(targetObject)) : Enum.GetName(propertyDescriptor.PropertyType, propertyDescriptor.GetValue(targetObject));
            }
            return new PropertyMultiChoiceItemEditor(itemsDefinition, isMultiChoice, this._TextColor, initialSelection);
        }

        private class PropertyMultiChoiceItemEditor : ItemContainer, IPropertyValueEditor
        {
            private KeyValuePair<object, string>[] _ItemsDefinition;
            private bool _IsMultiChoice;
            private Color _TextColor = Color.Black;
            private bool _SettingEditValue;
            private char StringValueSeparator = ',';
            private EventHandler EditValueChanged;

            public event EventHandler EditValueChanged
            {
                add
                {
                    EventHandler editValueChanged = this.EditValueChanged;
                    while (true)
                    {
                        EventHandler comparand = editValueChanged;
                        EventHandler handler3 = comparand + value;
                        editValueChanged = Interlocked.CompareExchange<EventHandler>(ref this.EditValueChanged, handler3, comparand);
                        if (ReferenceEquals(editValueChanged, comparand))
                        {
                            return;
                        }
                    }
                }
                remove
                {
                    EventHandler editValueChanged = this.EditValueChanged;
                    while (true)
                    {
                        EventHandler comparand = editValueChanged;
                        EventHandler handler3 = comparand - value;
                        editValueChanged = Interlocked.CompareExchange<EventHandler>(ref this.EditValueChanged, handler3, comparand);
                        if (ReferenceEquals(editValueChanged, comparand))
                        {
                            return;
                        }
                    }
                }
            }

            public PropertyMultiChoiceItemEditor(KeyValuePair<object, string>[] itemsDefinition, bool isMultiChoice, Color textColor, string initialSelection)
            {
                this._ItemsDefinition = itemsDefinition;
                this._IsMultiChoice = isMultiChoice;
                this._TextColor = textColor;
                this.CreateItems(initialSelection);
            }

            private void CreateItems(string initialSelection)
            {
                this.LayoutOrientation = eOrientation.Vertical;
                this.SubItems.Clear();
                base.ItemSpacing = 0;
                foreach (KeyValuePair<object, string> pair in this._ItemsDefinition)
                {
                    CheckBoxItem item = new CheckBoxItem {
                        Text = pair.Value
                    };
                    if (item.Text == initialSelection)
                    {
                        item.Checked = true;
                    }
                    item.Tag = pair.Key;
                    item.TextColor = this._TextColor;
                    item.CheckBoxStyle = !this._IsMultiChoice ? eCheckBoxStyle.RadioButton : eCheckBoxStyle.CheckBox;
                    item.CheckedChanged += new CheckBoxChangeEventHandler(this.ItemCheckedChanged);
                    this.SubItems.Add(item);
                }
                this.Style = eDotNetBarStyle.StyleManagerControlled;
            }

            public void FocusEditor()
            {
            }

            private void ItemCheckedChanged(object sender, CheckBoxChangeEventArgs e)
            {
                if (!this._SettingEditValue)
                {
                    this.OnEditValueChanged(EventArgs.Empty);
                }
            }

            private void OnEditValueChanged(EventArgs e)
            {
                EventHandler editValueChanged = this.EditValueChanged;
                if (editValueChanged != null)
                {
                    editValueChanged(this, e);
                }
            }

            public Font EditorFont
            {
                get => 
                    null;
                set
                {
                }
            }

            public bool IsEditorFocused =>
                false;

            public object EditValue
            {
                get
                {
                    object tag = null;
                    foreach (CheckBoxItem item in this.SubItems)
                    {
                        if (item.Checked)
                        {
                            if (!this._IsMultiChoice)
                            {
                                tag = item.Tag;
                                break;
                            }
                            if (tag == null)
                            {
                                tag = item.Tag;
                                continue;
                            }
                            if (tag is string)
                            {
                                tag = ((string) tag) + this.StringValueSeparator + ((string) item.Tag);
                                continue;
                            }
                            if (tag is uint)
                            {
                                tag = ((uint) tag) | ((uint) item.Tag);
                                continue;
                            }
                            if (tag is int)
                            {
                                tag = ((int) tag) | ((int) item.Tag);
                                continue;
                            }
                            if (tag is long)
                            {
                                tag = ((long) tag) | ((long) item.Tag);
                            }
                        }
                    }
                    return tag;
                }
                set
                {
                    this._SettingEditValue = true;
                    List<string> list = null;
                    if (this._IsMultiChoice)
                    {
                        if (value is string)
                        {
                            char[] separator = new char[] { this.StringValueSeparator };
                            list = new List<string>(value.ToString().Split(separator));
                        }
                        else if (value is string[])
                        {
                            list = new List<string>((string[]) value);
                        }
                    }
                    foreach (CheckBoxItem item in this.SubItems)
                    {
                        if (this._IsMultiChoice)
                        {
                            if ((list == null) || !list.Contains(item.Tag.ToString()))
                            {
                                continue;
                            }
                            item.Checked = true;
                            continue;
                        }
                        if (value == item.Tag)
                        {
                            item.Checked = true;
                            break;
                        }
                    }
                    this._SettingEditValue = false;
                }
            }
        }
    }
}

