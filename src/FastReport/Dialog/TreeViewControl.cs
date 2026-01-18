namespace FastReport.Dialog
{
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Threading;
    using System.Windows.Forms;

    public class TreeViewControl : DialogControl
    {
        private System.Windows.Forms.TreeView ebu2mY7YISN = new System.Windows.Forms.TreeView();
        private string vRf2mA9kKLP;
        private TreeViewEventHandler WmA2mlKte96;

        public event TreeViewEventHandler AfterSelect
        {
            [MethodImpl(MethodImplOptions.NoInlining)] add
            {
                TreeViewEventHandler objA = this.WmA2mlKte96;
                while (true)
                {
                    TreeViewEventHandler comparand = objA;
                    TreeViewEventHandler handler3 = comparand + value;
                    objA = Interlocked.CompareExchange<TreeViewEventHandler>(ref this.WmA2mlKte96, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
            [MethodImpl(MethodImplOptions.NoInlining)] remove
            {
                TreeViewEventHandler objA = this.WmA2mlKte96;
                while (true)
                {
                    TreeViewEventHandler comparand = objA;
                    TreeViewEventHandler handler3 = comparand - value;
                    objA = Interlocked.CompareExchange<TreeViewEventHandler>(ref this.WmA2mlKte96, handler3, comparand);
                    if (ReferenceEquals(objA, comparand))
                    {
                        return;
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public TreeViewControl()
        {
            base.Control = this.ebu2mY7YISN;
            this.TreeView.HideSelection = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void arZ2mpoDrb6(object  , TreeViewEventArgs  )
        {
            this.OnAfterSelect( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void AttachEvents()
        {
            base.AttachEvents();
            this.TreeView.AfterSelect += new TreeViewEventHandler(this.arZ2mpoDrb6);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void DetachEvents()
        {
            base.DetachEvents();
            this.TreeView.AfterSelect -= new TreeViewEventHandler(this.arZ2mpoDrb6);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void OnAfterSelect(TreeViewEventArgs e)
        {
            if (this.WmA2mlKte96 != null)
            {
                this.WmA2mlKte96(this, e);
            }
            base.InvokeEvent(this.AfterSelectEvent, e);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Serialize(FRWriter writer)
        {
            TreeViewControl diffObject = writer.DiffObject as TreeViewControl;
            base.Serialize(writer);
            if (this.CheckBoxes != diffObject.CheckBoxes)
            {
                writer.WriteBool("CheckBoxes", this.CheckBoxes);
            }
            if (this.ShowLines != diffObject.ShowLines)
            {
                writer.WriteBool("ShowLines", this.ShowLines);
            }
            if (this.ShowRootLines != diffObject.ShowRootLines)
            {
                writer.WriteBool("ShowRootLines", this.ShowRootLines);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeBackColor() => 
            this.BackColor != SystemColors.Window;

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool ShouldSerializeForeColor() => 
            this.ForeColor != SystemColors.WindowText;

        [Browsable(false)]
        public System.Windows.Forms.TreeView TreeView =>
            this.ebu2mY7YISN;

        [Category("Appearance"), DefaultValue(false)]
        public bool CheckBoxes
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TreeView.CheckBoxes;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TreeView.CheckBoxes = value;
        }

        [DefaultValue(true), Category("Behavior")]
        public bool ShowLines
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TreeView.ShowLines;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TreeView.ShowLines = value;
        }

        [DefaultValue(true), Category("Behavior")]
        public bool ShowRootLines
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TreeView.ShowRootLines;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TreeView.ShowRootLines = value;
        }

        [Browsable(false)]
        public System.Windows.Forms.ImageList ImageList
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TreeView.ImageList;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TreeView.ImageList = value;
        }

        [Browsable(false)]
        public TreeNodeCollection Nodes =>
            this.TreeView.Nodes;

        [Browsable(false)]
        public TreeNode SelectedNode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.TreeView.SelectedNode;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.TreeView.SelectedNode = value;
        }

        [Category("Events")]
        public string AfterSelectEvent
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.vRf2mA9kKLP;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.vRf2mA9kKLP = value;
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

