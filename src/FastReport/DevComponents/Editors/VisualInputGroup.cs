namespace FastReport.DevComponents.Editors
{
    using System;
    using System.ComponentModel;
    using System.Windows.Forms;

    public class VisualInputGroup : VisualGroup
    {
        private bool _TabNavigationEnabled = true;
        private bool _EnterNavigationEnabled = true;
        private bool _ArrowNavigationEnabled = true;
        private bool _AutoAdvance;
        private bool _IsReadOnly;
        private bool _AllowEmptyState = true;
        private bool _IsEmpty = true;
        private bool _ResettingValue;
        private bool _AutoOverwrite = true;
        private bool _IsUserInput;
        private string _SelectNextInputCharacters = "";

        protected virtual void OnAllowEmptyStateChanged()
        {
            foreach (VisualItem item in this.Items)
            {
                if (item is VisualNumericInput)
                {
                    ((VisualNumericInput) item).AllowEmptyState = this.AllowEmptyState;
                }
            }
        }

        private void OnAutoOverwriteChanged()
        {
            foreach (VisualItem item in this.Items)
            {
                VisualInputBase base2 = item as VisualInputBase;
                if ((base2 != null) && (base2.AutoOverwrite != this._AutoOverwrite))
                {
                    base2.AutoOverwrite = this._AutoOverwrite;
                }
            }
        }

        protected override bool OnCmdKey(ref Message msg, Keys keyData)
        {
            if ((((keyData == Keys.Tab) && (((Control.ModifierKeys & Keys.Shift) != Keys.Shift) && this.TabNavigationEnabled)) || ((keyData == Keys.Enter) && this.EnterNavigationEnabled)) || ((keyData == Keys.Right) && this.ArrowNavigationEnabled))
            {
                this.ValidateInput(base.FocusedItem);
                if (this.SelectNextInput())
                {
                    return true;
                }
            }
            else if (((keyData == Keys.Left) && this.ArrowNavigationEnabled) || (((keyData & Keys.Tab) == Keys.Tab) && (((keyData & Keys.Shift) == Keys.Shift) && this.TabNavigationEnabled)))
            {
                this.ValidateInput(base.FocusedItem);
                if (this.SelectPreviousInput())
                {
                    return true;
                }
            }
            return base.OnCmdKey(ref msg, keyData);
        }

        protected override void OnGroupFocused()
        {
            if (base.FocusedItem == null)
            {
                this.SelectInputItem(true);
            }
        }

        protected virtual void OnGroupInputComplete()
        {
            if (base.Parent != null)
            {
                base.Parent.ProcessInputComplete();
            }
        }

        protected override void OnInputChanged(VisualInputBase input)
        {
            this.UpdateIsEmpty();
            base.OnInputChanged(input);
        }

        protected override void OnInputComplete()
        {
            if (this.ValidateInput(base.FocusedItem) && (this._AutoAdvance && !this.SelectNextInput()))
            {
                this.OnGroupInputComplete();
            }
            base.OnInputComplete();
        }

        private void OnIsReadOnlyChanged()
        {
            for (int i = 0; i < this.Items.Count; i++)
            {
                VisualInputBase base2 = this.Items[i] as VisualInputBase;
                if (base2 != null)
                {
                    base2.IsReadOnly = this.IsReadOnly;
                }
            }
        }

        protected override void OnItemsCollectionChanged(CollectionChangedInfo collectionChangedInfo)
        {
            if (((collectionChangedInfo.ChangeType == eCollectionChangeType.Adding) || ((collectionChangedInfo.ChangeType == eCollectionChangeType.Removing) || (collectionChangedInfo.ChangeType == eCollectionChangeType.Clearing))) && (collectionChangedInfo.Added != null))
            {
                foreach (VisualItem item in collectionChangedInfo.Added)
                {
                    VisualInputBase base2 = item as VisualInputBase;
                    if (base2 != null)
                    {
                        base2.IsReadOnly = this.IsReadOnly;
                        base2.AutoOverwrite = this._AutoOverwrite;
                    }
                }
            }
            base.OnItemsCollectionChanged(collectionChangedInfo);
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if ((this._SelectNextInputCharacters.Length > 0) && (this._SelectNextInputCharacters.Contains(e.KeyChar.ToString()) && this.SelectNextInput()))
            {
                e.Handled = true;
            }
            else
            {
                base.OnKeyPress(e);
            }
        }

        public void ResetInputPosition()
        {
            foreach (VisualItem item in this.Items)
            {
                VisualInputBase base2 = item as VisualInputBase;
                if (base2 != null)
                {
                    base2.ResetInputPosition();
                }
            }
        }

        protected virtual void ResetValue()
        {
            this._ResettingValue = true;
            try
            {
                VisualItem[] array = new VisualItem[this.Items.Count];
                this.Items.CopyTo(array);
                foreach (VisualItem item in array)
                {
                    if (item is VisualInputGroup)
                    {
                        ((VisualInputGroup) item).IsEmpty = true;
                    }
                    else if (item is VisualInputBase)
                    {
                        ((VisualInputBase) item).IsEmpty = true;
                    }
                }
            }
            finally
            {
                this._ResettingValue = false;
            }
        }

        internal bool SelectInputItem(bool moveForward)
        {
            if ((base.FocusedItem is VisualInputGroup) && (base.FocusedItem as VisualInputGroup).SelectInputItem(moveForward))
            {
                return true;
            }
            VisualCollectionEnumerator enumerator = new VisualCollectionEnumerator(this.Items, !moveForward || base.IsRightToLeft) {
                CurrentIndex = this.Items.IndexOf(base.FocusedItem)
            };
            while (enumerator.MoveNext())
            {
                VisualInputBase current = enumerator.Current as VisualInputBase;
                if ((current != null) && this.CanFocus(current))
                {
                    base.FocusedItem = current;
                    return true;
                }
                if (enumerator.Current is VisualInputGroup)
                {
                    VisualInputGroup group2 = enumerator.Current as VisualInputGroup;
                    if (group2.SelectInputItem(moveForward))
                    {
                        base.FocusedItem = group2;
                        return true;
                    }
                }
            }
            return false;
        }

        internal bool SelectNextInput() => 
            this.SelectInputItem(true);

        internal bool SelectPreviousInput() => 
            this.SelectInputItem(false);

        public virtual void UpdateIsEmpty()
        {
            bool flag = true;
            foreach (VisualItem item in this.Items)
            {
                if ((item is VisualInputBase) && !((VisualInputBase) item).IsEmpty)
                {
                    flag = false;
                }
                else
                {
                    if (!(item is VisualInputGroup) || ((VisualInputGroup) item).IsEmpty)
                    {
                        continue;
                    }
                    flag = false;
                }
                break;
            }
            this.IsEmpty = flag;
        }

        protected virtual bool ValidateInput(VisualItem inputItem) => 
            true;

        [DefaultValue(true)]
        public bool TabNavigationEnabled
        {
            get => 
                this._TabNavigationEnabled;
            set => 
                this._TabNavigationEnabled = value;
        }

        [DefaultValue(true)]
        public bool EnterNavigationEnabled
        {
            get => 
                this._EnterNavigationEnabled;
            set => 
                this._EnterNavigationEnabled = value;
        }

        [DefaultValue(true)]
        public bool ArrowNavigationEnabled
        {
            get => 
                this._ArrowNavigationEnabled;
            set => 
                this._ArrowNavigationEnabled = value;
        }

        [DefaultValue(false)]
        public bool AutoAdvance
        {
            get => 
                this._AutoAdvance;
            set => 
                this._AutoAdvance = value;
        }

        public bool IsReadOnly
        {
            get => 
                this._IsReadOnly;
            set
            {
                if (this._IsReadOnly != value)
                {
                    this._IsReadOnly = value;
                    this.OnIsReadOnlyChanged();
                }
            }
        }

        [DefaultValue(true)]
        public bool AllowEmptyState
        {
            get => 
                this._AllowEmptyState;
            set
            {
                if (this._AllowEmptyState != value)
                {
                    this._AllowEmptyState = value;
                    this.OnAllowEmptyStateChanged();
                    this.InvalidateArrange();
                }
            }
        }

        [DefaultValue(true), Browsable(false)]
        public bool IsEmpty
        {
            get => 
                this._IsEmpty;
            set
            {
                if (this._IsEmpty != value)
                {
                    this._IsEmpty = value;
                    if (this._IsEmpty)
                    {
                        this.ResetValue();
                    }
                    if (base.Parent is VisualInputGroup)
                    {
                        ((VisualInputGroup) base.Parent).UpdateIsEmpty();
                    }
                }
            }
        }

        public bool AutoOverwrite
        {
            get => 
                this._AutoOverwrite;
            set
            {
                if (this._AutoOverwrite != value)
                {
                    this._AutoOverwrite = value;
                    this.OnAutoOverwriteChanged();
                }
            }
        }

        public bool IsUserInput
        {
            get => 
                this._IsUserInput;
            set => 
                this._IsUserInput = value;
        }

        public string SelectNextInputCharacters
        {
            get => 
                this._SelectNextInputCharacters;
            set
            {
                value ??= "";
                if (this._SelectNextInputCharacters != value)
                {
                    this._SelectNextInputCharacters = value;
                }
            }
        }
    }
}

