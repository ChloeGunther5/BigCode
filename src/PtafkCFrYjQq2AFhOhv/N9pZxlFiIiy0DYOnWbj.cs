namespace PtafkCFrYjQq2AFhOhv
{
    using FastReport;
    using FastReport.Controls;
    using FastReport.Forms;
    using FastReport.Utils;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class N9pZxlFiIiy0DYOnWbj : BaseDialogForm
    {
        private IContainer Xh5I89gdkL4;
        private GroupBox VsgI8GOdfgk;
        private GroupBox RUoI833SOgN;
        private ComboBox YElI8WhhU0A;
        private Label xp6I8eNnmbI;
        private DataColumnComboBox KZ5I8b8fqKo;
        private Label OD1I8wB9b6I;
        private GroupHeaderBand DivI8hJsXxV;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public N9pZxlFiIiy0DYOnWbj(GroupHeaderBand  )
        {
            this.DivI8hJsXxV =  ;
            this.ixpI8Cy81P6();
            this.Localize();
            this.dAvI8Efecs6();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void dAvI8Efecs6()
        {
            this.KZ5I8b8fqKo.Report = this.DivI8hJsXxV.Report;
            this.KZ5I8b8fqKo.Text = this.DivI8hJsXxV.Condition;
            if (this.DivI8hJsXxV.Bgt2fCLGsVy() != null)
            {
                this.KZ5I8b8fqKo.DataSource = this.DivI8hJsXxV.Bgt2fCLGsVy().DataSource;
            }
            this.YElI8WhhU0A.SelectedIndex = (int) this.DivI8hJsXxV.SortOrder;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.Xh5I89gdkL4 != null))
            {
                this.Xh5I89gdkL4.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void h3VI8Ul3OJs()
        {
            if (base.DialogResult == DialogResult.OK)
            {
                this.DivI8hJsXxV.Condition = this.KZ5I8b8fqKo.Text;
                this.DivI8hJsXxV.SortOrder = (SortOrder) this.YElI8WhhU0A.SelectedIndex;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ixpI8Cy81P6()
        {
            this.VsgI8GOdfgk = new GroupBox();
            this.OD1I8wB9b6I = new Label();
            this.KZ5I8b8fqKo = new DataColumnComboBox();
            this.RUoI833SOgN = new GroupBox();
            this.YElI8WhhU0A = new ComboBox();
            this.xp6I8eNnmbI = new Label();
            this.VsgI8GOdfgk.SuspendLayout();
            this.RUoI833SOgN.SuspendLayout();
            base.SuspendLayout();
            base.btnOk.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            base.btnOk.Location = new Point(0xbd, 0x98);
            base.btnCancel.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            base.btnCancel.Location = new Point(0x10d, 0x98);
            this.VsgI8GOdfgk.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.VsgI8GOdfgk.Controls.Add(this.OD1I8wB9b6I);
            this.VsgI8GOdfgk.Controls.Add(this.KZ5I8b8fqKo);
            this.VsgI8GOdfgk.Location = new Point(8, 4);
            this.VsgI8GOdfgk.Name = "gbCondition";
            this.VsgI8GOdfgk.Size = new Size(0x151, 0x4c);
            this.VsgI8GOdfgk.TabIndex = 1;
            this.VsgI8GOdfgk.TabStop = false;
            this.VsgI8GOdfgk.Text = "Group condition";
            this.OD1I8wB9b6I.AutoSize = true;
            this.OD1I8wB9b6I.Location = new Point(12, 20);
            this.OD1I8wB9b6I.Name = "lblHint";
            this.OD1I8wB9b6I.Size = new Size(0xd1, 13);
            this.OD1I8wB9b6I.TabIndex = 4;
            this.OD1I8wB9b6I.Text = "Select data column or type an expression:";
            this.KZ5I8b8fqKo.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.KZ5I8b8fqKo.Location = new Point(12, 40);
            this.KZ5I8b8fqKo.Name = "cbxCondition";
            this.KZ5I8b8fqKo.Size = new Size(0x139, 0x15);
            this.KZ5I8b8fqKo.TabIndex = 3;
            this.RUoI833SOgN.Anchor = AnchorStyles.Right | AnchorStyles.Left | AnchorStyles.Top;
            this.RUoI833SOgN.Controls.Add(this.YElI8WhhU0A);
            this.RUoI833SOgN.Controls.Add(this.xp6I8eNnmbI);
            this.RUoI833SOgN.Location = new Point(8, 0x54);
            this.RUoI833SOgN.Name = "gbSettings";
            this.RUoI833SOgN.Size = new Size(0x151, 0x38);
            this.RUoI833SOgN.TabIndex = 2;
            this.RUoI833SOgN.TabStop = false;
            this.RUoI833SOgN.Text = "Settings";
            this.YElI8WhhU0A.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            this.YElI8WhhU0A.DropDownStyle = ComboBoxStyle.DropDownList;
            this.YElI8WhhU0A.FormattingEnabled = true;
            this.YElI8WhhU0A.Location = new Point(0x91, 20);
            this.YElI8WhhU0A.Name = "cbxSort";
            this.YElI8WhhU0A.Size = new Size(180, 0x15);
            this.YElI8WhhU0A.TabIndex = 1;
            this.xp6I8eNnmbI.AutoSize = true;
            this.xp6I8eNnmbI.Location = new Point(12, 0x18);
            this.xp6I8eNnmbI.Name = "lblSort";
            this.xp6I8eNnmbI.Size = new Size(0x1f, 13);
            this.xp6I8eNnmbI.TabIndex = 0;
            this.xp6I8eNnmbI.Text = "Sort:";
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.ClientSize = new Size(0x161, 0xb9);
            base.Controls.Add(this.RUoI833SOgN);
            base.Controls.Add(this.VsgI8GOdfgk);
            base.Name = "GroupBandEditorForm";
            this.Text = "Edit Group";
            base.FormClosed += new FormClosedEventHandler(this.ogaI8jo5tk9);
            base.Controls.SetChildIndex(base.btnCancel, 0);
            base.Controls.SetChildIndex(this.VsgI8GOdfgk, 0);
            base.Controls.SetChildIndex(base.btnOk, 0);
            base.Controls.SetChildIndex(this.RUoI833SOgN, 0);
            this.VsgI8GOdfgk.ResumeLayout(false);
            this.VsgI8GOdfgk.PerformLayout();
            this.RUoI833SOgN.ResumeLayout(false);
            this.RUoI833SOgN.PerformLayout();
            base.ResumeLayout(false);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Localize()
        {
            base.Localize();
            MyRes res = new MyRes("Forms,GroupBandEditor");
            this.Text = res.Get("");
            this.VsgI8GOdfgk.Text = res.Get("Condition");
            this.RUoI833SOgN.Text = res.Get("Settings");
            this.OD1I8wB9b6I.Text = res.Get("Hint");
            this.xp6I8eNnmbI.Text = res.Get("Sort");
            this.YElI8WhhU0A.Items.Add(res.Get("NoSort"));
            this.YElI8WhhU0A.Items.Add(res.Get("Ascending"));
            this.YElI8WhhU0A.Items.Add(res.Get("Descending"));
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void ogaI8jo5tk9(object  , FormClosedEventArgs  )
        {
            this.h3VI8Ul3OJs();
        }
    }
}

