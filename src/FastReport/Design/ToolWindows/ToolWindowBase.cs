namespace FastReport.Design.ToolWindows
{
    using FastReport.Design;
    using FastReport.DevComponents.DotNetBar;
    using FastReport.Forms;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    public class ToolWindowBase : DockContainerItem, IDesignerPlugin
    {
        private FastReport.Design.Designer OYD7Y0Nx7y;
        private bool tJq7AhB7Xc;
        private eShortcut Cf97l8YOoO;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ToolWindowBase(FastReport.Design.Designer designer)
        {
            this.OYD7Y0Nx7y = designer;
            this.Cf97l8YOoO = 0;
            base.set_Control(new PanelDockContainer());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void aXg7gWcIMl(FastReport.DevComponents.DotNetBar.Bar  )
        {
             .Controls.Add(base.get_Control());
             .get_Items().Add(this);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private FastReport.DevComponents.DotNetBar.Bar CWhSJqjSPE()
        {
            FastReport.DevComponents.DotNetBar.Bar bar = new FastReport.DevComponents.DotNetBar.Bar();
            bar.set_Name(this.get_Name() + "Bar");
            bar.set_CanHide(true);
            bar.set_CloseSingleTab(true);
            bar.set_GrabHandleStyle(8);
            bar.set_LayoutType(2);
            bar.set_Stretch(true);
            bar.set_AutoSyncBarCaption(true);
            this.aXg7gWcIMl(bar);
            return bar;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void d8BSzbBvjE()
        {
            this.TCX72CLtNl(this.Designer.FYQ27vCvw47().get_RightDockSite(), this.Designer.INa275EbfLj(), 3);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void D9e7ZxxaRm(DockSite  )
        {
             .GetDocumentUIManager().Dock(this.CWhSJqjSPE());
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual DesignerOptionsPage GetOptionsPage() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Hide()
        {
            BarUtilities.SetDockContainerVisible(this, false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Localize()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Lock()
        {
            this.tJq7AhB7Xc = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void m297VpuEJC()
        {
            FastReport.DevComponents.DotNetBar.Bar bar = this.Bar;
            if (bar != null)
            {
                bar.CloseDockTab(this);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void OnContainerChanged(object objOldContainer)
        {
            base.OnContainerChanged(objOldContainer);
            FastReport.DevComponents.DotNetBar.Bar bar = this.Bar;
            if (bar != null)
            {
                bar.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
                bar.set_PaddingLeft(-2);
                bar.set_PaddingRight(-2);
                bar.set_PaddingTop(-2);
                bar.set_PaddingBottom(-2);
            }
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
        public void Show()
        {
            this.set_Visible(false);
            BarUtilities.SetDockContainerVisible(this, true);
            this.T7j7o7MFmQ();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void T7j7o7MFmQ()
        {
            FastReport.DevComponents.DotNetBar.Bar bar = this.Bar;
            if (bar != null)
            {
                bar.set_SelectedDockContainerItem(this);
                if (bar.get_AutoHide())
                {
                    bar.set_AutoHide(false);
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void TCX72CLtNl(DockSite  , ToolWindowBase  , eDockSide  )
        {
             .GetDocumentUIManager().Dock( .Bar, this.CWhSJqjSPE(),  );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Unlock()
        {
            this.tJq7AhB7Xc = false;
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateContent()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateUIStyle()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal void vW27Ic5SMj(ToolWindowBase  )
        {
            this.aXg7gWcIMl( .Bar);
        }

        public FastReport.Design.Designer Designer =>
            this.OYD7Y0Nx7y;

        public bool Locked =>
            this.tJq7AhB7Xc;

        public eShortcut Shortcut
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Cf97l8YOoO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Cf97l8YOoO = value;
        }

        public string PluginName =>
            this.get_Name();

        public bool CanHide
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Bar.get_CanHide();
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.Bar.set_CanHide(value);
        }

        internal FastReport.DevComponents.DotNetBar.Bar Bar
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get
            {
                BaseItem item = this;
                while (item.get_Parent() != null)
                {
                    item = item.get_Parent();
                }
                return (item.get_ContainerControl() as FastReport.DevComponents.DotNetBar.Bar);
            }
        }

        public Control ParentControl =>
            base.get_Control();
    }
}

