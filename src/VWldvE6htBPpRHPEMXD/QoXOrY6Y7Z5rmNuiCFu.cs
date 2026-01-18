namespace VWldvE6htBPpRHPEMXD
{
    using Ao3RPO4xOBBhFeGZ2B;
    using FastReport.Controls;
    using FastReport.Design;
    using FastReport.Forms;
    using FastReport.Utils;
    using fTkqshAbDs9MnYgTLJt;
    using System;
    using System.Collections.Generic;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class QoXOrY6Y7Z5rmNuiCFu : BaseDialogForm
    {
        private Designer FbB2O1RY0oF;
        private List<DesignerOptionsPage> dif2OO4XLKr;
        private PageControl abJ2OvXYt6A;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public QoXOrY6Y7Z5rmNuiCFu(Designer  )
        {
            this.FbB2O1RY0oF =  ;
            this.dif2OO4XLKr = new List<DesignerOptionsPage>();
            this.W8J2OS0tU9W();
            this.Localize();
            pAVuOd8nV9fQ0gRNhc nhc = new pAVuOd8nV9fQ0gRNhc( );
            this.wj42O7ulikb(nhc);
            VQrghhAjhfPWJqKcQSD cqsd = new VQrghhAjhfPWJqKcQSD( );
            this.wj42O7ulikb(cqsd);
            List<Type> list = new List<Type>();
            foreach (IDesignerPlugin plugin in this.FbB2O1RY0oF.Plugins)
            {
                if (list.IndexOf(plugin.GetType()) == -1)
                {
                    DesignerOptionsPage optionsPage = plugin.GetOptionsPage();
                    this.wj42O7ulikb(optionsPage);
                    list.Add(plugin.GetType());
                }
            }
            int num = 0;
            if (this.FbB2O1RY0oF.hAp27oTompN() != null)
            {
                foreach (IDesignerPlugin plugin2 in this.FbB2O1RY0oF.hAp27oTompN().Plugins)
                {
                    if (list.IndexOf(plugin2.GetType()) == -1)
                    {
                        DesignerOptionsPage optionsPage = plugin2.GetOptionsPage();
                        this.wj42O7ulikb(optionsPage);
                        list.Add(plugin2.GetType());
                        if (ReferenceEquals(plugin2, this.FbB2O1RY0oF.hAp27oTompN().JoW2oV4eio0()))
                        {
                            num = this.abJ2OvXYt6A.Controls.Count - 1;
                        }
                    }
                }
            }
            this.abJ2OvXYt6A.ActivePageIndex = num;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void KK02O4TVXxB(object  , FormClosingEventArgs  )
        {
            foreach (DesignerOptionsPage page in this.dif2OO4XLKr)
            {
                page.Done(base.DialogResult);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            this.Text = Res.Get("Designer,Options");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void W8J2OS0tU9W()
        {
            this.abJ2OvXYt6A = new PageControl();
            base.SuspendLayout();
            base.btnOk.Location = new Point(0x16c, 0x114);
            base.btnCancel.Location = new Point(0x1bc, 0x114);
            this.abJ2OvXYt6A.Location = new Point(12, 12);
            this.abJ2OvXYt6A.Name = "pageControl1";
            this.abJ2OvXYt6A.SelectorWidth = 0x8b;
            this.abJ2OvXYt6A.Size = new Size(0x1fc, 0xfc);
            this.abJ2OvXYt6A.TabIndex = 1;
            this.abJ2OvXYt6A.Text = "pageControl1";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x213, 310);
            base.Controls.Add(this.abJ2OvXYt6A);
            base.Name = "DesignerOptionsForm";
            base.FormClosing += new FormClosingEventHandler(this.KK02O4TVXxB);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.abJ2OvXYt6A, 0);
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void wj42O7ulikb(DesignerOptionsPage  )
        {
            if (  != null)
            {
                foreach (TabPage page in  .tc1.TabPages)
                {
                    PageControlPage page2 = new PageControlPage {
                        Text = page.Text,
                        Dock = DockStyle.Fill,
                        BackColor = SystemColors.Window
                    };
                    while (true)
                    {
                        if (page.Controls.Count <= 0)
                        {
                            this.abJ2OvXYt6A.Controls.Add(page2);
                            break;
                        }
                        page.Controls[0].Parent = page2;
                    }
                }
                this.dif2OO4XLKr.Add( );
                 .Init();
            }
        }
    }
}

