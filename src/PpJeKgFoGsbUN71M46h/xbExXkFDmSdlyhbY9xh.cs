namespace PpJeKgFoGsbUN71M46h
{
    using FastReport.Forms;
    using FastReport.Utils;
    using FMCENJfHrGa00UfobBL;
    using MemXXHJeim9sI0EXOeg;
    using System;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class xbExXkFDmSdlyhbY9xh : DesignerOptionsPage
    {
        private e2aK0oJvrewt68IdeCL LMOIkJa1ree;
        private CheckBox tZHIkzBjfLX;
        private CheckBox avZI8ZLh5rD;
        private CheckBox xY7I82B8WF6;
        private NumericUpDown Gm0I8IMbovt;
        private Label eaeI8gr3Z9Q;
        private CheckBox l12I8VDa7Ff;
        private CheckBox JSaI8o2L8Mq;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public xbExXkFDmSdlyhbY9xh(e2aK0oJvrewt68IdeCL  )
        {
            this.LMOIkJa1ree =  ;
            this.TptIkrqluOQ();
            this.zi4Ikcx59f5();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Done(DialogResult  )
        {
            if (  == DialogResult.OK)
            {
                WAJ7OPfdNOvYXNxlxbv.EnableCodeCompletion = this.tZHIkzBjfLX.Checked;
                WAJ7OPfdNOvYXNxlxbv.EnableVirtualSpace = this.avZI8ZLh5rD.Checked;
                WAJ7OPfdNOvYXNxlxbv.UseSpaces = this.JSaI8o2L8Mq.Checked;
                WAJ7OPfdNOvYXNxlxbv.AllowOutlining = this.xY7I82B8WF6.Checked;
                WAJ7OPfdNOvYXNxlxbv.LineNumbers = this.l12I8VDa7Ff.Checked;
                WAJ7OPfdNOvYXNxlxbv.TabSize = (int) this.Gm0I8IMbovt.Value;
                this.LMOIkJa1ree.c4UI4l6XgQ7();
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public override void Init()
        {
            this.tZHIkzBjfLX.Checked = WAJ7OPfdNOvYXNxlxbv.EnableCodeCompletion;
            this.avZI8ZLh5rD.Checked = WAJ7OPfdNOvYXNxlxbv.EnableVirtualSpace;
            this.JSaI8o2L8Mq.Checked = WAJ7OPfdNOvYXNxlxbv.UseSpaces;
            this.xY7I82B8WF6.Checked = WAJ7OPfdNOvYXNxlxbv.AllowOutlining;
            this.l12I8VDa7Ff.Checked = WAJ7OPfdNOvYXNxlxbv.LineNumbers;
            this.Gm0I8IMbovt.Value = WAJ7OPfdNOvYXNxlxbv.TabSize;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void TptIkrqluOQ()
        {
            this.tZHIkzBjfLX = new CheckBox();
            this.avZI8ZLh5rD = new CheckBox();
            this.JSaI8o2L8Mq = new CheckBox();
            this.xY7I82B8WF6 = new CheckBox();
            this.Gm0I8IMbovt = new NumericUpDown();
            this.eaeI8gr3Z9Q = new Label();
            this.l12I8VDa7Ff = new CheckBox();
            base.tc1.SuspendLayout();
            base.tab1.SuspendLayout();
            this.Gm0I8IMbovt.BeginInit();
            base.SuspendLayout();
            base.tab1.Controls.Add(this.l12I8VDa7Ff);
            base.tab1.Controls.Add(this.Gm0I8IMbovt);
            base.tab1.Controls.Add(this.eaeI8gr3Z9Q);
            base.tab1.Controls.Add(this.tZHIkzBjfLX);
            base.tab1.Controls.Add(this.avZI8ZLh5rD);
            base.tab1.Controls.Add(this.JSaI8o2L8Mq);
            base.tab1.Controls.Add(this.xY7I82B8WF6);
            this.tZHIkzBjfLX.AutoSize = true;
            this.tZHIkzBjfLX.Location = new Point(0x10, 0x10);
            this.tZHIkzBjfLX.Name = "cbEnableCodeCompletion";
            this.tZHIkzBjfLX.Size = new Size(0x7a, 0x11);
            this.tZHIkzBjfLX.TabIndex = 7;
            this.tZHIkzBjfLX.Text = "Enable code completion";
            this.tZHIkzBjfLX.UseVisualStyleBackColor = true;
            this.avZI8ZLh5rD.AutoSize = true;
            this.avZI8ZLh5rD.Location = new Point(0x10, 40);
            this.avZI8ZLh5rD.Name = "cbEnableVirtualSpace";
            this.avZI8ZLh5rD.Size = new Size(0x7a, 0x11);
            this.avZI8ZLh5rD.TabIndex = 0;
            this.avZI8ZLh5rD.Text = "Enable virtual space";
            this.avZI8ZLh5rD.UseVisualStyleBackColor = true;
            this.JSaI8o2L8Mq.AutoSize = true;
            this.JSaI8o2L8Mq.Location = new Point(0x10, 0x40);
            this.JSaI8o2L8Mq.Name = "cbUseSpaces";
            this.JSaI8o2L8Mq.Size = new Size(130, 0x11);
            this.JSaI8o2L8Mq.TabIndex = 1;
            this.JSaI8o2L8Mq.Text = "Use spaces to fill tabs";
            this.JSaI8o2L8Mq.UseVisualStyleBackColor = true;
            this.xY7I82B8WF6.AutoSize = true;
            this.xY7I82B8WF6.Location = new Point(0x10, 0x58);
            this.xY7I82B8WF6.Name = "cbAllowOutlining";
            this.xY7I82B8WF6.Size = new Size(0x5e, 0x11);
            this.xY7I82B8WF6.TabIndex = 2;
            this.xY7I82B8WF6.Text = "Allow outlining";
            this.xY7I82B8WF6.UseVisualStyleBackColor = true;
            this.Gm0I8IMbovt.Location = new Point(0x98, 140);
            this.Gm0I8IMbovt.Maximum = new decimal(new int[] { 0x10 });
            this.Gm0I8IMbovt.Minimum = new decimal(new int[] { 1 });
            this.Gm0I8IMbovt.Name = "udTabSize";
            this.Gm0I8IMbovt.Size = new Size(0x4c, 0x15);
            this.Gm0I8IMbovt.TabIndex = 5;
            this.Gm0I8IMbovt.Value = new decimal(new int[] { 1 });
            this.eaeI8gr3Z9Q.AutoSize = true;
            this.eaeI8gr3Z9Q.Location = new Point(0x10, 140);
            this.eaeI8gr3Z9Q.Name = "lblTabSize";
            this.eaeI8gr3Z9Q.Size = new Size(50, 13);
            this.eaeI8gr3Z9Q.TabIndex = 4;
            this.eaeI8gr3Z9Q.Text = "Tab size:";
            this.l12I8VDa7Ff.AutoSize = true;
            this.l12I8VDa7Ff.Location = new Point(0x10, 0x70);
            this.l12I8VDa7Ff.Name = "cbLineNumbers";
            this.l12I8VDa7Ff.Size = new Size(0x59, 0x11);
            this.l12I8VDa7Ff.TabIndex = 6;
            this.l12I8VDa7Ff.Text = "Line numbers";
            this.l12I8VDa7Ff.UseVisualStyleBackColor = true;
            base.AutoScaleDimensions = new SizeF(96f, 96f);
            base.AutoScaleMode = AutoScaleMode.Dpi;
            base.ClientSize = new Size(0x185, 0x139);
            base.Name = "CodePageOptions";
            base.tc1.ResumeLayout(false);
            base.tab1.ResumeLayout(false);
            base.tab1.PerformLayout();
            this.Gm0I8IMbovt.EndInit();
            base.ResumeLayout(false);
            base.PerformLayout();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        public void zi4Ikcx59f5()
        {
            MyRes res = new MyRes("Forms,CodePageOptions");
            base.tab1.Text = res.Get("");
            this.tZHIkzBjfLX.Text = res.Get("EnableCodeCompletion");
            this.avZI8ZLh5rD.Text = res.Get("EnableVirtualSpace");
            this.JSaI8o2L8Mq.Text = res.Get("UseSpaces");
            this.xY7I82B8WF6.Text = res.Get("AllowOutlining");
            this.l12I8VDa7Ff.Text = res.Get("LineNumbers");
            this.eaeI8gr3Z9Q.Text = res.Get("TabSize");
        }
    }
}

