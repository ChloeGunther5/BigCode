namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class CheckedListBoxControl : ListBoxBaseControl
    {
        private System.Windows.Forms.CheckedListBox xvWI8XueINZ = new System.Windows.Forms.CheckedListBox();
        private string Uj0I8Mx1Pkm;
        private Timer Mf0I8iwsOGR;
        private ItemCheckEventHandler EJjI8S05b1g;

        public event ItemCheckEventHandler ItemCheck
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                ItemCheckEventHandler objA = this.EJjI8S05b1g;
                while (true)
                {
                    ItemCheckEventHandler comparand = objA;
                    ItemCheckEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<ItemCheckEventHandler>(ref this.EJjI8S05b1g, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                ItemCheckEventHandler objA = this.EJjI8S05b1g;
                while (true)
                {
                    ItemCheckEventHandler comparand = objA;
                    ItemCheckEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<ItemCheckEventHandler>(ref this.EJjI8S05b1g, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public CheckedListBoxControl()
        {
            base.Control = this.xvWI8XueINZ;
            this.CheckedListBox.IntegralHeight = false;
            this.Mf0I8iwsOGR = new Timer();
            this.Mf0I8iwsOGR.Interval = 50;
            this.Mf0I8iwsOGR.Tick += new EventHandler(this.VgjI8nGH3uU);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void AttachEvents()
        {
            base.AttachEvents();
            this.CheckedListBox.ItemCheck += new ItemCheckEventHandler(this.VcKI85mxVlB);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DetachEvents()
        {
            base.DetachEvents();
            this.CheckedListBox.ItemCheck -= new ItemCheckEventHandler(this.VcKI85mxVlB);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            this.Mf0I8iwsOGR.Dispose();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override object GetValue()
        {
            List<string> list = new List<string>();
            foreach (object obj2 in this.CheckedItems)
            {
                list.Add((string) obj2);
            }
            return list.ToArray();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnItemCheck(ItemCheckEventArgs e)
        {
            if (this.EJjI8S05b1g != null)
            {
                this.EJjI8S05b1g(this, e);
            }
            base.InvokeEvent(this.ItemCheckEvent, e);
            this.Mf0I8iwsOGR.Start();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            CheckedListBoxControl diffObject = writer.DiffObject as CheckedListBoxControl;
            base.Serialize(writer);
            if (this.CheckOnClick != diffObject.CheckOnClick)
            {
                writer.WriteBool("CheckOnClick", this.CheckOnClick);
            }
            if (this.ItemCheckEvent != diffObject.ItemCheckEvent)
            {
                writer.WriteStr("ItemCheckEvent", this.ItemCheckEvent);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VcKI85mxVlB(object  , ItemCheckEventArgs  )
        {
            this.OnItemCheck( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void VgjI8nGH3uU(object  , EventArgs  )
        {
            this.Mf0I8iwsOGR.Stop();
            base.OnFilterChanged();
        }

        [Browsable(false)]
        public System.Windows.Forms.CheckedListBox CheckedListBox =>
            this.xvWI8XueINZ;

        [DefaultValue(false)]
        public bool CheckOnClick
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.CheckedListBox.CheckOnClick;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.CheckedListBox.CheckOnClick = value;
        }

        [Browsable(false)]
        public System.Windows.Forms.CheckedListBox.CheckedIndexCollection CheckedIndices =>
            this.CheckedListBox.CheckedIndices;

        [Browsable(false)]
        public System.Windows.Forms.CheckedListBox.CheckedItemCollection CheckedItems =>
            this.CheckedListBox.CheckedItems;

        [Category("Events")]
        public string ItemCheckEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Uj0I8Mx1Pkm;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Uj0I8Mx1Pkm = value;
        }

        [Browsable(false)]
        public override System.Windows.Forms.DrawMode DrawMode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.DrawMode;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.DrawMode = value;
        }

        [Browsable(false)]
        public override int ItemHeight
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                base.ItemHeight;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                base.ItemHeight = value;
        }
    }
}

