namespace FastReport.DevComponents.DotNetBar.Controls
{
    using System;

    public interface IScrollBarOverrideSupport
    {
        event EventHandler NonClientSizeChanged;

        event ScrollValueChangedHandler ScrollBarValueChanged;
    }
}

