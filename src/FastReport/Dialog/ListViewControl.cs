namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class ListViewControl : DialogControl
    {
        private System.Windows.Forms.ListView Ub6IIyfgSxE = new System.Windows.Forms.ListView();
        private string xTCIIuubF23;
        private string kHQIIrGPp3G;
        private ItemCheckedEventHandler gLcIIc0swYg;
        private EventHandler oqLIIJgjVNY;

        public event ItemCheckedEventHandler ItemChecked
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                ItemCheckedEventHandler objA = this.gLcIIc0swYg;
                while (true)
                {
                    ItemCheckedEventHandler comparand = objA;
                    ItemCheckedEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<ItemCheckedEventHandler>(ref this.gLcIIc0swYg, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                ItemCheckedEventHandler objA = this.gLcIIc0swYg;
                while (true)
                {
                    ItemCheckedEventHandler comparand = objA;
                    ItemCheckedEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<ItemCheckedEventHandler>(ref this.gLcIIc0swYg, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        public event EventHandler SelectedIndexChanged
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                EventHandler oqLIIJgjVNY = this.oqLIIJgjVNY;
                while (true)
                {
                    EventHandler comparand = oqLIIJgjVNY;
                    EventHandler handler3 = comparand + value;
                    oqLIIJgjVNY = Interlocked.CompareExchange<EventHandler>(ref this.oqLIIJgjVNY, handler3, comparand);
                    if (ReferenceEquals(oqLIIJgjVNY, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                EventHandler oqLIIJgjVNY = this.oqLIIJgjVNY;
                while (true)
                {
                    EventHandler comparand = oqLIIJgjVNY;
                    EventHandler handler3 = comparand - value;
                    oqLIIJgjVNY = Interlocked.CompareExchange<EventHandler>(ref this.oqLIIJgjVNY, handler3, comparand);
                    if (ReferenceEquals(oqLIIJgjVNY, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ListViewControl()
        {
            base.Control = this.Ub6IIyfgSxE;
            this.ListView.HideSelection = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void AttachEvents()
        {
            base.AttachEvents();
            this.ListView.ItemChecked += new ItemCheckedEventHandler(this.o1fII6oYGsL);
            this.ListView.SelectedIndexChanged += new EventHandler(this.VwhIIBJAndK);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DetachEvents()
        {
            base.DetachEvents();
            this.ListView.ItemChecked -= new ItemCheckedEventHandler(this.o1fII6oYGsL);
            this.ListView.SelectedIndexChanged -= new EventHandler(this.VwhIIBJAndK);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void o1fII6oYGsL(object  , ItemCheckedEventArgs  )
        {
            this.OnItemChecked( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnItemChecked(ItemCheckedEventArgs e)
        {
            if (this.gLcIIc0swYg != null)
            {
                this.gLcIIc0swYg(this, e);
            }
            base.InvokeEvent(this.ItemCheckedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnSelectedIndexChanged(EventArgs e)
        {
            if (this.oqLIIJgjVNY != null)
            {
                this.oqLIIJgjVNY(this, e);
            }
            base.InvokeEvent(this.SelectedIndexChangedEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            ListViewControl diffObject = writer.DiffObject as ListViewControl;
            base.Serialize(writer);
            if (this.CheckBoxes != diffObject.CheckBoxes)
            {
                writer.WriteBool("CheckBoxes", this.CheckBoxes);
            }
            if (this.MultiSelect != diffObject.MultiSelect)
            {
                writer.WriteBool("MultiSelect", this.MultiSelect);
            }
            if (this.ShowGroups != diffObject.ShowGroups)
            {
                writer.WriteBool("ShowGroups", this.ShowGroups);
            }
            if (this.View != diffObject.View)
            {
                writer.WriteValue("View", this.View);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeBackColor() => 
            this.BackColor != SystemColors.Window;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeForeColor() => 
            this.ForeColor != SystemColors.WindowText;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VwhIIBJAndK(object  , EventArgs  )
        {
            this.OnSelectedIndexChanged( );
        }

        [Browsable(false)]
        public System.Windows.Forms.ListView ListView =>
            this.Ub6IIyfgSxE;

        [DefaultValue(false), Category("Appearance")]
        public bool CheckBoxes
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ListView.CheckBoxes;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ListView.CheckBoxes = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool MultiSelect
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ListView.MultiSelect;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ListView.MultiSelect = value;
        }

        [Category("Behavior"), DefaultValue(true)]
        public bool ShowGroups
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ListView.ShowGroups;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ListView.ShowGroups = value;
        }

        [DefaultValue(0), Category("Appearance")]
        public System.Windows.Forms.View View
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ListView.View;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ListView.View = value;
        }

        [Category("Events")]
        public string ItemCheckedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.xTCIIuubF23;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.xTCIIuubF23 = value;
        }

        [Category("Events")]
        public string SelectedIndexChangedEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kHQIIrGPp3G;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.kHQIIrGPp3G = value;
        }

        [Browsable(false)]
        public System.Windows.Forms.ListView.CheckedIndexCollection CheckedIndices =>
            this.ListView.CheckedIndices;

        [Browsable(false)]
        public System.Windows.Forms.ListView.CheckedListViewItemCollection CheckedItems =>
            this.ListView.CheckedItems;

        [Browsable(false)]
        public System.Windows.Forms.ListView.ColumnHeaderCollection Columns =>
            this.ListView.Columns;

        [Browsable(false)]
        public ListViewGroupCollection Groups =>
            this.ListView.Groups;

        [Browsable(false)]
        public System.Windows.Forms.ListView.ListViewItemCollection Items =>
            this.ListView.Items;

        [Browsable(false)]
        public ImageList LargeImageList
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ListView.LargeImageList;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ListView.LargeImageList = value;
        }

        [Browsable(false)]
        public System.Windows.Forms.ListView.SelectedIndexCollection SelectedIndices =>
            this.ListView.SelectedIndices;

        [Browsable(false)]
        public System.Windows.Forms.ListView.SelectedListViewItemCollection SelectedItems =>
            this.ListView.SelectedItems;

        [Browsable(false)]
        public ImageList SmallImageList
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ListView.SmallImageList;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.ListView.SmallImageList = value;
        }

        [Browsable(false)]
        public override string Text
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.Text;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.Text = value;
        }
    }
}

