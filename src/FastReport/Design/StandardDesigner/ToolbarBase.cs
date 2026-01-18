namespace FastReport.Design.StandardDesigner
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Forms;
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;

    [ToolboxItem(false)]
    public class ToolbarBase : Bar, IDesignerPlugin
    {
        private DesignerControl rXd2gb3HwQR;
        private CustomizeItem goT2gwT3caU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ToolbarBase(FastReport.Design.Designer designer)
        {
            this.rXd2gb3HwQR = designer as DesignerControl;
            this.Font = FNF0rwJJ4ldsuMELpeu.wwSISDcYX9q();
            base.set_GrabHandleStyle(10);
            this.goT2gwT3caU = new CustomizeItem();
            this.goT2gwT3caU.set_CustomizeItemVisible(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ButtonItem CreateButton(string name, Image image, EventHandler click) => 
            this.CreateButton(name, image, "", click);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ButtonItem CreateButton(string name, Image image, string tooltip, EventHandler click)
        {
            ButtonItem item = new ButtonItem();
            item.set_Name(name);
            item.set_Image(image);
            item.set_Tooltip(tooltip);
            if (click != null)
            {
                item.add_Click(click);
            }
            return item;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual DesignerOptionsPage GetOptionsPage() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal CustomizeItem jE92gWJ4BjK() => 
            this.goT2gwT3caU;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Localize()
        {
            this.goT2gwT3caU.set_Text(Res.Get("Designer,Toolbar,AddOrRemove"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Lock()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void QPX2g3iipkG(BaseItem  , string  )
        {
             .set_Tooltip( );
             .set_Text( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void RestoreState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SaveState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SelectionChanged()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Unlock()
        {
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateContent()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateUIStyle()
        {
            base.set_Style(UIStyleUtils.GetDotNetBarStyle(this.Designer.UIStyle));
        }

        public DesignerControl Designer =>
            this.rXd2gb3HwQR;

        public string PluginName =>
            base.get_Name();
    }
}

