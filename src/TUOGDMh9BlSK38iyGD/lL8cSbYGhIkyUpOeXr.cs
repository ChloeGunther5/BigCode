namespace TUOGDMh9BlSK38iyGD
{
    using f1c5Jcx6oY6s5ScIhtG;
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Utils;
    using ipcObNxds0CeluGKWQY;
    using sfX0NZxsd3TPKiYoKi4;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;
    using System.Windows.Forms.DataVisualization.Charting;

    internal class lL8cSbYGhIkyUpOeXr : BaseDialogForm
    {
        private static int Ogu54kdFYJ;
        private SeriesChartType UXp51W1k0Z;
        private IContainer Mgn5OJMbhp;
        private CheckBox mH35v8E7Em;
        private PageControl nVn5NLxJnV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public lL8cSbYGhIkyUpOeXr()
        {
            this.zNy5XhdE8p();
            this.EvZ5lp8LrT();
            this.Localize();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.Mgn5OJMbhp != null))
            {
                this.Mgn5OJMbhp.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void EvZ5lp8LrT()
        {
            foreach (YFcrXTxxb4a8iJmCTYC mctyc in XAe9yjzMcmReXgsJ8b.eV85TACwNg)
            {
                PageControlPage page = new PageControlPage {
                    Text = Res.Get("Forms,ChartGallery,Categories," + mctyc.xFF5R3wy43).Replace("&", "&&"),
                    Parent = this.nVn5NLxJnV,
                    Dock = DockStyle.Fill,
                    BackColor = SystemColors.Window
                };
                this.QIf5klUSKE(mctyc, page);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public SeriesChartType H1I5M1E6b8() => 
            this.UXp51W1k0Z;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void hAI5Ae7MHS(object  , EventArgs  )
        {
            this.nVn5NLxJnV.ActivePageIndex = Ogu54kdFYJ;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public bool iKn5SpujNf() => 
            this.mH35v8E7Em.Checked;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = Res.Get("Forms,ChartGallery");
            this.mH35v8E7Em.Text = Res.Get("Forms,ChartGallery,NewArea");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void m2l55UgOxH(object  , EventArgs  )
        {
            if (base.btnOk.Enabled)
            {
                base.DialogResult = DialogResult.OK;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void QIf5klUSKE(YFcrXTxxb4a8iJmCTYC  , PageControlPage  )
        {
            ListView view = new ListView {
                Parent =  ,
                Location = new Point(0x10, 0x20),
                Size = new Size( .Width - 0x10,  .Height - 0x20),
                LargeImageList = XAe9yjzMcmReXgsJ8b.cdh5siXjHD,
                BorderStyle = BorderStyle.None
            };
            view.SelectedIndexChanged += new EventHandler(this.yNx58SlyTn);
            view.DoubleClick += new EventHandler(this.m2l55UgOxH);
            foreach (yNOjT1xHDWeC0vWCsF0 sf in  .d7B5Cua2ri)
            {
                ListViewItem item = view.Items.Add(Res.Get("Forms,ChartGallery,Series," + sf.ulR5EeXdtv));
                item.ImageIndex = sf.jHT59ot7bk;
                item.Tag = sf.QTR5jEDF4e;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void tm05nsBjsm(object  , FormClosedEventArgs  )
        {
            Ogu54kdFYJ = this.nVn5NLxJnV.ActivePageIndex;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void yNx58SlyTn(object  , EventArgs  )
        {
            if ((  as ListView).SelectedItems.Count > 0)
            {
                this.UXp51W1k0Z = (SeriesChartType) (  as ListView).SelectedItems[0].Tag;
            }
            base.btnOk.Enabled = (  as ListView).SelectedItems.Count > 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void zNy5XhdE8p()
        {
            this.mH35v8E7Em = new CheckBox();
            this.nVn5NLxJnV = new PageControl();
            base.SuspendLayout();
            base.btnOk.Enabled = false;
            base.btnOk.Location = new Point(0x134, 0x19c);
            base.btnCancel.Location = new Point(0x184, 0x19c);
            this.mH35v8E7Em.AutoSize = true;
            this.mH35v8E7Em.Location = new Point(12, 0x1a0);
            this.mH35v8E7Em.Name = "cbNewArea";
            this.mH35v8E7Em.Size = new Size(0xc6, 0x11);
            this.mH35v8E7Em.TabIndex = 4;
            this.mH35v8E7Em.Text = "Add new series with own chart area";
            this.mH35v8E7Em.UseVisualStyleBackColor = true;
            this.nVn5NLxJnV.Location = new Point(12, 12);
            this.nVn5NLxJnV.Name = "pcPages";
            this.nVn5NLxJnV.SelectorWidth = 140;
            this.nVn5NLxJnV.Size = new Size(0x1c4, 0x184);
            this.nVn5NLxJnV.TabIndex = 5;
            this.nVn5NLxJnV.Text = "pageControl1";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x1db, 0x1bf);
            base.Controls.Add(this.nVn5NLxJnV);
            base.Controls.Add(this.mH35v8E7Em);
            base.Name = "GalleryForm";
            this.Text = "Gallery";
            base.Shown += new EventHandler(this.hAI5Ae7MHS);
            base.FormClosed += new FormClosedEventHandler(this.tm05nsBjsm);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.mH35v8E7Em, 0);
            base.Controls.SetChildIndex(this.nVn5NLxJnV, 0);
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

