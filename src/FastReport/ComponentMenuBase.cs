namespace FastReport
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    [ToolboxItem(false)]
    public class ComponentMenuBase : ContextMenuBar
    {
        private FastReport.Design.Designer CT24w1KAUf;
        private ButtonItem V0r4hhBMEB;
        public ButtonItem miName;
        public ButtonItem miEdit;
        public ButtonItem miCut;
        public ButtonItem miCopy;
        public ButtonItem miPaste;
        public ButtonItem miDelete;
        public ButtonItem miBringToFront;
        public ButtonItem miSendToBack;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ComponentMenuBase(FastReport.Design.Designer designer)
        {
            this.CT24w1KAUf = designer;
            base.set_Style(UIStyleUtils.GetDotNetBarStyle(this.Designer.UIStyle));
            this.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.V0r4hhBMEB = new ButtonItem();
            base.get_Items().Add(this.V0r4hhBMEB);
            this.miName = this.CreateMenuItem("");
            this.miEdit = this.CreateMenuItem(Res.Get("ComponentMenu,Component,Edit"), new EventHandler(this.Designer.cmdEdit.Invoke));
            this.miEdit.set_BeginGroup(true);
            this.miCut = this.CreateMenuItem(Res.GetImage(5), Res.Get("Designer,Menu,Edit,Cut"), new EventHandler(this.Designer.cmdCut.Invoke));
            this.miCut.set_BeginGroup(true);
            this.miCopy = this.CreateMenuItem(Res.GetImage(6), Res.Get("Designer,Menu,Edit,Copy"), new EventHandler(this.Designer.cmdCopy.Invoke));
            this.miPaste = this.CreateMenuItem(Res.GetImage(7), Res.Get("Designer,Menu,Edit,Paste"), new EventHandler(this.Designer.cmdPaste.Invoke));
            this.miDelete = this.CreateMenuItem(Res.GetImage(0x33), Res.Get("Designer,Menu,Edit,Delete"), new EventHandler(this.Designer.cmdDelete.Invoke));
            this.miBringToFront = this.CreateMenuItem(Res.GetImage(14), Res.Get("Designer,Toolbar,Layout,BringToFront"), new EventHandler(this.Designer.cmdBringToFront.Invoke));
            this.miBringToFront.set_BeginGroup(true);
            this.miSendToBack = this.CreateMenuItem(Res.GetImage(15), Res.Get("Designer,Toolbar,Layout,SendToBack"), new EventHandler(this.Designer.cmdSendToBack.Invoke));
            this.miEdit.set_Visible(this.Designer.cmdEdit.Enabled);
            this.miCut.set_Enabled(this.Designer.cmdCut.Enabled);
            this.miCopy.set_Enabled(this.Designer.cmdCopy.Enabled);
            this.miPaste.set_Enabled(this.Designer.cmdPaste.Enabled);
            this.miDelete.set_Enabled(this.Designer.cmdDelete.Enabled);
            this.miBringToFront.set_Enabled(this.Designer.cmdBringToFront.Enabled);
            this.miSendToBack.set_Enabled(this.Designer.cmdSendToBack.Enabled);
            SelectedObjectCollection selectedObjects = this.Designer.SelectedObjects;
            this.miName.set_Text(((selectedObjects.Count == 1) ? selectedObjects[0].Name : string.Format(Res.Get("Designer,ToolWindow,Properties,NObjectsSelected"), selectedObjects.Count)) + ":");
            this.miName.set_FontBold(true);
            this.miName.set_HotFontBold(true);
            BaseItem[] itemArray = new BaseItem[] { this.miName, this.miEdit, this.miCut, this.miCopy, this.miPaste, this.miDelete, this.miBringToFront, this.miSendToBack };
            this.Items.AddRange(itemArray);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected void Change()
        {
            this.Designer.SetModified(null, "Change");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected ButtonItem CreateMenuItem(string text) => 
            this.CreateMenuItem(null, text, null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected ButtonItem CreateMenuItem(string text, EventHandler click) => 
            this.CreateMenuItem(null, text, click);

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected ButtonItem CreateMenuItem(Image image, string text, EventHandler click)
        {
            ButtonItem item = new ButtonItem();
            item.set_Image(image);
            item.set_Text(text);
            if (click != null)
            {
                item.add_Click(click);
            }
            return item;
        }

        public FastReport.Design.Designer Designer =>
            this.CT24w1KAUf;

        public SubItemsCollection Items =>
            this.V0r4hhBMEB.get_SubItems();
    }
}

