namespace FastReport.DevComponents.DotNetBar
{
    using System;

    public class PanelChangingEventArgs : EventArgs
    {
        public bool Cancel;
        public readonly NavigationPanePanel NewPanel;
        public readonly NavigationPanePanel OldPanel;

        public PanelChangingEventArgs(NavigationPanePanel oldpanel, NavigationPanePanel newpanel);
    }
}

