namespace FastReport.Design
{
    using System;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using Xg4PE6dzau9v4YdblBX;

    public class FindCommand : DesignerCommand
    {
        internal bool dcwIFRGR52L;

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal FindCommand(Designer designer) : base(designer)
        {
            this.dcwIFRGR52L = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override bool GetEnabled() => 
            !ReferenceEquals(base.XIEIFSiCiiU(), null);

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Invoke()
        {
            ScSZrtdhKfdeLQn78nn qnnn = new ScSZrtdhKfdeLQn78nn(base.Designer) {
                Replace = this.dcwIFRGR52L
            };
            qnnn.FormClosed += new FormClosedEventHandler(this.wYiIFtPoDu5);
            qnnn.Show();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wYiIFtPoDu5(object  , FormClosedEventArgs  )
        {
            (  as Form).Dispose();
        }
    }
}

