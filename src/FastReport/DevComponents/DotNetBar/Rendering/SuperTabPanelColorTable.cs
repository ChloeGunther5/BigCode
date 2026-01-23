namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;
    using System.ComponentModel;
    using System.Threading;

    [TypeConverter(typeof(SuperTabPanelColorTableConvertor))]
    public class SuperTabPanelColorTable : ICloneable
    {
        private EventHandler<EventArgs> ColorTableChanged;
        private SuperTabPanelItemColorTable _Default = new SuperTabPanelItemColorTable();
        private SuperTabPanelItemColorTable _Left;
        private SuperTabPanelItemColorTable _Bottom;
        private SuperTabPanelItemColorTable _Right;

        [Description("Event raised when the SuperTabPanelColorTable is changed")]
        public event EventHandler<EventArgs> ColorTableChanged
        {
            add
            {
                EventHandler<EventArgs> colorTableChanged = this.ColorTableChanged;
                while (true)
                {
                    EventHandler<EventArgs> comparand = colorTableChanged;
                    EventHandler<EventArgs> handler3 = comparand + value;
                    colorTableChanged = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ColorTableChanged, handler3, comparand);
                    if (ReferenceEquals(colorTableChanged, comparand))
                    {
                        return;
                    }
                }
            }
            remove
            {
                EventHandler<EventArgs> colorTableChanged = this.ColorTableChanged;
                while (true)
                {
                    EventHandler<EventArgs> comparand = colorTableChanged;
                    EventHandler<EventArgs> handler3 = comparand - value;
                    colorTableChanged = Interlocked.CompareExchange<EventHandler<EventArgs>>(ref this.ColorTableChanged, handler3, comparand);
                    if (ReferenceEquals(colorTableChanged, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public SuperTabPanelColorTable()
        {
            this._Default.ColorTableChanged += new EventHandler<EventArgs>(this.PctColorTableChanged);
            this._Left = new SuperTabPanelItemColorTable();
            this._Left.ColorTableChanged += new EventHandler<EventArgs>(this.PctColorTableChanged);
            this._Bottom = new SuperTabPanelItemColorTable();
            this._Bottom.ColorTableChanged += new EventHandler<EventArgs>(this.PctColorTableChanged);
            this._Right = new SuperTabPanelItemColorTable();
            this._Right.ColorTableChanged += new EventHandler<EventArgs>(this.PctColorTableChanged);
        }

        public object Clone() => 
            new SuperTabPanelColorTable { 
                Default = (SuperTabPanelItemColorTable) this.Default.Clone(),
                Left = (SuperTabPanelItemColorTable) this.Left.Clone(),
                Bottom = (SuperTabPanelItemColorTable) this.Bottom.Clone(),
                Right = (SuperTabPanelItemColorTable) this.Right.Clone()
            };

        private void OnColorTableChanged()
        {
            if (this.ColorTableChanged != null)
            {
                this.ColorTableChanged(this, EventArgs.Empty);
            }
        }

        private void PctColorTableChanged(object sender, EventArgs e)
        {
            this.OnColorTableChanged();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetBottom()
        {
            this.Bottom = new SuperTabPanelItemColorTable();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public void ResetDefault()
        {
            this.Default = new SuperTabPanelItemColorTable();
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetLeft()
        {
            this.Left = new SuperTabPanelItemColorTable();
        }

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public void ResetRight()
        {
            this.Right = new SuperTabPanelItemColorTable();
        }

        private void SetNewColorTable(ref SuperTabPanelItemColorTable sct, SuperTabPanelItemColorTable newSct)
        {
            if (sct != null)
            {
                sct.ColorTableChanged -= new EventHandler<EventArgs>(this.PctColorTableChanged);
            }
            sct = newSct;
            if (sct != null)
            {
                sct.ColorTableChanged += new EventHandler<EventArgs>(this.PctColorTableChanged);
            }
            this.OnColorTableChanged();
        }

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeBottom() => 
            !this._Bottom.IsEmpty;

        [EditorBrowsable(EditorBrowsableState.Never), Browsable(false)]
        public bool ShouldSerializeDefault() => 
            !this._Default.IsEmpty;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeLeft() => 
            !this._Left.IsEmpty;

        [Browsable(false), EditorBrowsable(EditorBrowsableState.Never)]
        public bool ShouldSerializeRight() => 
            !this._Right.IsEmpty;

        [Browsable(true), Description("Indicates the Default tab panel color settings."), NotifyParentProperty(true)]
        public SuperTabPanelItemColorTable Default
        {
            get => 
                this._Default;
            set => 
                this.SetNewColorTable(ref this._Default, value);
        }

        [Description("Indicates the Left Aligned tab panel color settings."), Browsable(true), NotifyParentProperty(true)]
        public SuperTabPanelItemColorTable Left
        {
            get => 
                this._Left;
            set => 
                this.SetNewColorTable(ref this._Left, value);
        }

        [NotifyParentProperty(true), Browsable(true), Description("Indicates the Bottom Aligned tab panel color settings.")]
        public SuperTabPanelItemColorTable Bottom
        {
            get => 
                this._Bottom;
            set => 
                this.SetNewColorTable(ref this._Bottom, value);
        }

        [Browsable(true), NotifyParentProperty(true), Description("Indicates the Right Aligned tab panel color settings.")]
        public SuperTabPanelItemColorTable Right
        {
            get => 
                this._Right;
            set => 
                this.SetNewColorTable(ref this._Right, value);
        }

        [Browsable(false)]
        public bool IsEmpty =>
            this._Default.IsEmpty && (this._Left.IsEmpty && (this._Bottom.IsEmpty && this._Right.IsEmpty));
    }
}

