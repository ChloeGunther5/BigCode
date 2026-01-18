namespace FastReport
{
    using FastReport.Design;
    using FastReport.Utils;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class SmartTagBase
    {
        private ContextMenuStrip cdViF2JsLY;
        private ComponentBase r9eiDIZLyC;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SmartTagBase(ComponentBase obj)
        {
            this.r9eiDIZLyC = obj;
            this.cdViF2JsLY = new ContextMenuStrip();
            this.cdViF2JsLY.Renderer = Config.DesignerSettings.ToolStripRenderer;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void CreateItems()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void ItemClicked()
        {
            this.Designer.SetModified(this, "Change", this.Obj.Name);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Show(Point pt)
        {
            this.CreateItems();
            this.cdViF2JsLY.Show(pt);
        }

        public ContextMenuStrip Menu =>
            this.cdViF2JsLY;

        public ComponentBase Obj =>
            this.r9eiDIZLyC;

        public FastReport.Design.Designer Designer =>
            this.r9eiDIZLyC.Report.Designer;
    }
}

