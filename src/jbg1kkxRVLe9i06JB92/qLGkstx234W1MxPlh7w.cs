namespace jbg1kkxRVLe9i06JB92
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

    internal class qLGkstx234W1MxPlh7w : BaseExportForm
    {
        private IContainer wEY5cJSOqQ;
        private GroupBox wuL5JqtNdN;
        private CheckBox fv05znN8Pf;
        private CheckBox Y9QnZteG7w;
        private CheckBox n9Dn2GNWYZ;
        private CheckBox gi0nImJUNW;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public qLGkstx234W1MxPlh7w()
        {
            this.G7J5rV3n1g();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.wEY5cJSOqQ != null))
            {
                this.wEY5cJSOqQ.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Done()
        {
            base.Done();
            Excel2007Export export = base.Export as Excel2007Export;
            export.Wysiwyg = this.fv05znN8Pf.Checked;
            export.PageBreaks = this.Y9QnZteG7w.Checked;
            export.DataOnly = this.n9Dn2GNWYZ.Checked;
            export.Seamless = this.gi0nImJUNW.Checked;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void G7J5rV3n1g()
        {
            this.wuL5JqtNdN = new GroupBox();
            this.n9Dn2GNWYZ = new CheckBox();
            this.Y9QnZteG7w = new CheckBox();
            this.fv05znN8Pf = new CheckBox();
            this.gi0nImJUNW = new CheckBox();
            base.gbPageRange.SuspendLayout();
            base.pcPages.SuspendLayout();
            base.panPages.SuspendLayout();
            this.wuL5JqtNdN.SuspendLayout();
            base.SuspendLayout();
            base.gbPageRange.Location = new Point(8, 4);
            base.pcPages.Location = new Point(0, 0);
            base.pcPages.Size = new Size(0x114, 0x100);
            base.panPages.Controls.Add(this.wuL5JqtNdN);
            base.panPages.Size = new Size(0x114, 0x100);
            base.panPages.Controls.SetChildIndex(base.gbPageRange, 0);
            base.panPages.Controls.SetChildIndex(this.wuL5JqtNdN, 0);
            base.cbOpenAfter.Location = new Point(8, 0x105);
            base.btnOk.Location = new Point(0x70, 0x11d);
            base.btnCancel.Location = new Point(0xc0, 0x11d);
            base.btnCancel.TabIndex = 1;
            this.wuL5JqtNdN.Controls.Add(this.gi0nImJUNW);
            this.wuL5JqtNdN.Controls.Add(this.n9Dn2GNWYZ);
            this.wuL5JqtNdN.Controls.Add(this.Y9QnZteG7w);
            this.wuL5JqtNdN.Controls.Add(this.fv05znN8Pf);
            this.wuL5JqtNdN.Location = new Point(8, 0x88);
            this.wuL5JqtNdN.Name = "gbOptions";
            this.wuL5JqtNdN.Size = new Size(260, 0x75);
            this.wuL5JqtNdN.TabIndex = 5;
            this.wuL5JqtNdN.TabStop = false;
            this.wuL5JqtNdN.Text = "Options";
            this.n9Dn2GNWYZ.AutoSize = true;
            this.n9Dn2GNWYZ.Location = new Point(12, 0x44);
            this.n9Dn2GNWYZ.Name = "cbDataOnly";
            this.n9Dn2GNWYZ.Size = new Size(0x48, 0x11);
            this.n9Dn2GNWYZ.TabIndex = 3;
            this.n9Dn2GNWYZ.Text = "Data only";
            this.n9Dn2GNWYZ.UseVisualStyleBackColor = true;
            this.Y9QnZteG7w.AutoSize = true;
            this.Y9QnZteG7w.Checked = true;
            this.Y9QnZteG7w.CheckState = CheckState.Checked;
            this.Y9QnZteG7w.Location = new Point(12, 0x2c);
            this.Y9QnZteG7w.Name = "cbPageBreaks";
            this.Y9QnZteG7w.Size = new Size(0x55, 0x11);
            this.Y9QnZteG7w.TabIndex = 2;
            this.Y9QnZteG7w.Text = "Page breaks";
            this.Y9QnZteG7w.UseVisualStyleBackColor = true;
            this.fv05znN8Pf.AutoSize = true;
            this.fv05znN8Pf.Checked = true;
            this.fv05znN8Pf.CheckState = CheckState.Checked;
            this.fv05znN8Pf.Location = new Point(12, 20);
            this.fv05znN8Pf.Name = "cbWysiwyg";
            this.fv05znN8Pf.Size = new Size(0x45, 0x11);
            this.fv05znN8Pf.TabIndex = 1;
            this.fv05znN8Pf.Text = "Wysiwyg";
            this.fv05znN8Pf.UseVisualStyleBackColor = true;
            this.gi0nImJUNW.AutoSize = true;
            this.gi0nImJUNW.Location = new Point(12, 0x5b);
            this.gi0nImJUNW.Name = "cbSeamless";
            this.gi0nImJUNW.Size = new Size(70, 0x11);
            this.gi0nImJUNW.TabIndex = 4;
            this.gi0nImJUNW.Text = "Seamless";
            this.gi0nImJUNW.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x114, 0x13f);
            base.Name = "Excel2007ExportForm";
            this.Text = "Export to Excel 2007";
            base.gbPageRange.ResumeLayout(false);
            base.gbPageRange.PerformLayout();
            base.pcPages.ResumeLayout(false);
            base.panPages.ResumeLayout(false);
            this.wuL5JqtNdN.ResumeLayout(false);
            this.wuL5JqtNdN.PerformLayout();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init(ExportBase  )
        {
            base.Init( );
            this.Text = new MyRes("Export,Xlsx").Get("");
            Excel2007Export export = base.Export as Excel2007Export;
            this.fv05znN8Pf.Checked = export.Wysiwyg;
            this.Y9QnZteG7w.Checked = export.PageBreaks;
            this.n9Dn2GNWYZ.Checked = export.DataOnly;
            this.gi0nImJUNW.Checked = export.Seamless;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Export,Misc");
            this.wuL5JqtNdN.Text = res.Get("Options");
            this.fv05znN8Pf.Text = res.Get("Wysiwyg");
            this.Y9QnZteG7w.Text = res.Get("PageBreaks");
            this.gi0nImJUNW.Text = res.Get("Seamless");
            this.n9Dn2GNWYZ.Text = Res.Get("Export,Csv,DataOnly");
        }
    }
}

