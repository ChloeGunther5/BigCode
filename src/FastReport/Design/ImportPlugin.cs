namespace FastReport.Design
{
    using FastReport;
    using FastReport.Forms;
    using System;
    using System.Runtime.CompilerServices;

    public class ImportPlugin : IDesignerPlugin
    {
        private string kx1WAdVPUf;
        private string c2sWl7CXa1;
        private FastReport.Design.Designer j4ZWkKN3KX;
        private FastReport.Report Is2W871Dmj;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ImportPlugin()
        {
            this.c2sWl7CXa1 = this.GetFilter();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ImportPlugin(FastReport.Design.Designer designer) : this()
        {
            this.j4ZWkKN3KX = designer;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual string GetFilter() => 
            "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        public DesignerOptionsPage GetOptionsPage() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void LoadReport(FastReport.Report report, string filename)
        {
            report.Clear();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Localize()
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
        public virtual void UpdateUIStyle()
        {
        }

        public string Name
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.kx1WAdVPUf;
            [MethodImpl(MethodImplOptions.NoInlining)]
            protected set => 
                this.kx1WAdVPUf = value;
        }

        public string Filter
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.c2sWl7CXa1;
            [MethodImpl(MethodImplOptions.NoInlining)]
            protected set => 
                this.c2sWl7CXa1 = value;
        }

        public FastReport.Design.Designer Designer
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.j4ZWkKN3KX;
            [MethodImpl(MethodImplOptions.NoInlining)]
            protected set => 
                this.j4ZWkKN3KX = value;
        }

        public FastReport.Report Report
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.Is2W871Dmj;
            [MethodImpl(MethodImplOptions.NoInlining)]
            protected set => 
                this.Is2W871Dmj = value;
        }

        public string PluginName =>
            this.kx1WAdVPUf;
    }
}

