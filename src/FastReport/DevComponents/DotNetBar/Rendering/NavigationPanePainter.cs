namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using FastReport.DevComponents.DotNetBar;
    using System;

    internal abstract class NavigationPanePainter
    {
        protected NavigationPanePainter();
        public abstract void PaintButtonBackground(NavPaneRenderEventArgs e);
    }
}

