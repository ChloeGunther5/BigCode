namespace FastReport.DevComponents.Editors
{
    using FastReport.DevComponents.Editors.Primitives;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Threading;

    public class VisualStringListInput : VisualListInput
    {
        private List<string> _Items = new List<string>();
        private string _Text = "";
        private string _LastValidatedInputStack = "";
        private string _LastMatch = "";
        private bool _LastMatchComplete;
        private EventHandler SelectedIndexChanged;

        public event EventHandler SelectedIndexChanged
        {
            add
            {
                EventHandler selectedIndexChanged = this.SelectedIndexChanged;
                while (true)
                {
                    EventHandler comparand = selectedIndexChanged;
                    EventHandler handler3 = comparand + value;
                    selectedIndexChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectedIndexChanged, handler3, comparand);
                    if (ReferenceEquals(selectedIndexChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler selectedIndexChanged = this.SelectedIndexChanged;
                while (true)
                {
                    EventHandler comparand = selectedIndexChanged;
                    EventHandler handler3 = comparand - value;
                    selectedIndexChanged = Interlocked.CompareExchange<EventHandler>(ref this.SelectedIndexChanged, handler3, comparand);
                    if (ReferenceEquals(selectedIndexChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        protected override string GetInputStringValue() => 
            (this._Text != null) ? this._Text : "";

        protected virtual List<string> GetItems() => 
            this._Items;

        protected override void OnInputKeyAccepted()
        {
            if (this._LastMatchComplete)
            {
                this.InputComplete(true);
                this._LastMatchComplete = false;
            }
            base.OnInputKeyAccepted();
        }

        protected override void OnInputStackChanged()
        {
            bool flag = false;
            if ((this._LastValidatedInputStack.Length > 0) && (base.InputStack == this._LastValidatedInputStack))
            {
                flag = this._Text != this._LastMatch;
                this._Text = this._LastMatch;
            }
            else if (base.InputStack.Length == 0)
            {
                flag = this._Text != "";
                this._Text = "";
            }
            this.InvalidateArrange();
            if (flag)
            {
                this.OnSelectedIndexChanged(new EventArgs());
            }
            base.OnInputStackChanged();
        }

        protected virtual void OnSelectedIndexChanged(EventArgs e)
        {
            if (this.SelectedIndexChanged != null)
            {
                this.SelectedIndexChanged(this, e);
            }
        }

        public override void SelectNext()
        {
            int num = this.SelectedIndex + 1;
            if (num >= this.GetItems().Count)
            {
                num = 0;
            }
            this.SelectedIndex = num;
            base.SelectNext();
        }

        public override void SelectPrevious()
        {
            int num = this.SelectedIndex - 1;
            if (num < 0)
            {
                num = this.GetItems().Count - 1;
            }
            this.SelectedIndex = num;
            base.SelectPrevious();
        }

        protected override bool ValidateNewInputStack(string s)
        {
            this._LastValidatedInputStack = "";
            this._LastMatch = "";
            this._LastMatchComplete = false;
            if (s.Length <= 0)
            {
                return base.ValidateNewInputStack(s);
            }
            List<string> list2 = this.GetItems().FindAll(new StartsWithPredicate(s.ToLower(), 2).MatchTop);
            if ((list2 == null) || (list2.Count == 0))
            {
                return false;
            }
            this._LastMatch = list2[0];
            this._LastValidatedInputStack = s;
            this._LastMatchComplete = list2.Count == 1;
            return true;
        }

        public List<string> Items =>
            this._Items;

        protected string LastValidatedInputStack
        {
            get => 
                this._LastValidatedInputStack;
            set => 
                this._LastValidatedInputStack = value;
        }

        protected string LastMatch
        {
            get => 
                this._LastMatch;
            set => 
                this._LastMatch = value;
        }

        protected bool LastMatchComplete
        {
            get => 
                this._LastMatchComplete;
            set => 
                this._LastMatchComplete = value;
        }

        [DefaultValue("")]
        public string Text
        {
            get => 
                this.GetInputStringValue();
            set
            {
                if (this._Text != value)
                {
                    List<string> items = this.GetItems();
                    if ((value == "") && (!base.AllowEmptyState && (items.Count > 0)))
                    {
                        value = items[0];
                    }
                    else if ((value != null) && ((value.Length > 0) && !items.Contains(value)))
                    {
                        value = (base.AllowEmptyState || (items.Count <= 0)) ? "" : items[0];
                    }
                    this._Text = value;
                    this.ResetInputStack();
                    this.OnInputChanged();
                    this.OnSelectedIndexChanged(new EventArgs());
                    this.InvalidateArrange();
                    if (this.IsEmpty)
                    {
                        this.IsEmpty = false;
                    }
                }
            }
        }

        [Browsable(false), DefaultValue(-1), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public int SelectedIndex
        {
            get => 
                (this.IsEmpty || (this._Text == "")) ? -1 : this.GetItems().IndexOf(this.Text);
            set
            {
                if (value < 0)
                {
                    this.Text = "";
                }
                else
                {
                    List<string> items = this.GetItems();
                    this.Text = items[value];
                }
            }
        }
    }
}

