namespace FastReport.Design.ToolWindows
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using mVVNk5xpFyB5oHAVQCo;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ReportTreeWindow : ToolWindowBase
    {
        private TreeView oID2glHl73V;
        private List<Base> sew2gkwB8Sf;
        private List<TreeNode> vhv2g8Q2kRf;
        private bool eaS2g5DJJ5S;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ReportTreeWindow(Designer designer) : base(designer)
        {
            this.set_Name("ReportTreeWindow");
            base.set_Image(Res.GetImage(0xbd));
            this.sew2gkwB8Sf = new List<Base>();
            this.vhv2g8Q2kRf = new List<TreeNode>();
            this.oID2glHl73V = new TreeView();
            this.oID2glHl73V.Dock = DockStyle.Fill;
            this.oID2glHl73V.BorderStyle = BorderStyle.None;
            this.oID2glHl73V.ShowRootLines = false;
            this.oID2glHl73V.HideSelection = false;
            this.oID2glHl73V.LabelEdit = true;
            this.oID2glHl73V.ImageList = Res.GetImages();
            this.oID2glHl73V.AllowDrop = true;
            this.oID2glHl73V.AfterSelect += new TreeViewEventHandler(this.HTQ2g231qqN);
            this.oID2glHl73V.ItemDrag += new ItemDragEventHandler(this.kYS2gIcCaG6);
            this.oID2glHl73V.DragOver += new DragEventHandler(this.Pe92gV9Lhka);
            this.oID2glHl73V.DragDrop += new DragEventHandler(this.avO2ggvxHte);
            this.oID2glHl73V.KeyDown += new KeyEventHandler(this.LSR2goHKfic);
            this.oID2glHl73V.BeforeLabelEdit += new NodeLabelEditEventHandler(this.xwq2gp4ebox);
            this.oID2glHl73V.AfterLabelEdit += new NodeLabelEditEventHandler(this.DN62gYvIPOB);
            this.oID2glHl73V.MouseUp += new MouseEventHandler(this.vd32gABZU82);
            base.ParentControl.Controls.Add(this.oID2glHl73V);
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void avO2ggvxHte(object  , DragEventArgs  )
        {
            TreeNode nodeAt = this.oID2glHl73V.GetNodeAt(this.oID2glHl73V.PointToClient(new Point( .X,  .Y)));
            Base tag = ((TreeNode)  .Data.GetData(typeof(TreeNode))).Tag as Base;
            Base base3 = nodeAt.Tag as Base;
            if ((base3 is IParent) && (base3 as IParent).CanContain(tag))
            {
                tag.Parent = base3;
            }
            else
            {
                tag.Parent = base3.Parent;
                tag.ZOrder = base3.ZOrder;
            }
            this.oID2glHl73V.SelectedNode = nodeAt;
            base.Designer.SetModified(null, "ChangeParent");
            this.G0y2IJtjlRY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void DN62gYvIPOB(object  , NodeLabelEditEventArgs  )
        {
            if ( .Label != null)
            {
                Base tag =  .Node.Tag as Base;
                string name = tag.Name;
                try
                {
                    tag.Name =  .Label;
                    base.Designer.SetModified(this, "Change");
                }
                catch (Exception exception1)
                {
                    Dyta3Wx934djXSeCRgt.trRSE409WX(exception1.Message);
                     .CancelEdit = true;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void G0y2IJtjlRY()
        {
            if (!this.eaS2g5DJJ5S && ((base.Designer.SelectedObjects != null) && (base.Designer.SelectedObjects.Count != 0)))
            {
                Base item = base.Designer.SelectedObjects[0];
                int index = this.sew2gkwB8Sf.IndexOf(item);
                if (index != -1)
                {
                    this.eaS2g5DJJ5S = true;
                    this.oID2glHl73V.SelectedNode = this.vhv2g8Q2kRf[index];
                    this.eaS2g5DJJ5S = false;
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HTQ2g231qqN(object  , TreeViewEventArgs  )
        {
            if (!this.eaS2g5DJJ5S)
            {
                Base tag =  .Node.Tag as Base;
                this.eaS2g5DJJ5S = true;
                if (!(tag is Report))
                {
                    base.Designer.hAp27oTompN().UDg2oIGp3vV(tag.Page);
                }
                this.eaS2g5DJJ5S = false;
                if (base.Designer.SelectedObjects != null)
                {
                    base.Designer.SelectedObjects.Clear();
                    base.Designer.SelectedObjects.Add(tag);
                    base.Designer.SelectionChanged(null);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void kYS2gIcCaG6(object  , ItemDragEventArgs  )
        {
            if (( .Item is TreeNode) && (( .Item as TreeNode).Parent != null))
            {
                this.oID2glHl73V.SelectedNode =  .Item as TreeNode;
                Base tag = this.oID2glHl73V.SelectedNode.Tag as Base;
                if ((tag is ComponentBase) && (tag.IsAncestor || !tag.HasFlag(Flags.CanChangeParent)))
                {
                    this.oID2glHl73V.DoDragDrop( .Item, DragDropEffects.None);
                }
                else
                {
                    this.oID2glHl73V.DoDragDrop( .Item, DragDropEffects.Move);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            this.set_Text(Res.Get("Designer,ToolWindow,ReportTree"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void LSR2goHKfic(object  , KeyEventArgs  )
        {
            if ( .KeyCode == Keys.Delete)
            {
                base.Designer.cmdDelete.Invoke();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Pe92gV9Lhka(object  , DragEventArgs  )
        {
            TreeNode data = (TreeNode)  .Data.GetData(typeof(TreeNode));
            TreeNode nodeAt = this.oID2glHl73V.GetNodeAt(this.oID2glHl73V.PointToClient(new Point( .X,  .Y)));
            Base tag = data.Tag as Base;
            Base objA = nodeAt.Tag as Base;
            if ((!object.ReferenceEquals(objA, tag) && !objA.HasParent(tag)) && (((objA is IParent) && (objA as IParent).CanContain(tag)) || ((objA.Parent != null) && (objA.Parent as IParent).CanContain(tag))))
            {
                 .Effect =  .AllowedEffect;
            }
            else
            {
                 .Effect = DragDropEffects.None;
                nodeAt = data;
            }
            this.eaS2g5DJJ5S = true;
            this.oID2glHl73V.SelectedNode = nodeAt;
            this.eaS2g5DJJ5S = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private bool RLF2gZhpcyE(Base  , TreeNode  )
        {
            if ( .Tag !=  )
            {
                return false;
            }
            if (!(  is Report) && ( .Text !=  .Name))
            {
                return false;
            }
            if ( .HasFlag(Flags.CanShowChildrenInReportTree))
            {
                ObjectCollection childObjects =  .ChildObjects;
                if (childObjects.Count !=  .Nodes.Count)
                {
                    return false;
                }
                for (int i = 0; i < childObjects.Count; i++)
                {
                    if (!this.RLF2gZhpcyE(childObjects[i],  .Nodes[i]))
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void SelectionChanged()
        {
            this.G0y2IJtjlRY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ttG2IcWyh8U()
        {
            if ((base.Designer.ActiveReport == null) || ((this.oID2glHl73V.Nodes.Count <= 0) || !this.RLF2gZhpcyE(base.Designer.ActiveReport, this.oID2glHl73V.Nodes[0])))
            {
                this.eaS2g5DJJ5S = true;
                this.oID2glHl73V.BeginUpdate();
                this.oID2glHl73V.Nodes.Clear();
                this.sew2gkwB8Sf.Clear();
                this.vhv2g8Q2kRf.Clear();
                if (base.Designer.ActiveReport != null)
                {
                    this.wlv2Iz0clql(base.Designer.ActiveReport, this.oID2glHl73V.Nodes);
                }
                this.oID2glHl73V.ExpandAll();
                this.oID2glHl73V.EndUpdate();
                this.eaS2g5DJJ5S = false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void UpdateContent()
        {
            this.ttG2IcWyh8U();
            this.G0y2IJtjlRY();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vd32gABZU82(object  , MouseEventArgs  )
        {
            if ( .Button == MouseButtons.Right)
            {
                this.oID2glHl73V.SelectedNode = null;
                this.oID2glHl73V.SelectedNode = this.oID2glHl73V.GetNodeAt( .Location);
                if (this.oID2glHl73V.SelectedNode != null)
                {
                    ContextMenuBar contextMenu = (this.oID2glHl73V.SelectedNode.Tag as Base).GetContextMenu();
                    if (contextMenu != null)
                    {
                        (contextMenu.get_Items().get_Item(0) as PopupItem).PopupMenu(this.oID2glHl73V.PointToScreen( .Location));
                    }
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wlv2Iz0clql(Base  , TreeNodeCollection  )
        {
            string text = (  is Report) ? ("Report - " + base.Designer.hAp27oTompN().ReportName) :  .Name;
            TreeNode item =  .Add(text);
            item.Tag =  ;
            this.sew2gkwB8Sf.Add( );
            this.vhv2g8Q2kRf.Add(item);
            ObjectInfo info = RegisteredObjects.H3oIAMctmIp( );
            if (info != null)
            {
                int imageIndex = info.ImageIndex;
                item.ImageIndex = imageIndex;
                item.SelectedImageIndex = imageIndex;
            }
            if ( .HasFlag(Flags.CanShowChildrenInReportTree))
            {
                foreach (Base base2 in  .ChildObjects)
                {
                    this.wlv2Iz0clql(base2, item.Nodes);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void xwq2gp4ebox(object  , NodeLabelEditEventArgs  )
        {
            if (( .Node.Tag as Base) is Report)
            {
                 .CancelEdit = true;
            }
        }
    }
}

