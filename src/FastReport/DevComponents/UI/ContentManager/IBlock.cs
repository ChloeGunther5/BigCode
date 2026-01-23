namespace FastReport.DevComponents.UI.ContentManager
{
    using FastReport.DevComponents.DotNetBar;
    using System;
    using System.Drawing;

    public interface IBlock
    {
        Rectangle Bounds { get; set; }

        bool Visible { get; set; }

        Padding Margin { get; set; }
    }
}

