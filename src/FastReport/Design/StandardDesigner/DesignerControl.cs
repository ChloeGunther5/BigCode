namespace FastReport.Design.StandardDesigner
{
    using FastReport;
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Utils;
    using fgm7n8HK7Y4UkrAYqWG;
    using Mtb8HKyPtMIBmGKCtRt;
    using S9DmQayHvUcyyvHEfGt;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using TddpL0RTF7ylniCJNdK;
    using XbFkMWGzFnTBF3G2iwB;

    [ToolboxItem(true), ToolboxBitmap(typeof(Report), "Resources.DesignerControl.bmp")]
    public class DesignerControl : Designer
    {
        private DesignerMenu K7L2DlPEJdD;
        private DesignerStatusBar SyG2DkGvM2h;
        private KpT8HyGh61kw2yijEp4 jhU2D81Iilv;
        private jTyVH7RynNwLg7XL7HC df02D5FdGMq;
        private huwGdvy6PuDhEKfXDFK GsB2Dnd7o0l;
        private APQNtwHEiJFTtdVJl84 gTL2DXTvYbZ;
        private pnud9cydaZhDdsYsrgB X6V2DMuP7vZ;
        private ContextMenuBar FHY2DiJSuqQ;
        private ButtonItem MAh2DSu1FIg;
        private bool mqM2D7oE7Oj;
        private bool DZc2D4DwrRW;
        private bool eWe2D1gOHa8;
        private LabelItem cQC2DOUFqQ9;
        private LabelItem fFo2DvFGFrS;
        private LabelItem YkH2DNJ352V;
        private IContainer No52DLT3P37;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DesignerControl()
        {
            this.i2i2DAwFHxG();
            this.ShowMainMenu = true;
            this.ShowStatusBar = true;
            this.eWe2D1gOHa8 = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DesignerControl(LabelItem location, LabelItem size, LabelItem text)
        {
            this.i2i2DAwFHxG();
            this.ShowMainMenu = true;
            this.ShowStatusBar = false;
            this.eWe2D1gOHa8 = true;
            this.cQC2DOUFqQ9 = location;
            this.fFo2DvFGFrS = size;
            this.YkH2DNJ352V = text;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void aVd2Do3gdBK()
        {
            this.FHY2DiJSuqQ = new ContextMenuBar();
            this.MAh2DSu1FIg = new ButtonItem();
            this.FHY2DiJSuqQ.get_Items().Add(this.MAh2DSu1FIg);
            foreach (IDesignerPlugin plugin in base.Plugins)
            {
                if (plugin is ToolbarBase)
                {
                    ButtonItem item = new ButtonItem();
                    item.set_Text((plugin as ToolbarBase).Text);
                    item.set_Tag(plugin);
                    item.add_Click(new EventHandler(this.m3b2DYGZsPU));
                    this.MAh2DSu1FIg.get_SubItems().Add(item);
                }
            }
            this.MAh2DSu1FIg.add_PopupOpen(new DotNetBarManager.PopupOpenEventHandler(this, this.Gj32DpaDkuy));
            this.FHY2DiJSuqQ.SetContextMenuEx(base.FYQ27vCvw47().get_ToolbarTopDockSite(), this.MAh2DSu1FIg);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.No52DLT3P37 != null))
            {
                this.No52DLT3P37.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void Gj32DpaDkuy(object  , PopupOpenEventArgs  )
        {
            this.FHY2DiJSuqQ.set_Style(base.FYQ27vCvw47().get_Style());
            foreach (BaseItem item in this.MAh2DSu1FIg.get_SubItems())
            {
                (item as ButtonItem).set_Checked((item.get_Tag() as ToolbarBase).get_Visible());
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void i2i2DAwFHxG()
        {
            this.BeginInit();
            base.SuspendLayout();
            base.Name = "DesignerControl";
            this.EndInit();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void InitPlugins()
        {
            base.InitPlugins();
            this.K7L2DlPEJdD = new DesignerMenu(this);
            this.SyG2DkGvM2h = new DesignerStatusBar(this);
            this.jhU2D81Iilv = new KpT8HyGh61kw2yijEp4(this);
            this.df02D5FdGMq = new jTyVH7RynNwLg7XL7HC(this);
            this.GsB2Dnd7o0l = new huwGdvy6PuDhEKfXDFK(this);
            this.gTL2DXTvYbZ = new APQNtwHEiJFTtdVJl84(this);
            this.X6V2DMuP7vZ = new pnud9cydaZhDdsYsrgB(this);
            base.FYQ27vCvw47().get_ToolbarTopDockSite().Controls.Add(this.jhU2D81Iilv);
            this.df02D5FdGMq.set_DockLine(1);
            base.FYQ27vCvw47().get_ToolbarTopDockSite().Controls.Add(this.df02D5FdGMq);
            this.GsB2Dnd7o0l.set_DockLine(1);
            base.FYQ27vCvw47().get_ToolbarTopDockSite().Controls.Add(this.GsB2Dnd7o0l);
            this.gTL2DXTvYbZ.set_DockLine(2);
            this.gTL2DXTvYbZ.Hide();
            base.FYQ27vCvw47().get_ToolbarTopDockSite().Controls.Add(this.gTL2DXTvYbZ);
            this.X6V2DMuP7vZ.set_DockLine(2);
            this.X6V2DMuP7vZ.Hide();
            base.FYQ27vCvw47().get_ToolbarTopDockSite().Controls.Add(this.X6V2DMuP7vZ);
            IDesignerPlugin[] pluginArray = new IDesignerPlugin[] { this.K7L2DlPEJdD, this.SyG2DkGvM2h, this.jhU2D81Iilv, this.df02D5FdGMq, this.GsB2Dnd7o0l, this.gTL2DXTvYbZ, this.X6V2DMuP7vZ };
            base.Plugins.qej4ua0Cwt(pluginArray);
            this.aVd2Do3gdBK();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void m3b2DYGZsPU(object  , EventArgs  )
        {
            ToolbarBase base2 = (  as ButtonItem).get_Tag() as ToolbarBase;
            base2.set_Visible(!base2.get_Visible());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void ShowStatus(string location, string size, string text)
        {
            if (!this.eWe2D1gOHa8)
            {
                this.SyG2DkGvM2h.UpdateLocationAndSize(location, size);
                this.SyG2DkGvM2h.UpdateText(text);
            }
            else
            {
                this.cQC2DOUFqQ9.set_Visible(!string.IsNullOrEmpty(location));
                this.cQC2DOUFqQ9.set_Text(location);
                this.fFo2DvFGFrS.set_Visible(!string.IsNullOrEmpty(size));
                this.fFo2DvFGFrS.set_Text(size);
                SelectedObjectCollection selectedObjects = base.SelectedObjects;
                string str = (selectedObjects.Count == 0) ? "" : ((selectedObjects.Count > 1) ? string.Format(Res.Get("Designer,ToolWindow,Properties,NObjectsSelected"), selectedObjects.Count) : selectedObjects[0].Name);
                if (!string.IsNullOrEmpty(text))
                {
                    str = str + ":  " + text.Replace('\r', ' ').Replace('\n', ' ');
                }
                this.YkH2DNJ352V.set_Text(str);
            }
        }

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public DesignerMenu MainMenu =>
            this.K7L2DlPEJdD;

        [DefaultValue(true), SRCategory("Toolbars")]
        public bool ShowMainMenu
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.mqM2D7oE7Oj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.mqM2D7oE7Oj = value;
                this.K7L2DlPEJdD.set_Visible(value);
            }
        }

        [DefaultValue(true), SRCategory("Toolbars")]
        public bool ShowStatusBar
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.DZc2D4DwrRW;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set
            {
                this.DZc2D4DwrRW = value;
                this.SyG2DkGvM2h.set_Visible(value);
            }
        }
    }
}

