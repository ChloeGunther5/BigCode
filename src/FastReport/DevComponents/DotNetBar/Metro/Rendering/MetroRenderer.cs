namespace FastReport.DevComponents.DotNetBar.Metro.Rendering
{
    using System;

    public abstract class MetroRenderer
    {
        protected MetroRenderer()
        {
        }

        public abstract void Render(MetroRendererInfo renderingInfo);
    }
}

