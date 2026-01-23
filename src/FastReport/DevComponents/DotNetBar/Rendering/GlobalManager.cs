namespace FastReport.DevComponents.DotNetBar.Rendering
{
    using System;

    public class GlobalManager
    {
        private static BaseRenderer m_Renderer;

        public static BaseRenderer Renderer { get; set; }
    }
}

