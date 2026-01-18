namespace aS5Yhd6FEO2AbtSWaGE
{
    using FastReport.Utils;
    using OPY2nPJf5U9Ht5vxIXu;
    using System;
    using System.ComponentModel;
    using System.Drawing;
    using System.Runtime.CompilerServices;
    using System.Windows.Forms;

    internal class NEEill6acKTbPXgaBAu : Form
    {
        private IContainer ClO259EP2C3;
        public TextBox UNQ25GSFvec;
        public Label lsO253cjQnm;
        private Button lFD25WnuyGB;
        private Button onF25elBZfF;

        [MethodImpl(MethodImplOptions.NoInlining)]
        public NEEill6acKTbPXgaBAu()
        {
            this.rfL25EQu30d();
            this.Font = FNF0rwJJ4ldsuMELpeu.zbAISGfteaM();
            this.Text = Res.Get("Forms,QueryBuilder,Alias");
            this.lsO253cjQnm.Text = Res.Get("Forms,QueryBuilder,InputAlias");
            this.lFD25WnuyGB.Text = Res.Get("Buttons,OK");
            this.onF25elBZfF.Text = Res.Get("Buttons,Cancel");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        protected override void Dispose(bool  )
        {
            if (  && (this.ClO259EP2C3 != null))
            {
                this.ClO259EP2C3.Dispose();
            }
            base.Dispose( );
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void HN325U3vjNq(object  , EventArgs  )
        {
            this.UNQ25GSFvec.Select();
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void rfL25EQu30d()
        {
            this.UNQ25GSFvec = new TextBox();
            this.lsO253cjQnm = new Label();
            this.lFD25WnuyGB = new Button();
            this.onF25elBZfF = new Button();
            base.SuspendLayout();
            this.UNQ25GSFvec.Location = new Point(11, 0x1c);
            this.UNQ25GSFvec.Name = "TextBox";
            this.UNQ25GSFvec.Size = new Size(0xf4, 0x15);
            this.UNQ25GSFvec.TabIndex = 0;
            this.lsO253cjQnm.AutoSize = true;
            this.lsO253cjQnm.Location = new Point(12, 12);
            this.lsO253cjQnm.Name = "TextLabel";
            this.lsO253cjQnm.Size = new Size(0x23, 13);
            this.lsO253cjQnm.TabIndex = 1;
            this.lsO253cjQnm.Text = "label1";
            this.lFD25WnuyGB.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.lFD25WnuyGB.DialogResult = DialogResult.OK;
            this.lFD25WnuyGB.Location = new Point(0x36, 0x3f);
            this.lFD25WnuyGB.Name = "button1";
            this.lFD25WnuyGB.Size = new Size(0x4b, 0x17);
            this.lFD25WnuyGB.TabIndex = 1;
            this.lFD25WnuyGB.Text = "Ok";
            this.lFD25WnuyGB.UseVisualStyleBackColor = true;
            this.onF25elBZfF.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            this.onF25elBZfF.DialogResult = DialogResult.Cancel;
            this.onF25elBZfF.Location = new Point(0x87, 0x3f);
            this.onF25elBZfF.Name = "button2";
            this.onF25elBZfF.Size = new Size(0x4b, 0x17);
            this.onF25elBZfF.TabIndex = 3;
            this.onF25elBZfF.Text = "Cancel";
            this.onF25elBZfF.UseVisualStyleBackColor = true;
            base.AcceptButton = this.lFD25WnuyGB;
            base.AutoScaleDimensions = new SizeF(6f, 13f);
            base.AutoScaleMode = AutoScaleMode.Font;
            base.ClientSize = new Size(0x10b, 0x62);
            base.Controls.Add(this.onF25elBZfF);
            base.Controls.Add(this.lFD25WnuyGB);
            base.Controls.Add(this.lsO253cjQnm);
            base.Controls.Add(this.UNQ25GSFvec);
            this.Font = new Font("Tahoma", 8.25f, FontStyle.Regular, GraphicsUnit.Point, 0xcc);
            base.FormBorderStyle = FormBorderStyle.FixedDialog;
            base.Name = "InputBox";
            base.StartPosition = FormStartPosition.CenterParent;
            this.Text = "InputBox";
            base.Load += new EventHandler(this.HN325U3vjNq);
            base.ResumeLayout(false);
            base.PerformLayout();
        }
    }
}

