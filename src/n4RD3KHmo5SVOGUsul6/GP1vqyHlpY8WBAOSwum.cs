namespace n4RD3KHmo5SVOGUsul6
{
    using FastReport;
    using FastReport.Design;
    using FastReport.Forms;
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class GP1vqyHlpY8WBAOSwum : Panel, IDesignerPlugin
    {
        private FastReport.Design.Designer aPT2ohDt67O;
        private PageBase dZq2oFaYDNb;
        private bool SCg2oD2wbkx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public GP1vqyHlpY8WBAOSwum(FastReport.Design.Designer  )
        {
            this.aPT2ohDt67O =  ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void CancelPaste()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            base.Dispose( );
            if ( )
            {
                this.SaveState();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void FillObjects(bool  )
        {
            this.Designer.Objects.Clear();
            this.Designer.Objects.Add(this.Page.Report);
            this.Designer.Objects.Add(this.Page);
            foreach (Base base2 in this.Page.AllObjects)
            {
                this.Designer.Objects.Add(base2);
            }
            if ( )
            {
                this.Designer.SelectedObjects.Clear();
                this.Designer.SelectedObjects.Add(this.Page);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual DesignerOptionsPage GetOptionsPage() => 
            null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual Base GetParentForPastedObjects() => 
            this.Page;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool JEw2oejS3TK() => 
            this.SCg2oD2wbkx;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Localize()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Lock()
        {
            this.SCg2oD2wbkx = true;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void PageActivated()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void PageDeactivated()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Paste(ObjectCollection  , InsertFrom  )
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void RestoreState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SaveState()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SelectAll()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void SelectionChanged()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void Unlock()
        {
            this.SCg2oD2wbkx = false;
            this.UpdateContent();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateContent()
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateUIStyle()
        {
        }

        public PageBase Page
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.dZq2oFaYDNb;
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.dZq2oFaYDNb = value;
        }

        public FastReport.Design.Designer Designer =>
            this.aPT2ohDt67O;

        public FastReport.Report Report =>
            this.Page.Report;

        public string PluginName =>
            base.Name;
    }
}

