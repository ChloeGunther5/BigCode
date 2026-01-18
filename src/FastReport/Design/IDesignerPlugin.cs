namespace FastReport.Design
{
    using FastReport.Forms;
    using System;

    public interface IDesignerPlugin
    {
        DesignerOptionsPage GetOptionsPage();
        void Localize();
        void Lock();
        void RestoreState();
        void SaveState();
        void SelectionChanged();
        void Unlock();
        void UpdateContent();
        void UpdateUIStyle();

        string PluginName { get; }
    }
}

