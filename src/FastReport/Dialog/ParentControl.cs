namespace FastReport.Dialog
{
    using FastReport;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ParentControl : DialogControl, IParent
    {
        private DialogComponentCollection POmOnTNDRM;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ParentControl()
        {
            this.POmOnTNDRM = new DialogComponentCollection(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void AddChild(Base child)
        {
            if (child is DialogComponentBase)
            {
                this.POmOnTNDRM.Add(child as DialogComponentBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual bool CanContain(Base child) => 
            child is DialogComponentBase;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void DrawSelection(FRPaintEventArgs e)
        {
            base.DrawSelection(e);
            e.Graphics.DrawImage(Res.GetImage(0x4b), (int) (this.AbsLeft + 8f), (int) (this.AbsTop - 8f));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void GetChildObjects(ObjectCollection list)
        {
            foreach (DialogComponentBase base2 in this.POmOnTNDRM)
            {
                list.Add(base2);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual int GetChildOrder(Base child) => 
            this.POmOnTNDRM.IndexOf(child as DialogComponentBase);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseDown(FRMouseEventArgs e)
        {
            this.HandleMouseHover(e);
            if (e.Handled)
            {
                e.Mode = WorkspaceMode2.Move;
            }
            else
            {
                base.HandleMouseDown(e);
                if (e.Handled && (e.ModifierKeys != Keys.Shift))
                {
                    e.Mode = WorkspaceMode2.SelectionRect;
                    e.ActiveObject = this;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseHover(FRMouseEventArgs e)
        {
            if (this.IsSelected && new RectangleF(this.AbsLeft + 8f, this.AbsTop - 8f, 16f, 16f).Contains(new PointF(e.X, e.Y)))
            {
                e.Handled = true;
                e.Cursor = Cursors.SizeAll;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void HandleMouseUp(FRMouseEventArgs e)
        {
            base.HandleMouseUp(e);
            if (ReferenceEquals(e.ActiveObject, this) && (e.Mode == WorkspaceMode2.SelectionRect))
            {
                ObjectCollection objects = new ObjectCollection();
                foreach (DialogComponentBase base2 in this.Controls)
                {
                    e.Handled = false;
                    base2.HandleMouseUp(e);
                    if (e.Handled)
                    {
                        objects.Add(base2);
                    }
                }
                if (objects.Count > 0)
                {
                    objects.CopyTo(base.Report.Designer.SelectedObjects);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void RemoveChild(Base child)
        {
            if (child is DialogComponentBase)
            {
                this.POmOnTNDRM.Remove(child as DialogComponentBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SetChildOrder(Base child, int order)
        {
            int zOrder = child.ZOrder;
            if ((zOrder != -1) && ((order != -1) && (zOrder != order)))
            {
                if (order > this.POmOnTNDRM.Count)
                {
                    order = this.POmOnTNDRM.Count;
                }
                if (zOrder <= order)
                {
                    order--;
                }
                this.POmOnTNDRM.Remove(child as DialogComponentBase);
                this.POmOnTNDRM.Insert(order, child as DialogComponentBase);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateLayout(float dx, float dy)
        {
        }

        [Browsable(false)]
        public DialogComponentCollection Controls =>
            this.POmOnTNDRM;
    }
}

