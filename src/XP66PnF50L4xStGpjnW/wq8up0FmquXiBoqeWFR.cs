namespace XP66PnF50L4xStGpjnW
{
    using FastReport.Export;
    using FastReport.Export.OoXML;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class wq8up0FmquXiBoqeWFR : BaseExportForm
    {
        private IContainer AWeIXA0C1UU;
        private GroupBox GdVIXlZAroX;
        private RadioButton qKfIXkPJEdg;
        private RadioButton jU7IX85kE7y;
        private CheckBox psqIX5yC9yY;
        private Label BFbIXnm0xlP;
        private ComboBox e9AIXXXYq7X;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public wq8up0FmquXiBoqeWFR()
        {
            this.vKDIXVAFM0W();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.AWeIXA0C1UU != null))
            {
                this.AWeIXA0C1UU.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            Word2007Export export = base.Export as Word2007Export;
            export.MatrixBased = this.jU7IX85kE7y.Checked;
            export.Wysiwyg = this.psqIX5yC9yY.Checked;
            if (this.psqIX5yC9yY.Checked && this.jU7IX85kE7y.Checked)
            {
                if (this.e9AIXXXYq7X.Text == "Exactly")
                {
                    export.RowHeightIs = "exact";
                }
                else if (this.e9AIXXXYq7X.Text == "Minimum")
                {
                    export.RowHeightIs = "min";
                }
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            this.Text = new MyRes("Export,Docx").Get("");
            Word2007Export export = base.Export as Word2007Export;
            this.jU7IX85kE7y.Checked = export.MatrixBased;
            this.psqIX5yC9yY.Checked = export.Wysiwyg;
            this.e9AIXXXYq7X.SelectedItem = this.e9AIXXXYq7X.Items[0];
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Export,Misc");
            this.GdVIXlZAroX.Text = res.Get("Options");
            this.jU7IX85kE7y.Text = res.Get("TableBased");
            this.qKfIXkPJEdg.Text = res.Get("LayerBased");
            this.psqIX5yC9yY.Text = res.Get("Wysiwyg");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ooYIXoF5HPb(object  , EventArgs  )
        {
            this.yE8IXY2MNcR();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void UKGIXpaVnGc(object  , EventArgs  )
        {
            this.yE8IXY2MNcR();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void vKDIXVAFM0W()
        {
            this.GdVIXlZAroX = new GroupBox();
            this.BFbIXnm0xlP = new Label();
            this.e9AIXXXYq7X = new ComboBox();
            this.psqIX5yC9yY = new CheckBox();
            this.qKfIXkPJEdg = new RadioButton();
            this.jU7IX85kE7y = new RadioButton();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.GdVIXlZAroX.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0xec);
            base.panPages.Controls.Add(this.GdVIXlZAroX);
            base.panPages.Size = new Size(0x114, 0xec);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.GdVIXlZAroX, 0);
            base.cbOpenAfter.Location = new Point(8, 0xf4);
            base.btnOk.Location = new Point(0x70, 0x10c);
            base.btnCancel.Location = new Point(0xc0, 0x10c);
            base.btnCancel.TabIndex = 1;
            this.GdVIXlZAroX.Controls.Add(this.BFbIXnm0xlP);
            this.GdVIXlZAroX.Controls.Add(this.e9AIXXXYq7X);
            this.GdVIXlZAroX.Controls.Add(this.psqIX5yC9yY);
            this.GdVIXlZAroX.Controls.Add(this.qKfIXkPJEdg);
            this.GdVIXlZAroX.Controls.Add(this.jU7IX85kE7y);
            this.GdVIXlZAroX.Location = new Point(8, 0x88);
            this.GdVIXlZAroX.Name = "gbOptions";
            this.GdVIXlZAroX.Size = new Size(260, 0x60);
            this.GdVIXlZAroX.TabIndex = 5;
            this.GdVIXlZAroX.TabStop = false;
            this.GdVIXlZAroX.Text = "Options";
            this.BFbIXnm0xlP.AutoSize = true;
            this.BFbIXnm0xlP.Location = new Point(12, 0x45);
            this.BFbIXnm0xlP.Name = "label1";
            this.BFbIXnm0xlP.Size = new Size(0x47, 13);
            this.BFbIXnm0xlP.TabIndex = 4;
            this.BFbIXnm0xlP.Text = "Row height is";
            this.BFbIXnm0xlP.Visible = false;
            this.e9AIXXXYq7X.DropDownStyle = ComboBoxStyle.DropDownList;
            this.e9AIXXXYq7X.FormattingEnabled = true;
            object[] items = new object[] { "Exactly", "Minimum" };
            this.e9AIXXXYq7X.Items.AddRange(items);
            this.e9AIXXXYq7X.Location = new Point(0x7f, 0x41);
            this.e9AIXXXYq7X.Name = "cbRh";
            this.e9AIXXXYq7X.Size = new Size(0x79, 0x15);
            this.e9AIXXXYq7X.TabIndex = 3;
            this.e9AIXXXYq7X.Visible = false;
            this.psqIX5yC9yY.AutoSize = true;
            this.psqIX5yC9yY.Location = new Point(0x88, 0x2a);
            this.psqIX5yC9yY.Name = "cbWysiwyg";
            this.psqIX5yC9yY.Size = new Size(0x45, 0x11);
            this.psqIX5yC9yY.TabIndex = 2;
            this.psqIX5yC9yY.Text = "Wysiwyg";
            this.psqIX5yC9yY.UseVisualStyleBackColor = true;
            this.psqIX5yC9yY.CheckedChanged += new EventHandler(this.ooYIXoF5HPb);
            this.qKfIXkPJEdg.AutoSize = true;
            this.qKfIXkPJEdg.Location = new Point(12, 0x2a);
            this.qKfIXkPJEdg.Name = "radioButtonLayers";
            this.qKfIXkPJEdg.Size = new Size(0x77, 0x11);
            this.qKfIXkPJEdg.TabIndex = 1;
            this.qKfIXkPJEdg.Text = "Layer based export";
            this.qKfIXkPJEdg.UseVisualStyleBackColor = true;
            this.jU7IX85kE7y.AutoSize = true;
            this.jU7IX85kE7y.Checked = true;
            this.jU7IX85kE7y.Location = new Point(12, 0x13);
            this.jU7IX85kE7y.Name = "radioButtonTable";
            this.jU7IX85kE7y.Size = new Size(0x76, 0x11);
            this.jU7IX85kE7y.TabIndex = 0;
            this.jU7IX85kE7y.TabStop = true;
            this.jU7IX85kE7y.Text = "Table based export";
            this.jU7IX85kE7y.UseVisualStyleBackColor = true;
            this.jU7IX85kE7y.CheckedChanged += new EventHandler(this.UKGIXpaVnGc);
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x12e);
            base.Name = "Word2007ExportForm";
            this.Text = "Export to MS Word 2007";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.GdVIXlZAroX.ResumeLayout(false);
            this.GdVIXlZAroX.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yE8IXY2MNcR()
        {
            if (this.psqIX5yC9yY.Checked && this.jU7IX85kE7y.Checked)
            {
                this.e9AIXXXYq7X.Visible = true;
                this.BFbIXnm0xlP.Visible = true;
            }
            else
            {
                this.e9AIXXXYq7X.Visible = false;
                this.BFbIXnm0xlP.Visible = false;
            }
        }
    }
}

