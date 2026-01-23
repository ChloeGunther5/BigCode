namespace FastReport.DevComponents.DotNetBar
{
    using FastReport.DevComponents.DotNetBar.Rendering;
    using System;

    public interface IRenderingSupport
    {
        BaseRenderer GetRenderer();

        eRenderMode RenderMode { get; set; }

        BaseRenderer Renderer { get; set; }
    }
}

