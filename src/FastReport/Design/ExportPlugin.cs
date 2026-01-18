namespace FastReport.Design
{
    using FastReport;
    using FastReport.Forms;
    using System;
    using System.Runtime.CompilerServices;

    public class ExportPlugin : IDesignerPlugin
    {
        private string uqtM5rLoqw;
        private string ffHMn2lyR4;
        private FastReport.Design.Designer aulMX0Sbq5;
        private FastReport.Report tGMMMcxmOO;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ExportPlugin()
        {
            this.ffHMn2lyR4 = this.GetFilter();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ExportPlugin(FastReport.Design.Designer designer) : this()
        {
            this.aulMX0Sbq5 = designer;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual string GetFilter() => 
            "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DesignerOptionsPage GetOptionsPage() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Localize()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Lock()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void RestoreState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SaveReport(FastReport.Report report, string filename)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SaveState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void SelectionChanged()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void Unlock()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateContent()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void UpdateUIStyle()
        {
        }

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.uqtM5rLoqw;
            [MethodImpl(MethodImplOptions.NoInlining)]
            protected set => 
                this.uqtM5rLoqw = value;
        }

        public string Filter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.ffHMn2lyR4;
            [MethodImpl(MethodImplOptions.NoInlining)]
            protected set => 
                this.ffHMn2lyR4 = value;
        }

        public FastReport.Design.Designer Designer
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.aulMX0Sbq5;
            [MethodImpl(MethodImplOptions.NoInlining)]
            protected set => 
                this.aulMX0Sbq5 = value;
        }

        public FastReport.Report Report
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.tGMMMcxmOO;
            [MethodImpl(MethodImplOptions.NoInlining)]
            protected set => 
                this.tGMMMcxmOO = value;
        }

        public string PluginName =>
            this.uqtM5rLoqw;
    }
}

