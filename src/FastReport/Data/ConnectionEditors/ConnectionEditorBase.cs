namespace FastReport.Data.ConnectionEditors
{
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    [ToolboxItem(false)]
    public class ConnectionEditorBase : UserControl
    {
        private IContainer Jbwe2m494w;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public ConnectionEditorBase()
        {
            this.rI1eZOYK76();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool disposing)
        {
            if (disposing && (this.Jbwe2m494w != null))
            {
                this.Jbwe2m494w.Dispose();
            }
            base.Dispose(disposing);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual string GetConnectionString() => 
            "";

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rI1eZOYK76()
        {
            base.SuspendLayout();
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            this.Font = new Font("Tahoma", 8f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            this.MaximumSize = new Size(0x150, 800);
            this.MinimumSize = new Size(0x150, 0);
            base.Name = "ConnectionEditorBase";
            base.Size = new Size(0x150, 0x80);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected virtual void SetConnectionString(string value)
        {
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public virtual void UpdateLayout()
        {
        }

        public string ConnectionString
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            get => 
                this.GetConnectionString();
            [MethodImpl(MethodImplOptions.NoInlining)]
            set => 
                this.SetConnectionString(value);
        }
    }
}

